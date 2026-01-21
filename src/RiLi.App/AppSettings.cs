using System;
using System.IO;
using System.Text.Json;

namespace RiLi;

// Removed BigTrayPosition enum as we use coordinates now

public class AppSettings
{
    public bool EnableBigTray { get; set; } = false;
    public int BigTrayX { get; set; } = -1; // -1 means default/auto
    public int BigTrayY { get; set; } = -1;

    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RiLi",
        "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                string json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch (Exception)
        {
            // Ignore errors and return default
        }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            var dir = Path.GetDirectoryName(SettingsPath);
            if (dir != null && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
        catch (Exception)
        {
            // Ignore save errors
        }
    }
}
