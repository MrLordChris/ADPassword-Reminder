using System.Diagnostics;

namespace ADPasswordReminder.Core;

public static class AppLog
{
    const string EventSource = "ADPasswordReminder";
    static readonly object Gate = new();

    public static int RetentionDays { get; set; } = 30;

    public static void Info(string message, bool eventLog = false) =>
        Write("INFO", message, eventLog ? EventLogEntryType.Information : null);

    public static void Warn(string message) => Write("WARN", message, EventLogEntryType.Warning);
    public static void Error(string message) => Write("ERROR", message, EventLogEntryType.Error);

    static void Write(string level, string message, EventLogEntryType? eventType)
    {
        try
        {
            Paths.EnsureDirs();
            var file = Path.Combine(Paths.LogDir, $"{DateTime.Now:yyyy-MM-dd}.log");
            lock (Gate)
            {
                File.AppendAllText(file,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {level,-5} | {message}{Environment.NewLine}");
            }
        }
        catch { /* logging must never disturb the program flow */ }

        if (eventType != null)
        {
            try { EventLog.WriteEntry(EventSource, message, eventType.Value); } catch { }
        }
    }

    /// <summary>Creates the event log source (needs admin rights; the service tries this on start).</summary>
    public static void EnsureEventSource()
    {
        try
        {
            if (!EventLog.SourceExists(EventSource))
                EventLog.CreateEventSource(EventSource, "Application");
        }
        catch { }
    }

    /// <summary>Deletes log files older than the retention period.</summary>
    public static void Cleanup()
    {
        try
        {
            if (!Directory.Exists(Paths.LogDir)) return;
            var limit = DateTime.Now.AddDays(-Math.Max(1, RetentionDays));
            foreach (var f in Directory.GetFiles(Paths.LogDir, "*.log"))
                if (File.GetLastWriteTime(f) < limit) File.Delete(f);
        }
        catch { }
    }

    /// <summary>Last lines of the newest log file.</summary>
    public static string ReadTail(int lines)
    {
        try
        {
            if (!Directory.Exists(Paths.LogDir)) return "";
            var file = Directory.GetFiles(Paths.LogDir, "*.log").OrderByDescending(f => f).FirstOrDefault();
            if (file == null) return "";
            using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var sr = new StreamReader(fs);
            var all = new Queue<string>();
            string? line;
            while ((line = sr.ReadLine()) != null)
            {
                all.Enqueue(line);
                if (all.Count > lines) all.Dequeue();
            }
            return string.Join(Environment.NewLine, all);
        }
        catch (Exception ex) { return "Could not read log: " + ex.Message; }
    }
}
