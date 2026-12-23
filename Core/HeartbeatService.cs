using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Globalization;

namespace AEAutoSave.Core;

public sealed class HeartbeatService : IDisposable
{
    private readonly object sync = new();

    private readonly string path = Path.Combine(
        SettingsManager.Folder,
        "heartbeat.txt");

    private readonly string tempPath;

    private readonly Timer timer;

    private readonly FileStream instanceLock;

    private bool disposed;
    private bool errorReported;

    public HeartbeatService()
    {
        Directory.CreateDirectory(SettingsManager.Folder);

        tempPath = path + "." +
            Environment.ProcessId + ".tmp";

        instanceLock = new FileStream(
            Path.Combine(
                SettingsManager.Folder,
                "application.lock"),
            FileMode.OpenOrCreate,
            FileAccess.ReadWrite,
            FileShare.None);

        try
        {
            WriteTimestamp();

            timer = new Timer(
                Tick,
                null,
                TimeSpan.FromSeconds(2),
                TimeSpan.FromSeconds(2));
        }
        catch
        {
            instanceLock.Dispose();
            throw;
        }
    }

    private void WriteTimestamp()
    {
        string value = DateTimeOffset.UtcNow
            .ToUnixTimeMilliseconds()
            .ToString(CultureInfo.InvariantCulture);

        File.WriteAllText(
            tempPath,
            value,
            new UTF8Encoding(false));

        File.Move(tempPath, path, true);
    }

    private void Tick(object? state)
    {
        lock (sync)
        {
            if (disposed)
                return;

            try
            {
                WriteTimestamp();
                errorReported = false;
            }
            catch (Exception ex)
            {
                if (!errorReported)
                {
                    errorReported = true;

                    SettingsManager.Log(
                        "Heartbeat: " + ex.Message);
                }
            }
        }
    }

    public void Dispose()
    {
        lock (sync)
        {
            if (disposed)
                return;

            disposed = true;

            timer.Dispose();

            try
            {
                if (File.Exists(path))
                    File.Delete(path);

                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
            catch (Exception ex)
            {
                SettingsManager.Log(
                    "Heartbeat shutdown: " + ex.Message);
            }
            finally
            {
                instanceLock.Dispose();
            }
        }
    }
}