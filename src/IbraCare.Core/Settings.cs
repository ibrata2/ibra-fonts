namespace IbraCare.Core;

public sealed class Settings
{
    /// <summary>"ar" (default) or "en".</summary>
    public string Language { get; set; } = "ar";

    /// <summary>"auto" = light or dark like Windows, "dark", or "light".</summary>
    public string Theme { get; set; } = "auto";

    // Font Doctor
    public bool BackupBeforeFontRepair { get; set; } = true; // always true in practice; kept visible in settings
    public int BackupDays { get; set; } = 60;

    // App
    public bool CheckUpdatesOnStart { get; set; } = true;
    public bool HasSeenWelcome { get; set; }

    // ---------- loading and saving ----------

    private static Settings? _current;
    public static Settings Current => _current ??= Load();
    public static event Action? Changed;

    private static string FilePath => Path.Combine(Paths.AppData, "settings.json");

    public static Settings Load()
    {
        var s = Json.Load<Settings>(FilePath) ?? new Settings();
        s.BackupDays = Math.Clamp(s.BackupDays, 7, 3650);
        if (s.Language is not ("ar" or "en")) s.Language = "ar";
        return s;
    }

    public void Save()
    {
        try { Json.SaveAtomic(FilePath, this); }
        catch (Exception e) { Log.Write($"settings save: {e.Message}"); }
        _current = this;
        Changed?.Invoke();
    }

    /// <summary>For tests.</summary>
    public static void Reset(Settings? s = null) => _current = s;
}
