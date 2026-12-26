
using System;
using System.IO;
using System.Text.Json;

namespace NightIsland;

public class AppSettings
{
    public bool AlwaysOnTop { get; set; } = true;
    public bool Animations { get; set; } = true;
    public bool ShowClock { get; set; } = true;
}

public static class SettingsStore
{
    private static readonly string Folder =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            "NIGHT ISLAND");

    private static readonly string FilePath =
        Path.Combine(Folder, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);

                return JsonSerializer.Deserialize<AppSettings>(json)
                    ?? new AppSettings();
            }
        }
        catch
        {
        }

        return new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Folder);

        string json = JsonSerializer.Serialize(
            settings,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(FilePath, json);
    }
}
