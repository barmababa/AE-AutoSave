namespace AEAutoSave.Models;

public class AppSettings
{
    public bool Enabled { get; set; } = true;
    public bool SmartMode { get; set; } = true;

    public int IntervalMs { get; set; } = 60000;
    public int IdleDelayMs { get; set; } = 5000;
    public int BackupCount { get; set; } = 3;
    public int SettingsVersion { get; set; } = 0;

    public bool Notifications { get; set; } = true;
    public bool Animations { get; set; } = true;
    public bool AutoStart { get; set; }
    public bool PowerSaving { get; set; }
    public bool Countdown { get; set; }
    public bool StartHidden { get; set; }

    public double CornerRadius { get; set; } = 24;
    public double Opacity { get; set; } = 1;

    public string AccentColor { get; set; } = "#9182F4";
    public string BackgroundColor { get; set; } = "#191F29";
    public string Language { get; set; } = "ru";

    public int ToastWidth { get; set; } = 330;
    public int ToastHeight { get; set; } = 88;
    public int ToastDuration { get; set; } = 3000;
    public int ToastMargin { get; set; } = 20;
    public int ToastRadius { get; set; } = 18;
    public int ToastFontSize { get; set; } = 14;

    public double ToastOpacity { get; set; } = 0.96;

    public string ToastBackground { get; set; } = "#222B39";
    public string ToastAccent { get; set; } = "#A18BFF";

    public int ToastPosition { get; set; } = 3;

    public bool ToastAnimation { get; set; } = true;
    public bool ToastProgress { get; set; } = true;
    public bool ToastTime { get; set; } = true;

    public string ProjectRoot { get; set; } =
        System.IO.Path.Combine(
            System.Environment.GetFolderPath(
                System.Environment.SpecialFolder.MyDocuments),
            "SavedProjects");
}