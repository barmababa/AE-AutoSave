using System;
using System.Windows;
using AEAutoSave.Core;

namespace AEAutoSave;

public partial class App : Application
{
    protected override void OnStartup(
        StartupEventArgs e)
    {
        if (e.Args.Length == 3 &&
            e.Args[0] == "--manage-jsx")
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            try
            {
                ScriptInstaller.Execute(
                    e.Args[1],
                    e.Args[2]);

                Shutdown(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "AE AutoSave — Installer",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown(1);
            }

            return;
        }

        base.OnStartup(e);

        var window = new MainWindow();

        MainWindow = window;

        if (!Dispatcher.HasShutdownStarted)
            window.Show();
    }
}