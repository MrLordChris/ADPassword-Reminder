using System.Net;
using System.ServiceProcess;
using System.Text;
using ADPasswordReminder.Core;

namespace ADPasswordReminder.Gui;

public partial class MainForm
{
    // ---------- form <-> configuration ----------

    void LoadForm(AppConfig c)
    {
        txtOrg.Text = c.Organization;
        lstBases.Items.Clear();
        foreach (var b in c.Ad.SearchBases) lstBases.Items.Add(b);
        txtInclude.Text = c.Ad.IncludeGroupDn;
        txtExclude.Text = c.Ad.ExcludeGroupDn;
        chkCcManager.Checked = c.Ad.CcManager;
        numManagerDays.Value = Math.Clamp(c.Ad.ManagerFromDays, 0, 60);

        txtServer.Text = c.Smtp.Server;
        cmbSecurity.SelectedIndex = Math.Clamp((int)c.Smtp.Security, 0, 2);
        numPort.Value = Math.Clamp(c.Smtp.Port, 1, 65535);   // set after the security option
        chkAcceptCert.Checked = c.Smtp.AcceptInvalidCertificate;
        chkAuth.Checked = c.Smtp.UseAuth;
        txtUser.Enabled = txtPass.Enabled = chkAuth.Checked;
        txtUser.Text = c.Smtp.User;
        txtPass.Clear();
        UpdatePassHint();
        txtFrom.Text = c.Smtp.From;
        txtFromName.Text = c.Smtp.FromName;
        txtReplyTo.Text = c.Smtp.ReplyTo;
        txtBcc.Text = c.Smtp.Bcc;

        dtpTime.Value = TimeSpan.TryParse(c.Schedule.RunTime, out var t) ? DateTime.Today.Add(t) : DateTime.Today.AddHours(7);
        txtDays.Text = string.Join(",", c.Schedule.NotifyDays);
        chkDryRun.Checked = c.DryRun;
        numLogDays.Value = Math.Clamp(c.LogRetentionDays, 1, 365);
        chkSummary.Checked = c.Summary.Enabled;
        txtSummaryTo.Text = c.Summary.Recipients;
        chkSummaryActivity.Checked = c.Summary.OnlyOnActivity;

        txtSubject.Text = c.Template.Subject;
        txtOverrides.Lines = c.Template.SubjectOverrides
            .OrderByDescending(k => k.Key).Select(k => $"{k.Key}={k.Value}").ToArray();
        txtLogo.Text = c.Template.LogoPath;
        txtBody.Text = ToCrLf(c.Template.BodyHtml);
        UpdatePreview();
    }

    static string ToCrLf(string s) => s.Replace("\r\n", "\n").Replace("\n", "\r\n");

    AdSettings ReadAd() => new()
    {
        SearchBases = lstBases.Items.Cast<string>().ToList(),
        IncludeGroupDn = txtInclude.Text.Trim(),
        ExcludeGroupDn = txtExclude.Text.Trim(),
        CcManager = chkCcManager.Checked,
        ManagerFromDays = (int)numManagerDays.Value
    };

    AppConfig ReadForm()
    {
        var c = new AppConfig
        {
            Language = Localizer.Language,
            Organization = txtOrg.Text.Trim(),
            Ad = ReadAd(),
            DryRun = chkDryRun.Checked,
            LogRetentionDays = (int)numLogDays.Value
        };

        c.Smtp.Server = txtServer.Text.Trim();
        c.Smtp.Port = (int)numPort.Value;
        c.Smtp.Security = (SmtpSecurity)Math.Max(0, cmbSecurity.SelectedIndex);
        c.Smtp.AcceptInvalidCertificate = chkAcceptCert.Checked;
        c.Smtp.UseAuth = chkAuth.Checked;
        c.Smtp.User = txtUser.Text.Trim();
        c.Smtp.PasswordProtected = string.IsNullOrEmpty(txtPass.Text) ? _passProtected : SecretProtector.Protect(txtPass.Text);
        c.Smtp.From = txtFrom.Text.Trim();
        c.Smtp.FromName = txtFromName.Text.Trim();
        c.Smtp.ReplyTo = txtReplyTo.Text.Trim();
        c.Smtp.Bcc = txtBcc.Text.Trim();

        c.Schedule.RunTime = dtpTime.Value.ToString("HH:mm");
        c.Schedule.NotifyDays = ParseDays(txtDays.Text);

        c.Summary.Enabled = chkSummary.Checked;
        c.Summary.Recipients = txtSummaryTo.Text.Trim();
        c.Summary.OnlyOnActivity = chkSummaryActivity.Checked;

        c.Template.Subject = txtSubject.Text;
        c.Template.BodyHtml = txtBody.Text.Replace("\r\n", "\n");
        c.Template.LogoPath = txtLogo.Text.Trim();
        c.Template.SubjectOverrides = new Dictionary<int, string>();
        foreach (var line in txtOverrides.Lines)
        {
            var i = line.IndexOf('=');
            if (i > 0 && int.TryParse(line[..i].Trim(), out var d) && line[(i + 1)..].Trim() is { Length: > 0 } text)
                c.Template.SubjectOverrides[d] = text;
        }
        return c;
    }

    static List<int> ParseDays(string text)
    {
        var list = new List<int>();
        foreach (var part in text.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(part, out var d) || d < 0 || d > 365)
                throw new FormatException(T("err.badDay", part));
            list.Add(d);
        }
        if (list.Count == 0) throw new FormatException(T("err.noDay"));
        return list.Distinct().OrderByDescending(x => x).ToList();
    }

    void UpdatePassHint() =>
        txtPass.PlaceholderText = _passProtected.Length > 0 ? T("smtp.passStored") : "";

    void Err(string message) =>
        MessageBox.Show(this, message, T("title.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);

    // ---------- save ----------

    void SaveClick(object? sender, EventArgs e)
    {
        try
        {
            var c = ReadForm();
            JsonStore.Save(Paths.ConfigFile, c);
            _cfg = c;
            _passProtected = c.Smtp.PasswordProtected;
            txtPass.Clear();
            UpdatePassHint();
            MessageBox.Show(this, T("msg.saved"), T("title.saved"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { Err(ex.Message); }
    }

    // ---------- language ----------

    static string Norm(string s) => s.Replace("\r\n", "\n").Trim();

    /// <summary>If subject/body still equal the default template of the old language, switch them to the new language.</summary>
    static void ApplyLanguageDefaults(AppConfig c, string oldLang, string newLang)
    {
        if (Norm(c.Template.Subject) == Norm(DefaultTemplate.GetSubject(oldLang)))
            c.Template.Subject = DefaultTemplate.GetSubject(newLang);
        if (Norm(c.Template.BodyHtml) == Norm(DefaultTemplate.GetBodyHtml(oldLang)))
            c.Template.BodyHtml = DefaultTemplate.GetBodyHtml(newLang);
        c.Language = newLang;
    }

    void LanguageChanged(object? sender, EventArgs e)
    {
        if (_loading || cmbLang.SelectedIndex < 0) return;
        var newLang = Localizer.Languages[cmbLang.SelectedIndex].Code;
        var oldLang = Localizer.Language;
        if (newLang == oldLang) return;

        AppConfig pending;
        try { pending = ReadForm(); }
        catch { pending = _cfg; }   // invalid input: fall back to the last saved state
        ApplyLanguageDefaults(pending, oldLang, newLang);

        // The language choice itself is stored immediately (also used for the language of the mails).
        try
        {
            var disk = JsonStore.Load<AppConfig>(Paths.ConfigFile);
            ApplyLanguageDefaults(disk, disk.Language, newLang);
            JsonStore.Save(Paths.ConfigFile, disk);
        }
        catch { }

        PendingConfig = pending;
        RestartRequested = true;
        Close();
    }

    // ---------- Active Directory ----------

    void PickOus(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var ous = AdService.ListOus();
            Cursor = Cursors.Default;
            using var dlg = new OuPickerForm(ous, lstBases.Items.Cast<string>());
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                lstBases.Items.Clear();
                foreach (var dn in dlg.Selected) lstBases.Items.Add(dn);
            }
        }
        catch (Exception ex)
        {
            Cursor = Cursors.Default;
            Err(T("err.loadOus", ex.Message));
        }
    }

    void AddBase(object? sender, EventArgs e)
    {
        var dn = txtNewBase.Text.Trim();
        if (dn.Length == 0 || lstBases.Items.Cast<string>().Contains(dn, StringComparer.OrdinalIgnoreCase)) return;
        lstBases.Items.Add(dn);
        txtNewBase.Clear();
    }

    // ---------- mail template ----------

    void InsertPlaceholder(string name)
    {
        var box = _lastTemplateBox ?? txtBody;
        box.SelectedText = "{" + name + "}";   // inserted at the cursor position (replaces a selection)
        box.Focus();
        if (ReferenceEquals(box, txtBody) || ReferenceEquals(box, txtSubject)) UpdatePreview();
    }

    void BrowseLogo(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Filter = T("dlg.imageFilter") };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            txtLogo.Text = dlg.FileName;
            UpdatePreview();
        }
    }

    void DefaultTemplateClick(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, T("msg.resetTpl"), T("title.defaultTpl"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        txtSubject.Text = DefaultTemplate.GetSubject(Localizer.Language);
        txtBody.Text = ToCrLf(DefaultTemplate.GetBodyHtml(Localizer.Language));
        txtOverrides.Clear();
        UpdatePreview();
    }

    void UpdatePreview()
    {
        try
        {
            var cfg = new AppConfig { Organization = txtOrg.Text.Trim() };
            cfg.Template.LogoPath = txtLogo.Text.Trim();
            cfg.Smtp.From = txtFrom.Text.Trim();
            cfg.Smtp.ReplyTo = txtReplyTo.Text.Trim();
            var user = new AdUser("jdoe", "John Doe", "John", "Doe",
                "john.doe@example.com", DateTime.Today.AddDays(7).AddHours(14), null);
            var policy = new PasswordPolicy { MinLength = 12, MaxAgeDays = 120, History = 5, Complexity = true };
            var values = ReminderRunner.BuildValues(cfg, policy, user, 7);

            lblSubjectPreview.Text = "  " + T("tpl.subjectPrefix") + " " + TemplateEngine.Render(txtSubject.Text, values, false);
            var html = TemplateEngine.Render(txtBody.Text.Replace("\r\n", "\n"), values, true, new HashSet<string> { "Logo" });
            if (File.Exists(cfg.Template.LogoPath))
                html = html.Replace("cid:logo", new Uri(cfg.Template.LogoPath).AbsoluteUri);
            browser.DocumentText = html;
        }
        catch (Exception ex)
        {
            browser.DocumentText = "<pre>" + WebUtility.HtmlEncode(ex.Message) + "</pre>";
        }
    }

    // ---------- test mail ----------

    async void TestClick(object? sender, EventArgs e)
    {
        btnTest.Enabled = false;
        txtTestResult.Text = T("test.sending");
        try
        {
            var cfg = ReadForm();
            cfg.Smtp.Bcc = "";
            if (string.IsNullOrWhiteSpace(cfg.Smtp.Server)) throw new InvalidOperationException(T("err.needServer"));
            if (string.IsNullOrWhiteSpace(cfg.Smtp.From)) throw new InvalidOperationException(T("err.needFrom"));
            var to = txtTestTo.Text.Trim();
            if (to.Length == 0) throw new InvalidOperationException(T("err.needTo"));

            var days = (int)numTestDays.Value;

            PasswordPolicy policy;
            try { policy = await Task.Run(() => AdService.GetPolicy()); }
            catch { policy = new PasswordPolicy { MinLength = 12, MaxAgeDays = 120, History = 5, Complexity = true }; }

            AdUser user;
            var sam = txtTestUser.Text.Trim();
            if (sam.Length > 0)
            {
                var found = await Task.Run(() => AdService.GetUserBySam(sam));
                user = found ?? throw new InvalidOperationException(T("err.userNotFound", sam));
                user = user with { Mail = to, Expiry = user.Expiry ?? DateTime.Today.AddDays(days) };
            }
            else
            {
                user = new AdUser("jdoe", "John Doe", "John", "Doe", to, DateTime.Today.AddDays(days), null);
            }

            var stage = ReminderRunner.StageFor(cfg.Schedule.NotifyDays, days);
            var values = ReminderRunner.BuildValues(cfg, policy, user, days);
            var (subject, html) = ReminderRunner.Render(cfg, values, stage);
            var message = MailService.Build(cfg, to, null, "[TEST] " + subject, html);
            await MailService.SendAsync(cfg.Smtp, message);

            txtTestResult.Text = T("test.sent", to, DateTime.Now.ToString("HH:mm:ss"));
        }
        catch (Exception ex)
        {
            txtTestResult.Text = T("test.error") + " " + ex.Message +
                                 (ex.InnerException != null ? Environment.NewLine + ex.InnerException.Message : "");
        }
        finally { btnTest.Enabled = true; }
    }

    // ---------- overview ----------

    async void RefreshUsers(object? sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        Cursor = Cursors.WaitCursor;
        try
        {
            var ad = ReadAd();
            var users = await Task.Run(() => AdService.GetUsers(ad));
            var state = JsonStore.Load<StateFile>(Paths.StateFile);
            var limit = (int)numDays.Value;
            var today = DateTime.Today;

            dgv.Rows.Clear();
            foreach (var u in users.Where(x => x.Expiry != null).OrderBy(x => x.Expiry))
            {
                var expiry = u.Expiry!.Value;
                var days = (expiry.Date - today).Days;
                if (days > limit) continue;

                var last = "–";
                if (state.Users.TryGetValue(u.Sam.ToLowerInvariant(), out var us)
                    && us.ExpiryTicks == expiry.ToUniversalTime().Ticks && us.LastStage != int.MaxValue)
                    last = T("ov.lastSent", us.LastStage, us.LastSentUtc.ToLocalTime().ToString("dd.MM.yyyy"));

                dgv.Rows.Add(u.DisplayName, u.Sam, u.Mail ?? T("ov.noMail"), expiry.ToString("dd.MM.yyyy HH:mm"), days, last);
            }
        }
        catch (Exception ex) { Err(T("err.adQuery", ex.Message)); }
        finally
        {
            btnRefresh.Enabled = true;
            Cursor = Cursors.Default;
        }
    }

    async void DryRunClick(object? sender, EventArgs e)
    {
        btnDry.Enabled = false;
        Cursor = Cursors.WaitCursor;
        try
        {
            var cfg = ReadForm();
            var result = await ReminderRunner.RunAsync(cfg, RunMode.DryRun, CancellationToken.None);
            ShowText(T("title.dryResult"), FormatResult(result));
        }
        catch (Exception ex) { Err(ex.Message); }
        finally
        {
            btnDry.Enabled = true;
            Cursor = Cursors.Default;
        }
    }

    static string FormatResult(RunResult r)
    {
        var sb = new StringBuilder();
        sb.AppendLine(T("res.mode") + " " + (r.Mode == RunMode.DryRun ? T("res.modeDry") : T("res.modeLive")));
        if (r.Error != null) sb.AppendLine(T("test.error") + " " + r.Error);
        sb.AppendLine();
        sb.AppendLine(T("res.mails", r.Entries.Count));
        foreach (var x in r.Entries)
            sb.AppendLine("  " + T("res.entry", T("status." + x.Status), x.Name, x.Mail, x.Expiry.ToString("dd.MM.yyyy"), x.DaysLeft, x.Stage) +
                          (x.Message.Length > 0 ? " – " + x.Message : ""));
        if (r.NoMail.Count > 0)
        {
            sb.AppendLine().AppendLine(T("res.noMail", r.NoMail.Count));
            foreach (var x in r.NoMail) sb.AppendLine("  " + x);
        }
        if (r.ExpiredCount > 0)
        {
            sb.AppendLine().AppendLine(T("res.expired", r.ExpiredCount));
            foreach (var x in r.Expired) sb.AppendLine("  " + x);
        }
        return sb.ToString();
    }

    void ShowText(string title, string text)
    {
        using var f = new Form { Text = title, Width = 900, Height = 600, StartPosition = FormStartPosition.CenterParent, Font = Font };
        f.Controls.Add(new TextBox
        {
            Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false,
            Font = new Font("Consolas", 9f), Text = ToCrLf(text)
        });
        f.ShowDialog(this);
    }

    void RefreshLog()
    {
        txtLog.Text = ToCrLf(AppLog.ReadTail(300));
        txtLog.SelectionStart = txtLog.TextLength;
        txtLog.ScrollToCaret();
    }

    // ---------- service ----------

    void RefreshServiceInfo()
    {
        try
        {
            using var sc = new ServiceController(Paths.ServiceName);
            var text = sc.Status switch
            {
                ServiceControllerStatus.Running => T("svc.running"),
                ServiceControllerStatus.Stopped => T("svc.stopped"),
                ServiceControllerStatus.StartPending => T("svc.starting"),
                ServiceControllerStatus.StopPending => T("svc.stopping"),
                _ => sc.Status.ToString()
            };
            lblSvc.Text = T("svc.status") + " " + text;
        }
        catch { lblSvc.Text = T("svc.status") + " " + T("svc.notInstalled"); }

        var st = JsonStore.Load<ServiceStatus>(Paths.StatusFile);
        var r = st.LastRun;
        lblLast.Text = r == null
            ? T("svc.lastNone")
            : T("svc.last", r.StartedAt.ToString("dd.MM.yyyy HH:mm"), r.Sent, r.Failed, r.NoMail.Count) +
              (r.Mode == RunMode.DryRun ? " " + T("svc.lastDry") : "") +
              (r.Error != null ? Environment.NewLine + T("test.error") + " " + r.Error : "");
    }

    static void StartSvc(ServiceController sc)
    {
        sc.Refresh();
        if (sc.Status == ServiceControllerStatus.Running) return;
        sc.Start();
        sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(20));
    }

    static void StopSvc(ServiceController sc)
    {
        sc.Refresh();
        if (sc.Status == ServiceControllerStatus.Stopped) return;
        sc.Stop();
        sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(20));
    }

    void SvcAction(Action<ServiceController> action)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            using var sc = new ServiceController(Paths.ServiceName);
            action(sc);
        }
        catch (Exception ex) { Err(T("err.svc", ex.Message)); }
        finally { Cursor = Cursors.Default; }
        RefreshServiceInfo();
    }

    void RunNowClick(object? sender, EventArgs e)
    {
        try
        {
            using var sc = new ServiceController(Paths.ServiceName);
            if (sc.Status != ServiceControllerStatus.Running)
            {
                MessageBox.Show(this, T("msg.svcNotRunning"), T("title.service"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Paths.EnsureDirs();
            File.WriteAllText(Paths.TriggerFile, "live");
            MessageBox.Show(this, T("msg.runRequested"), T("title.service"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { Err(ex.Message); }
    }
}
