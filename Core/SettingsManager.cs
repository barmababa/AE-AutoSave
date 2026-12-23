using System;
using System.IO;
using System.Text.Json;
using AEAutoSave.Models;

namespace AEAutoSave.Core;

public static class SettingsManager
{
    public static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),
        "AEAutoSave");

    public static readonly string FilePath =
        Path.Combine(Folder, "settings.json");

    public static readonly string EventsPath =
        Path.Combine(Folder, "events.log");

    public static readonly string ErrorsPath =
        Path.Combine(Folder, "errors.log");

    public static AppSettings Load()
    {
        Directory.CreateDirectory(Folder);

        if (!File.Exists(FilePath))
        {
            var defaults = new AppSettings();
            Save(defaults);
            return defaults;
        }

        var json = File.ReadAllText(FilePath);

        return JsonSerializer.Deserialize<AppSettings>(json)
            ?? throw new InvalidDataException(
                "Файл настроек пуст.");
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

        string temp = FilePath + "." +
            Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            File.WriteAllText(temp, json);
            File.Move(temp, FilePath, true);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }

    public static void Log(string message)
    {
        try
        {
            Directory.CreateDirectory(Folder);

            File.AppendAllText(
                ErrorsPath,
                DateTime.Now.ToString("s") +
                " | " + message + Environment.NewLine);
        }
        catch
        {
        }
    }
}