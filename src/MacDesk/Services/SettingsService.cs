using System;
using System.IO;
using System.Text.Json;

namespace MacDesk.Services
{
    public static class SettingsService
    {
        public static AppSettings Current { get; private set; } = new();

        private static string DirectoryPath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MacDesk");

        private static string FilePath => Path.Combine(DirectoryPath, "settings.json");

        public static void Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    Current = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
                }
            }
            catch
            {
                Current = new AppSettings();
            }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(DirectoryPath);
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, options));
            }
            catch
            {
            }
        }
    }
}
