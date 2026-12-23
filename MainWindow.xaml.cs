using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using AEAutoSave.Core;
using AEAutoSave.Models;

using Forms = System.Windows.Forms;

namespace AEAutoSave;

public partial class MainWindow : Window
{
    private AppSettings settings = new();

    private HeartbeatService? heartbeat;
    private readonly DispatcherTimer timer = new();
    private readonly Forms.NotifyIcon tray = new();

    private bool exiting;
    private bool ready;
    private int pageIndex;
    private long logLength = -1;

    private readonly string[] titles =
    {
        "Автосохранение",
        "Оформление",
        "Уведомления",
        "Статистика",
        "Настройки",
        "О программе"
    };

    private readonly string[] subtitles =
    {
        "Настройки проекта After Effects",
        "Персонализация интерфейса",
        "Настройка уведомлений",
        "История работы автосохранения",
        "Дополнительные параметры",
        "Информация о приложении"
    };

    public MainWindow()
    {
        InitializeComponent();

        try
        {
            settings = SettingsManager.Load();
        }
        catch (Exception ex)
        {
            SettingsManager.Log(ex.ToString());

            MessageBox.Show(
                "Не удалось прочитать настройки.\n" +
                ex.Message +
                "\nЗагружены стандартные значения.");
        }

        try
        {
            heartbeat = new HeartbeatService();

            if (settings.SettingsVersion < 4)
            {
                settings.BackupCount = 3;
                settings.SettingsVersion = 4;

                SettingsManager.Save(settings);
            }
        }
        catch (Exception ex)
        {
            heartbeat?.Dispose();

            MessageBox.Show(
                "Не удалось запустить AE AutoSave.\n" +
                "Возможно, приложение уже запущено.\n\n" +
                ex.Message,
                "AE AutoSave");

            Application.Current.Shutdown();
            return;
        }

        Application.Current.Exit += (_, _) =>
        {
            heartbeat?.Dispose();
        };

        SetupTray();

        DisplaySettings(settings);

        ready = true;

        ApplyAppearance();
        ShowPage(0);
        ApplyLanguage();

        ReadEvents(false);

        timer.Interval = TimeSpan.FromSeconds(
            settings.PowerSaving ? 5 : 2);

        timer.Tick += (_, _) => ReadEvents(true);
        timer.Start();

        Closing += WindowClosing;

        Loaded += (_, _) =>
        {
            if (settings.StartHidden)
                Hide();
        };
    }

    private void SetupTray()
    {
        try
        {
            using var stream = Application.GetResourceStream(
                new Uri("pack://application:,,,/Assets/App.ico"))
                .Stream;

            using var sourceIcon =
                new System.Drawing.Icon(stream, 32, 32);

            tray.Icon = (System.Drawing.Icon)sourceIcon.Clone();
        }
        catch
        {
            tray.Icon = System.Drawing.SystemIcons.Application;
        }
        tray.Text = "AE AutoSave";
        tray.Visible = true;

        tray.DoubleClick += (_, _) => RestoreWindow();

        var menu = new Forms.ContextMenuStrip();

        menu.Items.Add(
            "Открыть AE AutoSave",
            null,
            (_, _) => RestoreWindow());

        menu.Items.Add(
            "Включить / выключить автосохранение",
            null,
            (_, _) => ToggleAutoSave());

        menu.Items.Add(new Forms.ToolStripSeparator());

        menu.Items.Add(
            "Выход из приложения",
            null,
            (_, _) =>
            {
                exiting = true;
                Close();
            });

        tray.ContextMenuStrip = menu;
    }

    private void RestoreWindow()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private void ToggleAutoSave()
    {
        try
        {
            var current = SettingsManager.Load();

            current.Enabled = !current.Enabled;

            SettingsManager.Save(current);

            settings = current;
            EnabledSwitch.IsChecked = current.Enabled;

            Notify(current.Enabled
                ? "Автосохранение включено"
                : "Автосохранение выключено");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void WindowClosing(
        object? sender, CancelEventArgs e)
    {
        if (!exiting)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        heartbeat?.Dispose();
        timer.Stop();

        toast?.Close();
        tray.Visible = false;
        tray.ContextMenuStrip?.Dispose();
        tray.Dispose();
    }

    private void Notify(string text)
    {
        const string saved = "Проект сохранён: ";

        if (text.StartsWith(saved))
        {
            ShowToast(
                settings,
                T("Проект сохранён"),
                text.Substring(saved.Length));

            return;
        }

        if (text.StartsWith("Ошибка сохранения"))
        {
            ShowToast(
                settings,
                T("Ошибка сохранения"),
                T("Проверьте журнал"),
                true);

            return;
        }

        ShowToast(settings, "AE AutoSave", T(text));
    }

    private void ReadEvents(bool notify)
    {
        try
        {
            string path = SettingsManager.EventsPath;

            if (!File.Exists(path))
                return;

            var info = new FileInfo(path);

            if (info.Length == logLength)
                return;

            long newLength = info.Length;

            var lines = File.ReadAllLines(path)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToArray();

            int count = lines.Count(
                x => x.StartsWith("SAVE|"));

            SaveCount.Text = count.ToString();

            string? lastSave = lines.LastOrDefault(
                x => x.StartsWith("SAVE|"));

            if (lastSave != null)
            {
                LastSaveText.Text =
                    lastSave.Substring(5).Replace("|", "  •  ");
            }

            if (notify &&
                lines.Length > 0 &&
                newLength > logLength)
            {
                string last = lines[^1];

                if (last.StartsWith("SAVE|") &&
                    settings.Notifications)
                {
                    Notify("Проект сохранён: " +
                        last.Split('|')[^1]);
                }

                if (last.StartsWith("ERROR|"))
                {
                    Notify("Ошибка сохранения. Проверь журнал.");
                }
            }

            logLength = newLength;
        }
        catch (IOException)
        {
            // Файл может быть занят After Effects.
        }
        catch (Exception ex)
        {
            SettingsManager.Log(ex.Message);
        }
    }

    private void DisplaySettings(AppSettings data)
    {
        TimeSpan t = TimeSpan.FromMilliseconds(
            Math.Max(1000, data.IntervalMs));

        HoursBox.Text = ((int)t.TotalHours).ToString("00");
        MinutesBox.Text = t.Minutes.ToString("00");
        SecondsBox.Text = t.Seconds.ToString("00");
        MillisecondsBox.Text = t.Milliseconds.ToString("000");

        EnabledSwitch.IsChecked = data.Enabled;
        SmartSwitch.IsChecked = data.SmartMode;

        NotificationSwitch.IsChecked = data.Notifications;
        AnimationSwitch.IsChecked = data.Animations;
        StartupSwitch.IsChecked = data.AutoStart;
        HiddenSwitch.IsChecked = data.StartHidden;
        PowerSwitch.IsChecked = data.PowerSaving;

        DelayBox.Text = data.IdleDelayMs.ToString();

        BackupCountBox.Text =
            Math.Clamp(data.BackupCount, 1, 10).ToString();

        RadiusSlider.Value = data.CornerRadius;
        OpacitySlider.Value = data.Opacity * 100;
        AccentBox.Text = data.AccentColor;
        DisplayToastSettings(data);

        ProjectRootBox.Text = data.ProjectRoot;
    }

    private void ShowPage(int index)
    {
        pageIndex = index;

        for (int i = 0; i < Pages.Children.Count; i++)
        {
            Pages.Children[i].Visibility =
                i == index
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        PageTitle.Text = T(titles[index]);
        PageSubtitle.Text = T(subtitles[index]);

        foreach (Button b in Navigation.Children)
        {
            if (b.Tag?.ToString() == index.ToString())
            {
                b.SetResourceReference(
                    Control.BackgroundProperty, "Accent");
            }
            else
            {
                b.Background = new SolidColorBrush(
                    Color.FromRgb(48, 59, 77));
            }
        }

        if (settings.Animations &&
            !settings.PowerSaving &&
            IsVisible)
        {
            var animation = new DoubleAnimation(
                0.25,
                1,
                TimeSpan.FromMilliseconds(180));

            Pages.BeginAnimation(
                OpacityProperty, animation);
        }
    }

    private void Navigate(
        object sender, RoutedEventArgs e)
    {
        if (sender is Button b &&
            int.TryParse(b.Tag?.ToString(), out int index))
        {
            ShowPage(index);
        }
    }

    private void PresetClick(
        object sender, RoutedEventArgs e)
    {
        if (sender is Button b &&
            int.TryParse(b.Tag?.ToString(), out int m))
        {
            HoursBox.Text = "00";
            MinutesBox.Text = m.ToString("00");
            SecondsBox.Text = "00";
            MillisecondsBox.Text = "000";

            StatusText.Text = T("Нажмите «Применить»");
        }
    }

    private void ApplyAppearance()
    {
        Shell.CornerRadius =
            new CornerRadius(RadiusSlider.Value);

        Surface.CornerRadius =
            new CornerRadius(
                Math.Max(0, RadiusSlider.Value - 4));

        Opacity = OpacitySlider.Value / 100;

        try
        {
            var color = (Color)ColorConverter.ConvertFromString(
                AccentBox.Text)!;

            Resources["Accent"] = new SolidColorBrush(color);
        }
        catch
        {
            Resources["Accent"] = new SolidColorBrush(
                Color.FromRgb(145, 130, 244));
        }
    }

    private void AppearanceChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double> e)
    {
        if (ready)
            ApplyAppearance();
    }

    private void ColorClick(
        object sender, RoutedEventArgs e)
    {
        if (sender is Button b)
        {
            AccentBox.Text = b.Tag?.ToString() ?? "#9182F4";

            ApplyAppearance();

            StatusText.Text = T("Нажмите «Применить»");
        }
    }

    private void ApplyClick(
        object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(HoursBox.Text, out int h) ||
                !int.TryParse(MinutesBox.Text, out int m) ||
                !int.TryParse(SecondsBox.Text, out int s) ||
                !int.TryParse(MillisecondsBox.Text, out int ms) ||
                !int.TryParse(DelayBox.Text, out int delay))
            {
                StatusText.Text = T("Проверьте числовые поля");
                return;
            }

            long total = h * 3600000L +
                m * 60000L + s * 1000L + ms;

            if (h < 0 || m < 0 || m > 59 ||
                s < 0 || s > 59 ||
                ms < 0 || ms > 999 ||
                total < 1000 || total > int.MaxValue ||
                delay < 0 || delay > 600000)
            {
                StatusText.Text = T("Некорректное время");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                AccentBox.Text, "^#[0-9a-fA-F]{6}$"))
            {
                StatusText.Text = T("Цвет должен иметь вид #9182F4");
                return;
            }

            if (!int.TryParse(
                BackupCountBox.Text,
                out int backupCount) ||
                backupCount < 1 ||
                backupCount > 10)
            {
                StatusText.Text =
                    T("Количество копий: от 1 до 10");

                return;
            }

            var next = new AppSettings
            {
                Enabled = EnabledSwitch.IsChecked == true,
                SmartMode = SmartSwitch.IsChecked == true,
                IntervalMs = (int)total,
                IdleDelayMs = delay,

                Animations = AnimationSwitch.IsChecked == true,
                Notifications = NotificationSwitch.IsChecked == true,
                PowerSaving = PowerSwitch.IsChecked == true,
                AutoStart = StartupSwitch.IsChecked == true,
                StartHidden = HiddenSwitch.IsChecked == true,

                AccentColor = AccentBox.Text,
                CornerRadius = RadiusSlider.Value,
                Opacity = OpacitySlider.Value / 100,

                BackgroundColor = settings.BackgroundColor,
                Language = LanguageBox.SelectedIndex == 1 ? "en" : "ru",
                BackupCount = backupCount,
                ProjectRoot = ProjectRootBox.Text,
                SettingsVersion = 4,
                Countdown = settings.Countdown
            };

            CollectToastSettings(next);

            if (next.AutoStart != settings.AutoStart)
                StartupManager.Set(next.AutoStart);

            SettingsManager.Save(next);

            settings = next;

            timer.Interval = TimeSpan.FromSeconds(
                settings.PowerSaving ? 5 : 2);

            DisplaySettings(settings);
            ApplyAppearance();

            ApplyLanguage();
            StatusText.Text = T("Настройки сохранены ✓");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ResetClick(
        object sender, RoutedEventArgs e)
    {
        var d = new AppSettings();

        switch (pageIndex)
        {
            case 0:
                HoursBox.Text = "00";
                MinutesBox.Text = "01";
                SecondsBox.Text = "00";
                MillisecondsBox.Text = "000";
                EnabledSwitch.IsChecked = d.Enabled;
                SmartSwitch.IsChecked = d.SmartMode;
                break;

            case 1:
                AccentBox.Text = d.AccentColor;
                RadiusSlider.Value = d.CornerRadius;
                OpacitySlider.Value = 100;
                AnimationSwitch.IsChecked = d.Animations;
                ApplyAppearance();
                break;

            case 2:
                NotificationSwitch.IsChecked = d.Notifications;
                int previousLanguage = LanguageBox.SelectedIndex;
                DisplayToastSettings(d);
                LanguageBox.SelectedIndex = previousLanguage;
                break;

            case 4:
                LanguageBox.SelectedIndex = 0;
                StartupSwitch.IsChecked = false;
                HiddenSwitch.IsChecked = false;
                PowerSwitch.IsChecked = false;
                DelayBox.Text = d.IdleDelayMs.ToString();
                BackupCountBox.Text = "3";
                ProjectRootBox.Text = d.ProjectRoot;
                break;

            default:
                return;
        }

        StatusText.Text = T("Нажмите «Применить»");
    }

    private void ResetAllClick(
        object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show(
            (settings.Language == "en" ? "Reset all settings?\n" : "Сбросить все настройки приложения?\n") +
            (settings.Language == "en" ? "Projects and backups will not be affected." : "Проекты и резервные копии не затрагиваются."),
            "AE AutoSave",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        try
        {
            StartupManager.Set(false);

            var defaults = new AppSettings
            {
                SettingsVersion = 4
            };

            SettingsManager.Save(defaults);

            settings = defaults;

            DisplaySettings(settings);
            ApplyAppearance();

            timer.Interval = TimeSpan.FromSeconds(2);

            ApplyLanguage();
            StatusText.Text = T("Настройки сброшены");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void TestNotification(
        object sender, RoutedEventArgs e)
    {
        PreviewToast();
    }

    private void OpenLogs(
        object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = SettingsManager.Folder,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ShowError(Exception ex)
    {
        SettingsManager.Log(ex.ToString());

        MessageBox.Show(
            ex.Message,
            "AE AutoSave",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }

    private void DragWindow(
        object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    private void MinimizeClick(
        object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseClick(
        object sender, RoutedEventArgs e)
    {
        Hide();
    }
}