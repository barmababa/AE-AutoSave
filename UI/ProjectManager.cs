using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Windows;

using Microsoft.Win32;

using AEAutoSave.Core;
using AEAutoSave.Models;

namespace AEAutoSave;

public partial class MainWindow
{
    private void BrowseProjectRoot(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            var picker = new OpenFolderDialog
            {
                Title = T("Выберите папку проектов"),
                Multiselect = false
            };

            if (Directory.Exists(ProjectRootBox.Text))
            {
                picker.InitialDirectory =
                    ProjectRootBox.Text;
            }

            if (picker.ShowDialog(this) != true)
                return;

            ProjectRootBox.Text =
                Path.GetFullPath(picker.FolderName);

            StatusText.Text =
                T("Нажмите «Применить»");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void DefaultProjectRoot(
        object sender,
        RoutedEventArgs e)
    {
        ProjectRootBox.Text =
            new AppSettings().ProjectRoot;

        StatusText.Text =
            T("Нажмите «Применить»");
    }

    private string PrepareProjectFolder()
    {
        string raw = ProjectRootBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(raw) ||
            !Path.IsPathFullyQualified(raw))
        {
            throw new IOException(
                settings.Language == "en"
                    ? "Invalid project folder."
                    : "Некорректная папка проектов.");
        }

        string folder = Path.GetFullPath(raw);

        Directory.CreateDirectory(folder);

        return folder;
    }

    private void OpenProjectRoot(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            string folder = PrepareProjectFolder();

            Process.Start(new ProcessStartInfo
            {
                FileName = folder,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void CheckFolderWriteAccess(string folder)
    {
        string test = Path.Combine(
            folder,
            ".aeautosave_" +
            Guid.NewGuid().ToString("N") +
            ".tmp");

        using var file = new FileStream(
            test,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            4096,
            FileOptions.DeleteOnClose);

        file.WriteByte(1);
    }

    private void OrganizeProject(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            if (!settings.Enabled)
            {
                StatusText.Text =
                    T("Включите автосохранение");

                return;
            }

            if (!string.Equals(
                ProjectRootBox.Text,
                settings.ProjectRoot,
                StringComparison.OrdinalIgnoreCase))
            {
                StatusText.Text =
                    T("Сначала нажмите Применить");

                return;
            }

            var processes =
                Process.GetProcessesByName("AfterFX");

            int processCount = processes.Length;

            foreach (var process in processes)
                process.Dispose();

            if (processCount == 0)
            {
                StatusText.Text =
                    T("Запустите After Effects");

                return;
            }

            string folder = PrepareProjectFolder();

            CheckFolderWriteAccess(folder);

            string request = Path.Combine(
                SettingsManager.Folder,
                "organize.request");

            string temp = request + "." +
                Guid.NewGuid().ToString("N") +
                ".tmp";

            string language =
                settings.Language == "en"
                    ? "en"
                    : "ru";

            string payload =
                DateTimeOffset.UtcNow
                    .ToUnixTimeMilliseconds()
                    .ToString(
                        System.Globalization
                        .CultureInfo.InvariantCulture) +
                "\n" +
                language +
                "\n" +
                Uri.EscapeDataString(folder);

            try
            {
                File.WriteAllText(
                    temp,
                    payload,
                    new UTF8Encoding(false));

                File.Move(temp, request, true);
            }
            finally
            {
                if (File.Exists(temp))
                    File.Delete(temp);
            }

            StatusText.Text =
                T("Ожидание подтверждения в AE");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }
}