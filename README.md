<div align="center">

<img src="Assets/Logo.png" width="140" alt="AE AutoSave Logo">

# AE AutoSave

### Focus on creating, not on saving.

Smart, customizable auto-save utility for Adobe After Effects.

![Version](https://img.shields.io/badge/Version-0.3.0_Alpha-9182F4?style=for-the-badge)
![Windows](https://img.shields.io/badge/Windows-11-4285F4?style=for-the-badge&logo=windows)
![After Effects](https://img.shields.io/badge/After_Effects-2025-9999FF?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-23BF99?style=for-the-badge)

<br>

[![Download](https://img.shields.io/badge/Download-Releases-9182F4?style=for-the-badge&logo=github&logoColor=white)](https://github.com/barmababa/AE-AutoSave/releases)
[![Telegram](https://img.shields.io/badge/Telegram-Contact-229ED9?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/envxw)
[![Issues](https://img.shields.io/badge/Report_a_Bug-343B4A?style=for-the-badge&logo=github&logoColor=white)](https://github.com/barmababa/AE-AutoSave/issues)

**Free • Open Source • No Ads • No Registration • No Telemetry**

[English](#english) | [Русский](#russian)
<img width="895" height="594" alt="{42969371-0B58-4956-BDAA-914218E13D61}" src="https://github.com/user-attachments/assets/cb81cc29-ade0-4bc4-8821-b62d1f835007" />



</div>

<details>
<summary><b>📸 More screenshots / Больше скриншотов</b></summary>

### Appearance / Оформление

<img width="939" height="600" alt="{8198E55E-C6AB-4893-A421-195B7CEC950A}" src="https://github.com/user-attachments/assets/c3a45597-f0f3-4140-96ad-b7f3ef96fdac" />



### Notifications / Уведомления

<img width="929" height="599" alt="{DA5CAF68-2759-417E-90D1-0EEFBA1516B2}" src="https://github.com/user-attachments/assets/d39c2a4c-3305-4f91-b764-738425fe522c" />


### Notification preview / Пример уведомления

<img width="357" height="108" alt="{64463A1F-C96D-4F70-8131-CCD040966342}" src="https://github.com/user-attachments/assets/6d9deced-66a6-4432-aa65-f6652ef694f1" />


</details>


---

<a id="english"></a>

# English

AE AutoSave is a free and open-source desktop utility designed to make working in Adobe After Effects more comfortable.

Instead of constantly pressing Ctrl + S and worrying about losing your work, you can configure automatic saving according to your workflow.

The application works locally and does not require an internet connection.

> [!WARNING]
> AE AutoSave is currently in Alpha. Bugs and unexpected behavior are possible. Test it on a copy of your project first and always keep independent backups of important work.

## Features

| Feature | Description |
|---|---|
| Smart Auto-Save | Waits for detected editing activity to stop before saving |
| Custom Intervals | Configurable hours, minutes, seconds and milliseconds |
| Quick Presets | 1, 2, 5 and 10-minute intervals |
| Automatic Backups | Retains the previous saved project version |
| Change Detection | Skips saving when nothing has changed |
| Custom Notifications | Adjustable size, colors, position and duration |
| Personalization | Accent colors, transparency and rounded corners |
| Animations | Optional interface and notification animations |
| System Tray | Run the application in the background |
| Power Saving | Reduces interface activity |
| Statistics | Local history of successful automatic saves |
| Windows Startup | Optional automatic application startup |
| Languages | English and Russian |
| Offline | No account or internet connection required |

## How Smart Auto-Save Works

Imagine setting your save interval to one minute.

1. One minute passes.
2. AE AutoSave checks whether the project has changed.
3. If nothing has changed, saving is skipped.
4. If editing activity is still detected, saving is postponed.
5. After the configured idle period, the project is saved.
6. The previous saved version is retained as a backup.
7. A notification appears if enabled.

The default idle delay is 5 seconds and can be customized.

Smart mode uses project revision changes to estimate editing activity. It cannot detect every possible interaction with After Effects.

## Backup System

AE AutoSave is designed to avoid accumulating unnecessary project copies.

The current project and its previous saved version are stored as follows:

```text
MyProject/
├── MyProject.aep
└── AEAutoSave Backups/
    └── MyProject_backup.aep
```

The backup is replaced after the next successful automatic save.

This helps reduce disk usage compared with retaining multiple backup versions.

> [!IMPORTANT]
> A single backup is not a replacement for a complete backup strategy. Keep separate copies of important projects.

## Installation

### 1. Download

Download the latest available Windows ZIP archive from the [Releases page](https://github.com/barmababa/AE-AutoSave/releases).

Extract the archive into a permanent folder.

### 2. Install the After Effects script

Close Adobe After Effects.

Copy the following file from the extracted archive:

```text
Scripts\AEAutoSave.jsx
```

Into the After Effects Startup directory:

```text
C:\Program Files\Adobe\Adobe After Effects 2025\Support Files\Scripts\Startup
```

The installation path may be different on your computer.

### 3. Enable scripting permissions

Open After Effects and navigate to:

**Edit → Preferences → Scripting & Expressions**

Enable:

**Allow Scripts to Write Files and Access Network**

This permission is required for local file operations. AE AutoSave itself does not require network access.

### 4. Launch

Run `AEAutoSave.exe`.

Configure your preferred save interval and click **Apply**.

Save your After Effects project manually at least once before using automatic saving.

## System Requirements

| Component | Requirement |
|---|---|
| Operating System | Windows 11 x64 |
| After Effects | 2025 (tested version) |
| Storage | SSD or NVMe recommended |
| Internet | Not required |
| Additional .NET installation | Not required for the self-contained release |

Other After Effects versions have not been tested yet.

## Privacy

- No advertising.
- No registration.
- No analytics or telemetry.
- No cloud storage.
- No external servers required.

Settings and local logs are stored in:

```text
%LOCALAPPDATA%\AEAutoSave
```

The event log contains timestamps and saved project filenames.

## Known Limitations

- The application is currently in Alpha.
- Saving large projects may temporarily interrupt playback.
- Preview detection is not implemented yet.
- Settings and project changes are checked approximately once per second.
- Millisecond input does not guarantee millisecond-accurate saving.
- Only one previous project version is retained.
- The script currently supports saved `.aep` projects.
- Closing the desktop application does not stop the JSX script.
- Smart mode cannot detect every editing action.

To stop automatic saving, disable it in the application and click **Apply**.

## Uninstallation

1. Disable automatic saving.
2. Disable Windows startup in the application settings.
3. Exit AE AutoSave through the system tray.
4. Close After Effects.
5. Remove `AEAutoSave.jsx` from the After Effects Startup folder.
6. Delete the application directory.

Optionally remove the local settings and logs:

```text
%LOCALAPPDATA%\AEAutoSave
```

Your existing projects and backup folders can be kept.

## The Story Behind This Project

When I was working on my first edit in After Effects, I spent a lot of time creating it.

At some point, After Effects crashed, and I lost the work I had done. After that experience, I had no motivation to return to editing for quite some time.

Eventually, I wanted to make another edit. Before starting, I decided to look for a convenient automatic saving solution.

I couldn't find something that suited my needs, so I decided to create my own.

That's how AE AutoSave was born.

### Why I Created It

Personally, I wasn't completely satisfied with the built-in auto-save functionality of After Effects.

I wanted something more customizable that could consider editing activity without accumulating unnecessary backup files.

I also noticed that many editors on TikTok still constantly press Ctrl + S because they are afraid of losing their work.

I wanted to create a tool that would:

- Reduce interruptions during the creative process.
- Avoid unnecessary backup accumulation.
- Skip saving unchanged projects.
- Wait for detected editing activity to stop.
- Be simple enough for beginners.
- Remain useful for experienced editors.

My goal is to help people focus on creating rather than constantly worrying about losing their work.

## About AI-Assisted Development

I want to be completely transparent about how this project was created.

I am not a professional programmer, and when I started this project, I had very little experience with software development.

Most of the code was generated with assistance from GPT Astra 6.3. I was responsible for the original idea, functionality, design direction, testing and further development of the application.

I understand that some people are skeptical about AI-generated software.

That is one of the reasons why I decided to make this project open source. Anyone can inspect the source code, suggest improvements, report problems or contribute directly.

My goal is to build something genuinely useful that I would personally use.

## Roadmap

- [ ] Simplified JSX installation
- [ ] Playback and preview detection
- [ ] Disk space monitoring
- [ ] Project recovery tools
- [ ] Configurable backup history
- [ ] Aero Glass and additional visual themes
- [ ] Custom interface fonts
- [ ] Settings import and export
- [ ] Optional save countdown
- [ ] Improved multi-monitor support
- [ ] Additional performance optimizations
- [ ] Compatibility testing with other After Effects versions

These are planned improvements, not guaranteed release dates.

## Feedback

I plan to continue developing AE AutoSave, improving its performance, usability and features.

If you have suggestions, ideas, feedback or have encountered a bug, please feel free to contact me.

I am especially interested in hearing what features you feel are missing from your After Effects workflow.

Every piece of feedback helps make this application better.

- [Telegram — @envxw](https://t.me/envxw)
- [GitHub Issues](https://github.com/barmababa/AE-AutoSave/issues)

If you find this project useful, consider giving it a star on GitHub.

Thank you to everyone who decides to try my first project.

**— envxw**

---

<a id="russian"></a>

# Русский

### Сосредоточьтесь на творчестве, а не на сохранении.

AE AutoSave — бесплатная программа с открытым исходным кодом, созданная для более комфортной работы в Adobe After Effects.

Вместо постоянного нажатия Ctrl + S и беспокойства о возможной потере работы вы можете настроить автоматическое сохранение под собственный стиль работы.

Программа работает локально и не требует подключения к интернету.

> [!WARNING]
> Программа находится на стадии Alpha. Возможны ошибки и непредвиденное поведение. Перед использованием протестируйте программу на копии проекта и сохраняйте независимые резервные копии важных работ.

## Возможности

| Функция | Описание |
|---|---|
| Умное сохранение | Ожидание окончания обнаруженного редактирования |
| Настраиваемый интервал | Часы, минуты, секунды и миллисекунды |
| Быстрые пресеты | 1, 2, 5 и 10 минут |
| Резервные копии | Хранение предыдущей сохранённой версии проекта |
| Проверка изменений | Пропуск сохранения неизменённых проектов |
| Свои уведомления | Настройка размеров, цветов, положения и длительности |
| Персонализация | Цвета, прозрачность и скругление углов |
| Анимации | Отключаемые анимации интерфейса и уведомлений |
| Системный трей | Работа приложения в фоновом режиме |
| Экономия ресурсов | Снижение активности интерфейса |
| Статистика | Локальная история успешных автосохранений |
| Автозапуск | Запуск приложения вместе с Windows |
| Языки | Русский и английский |
| Автономность | Работа без интернета и регистрации |

## Как работает умное сохранение?

Представьте, что вы установили интервал сохранения в одну минуту.

1. Проходит одна минута.
2. Программа проверяет наличие изменений в проекте.
3. Если ничего не изменилось, сохранение пропускается.
4. Если продолжается обнаруженное редактирование, сохранение откладывается.
5. После заданного периода без изменений проект сохраняется.
6. Предыдущая сохранённая версия остаётся в качестве резервной копии.
7. Появляется уведомление, если оно включено.

По умолчанию задержка после редактирования составляет 5 секунд. Её можно настроить самостоятельно.

Умный режим отслеживает изменения ревизии проекта, поэтому не может распознать абсолютно все действия пользователя.

## Система резервных копий

AE AutoSave разработан таким образом, чтобы не создавать десятки ненужных копий проекта.

```text
Мой проект/
├── MyProject.aep
└── AEAutoSave Backups/
    └── MyProject_backup.aep
```

После следующего успешного автосохранения резервная копия обновляется.

Это позволяет экономить место на диске по сравнению с хранением множества предыдущих версий.

> [!IMPORTANT]
> Одна резервная копия не заменяет полноценное резервное копирование. Сохраняйте отдельные копии важных проектов.

## Установка

### 1. Скачивание

Скачайте последний доступный ZIP-архив программы для Windows в разделе [Releases](https://github.com/barmababa/AE-AutoSave/releases).

Распакуйте архив в постоянную папку.

### 2. Установка скрипта

Закройте Adobe After Effects.

Скопируйте из распакованного архива файл:

```text
Scripts\AEAutoSave.jsx
```

В папку автоматического запуска сценариев After Effects:

```text
C:\Program Files\Adobe\Adobe After Effects 2025\Support Files\Scripts\Startup
```

Путь может отличаться в зависимости от места установки After Effects.

### 3. Разрешение сценариев

Откройте After Effects и перейдите в:

**Установки → Сценарии и выражения**

Включите параметр:

**Разрешить сценариям выполнять запись файлов и доступ к сети.**

Это разрешение необходимо для работы с локальными файлами. Само приложение не требует подключения к сети.

### 4. Запуск

Запустите `AEAutoSave.exe`.

Настройте интервал сохранения и нажмите **Применить**.

Перед использованием автосохранения необходимо хотя бы один раз вручную сохранить проект After Effects.

## Системные требования

| Компонент | Требования |
|---|---|
| Операционная система | Windows 11 x64 |
| After Effects | 2025 (протестированная версия) |
| Накопитель | Рекомендуется SSD или NVMe |
| Интернет | Не требуется |
| Дополнительная установка .NET | Не требуется для самостоятельной сборки релиза |

Другие версии After Effects пока не проверялись.

## Конфиденциальность

- Без рекламы.
- Без регистрации.
- Без аналитики и телеметрии.
- Без облачных хранилищ.
- Без необходимости подключения к внешним серверам.

Настройки и журналы хранятся локально:

```text
%LOCALAPPDATA%\AEAutoSave
```

В журнале событий сохраняются время сохранения и названия файлов проектов.

## Известные ограничения

- Программа находится на стадии Alpha.
- Сохранение больших проектов может временно прерывать воспроизведение.
- Определение предпросмотра пока не реализовано.
- Проверка изменений выполняется примерно раз в секунду.
- Ввод миллисекунд не гарантирует точность сохранения до миллисекунды.
- На данный момент хранится одна предыдущая версия проекта.
- Поддерживаются предварительно сохранённые проекты `.aep`.
- Закрытие приложения не останавливает запущенный JSX-скрипт.
- Умный режим не может распознать все действия пользователя.

Чтобы остановить автосохранение, выключите его в приложении и нажмите **Применить**.

## Удаление

1. Отключите автосохранение.
2. Отключите автозапуск с Windows.
3. Выйдите из приложения через системный трей.
4. Закройте After Effects.
5. Удалите `AEAutoSave.jsx` из папки Startup.
6. Удалите папку приложения.

При необходимости удалите локальные настройки и журналы:

```text
%LOCALAPPDATA%\AEAutoSave
```

Существующие проекты и их резервные копии можно оставить.

## История создания

Когда я впервые делал эдит в After Effects, я потратил на него довольно много времени.

В какой-то момент программа вылетела, и я потерял проделанную работу. После этого у меня надолго пропало желание возвращаться к монтажу.

Спустя некоторое время мне снова захотелось сделать эдит. Но перед этим я решил найти удобную программу для автоматического сохранения проектов.

Не найдя подходящего для себя решения, я решил создать собственное.

Так появился AE AutoSave.

### Почему я создал эту программу?

Меня не совсем устраивало стандартное автосохранение After Effects.

Мне хотелось более гибкого решения, которое учитывало бы активность пользователя и не занимало лишнее место на диске.

Я также замечал в TikTok, что многие эдиторы до сих пор постоянно нажимают Ctrl + S, опасаясь потерять свою работу.

Мне хотелось создать программу, которая:

- Не отвлекает от творческого процесса.
- Не создаёт десятки ненужных резервных копий.
- Не сохраняет проект, если ничего не изменилось.
- Старается дождаться окончания редактирования перед сохранением.
- Не требует сложной настройки.
- Подходит как новичкам, так и опытным эдиторам.

Я хочу, чтобы люди могли сосредоточиться на создании своих работ, а не на постоянном страхе их потерять.

## Об использовании искусственного интеллекта

Хочу быть честным с пользователями: я не профессиональный программист и на момент создания этого проекта практически не имел опыта в разработке приложений.

Основная часть кода была написана при помощи искусственного интеллекта GPT Astra 6.3.

Я занимался идеей, проектированием функционала, выбором дизайна, тестированием и дальнейшим развитием программы.

Я понимаю, что некоторые люди скептически относятся к программам, созданным с помощью ИИ.

Именно поэтому я решил сделать проект полностью открытым, чтобы каждый желающий мог изучить исходный код, проверить его, предложить улучшения или принять участие в разработке.

Моя цель — создать действительно полезный инструмент, которым я сам буду пользоваться.

## Планы на будущее

- [ ] Упрощённая установка JSX
- [ ] Определение воспроизведения и предпросмотра
- [ ] Мониторинг свободного места на диске
- [ ] Восстановление проектов
- [ ] Настройка количества резервных копий
- [ ] Эффект Aero Glass и дополнительные темы
- [ ] Настройка шрифтов интерфейса
- [ ] Импорт и экспорт настроек
- [ ] Отключаемый обратный отсчёт
- [ ] Улучшенная поддержка нескольких мониторов
- [ ] Дополнительная оптимизация производительности
- [ ] Тестирование других версий After Effects

Это планы развития проекта, а не гарантированные сроки выхода обновлений.

## Обратная связь

Я планирую продолжать развивать AE AutoSave, улучшать производительность, удобство использования и добавлять новые возможности для работы в After Effects.

Если у вас есть замечания, предложения, идеи или вы обнаружили ошибку — пожалуйста, напишите мне.

Мне особенно интересно узнать, каких возможностей вам не хватает при работе в After Effects.

Каждый отзыв поможет сделать программу лучше.

- [Telegram — @envxw](https://t.me/envxw)
- [GitHub Issues](https://github.com/barmababa/AE-AutoSave/issues)

Если программа оказалась вам полезна, вы можете поддержать проект, поставив звезду на GitHub.

Спасибо каждому, кто решил попробовать мой первый проект.

**— envxw**

---

## Development

### Technology Stack

- C#
- WPF
- .NET 10
- Adobe ExtendScript (JSX)
- Windows Forms (system tray integration)

### Building from Source

Requires the .NET 10 SDK on Windows.

```powershell
git clone https://github.com/barmababa/AE-AutoSave.git
cd AE-AutoSave
dotnet build AEAutoSave.csproj -c Release
```

### Contributing

Contributions, bug reports, suggestions and pull requests are welcome.

## License

This project is licensed under the [MIT License](LICENSE).

Copyright © 2026 envxw.

This is an independent project and is not affiliated with, sponsored by or endorsed by Adobe.

---

<div align="center">

<img src="Assets/Logo.png" width="65" alt="AE AutoSave">

**AE AutoSave**

Made by envxw with assistance from GPT Astra 6.3.

[Telegram](https://t.me/envxw) · [Releases](https://github.com/barmababa/AE-AutoSave/releases) · [Issues](https://github.com/barmababa/AE-AutoSave/issues)

</div>
