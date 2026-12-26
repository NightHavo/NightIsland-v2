using System.IO;
using System.Text.Json;

namespace NightIsland.Core;

public sealed class AppSettings
{
    public bool AlwaysOnTop { get; set; } = true;
    public bool Animations { get; set; } = true;
    public bool ShowClock { get; set; } = true;
    public bool ShowKeyboardLayout { get; set; } = true;
    public bool StartExpanded { get; set; } = false;
    public double IslandScale { get; set; } = 1.0;
    public string AccentColor { get; set; } = "#B8A2FF";
    public string NoteText { get; set; } = "";
    public bool LaunchAtStartup { get; set; } = false;

    [System.Text.Json.Serialization.JsonIgnore]
    public static string FolderPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NIGHT ISLAND");
    [System.Text.Json.Serialization.JsonIgnore]
    public static string FilePath => Path.Combine(FolderPath, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new AppSettings();
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
        }
        catch { return new AppSettings(); }
    }

    public void Save()
    {
        Directory.CreateDirectory(FolderPath);
        string temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, FilePath, true);
    }
}
