using System;
using System.Text.RegularExpressions;
using AEAutoSave.Models;
using AEAutoSave.UI;

namespace AEAutoSave;

public partial class MainWindow
{
    private ToastWindow? toast;

    private void DisplayToastSettings(AppSettings s)
    {
        ToastWidthBox.Text = s.ToastWidth.ToString();
        ToastHeightBox.Text = s.ToastHeight.ToString();
        ToastFontBox.Text = s.ToastFontSize.ToString();

        ToastDurationBox.Text = s.ToastDuration.ToString();
        ToastMarginBox.Text = s.ToastMargin.ToString();
        ToastRadiusBox.Text = s.ToastRadius.ToString();

        ToastOpacitySlider.Value = s.ToastOpacity * 100;

        ToastBackgroundBox.Text = s.ToastBackground;
        ToastAccentBox.Text = s.ToastAccent;

        ToastPositionBox.SelectedIndex =
            Math.Clamp(s.ToastPosition, 0, 5);

        ToastAnimationSwitch.IsChecked = s.ToastAnimation;
        ToastTimeSwitch.IsChecked = s.ToastTime;
        ToastProgressSwitch.IsChecked = s.ToastProgress;

        LanguageBox.SelectedIndex =
            s.Language == "en" ? 1 : 0;
    }

    private int Number(
        string text, int min, int max, string field)
    {
        if (!int.TryParse(text, out int value) ||
            value < min || value > max)
        {
            throw new Exception(
                field + ": " + min + " – " + max);
        }

        return value;
    }

    private void CollectToastSettings(AppSettings s)
    {
        s.ToastWidth = Number(
            ToastWidthBox.Text, 240, 800, T("Ширина"));

        s.ToastHeight = Number(
            ToastHeightBox.Text, 70, 250, T("Высота"));

        s.ToastFontSize = Number(
            ToastFontBox.Text, 10, 24, T("Шрифт"));

        s.ToastDuration = Number(
            ToastDurationBox.Text, 500, 60000, T("Время (мс)"));

        s.ToastMargin = Number(
            ToastMarginBox.Text, 0, 200, T("Отступ"));

        s.ToastRadius = Number(
            ToastRadiusBox.Text, 0, 60, T("Скругление"));

        if (!Regex.IsMatch(
            ToastBackgroundBox.Text, "^#[0-9a-fA-F]{6}$") ||
            !Regex.IsMatch(
            ToastAccentBox.Text, "^#[0-9a-fA-F]{6}$"))
        {
            throw new Exception(
                T("Цвет должен иметь вид #9182F4"));
        }

        s.ToastBackground = ToastBackgroundBox.Text;
        s.ToastAccent = ToastAccentBox.Text;

        s.ToastOpacity = ToastOpacitySlider.Value / 100;

        s.ToastPosition =
            Math.Max(0, ToastPositionBox.SelectedIndex);

        s.ToastAnimation =
            ToastAnimationSwitch.IsChecked == true;

        s.ToastTime =
            ToastTimeSwitch.IsChecked == true;

        s.ToastProgress =
            ToastProgressSwitch.IsChecked == true;
    }

    private void ShowToast(
        AppSettings s,
        string title,
        string message,
        bool error = false)
    {
        try
        {
            toast?.Close();

            var next = new ToastWindow(
                s, title, message, error);

            toast = next;

            next.Closed += (_, _) =>
            {
                if (ReferenceEquals(toast, next))
                    toast = null;
            };

            next.Show();
        }
        catch (Exception ex)
        {
            Core.SettingsManager.Log(ex.ToString());
        }
    }

    private void PreviewToast()
    {
        try
        {
            var preview = new AppSettings
            {
                Animations = AnimationSwitch.IsChecked == true,

                PowerSaving = PowerSwitch.IsChecked == true
            };

            CollectToastSettings(preview);

            ShowToast(
                preview,
                T("Проект сохранён"),
                "My Composition.aep");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }
}