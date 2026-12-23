using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AEAutoSave.Core;

public sealed class AfterEffectsInstallation
{
    public string Name { get; }
    public string SupportPath { get; }

    public string StartupPath =>
        Path.Combine(
            SupportPath,
            "Scripts",
            "Startup");

    public string ScriptPath =>
        Path.Combine(
            StartupPath,
            "AEAutoSave.jsx");

    public AfterEffectsInstallation(
        string name,
        string supportPath)
    {
        Name = name;
        SupportPath = supportPath;
    }

    public override string ToString()
    {
        return Name;
    }
}

public static class AfterEffectsFinder
{
    public static List<AfterEffectsInstallation> Find()
    {
        var results =
            new Dictionary<string, AfterEffectsInstallation>(
                StringComparer.OrdinalIgnoreCase);

        void Add(string? rawPath)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
                return;

            try
            {
                string path = Path.GetFullPath(
                    rawPath.Trim().Trim('"'));

                path = Path.TrimEndingDirectorySeparator(path);

                if (!string.Equals(
                    Path.GetFileName(path),
                    "Support Files",
                    StringComparison.OrdinalIgnoreCase))
                {
                    path = Path.Combine(path, "Support Files");
                }

                if (!File.Exists(
                    Path.Combine(path, "AfterFX.exe")))
                    return;

                if (!Directory.Exists(
                    Path.Combine(path, "Scripts")))
                    return;

                string name =
                    Directory.GetParent(path)?.Name
                    ?? "Adobe After Effects";

                results[path] =
                    new AfterEffectsInstallation(name, path);
            }
            catch
            {
                // Недоступный или некорректный путь.
            }
        }

        string adobeFolder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ProgramFiles),
            "Adobe");

        try
        {
            if (Directory.Exists(adobeFolder))
            {
                foreach (string folder in
                    Directory.GetDirectories(
                        adobeFolder,
                        "Adobe After Effects*"))
                {
                    Add(folder);
                }
            }
        }
        catch
        {
        }

        foreach (var view in new[]
        {
            RegistryView.Registry64,
            RegistryView.Registry32
        })
        {
            try
            {
                using var machine = RegistryKey.OpenBaseKey(
                    RegistryHive.LocalMachine, view);

                using var key = machine.OpenSubKey(
                    @"SOFTWARE\Adobe\After Effects");

                if (key == null)
                    continue;

                foreach (string version in key.GetSubKeyNames())
                {
                    using var versionKey =
                        key.OpenSubKey(version);

                    Add(versionKey?
                        .GetValue("InstallPath") as string);
                }
            }
            catch
            {
            }
        }

        return results.Values
            .OrderByDescending(x => x.Name)
            .ToList();
    }
}