namespace TiltMaze.Helpers;

public static class GameSettings
{
    private const string VolumeKey = "master_volume";
    private const string MusicKey = "music_enabled";
    private const string HapticKey = "haptic_enabled";
    private const string DifficultyKey = "difficulty";
    private const string UnlockedLevelKey = "unlocked_level";

    public static double MasterVolume { get; set; } = 85;
    public static bool MusicEnabled { get; set; } = true;
    public static bool HapticEnabled { get; set; } = true;
    public static string Difficulty { get; set; } = "Pilot";
    public static int UnlockedLevel { get; set; } = 1;

    public static void Load()
    {
        MasterVolume = Preferences.Get(VolumeKey, 85.0);
        MusicEnabled = Preferences.Get(MusicKey, true);
        HapticEnabled = Preferences.Get(HapticKey, true);
        Difficulty = Preferences.Get(DifficultyKey, "Pilot");
        UnlockedLevel = Preferences.Get(UnlockedLevelKey, 1);
    }

    public static void Save()
    {
        Preferences.Set(VolumeKey, MasterVolume);
        Preferences.Set(MusicKey, MusicEnabled);
        Preferences.Set(HapticKey, HapticEnabled);
        Preferences.Set(DifficultyKey, Difficulty);
        Preferences.Set(UnlockedLevelKey, UnlockedLevel);
    }

    public static void ResetAll()
    {
        Preferences.Clear();
        MasterVolume = 85;
        MusicEnabled = true;
        HapticEnabled = true;
        Difficulty = "Pilot";
        UnlockedLevel = 1;
        Save();
    }

    public static double SpeedMultiplier => Difficulty switch
    {
        "Cadet" => 0.75,
        "Elite" => 1.25,
        _ => 1.0
    };
}
