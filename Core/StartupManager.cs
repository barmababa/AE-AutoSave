using Microsoft.Win32;
using System;

namespace AEAutoSave.Core;

public static class StartupManager
{
    private const string KeyPath =
        @"Software\Microsoft\Windows\CurrentVersion\Run";

    public static void Set(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(KeyPath);

        if (enabled)
        {
            string path = Environment.ProcessPath
                ?? throw new Exception("Не найден EXE программы.");

            key.SetValue("AEAutoSave", "\"" + path + "\"");
        }
        else
        {
            key.DeleteValue("AEAutoSave", false);
        }
    }
}