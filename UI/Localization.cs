using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace AEAutoSave;

public partial class MainWindow
{
    private readonly Dictionary<string, string> translations = new()
    {
        ["Количество резервных копий"] = "Backup count",
        ["От 1 до 10 предыдущих версий"] = "Keep 1 to 10 previous versions",
        ["Количество копий: от 1 до 10"] = "Backup count: 1 to 10",
        ["Библиотека проектов"] = "Project library",

        ["Папка для организованных проектов и резервных копий"] =
            "Storage for organized projects and backups",

        ["Обзор"] = "Browse",

        ["Открыть папку"] = "Open folder",

        ["По умолчанию"] = "Default",

        ["Организовать текущий проект"] =
            "Organize current project",

        ["Исходный файл проекта не удаляется."] =
            "The original project file will not be deleted.",

        ["Сначала нажмите Применить"] =
            "Click Apply first",

        ["Запустите After Effects"] =
            "Launch After Effects first",

        ["Включите автосохранение"] =
            "Enable auto-save first",

        ["Ожидание подтверждения в AE"] =
            "Waiting for confirmation in AE",

        ["Выберите папку проектов"] =
            "Select project folder",

        ["Управление After Effects"] = "Manage After Effects",
        ["Главная"] = "Home",
        ["Оформление"] = "Appearance",
        ["Уведомления"] = "Notifications",
        ["Статистика"] = "Statistics",
        ["Настройки"] = "Settings",
        ["О программе"] = "About",
        ["?   О программе"] = "?   About",

        ["Автосохранение"] = "Auto Save",
        ["Настройки проекта After Effects"] =
            "After Effects project settings",

        ["Интервал сохранения"] = "Save interval",
        ["Часы"] = "Hours",
        ["Минуты"] = "Minutes",
        ["Секунды"] = "Seconds",
        ["Миллисекунды"] = "Milliseconds",

        ["1 мин"] = "1 min",
        ["2 мин"] = "2 min",
        ["5 мин"] = "5 min",
        ["10 мин"] = "10 min",

        ["Автоматически сохранять проект"] =
            "Automatically save your project",

        ["Умное сохранение"] = "Smart Save",
        ["Ожидать окончания редактирования"] =
            "Wait until editing stops",

        ["Персонализация интерфейса"] =
            "Customize your interface",

        ["Акцентный цвет"] = "Accent color",
        ["Скругление окна"] = "Window corner radius",
        ["Непрозрачность"] = "Opacity",

        ["Плавные переходы вкладок"] =
            "Smooth page transitions",

        ["Настройка уведомлений"] =
            "Customize notifications",

        ["Уведомлять о сохранении"] =
            "Show save notifications",

        ["Внешний вид уведомления"] =
            "Notification appearance",

        ["Ширина"] = "Width",
        ["Высота"] = "Height",
        ["Шрифт"] = "Font size",
        ["Время (мс)"] = "Duration (ms)",
        ["Отступ"] = "Margin",
        ["Скругление"] = "Corner radius",
        ["Цвет фона"] = "Background color",
        ["Цвет акцента"] = "Accent color",

        ["Положение на экране"] = "Screen position",

        ["Сверху слева"] = "Top left",
        ["Сверху справа"] = "Top right",
        ["Снизу слева"] = "Bottom left",
        ["Снизу справа"] = "Bottom right",
        ["Сверху по центру"] = "Top center",
        ["Снизу по центру"] = "Bottom center",

        ["Анимация уведомления"] = "Notification animation",
        ["Полоска времени"] = "Progress bar",
        ["Показывать время"] = "Show time",

        ["Предварительный просмотр"] = "Preview notification",

        ["История работы автосохранения"] =
            "Auto Save history",

        ["Успешных автосохранений"] =
            "Successful auto saves",

        ["Последнее сохранение"] = "Last save",
        ["Нет данных"] = "No data",
        ["Открыть папку с журналами"] = "Open logs folder",

        ["Дополнительные параметры"] = "Advanced preferences",
        ["Язык интерфейса"] = "Language",
        ["Автозапуск с Windows"] = "Start with Windows",
        ["Запускать в трее"] = "Start minimized to tray",
        ["Экономия ресурсов"] = "Power saving",

        ["Задержка умного режима (мс)"] =
            "Smart Save delay (ms)",

        ["Сбросить все настройки"] = "Reset all settings",
        ["Информация о приложении"] = "Application information",

        ["Версия 0.4.0 Beta"] = "Version 0.4.0 Beta",

        ["Приложение разработано при помощи ИИ."] =
            "Developed with the assistance of AI.",

        ["Без рекламы, регистрации и телеметрии."] =
            "No ads, registration or telemetry.",

        ["Для больших проектов рекомендуется SSD или NVMe. Скорость сохранения зависит от размера проекта и самого After Effects."] =
            "An SSD or NVMe drive is recommended for large projects. Save times depend on project size and After Effects.",

        ["Применить"] = "Apply",
        ["Сбросить"] = "Reset",

        ["Настройки загружены"] = "Settings loaded",
        ["Настройки сохранены ✓"] = "Settings saved ✓",
        ["Настройки сброшены"] = "Settings reset",
        ["Нажмите «Применить»"] = "Click Apply",
        ["Некорректное время"] = "Invalid time",
        ["Проверьте числовые поля"] = "Check numeric fields",

        ["Цвет должен иметь вид #9182F4"] =
            "Color must look like #9182F4",

        ["Проект сохранён"] = "Project saved",
        ["Ошибка сохранения"] = "Save failed",
        ["Проверьте журнал"] = "Check the log",

        ["Автосохранение включено"] = "Auto Save enabled",
        ["Автосохранение выключено"] = "Auto Save disabled",

        ["Открыть AE AutoSave"] = "Open AE AutoSave",

        ["Включить / выключить автосохранение"] =
            "Toggle Auto Save",

        ["Выход из приложения"] = "Exit application"
    };

    private readonly Dictionary<DependencyObject, string>
        originalTexts = new();

    private string T(string text)
    {
        if (settings.Language == "en" &&
            translations.TryGetValue(text, out var result))
        {
            return result;
        }

        return text;
    }

    private void TranslateTree(DependencyObject parent)
    {
        foreach (object item in LogicalTreeHelper.GetChildren(parent))
        {
            if (item is not DependencyObject child)
                continue;

            if (child is TextBlock text &&
                text != PageTitle &&
                text != PageSubtitle &&
                text != StatusText &&
                text != SaveCount)
            {
                if (!originalTexts.ContainsKey(text) &&
                    translations.ContainsKey(text.Text))
                {
                    originalTexts[text] = text.Text;
                }

                if (originalTexts.TryGetValue(text, out var source))
                {
                    if (text != LastSaveText ||
                        text.Text == "Нет данных" ||
                        text.Text == "No data")
                    {
                        text.Text = T(source);
                    }
                }
            }

            if (child is ContentControl control &&
                control.Content is string value)
            {
                if (!originalTexts.ContainsKey(control) &&
                    translations.ContainsKey(value))
                {
                    originalTexts[control] = value;
                }

                if (originalTexts.TryGetValue(control, out var source))
                    control.Content = T(source);
            }

            if (child is FrameworkElement &&
                child is not TextBlock &&
                child is not TextBox)
            {
                TranslateTree(child);
            }
        }
    }

    private void ApplyLanguage()
    {
        TranslateTree(this);

        PageTitle.Text = T(titles[pageIndex]);
        PageSubtitle.Text = T(subtitles[pageIndex]);

        StatusText.Text = T("Настройки загружены");

        var items = tray.ContextMenuStrip?.Items;

        if (items != null && items.Count >= 4)
        {
            items[0].Text = T("Открыть AE AutoSave");

            items[1].Text =
                T("Включить / выключить автосохранение");

            items[3].Text = T("Выход из приложения");
        }
    }
}