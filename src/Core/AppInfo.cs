using System.Reflection;

namespace ADPasswordReminder.Core;

public static class AppInfo
{
    public const string Name = "ADPassword-Reminder";
    public const string RepositoryUrl = "https://github.com/MrLordChris/ADPassword-Reminder";

    /// <summary>Version taken from Directory.Build.props (single source of truth).</summary>
    public static string Version
    {
        get
        {
            var v = typeof(AppInfo).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                    ?? "1.0.0";
            var plus = v.IndexOf('+');
            return plus > 0 ? v[..plus] : v;
        }
    }
}
