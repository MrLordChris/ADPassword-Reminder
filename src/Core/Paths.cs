namespace ADPasswordReminder.Core;

/// <summary>Central paths. All data lives under C:\ProgramData\ADPasswordReminder.</summary>
public static class Paths
{
    public const string ServiceName = "ADPasswordReminder";

    public static readonly string DataDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "ADPasswordReminder");

    public static string ConfigFile => Path.Combine(DataDir, "config.json");
    public static string StateFile => Path.Combine(DataDir, "state.json");
    public static string StatusFile => Path.Combine(DataDir, "status.json");
    public static string TriggerFile => Path.Combine(DataDir, "run.trigger");
    public static string LogDir => Path.Combine(DataDir, "Logs");

    public static void EnsureDirs()
    {
        Directory.CreateDirectory(DataDir);
        Directory.CreateDirectory(LogDir);
    }
}
