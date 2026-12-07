using System.Diagnostics;
using ADPasswordReminder.Core;

namespace ADPasswordReminder.Gui;

public partial class MainForm : Form
{
    static string T(string key, params object[] args) => Localizer.T(key, args);

    AppConfig _cfg;
    string _passProtected;
    bool _loading = true;
    TextBox? _lastTemplateBox;
    SplitContainer? _tplSplit;
    readonly ToolTip _tip = new() { AutoPopDelay = 8000 };

    public bool RestartRequested { get; private set; }
    public AppConfig PendingConfig { get; private set; }

    readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    readonly ComboBox cmbLang = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };

    // Active Directory
    readonly TextBox txtOrg = new();
    readonly ListBox lstBases = new();
    readonly TextBox txtNewBase = new();
    readonly TextBox txtInclude = new();
    readonly TextBox txtExclude = new();
    readonly CheckBox chkCcManager = new() { AutoSize = true };
    readonly NumericUpDown numManagerDays = new() { Minimum = 0, Maximum = 60, Value = 3, Width = 60 };

    // SMTP
    readonly TextBox txtServer = new();
    readonly NumericUpDown numPort = new() { Minimum = 1, Maximum = 65535, Value = 587 };
    readonly ComboBox cmbSecurity = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly CheckBox chkAcceptCert = new() { AutoSize = true };
    readonly CheckBox chkAuth = new() { AutoSize = true };
    readonly TextBox txtUser = new();
    readonly TextBox txtPass = new() { UseSystemPasswordChar = true };
    readonly TextBox txtFrom = new(), txtFromName = new(), txtReplyTo = new(), txtBcc = new();

    // Schedule & report
    readonly DateTimePicker dtpTime = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true };
    readonly TextBox txtDays = new();
    readonly CheckBox chkDryRun = new() { AutoSize = true };
    readonly NumericUpDown numLogDays = new() { Minimum = 1, Maximum = 365, Value = 30 };
    readonly CheckBox chkSummary = new() { AutoSize = true };
    readonly TextBox txtSummaryTo = new();
    readonly CheckBox chkSummaryActivity = new() { AutoSize = true };

    // Mail template
    readonly TextBox txtSubject = new();
    readonly TextBox txtOverrides = new() { Multiline = true, ScrollBars = ScrollBars.Vertical };
    readonly TextBox txtLogo = new();
    readonly TextBox txtBody = new() { Multiline = true, ScrollBars = ScrollBars.Both, WordWrap = false, AcceptsReturn = true, Font = new Font("Consolas", 9f) };
    readonly WebBrowser browser = new() { Dock = DockStyle.Fill, ScriptErrorsSuppressed = true };
    readonly Label lblSubjectPreview = new() { Dock = DockStyle.Top, Height = 28, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

    // Test mail
    readonly TextBox txtTestTo = new();
    readonly TextBox txtTestUser = new();
    readonly NumericUpDown numTestDays = new() { Minimum = 0, Maximum = 60, Value = 7 };
    readonly Button btnTest = new() { Height = 30 };
    readonly TextBox txtTestResult = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

    // Overview
    readonly NumericUpDown numDays = new() { Minimum = 1, Maximum = 365, Value = 30, Width = 60 };
    readonly DataGridView dgv = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect
    };
    readonly TextBox txtLog = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Font = new Font("Consolas", 9f) };
    readonly Button btnRefresh = new() { AutoSize = true };
    readonly Button btnDry = new() { AutoSize = true };

    // Service
    readonly Label lblSvc = new() { AutoSize = true, Font = new Font("Segoe UI", 11f, FontStyle.Bold) };
    readonly Label lblLast = new() { AutoSize = false, Width = 800, Height = 60 };

    public MainForm(AppConfig cfg)
    {
        _cfg = cfg;
        PendingConfig = cfg;
        _passProtected = cfg.Smtp.PasswordProtected;

        Text = AppInfo.Name;
        Width = 1000;
        Height = 780;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9f);

        BuildAdTab();
        BuildSmtpTab();
        BuildScheduleTab();
        BuildTemplateTab();
        BuildTestTab();
        BuildOverviewTab();
        BuildServiceTab();
        BuildAboutTab();

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 48 };
        bottom.Controls.Add(Btn(T("btn.save"), 14, 9, 110, SaveClick));
        bottom.Controls.Add(Btn(T("btn.close"), 134, 9, 110, (_, _) => Close()));
        bottom.Controls.Add(new Label { Text = T("lbl.language"), Left = 274, Top = 15, Width = 70, Height = 20 });
        cmbLang.Left = 346;
        cmbLang.Top = 11;
        foreach (var l in Localizer.Languages) cmbLang.Items.Add(l.Name);
        cmbLang.SelectedIndex = Math.Max(0, Array.FindIndex(Localizer.Languages, l => l.Code == Localizer.Language));
        cmbLang.SelectedIndexChanged += LanguageChanged;
        bottom.Controls.Add(cmbLang);

        // Repository link and version, bottom right
        var info = new FlowLayoutPanel
        {
            Dock = DockStyle.Right, AutoSize = true, WrapContents = false,
            FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 15, 14, 0)
        };
        info.Controls.Add(new Label { Text = T("lbl.version", AppInfo.Version), AutoSize = true, Margin = new Padding(14, 0, 0, 0) });
        var link = new LinkLabel { Text = "GitHub", AutoSize = true };
        link.LinkClicked += (_, _) => OpenUrl(AppInfo.RepositoryUrl);
        info.Controls.Add(link);
        bottom.Controls.Add(info);

        Controls.Add(tabs);     // Fill first, then the edge panels
        Controls.Add(bottom);

        Load += (_, _) =>
        {
            try { if (_tplSplit != null) _tplSplit.SplitterDistance = 520; } catch { }
        };

        LoadForm(_cfg);
        _loading = false;
        RefreshServiceInfo();
        RefreshLog();

        var timer = new System.Windows.Forms.Timer { Interval = 3000 };
        timer.Tick += (_, _) => RefreshServiceInfo();
        timer.Start();
    }

    // ---------- helpers ----------

    TabPage NewTab(string title)
    {
        var p = new TabPage(title) { AutoScroll = true, Padding = new Padding(8) };
        tabs.TabPages.Add(p);
        return p;
    }

    int Row(TabPage p, int y, string label, Control c, int width = 420)
    {
        if (label.Length > 0)
            p.Controls.Add(new Label { Text = label, Left = 14, Top = y + 3, Width = 300, Height = 20 });
        c.Left = 320;
        c.Top = y;
        if (c is not CheckBox) c.Width = width;
        p.Controls.Add(c);
        return y + Math.Max(c.Height, 24) + 8;
    }

    static Button Btn(string text, int x, int y, int w, EventHandler onClick)
    {
        var b = new Button { Text = text, Left = x, Top = y, Width = w, Height = 28 };
        b.Click += onClick;
        return b;
    }

    static Label Hint(string text, int x, int y, int w, int h = 40) =>
        new() { Text = text, Left = x, Top = y, Width = w, Height = h, ForeColor = Color.DimGray };

    public static void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
    }

    // ---------- tabs ----------

    void BuildAdTab()
    {
        var p = NewTab(T("tab.ad"));
        int y = 14;
        y = Row(p, y, T("ad.org"), txtOrg);

        p.Controls.Add(new Label { Text = T("ad.bases"), Left = 14, Top = y, Width = 600, Height = 20 });
        y += 24;
        lstBases.SetBounds(14, y, 600, 100);
        p.Controls.Add(lstBases);
        p.Controls.Add(Btn(T("btn.pickOus"), 630, y, 170, PickOus));
        p.Controls.Add(Btn(T("btn.removeSel"), 630, y + 36, 170, (_, _) =>
        {
            if (lstBases.SelectedIndex >= 0) lstBases.Items.RemoveAt(lstBases.SelectedIndex);
        }));
        y += 108;
        txtNewBase.SetBounds(14, y, 600, 23);
        p.Controls.Add(txtNewBase);
        p.Controls.Add(Btn(T("btn.addDn"), 630, y - 2, 170, AddBase));
        y += 40;

        y = Row(p, y, T("ad.include"), txtInclude, 560);
        y = Row(p, y, T("ad.exclude"), txtExclude, 560);
        p.Controls.Add(Hint(T("ad.groupHint"), 14, y, 780, 36));
        y += 44;

        chkCcManager.Text = T("ad.ccManager");
        chkCcManager.Left = 14; chkCcManager.Top = y;
        p.Controls.Add(chkCcManager);
        y += 28;
        p.Controls.Add(new Label { Text = T("ad.ccFrom"), Left = 34, Top = y + 3, Width = 280, Height = 20 });
        numManagerDays.Left = 320; numManagerDays.Top = y;
        p.Controls.Add(numManagerDays);
        p.Controls.Add(new Label { Text = T("lbl.days"), Left = 390, Top = y + 3, Width = 80, Height = 20 });
    }

    void BuildSmtpTab()
    {
        var p = NewTab(T("tab.smtp"));
        int y = 14;
        cmbSecurity.Items.AddRange(new object[] { T("smtp.secNone"), T("smtp.secStartTls"), T("smtp.secSsl") });
        cmbSecurity.SelectedIndexChanged += (_, _) =>
        {
            if (_loading) return;
            var port = (int)numPort.Value;
            if (port is 25 or 465 or 587)
                numPort.Value = cmbSecurity.SelectedIndex switch { 0 => 25, 1 => 587, _ => 465 };
        };
        chkAuth.CheckedChanged += (_, _) => { txtUser.Enabled = txtPass.Enabled = chkAuth.Checked; };
        chkAcceptCert.Text = T("smtp.acceptCert");
        chkAuth.Text = T("smtp.useAuth");

        y = Row(p, y, T("smtp.server"), txtServer);
        y = Row(p, y, T("smtp.security"), cmbSecurity, 280);
        y = Row(p, y, T("smtp.port"), numPort, 90);
        y = Row(p, y, "", chkAcceptCert);
        y = Row(p, y, "", chkAuth);
        y = Row(p, y, T("smtp.user"), txtUser);
        y = Row(p, y, T("smtp.password"), txtPass);
        y += 8;
        y = Row(p, y, T("smtp.from"), txtFrom);
        y = Row(p, y, T("smtp.fromName"), txtFromName);
        y = Row(p, y, T("smtp.replyTo"), txtReplyTo);
        y = Row(p, y, T("smtp.bcc"), txtBcc);
    }

    void BuildScheduleTab()
    {
        var p = NewTab(T("tab.schedule"));
        int y = 14;
        chkDryRun.Text = T("sch.dryRun");
        chkSummary.Text = T("sch.summary");
        chkSummaryActivity.Text = T("sch.onlyActivity");

        y = Row(p, y, T("sch.runAt"), dtpTime, 80);
        y = Row(p, y, T("sch.days"), txtDays, 300);
        p.Controls.Add(Hint(T("sch.daysHint"), 14, y, 780, 40));
        y += 48;
        y = Row(p, y, "", chkDryRun);
        y = Row(p, y, T("sch.logDays"), numLogDays, 80);
        y += 12;
        y = Row(p, y, "", chkSummary);
        y = Row(p, y, T("sch.summaryTo"), txtSummaryTo);
        y = Row(p, y, "", chkSummaryActivity);
        p.Controls.Add(Hint(T("sch.summaryHint"), 14, y, 780, 36));
    }

    static string PlaceholderLabel(string name) => T("ph." + name);

    void BuildTemplateTab()
    {
        var p = NewTab(T("tab.template"));
        var split = new SplitContainer { Dock = DockStyle.Fill };
        _tplSplit = split;
        p.Controls.Add(split);

        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
        void AddRow(Control c, bool fill = false)
        {
            left.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
            c.Dock = DockStyle.Fill;
            left.Controls.Add(c, 0, left.RowCount++);
        }
        static Label L(string t) => new() { Text = t, Height = 20, AutoSize = false };

        AddRow(L(T("tpl.subject")));
        txtSubject.Height = 23;
        AddRow(txtSubject);
        AddRow(L(T("tpl.overrides")));
        txtOverrides.Height = 56;
        AddRow(txtOverrides);
        AddRow(L(T("tpl.logo")));
        var logoPanel = new Panel { Height = 26 };
        txtLogo.Dock = DockStyle.Fill;
        var browseLogo = Btn("…", 0, 0, 40, BrowseLogo);
        browseLogo.Dock = DockStyle.Right;
        logoPanel.Controls.Add(txtLogo);
        logoPanel.Controls.Add(browseLogo);
        AddRow(logoPanel);

        AddRow(L(T("tpl.insert")));
        var phPanel = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true };
        foreach (var name in TemplateEngine.PlaceholderNames)
        {
            var n = name;
            var b = new Button { Text = PlaceholderLabel(n), AutoSize = true, Margin = new Padding(2), Padding = new Padding(4, 0, 4, 0) };
            _tip.SetToolTip(b, "{" + n + "}  –  " + T("phd." + n));
            b.Click += (_, _) => InsertPlaceholder(n);
            phPanel.Controls.Add(b);
        }
        AddRow(phPanel);

        AddRow(L(T("tpl.body")));
        AddRow(txtBody, true);

        var buttons = new FlowLayoutPanel { Height = 36 };
        var btnPrev = new Button { Text = T("btn.preview"), AutoSize = true };
        var btnDef = new Button { Text = T("btn.defaultTpl"), AutoSize = true };
        btnPrev.Click += (_, _) => UpdatePreview();
        btnDef.Click += DefaultTemplateClick;
        buttons.Controls.Add(btnPrev);
        buttons.Controls.Add(btnDef);
        AddRow(buttons);

        txtSubject.Leave += (_, _) => _lastTemplateBox = txtSubject;
        txtOverrides.Leave += (_, _) => _lastTemplateBox = txtOverrides;
        txtBody.Leave += (_, _) => _lastTemplateBox = txtBody;

        split.Panel1.Controls.Add(left);
        split.Panel2.Controls.Add(browser);
        split.Panel2.Controls.Add(lblSubjectPreview);
    }

    void BuildTestTab()
    {
        var p = NewTab(T("tab.test"));
        int y = 14;
        btnTest.Text = T("btn.sendTest");
        y = Row(p, y, T("test.to"), txtTestTo);
        y = Row(p, y, T("test.user"), txtTestUser, 260);
        y = Row(p, y, T("test.days"), numTestDays, 80);
        p.Controls.Add(Hint(T("test.hint"), 14, y, 780, 50));
        y += 58;
        btnTest.SetBounds(320, y, 200, 30);
        btnTest.Click += TestClick;
        p.Controls.Add(btnTest);
        y += 44;
        txtTestResult.SetBounds(14, y, 780, 200);
        p.Controls.Add(txtTestResult);
    }

    void BuildOverviewTab()
    {
        var p = NewTab(T("tab.overview"));
        dgv.Columns.Add("name", T("ov.colName"));
        dgv.Columns.Add("sam", T("ov.colUser"));
        dgv.Columns.Add("mail", T("ov.colMail"));
        dgv.Columns.Add("expiry", T("ov.colExpiry"));
        dgv.Columns.Add("days", T("ov.colDays"));
        dgv.Columns.Add("last", T("ov.colLast"));

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
        split.Panel1.Controls.Add(dgv);

        var logTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34 };
        logTop.Controls.Add(new Label { Text = T("ov.log"), AutoSize = true, Margin = new Padding(3, 8, 8, 0) });
        var btnLog = new Button { Text = T("btn.refreshLog"), AutoSize = true };
        btnLog.Click += (_, _) => RefreshLog();
        logTop.Controls.Add(btnLog);
        split.Panel2.Controls.Add(txtLog);
        split.Panel2.Controls.Add(logTop);

        btnRefresh.Text = T("btn.load");
        btnDry.Text = T("btn.dryRunLocal");
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
        top.Controls.Add(new Label { Text = T("ov.within"), AutoSize = true, Margin = new Padding(3, 8, 3, 0) });
        top.Controls.Add(numDays);
        top.Controls.Add(new Label { Text = T("ov.daysExpire"), AutoSize = true, Margin = new Padding(3, 8, 12, 0) });
        top.Controls.Add(btnRefresh);
        top.Controls.Add(btnDry);
        btnRefresh.Click += RefreshUsers;
        btnDry.Click += DryRunClick;

        p.Controls.Add(split);   // Fill first
        p.Controls.Add(top);
    }

    void BuildServiceTab()
    {
        var p = NewTab(T("tab.service"));
        lblSvc.Left = 14; lblSvc.Top = 16;
        p.Controls.Add(lblSvc);
        p.Controls.Add(Btn(T("btn.start"), 14, 56, 120, (_, _) => SvcAction(StartSvc)));
        p.Controls.Add(Btn(T("btn.stop"), 144, 56, 120, (_, _) => SvcAction(StopSvc)));
        p.Controls.Add(Btn(T("btn.restart"), 274, 56, 120, (_, _) => SvcAction(sc => { StopSvc(sc); StartSvc(sc); })));
        p.Controls.Add(Btn(T("btn.runNow"), 14, 104, 220, RunNowClick));
        p.Controls.Add(Hint(T("svc.hint"), 14, 140, 780, 54));
        lblLast.Left = 14; lblLast.Top = 206;
        p.Controls.Add(lblLast);
    }

    void BuildAboutTab()
    {
        var p = NewTab(T("tab.about"));

        var title = new Label
        {
            Text = $"{AppInfo.Name}  {T("lbl.version", AppInfo.Version)}",
            Left = 14, Top = 14, AutoSize = true, Font = new Font("Segoe UI", 12f, FontStyle.Bold)
        };
        p.Controls.Add(title);

        p.Controls.Add(new Label { Text = T("about.repo"), Left = 14, Top = 50, AutoSize = true });
        var link = new LinkLabel { Text = AppInfo.RepositoryUrl, Left = 120, Top = 50, AutoSize = true };
        link.LinkClicked += (_, _) => OpenUrl(AppInfo.RepositoryUrl);
        p.Controls.Add(link);

        var info = new TextBox
        {
            Left = 14, Top = 84, Width = 900, Height = 520, Multiline = true, ReadOnly = true,
            ScrollBars = ScrollBars.Vertical, BackColor = SystemColors.Window,
            Text = T("about.text").Replace("\r\n", "\n").Replace("\n", "\r\n")
        };
        p.Controls.Add(info);
    }
}
