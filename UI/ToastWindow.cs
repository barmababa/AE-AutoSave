using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using AEAutoSave.Models;

namespace AEAutoSave.UI;

public sealed class ToastWindow : Window
{
    private readonly DispatcherTimer timer = new();

    private readonly AppSettings config;
    private readonly bool animate;

    private readonly ScaleTransform progressScale = new(1, 1);

    private readonly TranslateTransform slide = new();

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetStyle(IntPtr hwnd, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
    private static extern int SetStyle(
        IntPtr hwnd, int index, int style);

    private static Brush MakeBrush(string hex)
    {
        return new SolidColorBrush(
            (Color)ColorConverter.ConvertFromString(hex)!);
    }

    public ToastWindow(
        AppSettings settings,
        string title,
        string message,
        bool error = false)
    {
        config = settings;

        animate = settings.ToastAnimation &&
                  settings.Animations &&
                  !settings.PowerSaving;

        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;

        Background = Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        Focusable = false;
        Topmost = true;

        FontFamily = new FontFamily(
            "Segoe UI Variable Text, Segoe UI");

        WindowStartupLocation =
            WindowStartupLocation.Manual;

        Rect area = SystemParameters.WorkArea;

        Width = Math.Min(
            Math.Clamp(settings.ToastWidth, 240, 800),
            area.Width);

        Height = Math.Min(
            Math.Clamp(settings.ToastHeight, 70, 250),
            area.Height);

        double margin = Math.Clamp(
            settings.ToastMargin, 0, 200);

        double radius = Math.Clamp(
            settings.ToastRadius, 0, 60);

        int fontSize = Math.Clamp(
            settings.ToastFontSize, 10, 24);

        double alpha = Math.Clamp(
            settings.ToastOpacity, 0.3, 1);

        int position = settings.ToastPosition;

        Left = position switch
        {
            0 or 2 => area.Left + margin,
            4 or 5 => area.Left + (area.Width - Width) / 2,
            _ => area.Right - Width - margin
        };

        Top = position switch
        {
            0 or 1 or 4 => area.Top + margin,
            _ => area.Bottom - Height - margin
        };

        Left = Math.Clamp(
            Left, area.Left, area.Right - Width);

        Top = Math.Clamp(
            Top, area.Top, area.Bottom - Height);

        Brush accent = MakeBrush(
            error ? "#FF7489" : settings.ToastAccent);

        var panel = new Border
        {
            Background = MakeBrush(settings.ToastBackground),

            CornerRadius = new CornerRadius(radius),

            BorderThickness = new Thickness(1),

            BorderBrush = new SolidColorBrush(
                Color.FromArgb(35, 255, 255, 255)),

            RenderTransform = slide,

            Padding = new Thickness(15, 8, 15, 8)
        };

        var root = new Grid();

        root.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width = new GridLength(43)
            });

        root.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width = new GridLength(1, GridUnitType.Star)
            });

        root.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width = GridLength.Auto
            });

        var iconBackground = accent.Clone();

        iconBackground.Opacity = 0.16;

        var icon = new Border
        {
            Width = 36,
            Height = 36,

            CornerRadius = new CornerRadius(12),

            Background = iconBackground,

            VerticalAlignment = VerticalAlignment.Center,

            HorizontalAlignment = HorizontalAlignment.Left,

            Child = new TextBlock
            {
                Text = error ? "!" : "✓",

                FontFamily = new FontFamily("Segoe UI Symbol"),

                FontSize = 19,

                Foreground = accent,

                HorizontalAlignment = HorizontalAlignment.Center,

                VerticalAlignment = VerticalAlignment.Center
            }
        };

        root.Children.Add(icon);

        var text = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,

            Margin = new Thickness(4, 0, 5, 0)
        };

        text.Children.Add(new TextBlock
        {
            Text = title,

            FontSize = fontSize,

            Foreground = Brushes.White,

            FontWeight = FontWeights.Medium,

            TextTrimming = TextTrimming.CharacterEllipsis
        });

        text.Children.Add(new TextBlock
        {
            Text = message,

            FontSize = Math.Max(10, fontSize - 2),

            Margin = new Thickness(0, 4, 0, 0),

            Foreground = new SolidColorBrush(
                Color.FromRgb(166, 180, 203)),

            TextTrimming = TextTrimming.CharacterEllipsis
        });

        Grid.SetColumn(text, 1);

        root.Children.Add(text);

        if (settings.ToastTime)
        {
            var clock = new TextBlock
            {
                Text = DateTime.Now.ToString("HH:mm"),

                FontSize = 11,

                Foreground = new SolidColorBrush(
                    Color.FromRgb(156, 169, 193)),

                VerticalAlignment = VerticalAlignment.Center
            };

            Grid.SetColumn(clock, 2);

            root.Children.Add(clock);
        }

        if (settings.ToastProgress && !settings.PowerSaving)
        {
            var progress = new Border
            {
                Background = accent,
                Height = 2,
                CornerRadius = new CornerRadius(1),

                VerticalAlignment = VerticalAlignment.Bottom,

                RenderTransformOrigin = new Point(0, 0.5),

                RenderTransform = progressScale
            };

            Grid.SetColumnSpan(progress, 3);

            root.Children.Add(progress);
        }

        panel.Child = root;

        Content = panel;

        int duration = Math.Clamp(
            settings.ToastDuration, 500, 60000);

        Opacity = animate ? 0 : alpha;

        SourceInitialized += (_, _) =>
        {
            IntPtr hwnd = new WindowInteropHelper(this).Handle;

            int style = GetStyle(hwnd, -20);

            SetStyle(hwnd, -20,
                style | 0x08000000 | 0x00000080 | 0x00000020);
        };

        Loaded += (_, _) =>
        {
            if (animate)
            {
                BeginAnimation(
                    OpacityProperty,

                    new DoubleAnimation(
                        0, alpha,
                        TimeSpan.FromMilliseconds(180)));

                slide.BeginAnimation(
                    TranslateTransform.YProperty,

                    new DoubleAnimation(
                        7, 0,
                        TimeSpan.FromMilliseconds(180)));
            }

            if (config.ToastProgress && !config.PowerSaving)
            {
                progressScale.BeginAnimation(
                    ScaleTransform.ScaleXProperty,

                    new DoubleAnimation(
                        1, 0,
                        TimeSpan.FromMilliseconds(duration)));
            }

            timer.Interval =
                TimeSpan.FromMilliseconds(duration);

            timer.Tick += OnTimeout;

            timer.Start();
        };

        Closed += (_, _) =>
        {
            timer.Stop();
            timer.Tick -= OnTimeout;

            progressScale.BeginAnimation(
                ScaleTransform.ScaleXProperty, null);
        };
    }

    private void OnTimeout(object? sender, EventArgs e)
    {
        timer.Stop();

        if (!animate)
        {
            Close();
            return;
        }

        var fade = new DoubleAnimation(
            Opacity,
            0,
            TimeSpan.FromMilliseconds(180));

        fade.Completed += (_, _) =>
        {
            if (IsVisible)
                Close();
        };

        BeginAnimation(OpacityProperty, fade);
    }
}