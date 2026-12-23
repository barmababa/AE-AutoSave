using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;

namespace AEAutoSave.Core;

public static class ScriptInstaller
{
    private static byte[] GetScript()
    {
        using var stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("AEAutoSave.Script");

        if (stream == null)
            throw new IOException(
                "Embedded JSX script not found.");

        using var memory = new MemoryStream();

        stream.CopyTo(memory);

        return memory.ToArray();
    }

    public static bool IsAfterEffectsRunning()
    {
        var processes =
            Process.GetProcessesByName("AfterFX");

        bool running = processes.Length > 0;

        foreach (var process in processes)
            process.Dispose();

        return running;
    }

    public static int GetStatus(
        AfterEffectsInstallation installation)
    {
        if (!File.Exists(installation.ScriptPath))
            return 0;

        byte[] installed =
            File.ReadAllBytes(installation.ScriptPath);

        return installed.SequenceEqual(GetScript())
            ? 1
            : 2;
    }

    private static AfterEffectsInstallation Validate(
        string supportPath)
    {
        var installation = AfterEffectsFinder.Find()
            .FirstOrDefault(x =>
                string.Equals(
                    x.SupportPath,
                    supportPath,
                    StringComparison.OrdinalIgnoreCase));

        if (installation == null)
            throw new IOException(
                "After Effects installation not found.");

        return installation;
    }

    private static void CheckDirectory(string path)
    {
        DirectoryInfo? current =
            new DirectoryInfo(path);

        while (current != null)
        {
            if (current.Exists &&
                (current.Attributes &
                    FileAttributes.ReparsePoint) != 0)
            {
                throw new IOException(
                    "Linked installation folders are not supported.");
            }

            current = current.Parent;
        }
    }

    public static void Execute(
        string operation,
        string supportPath)
    {
        if (operation != "install" &&
            operation != "remove")
        {
            throw new ArgumentException(
                "Invalid operation.");
        }

        if (IsAfterEffectsRunning())
            throw new IOException(
                "Close After Effects first.");

        var installation = Validate(supportPath);

        CheckDirectory(installation.StartupPath);

        string target = installation.ScriptPath;

        if (File.Exists(target) &&
            (File.GetAttributes(target) &
                FileAttributes.ReparsePoint) != 0)
        {
            throw new IOException(
                "Linked script files are not supported.");
        }

        if (operation == "remove")
        {
            if (File.Exists(target))
            {
                if (GetStatus(installation) != 1)
                {
                    throw new IOException(
                        "Unknown or modified script. " +
                        "Automatic removal was cancelled.");
                }

                File.Delete(target);
            }

            return;
        }

        Directory.CreateDirectory(
            installation.StartupPath);

        CheckDirectory(installation.StartupPath);

        byte[] script = GetScript();

        if (File.Exists(target))
        {
            if (GetStatus(installation) == 1)
                return;

            string previous = target +
                ".previous-" +
                DateTime.Now.ToString(
                    "yyyyMMdd-HHmmss-fff") +
                ".bak";

            File.Copy(target, previous, false);
        }

        string temp = Path.Combine(
            installation.StartupPath,
            "AEAutoSave-" +
            Guid.NewGuid().ToString("N") +
            ".tmp");

        try
        {
            using (var output = new FileStream(
                temp,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                output.Write(script, 0, script.Length);
                output.Flush(true);
            }

            if (!File.ReadAllBytes(temp)
                .SequenceEqual(script))
            {
                throw new IOException(
                    "JSX verification failed.");
            }

            if (IsAfterEffectsRunning())
                throw new IOException(
                    "After Effects was started.");

            File.Move(temp, target, true);

            if (GetStatus(installation) != 1)
                throw new IOException(
                    "Installed script verification failed.");
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }

    public static async Task RunAsync(
        string operation,
        AfterEffectsInstallation installation)
    {
        try
        {
            Execute(operation, installation.SupportPath);
            return;
        }
        catch (UnauthorizedAccessException)
        {
            // Для защищённой папки понадобится UAC.
        }

        string exe = Environment.ProcessPath
            ?? throw new IOException(
                "Application executable not found.");

        var start = new ProcessStartInfo
        {
            FileName = exe,
            UseShellExecute = true,
            Verb = "runas"
        };

        start.ArgumentList.Add("--manage-jsx");
        start.ArgumentList.Add(operation);
        start.ArgumentList.Add(
            installation.SupportPath);

        using var process = Process.Start(start)
            ?? throw new IOException(
                "Unable to start installer.");

        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
            throw new IOException(
                "Installation was not completed.");
    }
}