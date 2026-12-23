using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AEAutoSave.Core;

namespace AEAutoSave.UI;

public partial class IntegrationWindow : Window
{
    private readonly bool english;

    private bool busy;

    public IntegrationWindow(bool englishLanguage)
    {
        InitializeComponent();

        english = englishLanguage;

        if (english)
        {
            WindowTitle.Text =
                "After Effects integration";

            VersionLabel.Text =
                "After Effects version";

            InstallButton.Content =
                "Install / Update script";

            RemoveButton.Content =
                "Remove script";

            RefreshButton.Content =
                "Scan again";

            Hint.Text =
                "Close After Effects before installation.";
        }

        Scan();
    }

    private string T(string ru, string en)
    {
        return english ? en : ru;
    }

    private void Scan()
    {
        var installations = AfterEffectsFinder.Find();

        Versions.ItemsSource = installations;

        if (installations.Count > 0)
            Versions.SelectedIndex = 0;

        UpdateStatus();
    }

    private void SetStatus(
        string label,
        string color)
    {
        StatusLabel.Text = label;

        StatusDot.Fill = new SolidColorBrush(
            (Color)ColorConverter.ConvertFromString(
                color)!);
    }

    private void UpdateStatus()
    {
        InstallButton.IsEnabled = false;
        RemoveButton.IsEnabled = false;

        if (Versions.SelectedItem is not
            AfterEffectsInstallation installation)
        {
            SetStatus(
                T("After Effects не найден",
                  "After Effects not found"),
                "#FF7489");

            InstallPath.Text = "";

            return;
        }

        InstallPath.Text =
            installation.ScriptPath;

        try
        {
            int state =
                ScriptInstaller.GetStatus(installation);

            switch (state)
            {
                case 0:

                    SetStatus(
                        T("Скрипт не установлен",
                          "Script not installed"),
                        "#FF7489");

                    break;

                case 1:

                    SetStatus(
                        T("Установлена актуальная версия",
                          "Script is up to date"),
                        "#46D9A1");

                    break;

                default:

                    SetStatus(
                        T("Другая версия скрипта",
                          "Different script version"),
                        "#EEC365");

                    break;
            }

            InstallButton.IsEnabled =
                !busy && state != 1;

            RemoveButton.IsEnabled =
                !busy && state == 1;
        }
        catch (Exception ex)
        {
            SetStatus(
                T("Ошибка проверки",
                  "Verification failed"),
                "#FF7489");

            InstallPath.Text = ex.Message;
        }
    }

    private async System.Threading.Tasks.Task
        Manage(string operation)
    {
        if (busy)
            return;

        if (Versions.SelectedItem is not
            AfterEffectsInstallation installation)
            return;

        if (ScriptInstaller.IsAfterEffectsRunning())
        {
            MessageBox.Show(
                T("Сначала закройте After Effects.",
                  "Close After Effects first."),
                "AE AutoSave");

            return;
        }

        bool remove = operation == "remove";

        string question = remove
            ? T("Удалить скрипт AE AutoSave?",
                "Remove the AE AutoSave script?")
            : T("Установить или обновить скрипт?\n" +
                "Существующая версия будет сохранена " +
                "в резервной копии.",
                "Install or update the script?\n" +
                "An existing version will be backed up.");

        if (MessageBox.Show(
            question + "\n\n" + installation.ScriptPath,
            "AE AutoSave",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question) !=
            MessageBoxResult.Yes)
            return;

        try
        {
            busy = true;

            Versions.IsEnabled = false;
            RefreshButton.IsEnabled = false;
            InstallButton.IsEnabled = false;
            RemoveButton.IsEnabled = false;

            SetStatus(
                T("Выполнение операции...",
                  "Working..."),
                "#EEC365");

            await ScriptInstaller.RunAsync(
                operation,
                installation);

            int result =
                ScriptInstaller.GetStatus(installation);

            if (result != (remove ? 0 : 1))
                throw new Exception(
                    T("Проверка установки не пройдена.",
                      "Installation verification failed."));

            Hint.Text = remove
                ? T("Скрипт удалён.",
                    "Script removed.")
                : T("Готово. Можно запускать After Effects.",
                    "Ready. You can launch After Effects.");
        }
        catch (System.ComponentModel.Win32Exception ex)
            when (ex.NativeErrorCode == 1223)
        {
            Hint.Text =
                T("Операция отменена.",
                  "Operation cancelled.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "AE AutoSave",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            busy = false;

            Versions.IsEnabled = true;
            RefreshButton.IsEnabled = true;

            UpdateStatus();
        }
    }

    private async void InstallClick(
        object sender,
        RoutedEventArgs e)
    {
        await Manage("install");
    }

    private async void RemoveClick(
        object sender,
        RoutedEventArgs e)
    {
        await Manage("remove");
    }

    private void RefreshClick(
        object sender,
        RoutedEventArgs e)
    {
        if (!busy)
            Scan();
    }

    private void SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (InstallButton != null)
            UpdateStatus();
    }

    private void DragWindow(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    protected override void OnClosing(
        System.ComponentModel.CancelEventArgs e)
    {
        if (busy)
            e.Cancel = true;

        base.OnClosing(e);
    }

    private void CloseClick(
        object sender,
        RoutedEventArgs e)
    {
        if (!busy)
            Close();
    }
}