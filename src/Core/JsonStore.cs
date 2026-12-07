using System.Text.Json;

namespace ADPasswordReminder.Core;

public static class JsonStore
{
    static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static T Load<T>(string path) where T : new()
    {
        try
        {
            if (!File.Exists(path)) return new T();
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return JsonSerializer.Deserialize<T>(fs, Options) ?? new T();
        }
        catch (Exception ex)
        {
            AppLog.Warn($"Could not read file ({path}): {ex.Message}");
            return new T();
        }
    }

    /// <summary>Writes atomically (temporary file first, then replace).</summary>
    public static void Save<T>(string path, T obj)
    {
        Paths.EnsureDirs();
        var tmp = path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(obj, Options));
        File.Move(tmp, path, true);
    }
}
