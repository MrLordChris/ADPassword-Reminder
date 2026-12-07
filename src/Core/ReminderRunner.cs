using System.Net;
using System.Text;

namespace ADPasswordReminder.Core;

public enum RunMode { Live = 0, DryRun = 1 }

public class RunEntry
{
    public string Name { get; set; } = "";
    public string Sam { get; set; } = "";
    public string Mail { get; set; } = "";
    public int DaysLeft { get; set; }
    public DateTime Expiry { get; set; }
    public int Stage { get; set; }
    public string Status { get; set; } = "";   // Sent | Error | DryRun
    public string Message { get; set; } = "";
}

public class RunResult
{
    public DateTime StartedAt { get; set; }
    public DateTime FinishedAt { get; set; }
    public RunMode Mode { get; set; }
    public string? Error { get; set; }
    public int Sent { get; set; }
    public int Failed { get; set; }
    public List<RunEntry> Entries { get; set; } = new();
    public List<string> NoMail { get; set; } = new();
    public List<string> Expired { get; set; } = new();
    public int ExpiredCount { get; set; }
}

public class UserState
{
    public long ExpiryTicks { get; set; }
    public int LastStage { get; set; } = int.MaxValue;
    public DateTime LastSentUtc { get; set; }
}

public class StateFile
{
    public Dictionary<string, UserState> Users { get; set; } = new();
}

public class ServiceStatus
{
    public string LastScheduledDate { get; set; } = "";
    public RunResult? LastRun { get; set; }
}

public static class ReminderRunner
{
    static readonly HashSet<string> RawKeys = new() { "Logo" };

    public static string TimeLeftText(int days) =>
        days <= 0 ? Localizer.T("time.today") : days == 1 ? Localizer.T("time.tomorrow") : Localizer.T("time.inDays", days);

    /// <summary>Effective stage: the smallest configured day that is still &gt;= days left.</summary>
    public static int StageFor(IEnumerable<int> notifyDays, int daysLeft)
    {
        foreach (var d in notifyDays.Where(d => d >= 0).Distinct().OrderBy(d => d))
            if (daysLeft <= d) return d;
        return daysLeft;
    }

    public static Dictionary<string, string> BuildValues(AppConfig cfg, PasswordPolicy policy, AdUser u, int daysLeft)
    {
        var expiry = u.Expiry ?? DateTime.Now.AddDays(daysLeft);
        var logo = !string.IsNullOrWhiteSpace(cfg.Template.LogoPath) && File.Exists(cfg.Template.LogoPath)
            ? "<img src=\"cid:logo\" alt=\"\" style=\"max-height:40px;vertical-align:middle;margin-right:12px;\">"
            : "";
        return new Dictionary<string, string>
        {
            ["DisplayName"] = u.DisplayName,
            ["FirstName"] = u.GivenName,
            ["LastName"] = u.Surname,
            ["Username"] = u.Sam,
            ["Email"] = u.Mail ?? "",
            ["ExpiryDate"] = expiry.ToString("dd.MM.yyyy"),
            ["ExpiryTime"] = expiry.ToString("HH:mm"),
            ["DaysLeft"] = Math.Max(0, daysLeft).ToString(),
            ["TimeLeft"] = TimeLeftText(daysLeft),
            ["MinLength"] = policy.MinLength.ToString(),
            ["MaxAgeDays"] = policy.MaxAgeDays.ToString(),
            ["HistoryCount"] = policy.History.ToString(),
            ["SenderAddress"] = cfg.Smtp.From,
            ["ReplyToAddress"] = string.IsNullOrWhiteSpace(cfg.Smtp.ReplyTo) ? cfg.Smtp.From : cfg.Smtp.ReplyTo,
            ["Organization"] = cfg.Organization,
            ["Logo"] = logo
        };
    }

    public static (string Subject, string Html) Render(AppConfig cfg, Dictionary<string, string> values, int stage)
    {
        var subjectTemplate =
            cfg.Template.SubjectOverrides.TryGetValue(stage, out var s) && !string.IsNullOrWhiteSpace(s)
                ? s
                : cfg.Template.Subject;
        var subject = TemplateEngine.Render(subjectTemplate, values, false);
        var html = TemplateEngine.Render(cfg.Template.BodyHtml, values, true, RawKeys);
        return (subject, html);
    }

    public static async Task<RunResult> RunAsync(AppConfig cfg, RunMode requestedMode, CancellationToken ct)
    {
        Localizer.SetLanguage(cfg.Language);
        var mode = cfg.DryRun ? RunMode.DryRun : requestedMode;
        var res = new RunResult { StartedAt = DateTime.Now, Mode = mode };
        try
        {
            var users = await Task.Run(() => AdService.GetUsers(cfg.Ad), ct);
            var policy = await Task.Run(() => AdService.GetPolicy(), ct);

            var notifyDays = cfg.Schedule.NotifyDays.Where(d => d >= 0).Distinct().OrderBy(d => d).ToList();
            if (notifyDays.Count == 0)
                throw new InvalidOperationException(Localizer.T("err.nodays"));
            var maxDays = notifyDays.Max();

            var state = JsonStore.Load<StateFile>(Paths.StateFile);
            var today = DateTime.Today;
            var managerCache = new Dictionary<string, string?>();

            foreach (var u in users)
            {
                ct.ThrowIfCancellationRequested();
                if (u.Expiry is null) continue;

                var expiry = u.Expiry.Value;
                var daysLeft = (expiry.Date - today).Days;

                if (daysLeft < 0)
                {
                    res.ExpiredCount++;
                    if (res.Expired.Count < 50)
                        res.Expired.Add(Localizer.T("run.expired", u.DisplayName, u.Sam, expiry));
                    continue;
                }
                if (daysLeft > maxDays) continue;

                if (string.IsNullOrWhiteSpace(u.Mail))
                {
                    res.NoMail.Add(Localizer.T("run.noMail", u.DisplayName, u.Sam, TimeLeftText(daysLeft), expiry));
                    continue;
                }

                var key = u.Sam.ToLowerInvariant();
                var ticks = expiry.ToUniversalTime().Ticks;
                if (!state.Users.TryGetValue(key, out var us) || us.ExpiryTicks != ticks)
                {
                    // New cycle (e.g. password was changed): reset state.
                    us = new UserState { ExpiryTicks = ticks };
                    state.Users[key] = us;
                }

                var stage = StageFor(notifyDays, daysLeft);
                if (stage >= us.LastStage) continue; // this or a more urgent stage was already sent

                var entry = new RunEntry
                {
                    Name = u.DisplayName, Sam = u.Sam, Mail = u.Mail,
                    DaysLeft = daysLeft, Expiry = expiry, Stage = stage
                };

                if (mode == RunMode.DryRun)
                {
                    entry.Status = "DryRun";
                    res.Entries.Add(entry);
                    continue;
                }

                try
                {
                    string? cc = null;
                    if (cfg.Ad.CcManager && daysLeft <= cfg.Ad.ManagerFromDays && u.ManagerDn != null)
                    {
                        if (!managerCache.TryGetValue(u.ManagerDn, out cc))
                        {
                            cc = AdService.GetMail(u.ManagerDn);
                            managerCache[u.ManagerDn] = cc;
                        }
                    }

                    var values = BuildValues(cfg, policy, u, daysLeft);
                    var (subject, html) = Render(cfg, values, stage);
                    var message = MailService.Build(cfg, u.Mail, cc, subject, html);
                    await MailService.SendAsync(cfg.Smtp, message, ct);

                    us.LastStage = stage;
                    us.LastSentUtc = DateTime.UtcNow;
                    entry.Status = "Sent";
                    res.Sent++;
                    AppLog.Info(Localizer.T("log.sent", u.Mail, daysLeft, stage));
                    await Task.Delay(200, ct);
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    entry.Status = "Error";
                    entry.Message = ex.Message;
                    res.Failed++;
                    AppLog.Error(Localizer.T("log.failed", u.Mail, ex.Message));
                }
                res.Entries.Add(entry);
            }

            if (mode == RunMode.Live)
            {
                var known = users.Select(x => x.Sam.ToLowerInvariant()).ToHashSet();
                foreach (var k in state.Users.Keys.Where(k => !known.Contains(k)).ToList())
                    state.Users.Remove(k);
                JsonStore.Save(Paths.StateFile, state);

                await SendSummaryAsync(cfg, res, ct);
            }
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            res.Error = ex.Message;
            if (mode == RunMode.Live) AppLog.Error(Localizer.T("log.runFailed", ex.ToString()));
        }
        finally
        {
            res.FinishedAt = DateTime.Now;
            if (mode == RunMode.Live)
                AppLog.Info(Localizer.T("log.runDone", res.Sent, res.Failed, res.NoMail.Count, res.ExpiredCount), true);
        }
        return res;
    }

    static async Task SendSummaryAsync(AppConfig cfg, RunResult r, CancellationToken ct)
    {
        if (!cfg.Summary.Enabled || string.IsNullOrWhiteSpace(cfg.Summary.Recipients)) return;
        var activity = r.Entries.Count > 0 || r.NoMail.Count > 0 || r.Failed > 0;
        if (cfg.Summary.OnlyOnActivity && !activity) return;

        try
        {
            var html = BuildSummaryHtml(r);
            var message = MailService.Build(cfg, cfg.Summary.Recipients, null,
                Localizer.T("sum.subject", r.Sent, r.Failed), html, userMail: false);
            await MailService.SendAsync(cfg.Smtp, message, ct);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            AppLog.Error(Localizer.T("log.summaryFailed", ex.Message));
        }
    }

    static string BuildSummaryHtml(RunResult r)
    {
        static string E(string s) => WebUtility.HtmlEncode(s);
        var sb = new StringBuilder();
        sb.Append("<html><body style='font-family:Segoe UI,Arial,sans-serif;font-size:14px'>");
        sb.Append($"<h3>{E(Localizer.T("sum.title", r.StartedAt))}</h3>");
        sb.Append($"<p>{Localizer.T("sum.counts", r.Sent, r.Failed, r.NoMail.Count, r.ExpiredCount)}</p>");

        if (r.Entries.Count > 0)
        {
            sb.Append("<table cellpadding='4' cellspacing='0' style='border-collapse:collapse;border:1px solid #ccc'>");
            sb.Append($"<tr style='background:#eee'><th>{E(Localizer.T("sum.colName"))}</th><th>{E(Localizer.T("sum.colMail"))}</th>" +
                      $"<th>{E(Localizer.T("sum.colExpiry"))}</th><th>{E(Localizer.T("sum.colLeft"))}</th><th>{E(Localizer.T("sum.colStatus"))}</th></tr>");
            foreach (var e in r.Entries)
                sb.Append($"<tr><td>{E(e.Name)}</td><td>{E(e.Mail)}</td><td>{e.Expiry:dd.MM.yyyy}</td>" +
                          $"<td>{e.DaysLeft}</td><td>{E(Localizer.T("status." + e.Status))}{(e.Message.Length > 0 ? ": " + E(e.Message) : "")}</td></tr>");
            sb.Append("</table>");
        }
        AppendList(sb, Localizer.T("sum.noMail"), r.NoMail);
        AppendList(sb, r.ExpiredCount > r.Expired.Count
            ? Localizer.T("sum.expiredPartial", r.Expired.Count, r.ExpiredCount)
            : Localizer.T("sum.expired"), r.Expired);
        sb.Append("</body></html>");
        return sb.ToString();
    }

    static void AppendList(StringBuilder sb, string title, List<string> items)
    {
        if (items.Count == 0) return;
        sb.Append($"<h4>{WebUtility.HtmlEncode(title)}</h4><ul>");
        foreach (var i in items) sb.Append($"<li>{WebUtility.HtmlEncode(i)}</li>");
        sb.Append("</ul>");
    }
}
