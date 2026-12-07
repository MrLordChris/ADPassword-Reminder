namespace ADPasswordReminder.Core;

public enum SmtpSecurity
{
    None = 0,
    StartTls = 1,
    SslOnConnect = 2
}

public class AppConfig
{
    /// <summary>UI and mail language: "en" (default) or "de".</summary>
    public string Language { get; set; } = "en";

    public string Organization { get; set; } = "IT Service";
    public AdSettings Ad { get; set; } = new();
    public SmtpSettings Smtp { get; set; } = new();
    public ScheduleSettings Schedule { get; set; } = new();
    public TemplateSettings Template { get; set; } = new();
    public SummarySettings Summary { get; set; } = new();

    /// <summary>Dry run: nothing is sent and no state is saved.</summary>
    public bool DryRun { get; set; }

    public int LogRetentionDays { get; set; } = 30;
}

public class AdSettings
{
    /// <summary>Distinguished names of the OUs to search. Empty = entire domain.</summary>
    public List<string> SearchBases { get; set; } = new();

    /// <summary>Optional: only members of this group (DN, nested).</summary>
    public string IncludeGroupDn { get; set; } = "";

    /// <summary>Optional: exclude members of this group (DN, nested).</summary>
    public string ExcludeGroupDn { get; set; } = "";

    public bool CcManager { get; set; }

    /// <summary>CC the manager only when the remaining time (days) is at most this value.</summary>
    public int ManagerFromDays { get; set; } = 3;
}

public class SmtpSettings
{
    public string Server { get; set; } = "";
    public int Port { get; set; } = 587;
    public SmtpSecurity Security { get; set; } = SmtpSecurity.StartTls;
    public bool AcceptInvalidCertificate { get; set; }
    public bool UseAuth { get; set; } = true;
    public string User { get; set; } = "";

    /// <summary>Password, encrypted with DPAPI (LocalMachine), Base64.</summary>
    public string PasswordProtected { get; set; } = "";

    public string From { get; set; } = "";
    public string FromName { get; set; } = "";
    public string ReplyTo { get; set; } = "";

    /// <summary>Separate multiple addresses with comma or semicolon.</summary>
    public string Bcc { get; set; } = "";
}

public class ScheduleSettings
{
    /// <summary>Time of the daily run, format HH:mm.</summary>
    public string RunTime { get; set; } = "07:00";

    public List<int> NotifyDays { get; set; } = new() { 21, 14, 7, 5, 4, 3, 2, 1 };
}

public class TemplateSettings
{
    public string Subject { get; set; } = DefaultTemplate.GetSubject("en");

    /// <summary>Different subject per stage (key = notification day).</summary>
    public Dictionary<int, string> SubjectOverrides { get; set; } = new();

    public string BodyHtml { get; set; } = DefaultTemplate.GetBodyHtml("en");

    /// <summary>Optional logo, embedded into the mail and inserted via {Logo}.</summary>
    public string LogoPath { get; set; } = "";
}

public class SummarySettings
{
    public bool Enabled { get; set; }
    public string Recipients { get; set; } = "";

    /// <summary>Only send when something happened (mails sent, errors, missing addresses).</summary>
    public bool OnlyOnActivity { get; set; } = true;
}
