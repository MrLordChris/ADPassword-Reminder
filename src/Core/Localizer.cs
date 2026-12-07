namespace ADPasswordReminder.Core;

/// <summary>
/// Simple string localization (English = default, German selectable).
/// Core strings are defined here; the GUI registers its own strings via Register().
/// </summary>
public static class Localizer
{
    public static readonly (string Code, string Name)[] Languages = { ("en", "English"), ("de", "Deutsch") };

    static readonly Dictionary<string, (string En, string De)> Strings = new();

    public static string Language { get; private set; } = "en";

    public static void SetLanguage(string? code) =>
        Language = string.Equals(code, "de", StringComparison.OrdinalIgnoreCase) ? "de" : "en";

    public static void Register(IDictionary<string, (string En, string De)> items)
    {
        foreach (var kv in items) Strings[kv.Key] = kv.Value;
    }

    public static string T(string key, params object[] args)
    {
        if (!Strings.TryGetValue(key, out var v)) return key;
        var s = Language == "de" && !string.IsNullOrEmpty(v.De) ? v.De : v.En;
        return args.Length > 0 ? string.Format(s, args) : s;
    }

    static Localizer()
    {
        Register(new Dictionary<string, (string, string)>
        {
            ["err.decrypt"] = (
                "The stored password cannot be decrypted (configuration copied from another server?). Please enter it again in the GUI.",
                "Das gespeicherte Passwort kann nicht entschlüsselt werden (Konfiguration von einem anderen Server?). Bitte in der GUI neu eingeben."),
            ["err.domain"] = (
                "Domain not reachable (defaultNamingContext missing). Is this server a domain member?",
                "Domäne nicht erreichbar (defaultNamingContext fehlt). Ist der Server Mitglied einer Domäne?"),
            ["err.nodays"] = (
                "No notification days are configured.",
                "Es sind keine Benachrichtigungstage konfiguriert."),

            ["time.today"] = ("today", "heute"),
            ["time.tomorrow"] = ("tomorrow", "morgen"),
            ["time.inDays"] = ("in {0} days", "in {0} Tagen"),

            ["log.sent"] = ("SENT | {0} | {1} days | stage {2}", "GESENDET | {0} | {1} Tage | Stufe {2}"),
            ["log.failed"] = ("FAILED | {0} | {1}", "FEHLER | {0} | {1}"),
            ["log.runFailed"] = ("Run failed: {0}", "Lauf fehlgeschlagen: {0}"),
            ["log.runDone"] = (
                "Run finished: {0} sent, {1} failed, {2} without email address, {3} expired",
                "Lauf beendet: {0} gesendet, {1} Fehler, {2} ohne Mailadresse, {3} abgelaufen"),
            ["log.summaryFailed"] = ("Summary mail could not be sent: {0}", "Zusammenfassung konnte nicht gesendet werden: {0}"),

            ["run.noMail"] = ("{0} ({1}) – expires {2} ({3:dd.MM.yyyy})", "{0} ({1}) – läuft {2} ab ({3:dd.MM.yyyy})"),
            ["run.expired"] = ("{0} ({1}) – expired on {2:dd.MM.yyyy}", "{0} ({1}) – seit {2:dd.MM.yyyy} abgelaufen"),

            ["sum.subject"] = ("Password reminder: {0} sent, {1} failed", "Kennwort-Erinnerung: {0} gesendet, {1} Fehler"),
            ["sum.title"] = ("Password reminder – summary {0:dd.MM.yyyy HH:mm}", "Kennwort-Erinnerung – Zusammenfassung {0:dd.MM.yyyy HH:mm}"),
            ["sum.counts"] = (
                "Sent: <b>{0}</b> &nbsp; Failed: <b>{1}</b> &nbsp; Without email address: <b>{2}</b> &nbsp; Already expired: <b>{3}</b>",
                "Gesendet: <b>{0}</b> &nbsp; Fehler: <b>{1}</b> &nbsp; Ohne Mailadresse: <b>{2}</b> &nbsp; Bereits abgelaufen: <b>{3}</b>"),
            ["sum.colName"] = ("Name", "Name"),
            ["sum.colMail"] = ("Email", "E-Mail"),
            ["sum.colExpiry"] = ("Expires", "Läuft ab"),
            ["sum.colLeft"] = ("Days left", "Resttage"),
            ["sum.colStatus"] = ("Status", "Status"),
            ["sum.noMail"] = ("Without email address (could not be notified)", "Ohne Mailadresse (konnten nicht benachrichtigt werden)"),
            ["sum.expired"] = ("Already expired", "Bereits abgelaufen"),
            ["sum.expiredPartial"] = ("Already expired (first {0} of {1})", "Bereits abgelaufen (erste {0} von {1})"),

            ["status.Sent"] = ("Sent", "Gesendet"),
            ["status.Error"] = ("Error", "Fehler"),
            ["status.DryRun"] = ("Dry run", "Trockenlauf"),
        });
    }
}
