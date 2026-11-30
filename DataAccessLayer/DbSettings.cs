using Contracts;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DataAccessLayer;

public static class DbSettings
{
    /// <summary>Переменные LABA_DB_* имеют приоритет над JSON рядом с приложением.</summary>
    public static DatabaseOptions Load(string? settingsPath = null, Func<string, string?>? getEnvironment = null)
    {
        getEnvironment ??= Environment.GetEnvironmentVariable;
        try
        {
            settingsPath = Path.GetFullPath(settingsPath ?? Path.Combine(AppContext.BaseDirectory, "database.settings.json"));
            if (!File.Exists(settingsPath))
                throw new DataAccessException("Не найден database.settings.json рядом с приложением. Скопируйте файл настроек из проекта.");
            var settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(settingsPath), new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
            }) ?? throw new JsonException("Настройки не могут быть null.");
            string instance = getEnvironment("LABA_DB_INSTANCE") ?? settings.Instance;
            string database = getEnvironment("LABA_DB_DATABASE") ?? settings.Database;
            string? file = getEnvironment("LABA_DB_FILE") ?? settings.DataFile;
            if (string.IsNullOrWhiteSpace(file))
                file = (string.Equals(database, "Laba2Students", StringComparison.OrdinalIgnoreCase)
                    ? FindExistingFile(settingsPath) : null) ?? Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Laba1", database, "Students.mdf");
            else if (!Path.IsPathRooted(file))
                file = Path.Combine(Path.GetDirectoryName(settingsPath)!, file);
            return new DatabaseOptions(instance, database, file);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or IOException or UnauthorizedAccessException)
        {
            throw new DataAccessException("Проверьте Instance, Database и DataFile в database.settings.json и переменные LABA_DB_*.", ex);
        }
    }

    // Существующий учебный файл сохраняем на месте: не создаём молча новую базу вместо старой.
    private static string? FindExistingFile(string settingsPath)
    {
        for (DirectoryInfo? dir = new(Path.GetDirectoryName(settingsPath)!); dir != null; dir = dir.Parent)
        {
            string file = Path.Combine(dir.FullName, "DataAccessLayer", "Laba2DB.mdf");
            if (File.Exists(file)) return file;
        }
        return null;
    }

    private sealed class Settings
    {
        public string Instance { get; set; } = "";
        public string Database { get; set; } = "";
        public string? DataFile { get; set; }
    }
}
