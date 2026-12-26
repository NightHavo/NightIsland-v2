
using System.IO;
using System.Text.Json;

namespace NightIsland.Core;

public sealed class AppSettings
{
    public bool AlwaysOnTop { get; set; } = true;
    public bool Animations { get; set; } = true;
    public bool ShowClock { get; set; } = true;
    public bool ShowKeyboardLayout { get; set; } = true;
    public bool StartExpanded { get; set; }

    public double IslandScale { get; set; } = 1.0;
    public string Theme { get; set; } = "Obsidian";
    public double IslandOpacity { get; set; } = 96;
    public bool GlowEnabled { get; set; } = true;

    // Основные модули
    public bool ShowSystemModule { get; set; } = true;
    public bool ShowNotesModule { get; set; } = true;
    public bool ShowMusicModule { get; set; } = true;

    // Дополнительные модули
    public bool ShowQuickLauncherModule { get; set; } = false;
    public bool ShowFocusModule { get; set; } = true;

    // Системные функции
    public bool ShowNotifications { get; set; } = true;
    public bool ShowDownloadStatus { get; set; } = true;

    public string NoteText { get; set; } = "";
    public bool LaunchAtStartup { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public static string FolderPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "NIGHT ISLAND"
        );

    [System.Text.Json.Serialization.JsonIgnore]
    public static string FilePath =>
        Path.Combine(FolderPath, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(FilePath))
                return new AppSettings();

            return JsonSerializer.Deserialize<AppSettings>(
                File.ReadAllText(FilePath)
            ) ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(FolderPath);

        string temp = FilePath + ".tmp";

        File.WriteAllText(
            temp,
            JsonSerializer.Serialize(
                this,
                new JsonSerializerOptions { WriteIndented = true }
            )
        );

        File.Move(temp, FilePath, true);
    }
}
