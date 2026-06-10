namespace SoftRestaurant607.Core.Configuration;

public static class AppPaths
{
    public static string SettingsDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SoftRestaurant607");

    public static string SettingsFilePath => Path.Combine(SettingsDirectory, "connection-settings.json");

    public static string StartupLogPath => Path.Combine(SettingsDirectory, "startup-error.log");
}
