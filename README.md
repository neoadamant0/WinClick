# WinClick

[Русский](README.ru.md)

WinClick is a small WinUI 3 autoclicker for Windows.

It is intended for personal desktop automation. It does not include game injection, drivers, process hiding, anti-cheat bypasses, or anti-detection features.

## Download

Most users do not need to build the app.

1. Open the repository Releases page.
2. Download `WinClick-x64.zip` from the latest release.
3. Unzip it.
4. Run `WinClick.exe`.

## Features

- Left or right mouse clicks
- Single or double click mode
- Configurable interval
- Start delay
- Random interval jitter
- Stop after a fixed number of clicks
- Global start/stop hotkey
- Does not click on its own window
- Tray icon with quick menu
- Always-on-top option
- Settings saved in `%LocalAppData%\WinClick\settings.json`
- Automatic UI language: English, Russian, German, French, Spanish, Ukrainian

## Requirements for Users

- Windows 10 1809 or newer

## Requirements for Building

- Windows 10 1809 or newer
- .NET 8 SDK
- Visual Studio with Windows App SDK / WinUI build tools

## Build from Source

```cmd
scripts\build-release.cmd
```

Output:

```text
bin\x64\Release\net8.0-windows10.0.19041.0\WinClick.exe
```

## Publish

```cmd
scripts\publish-release.cmd
```

Output:

```text
artifacts\publish\x64
```

## Create a Release Zip Locally

```cmd
scripts\package-release.cmd
```

Output:

```text
artifacts\WinClick-x64.zip
```

## Project Layout

```text
Models/       Settings models
Native/       Win32 interop
Services/     Clicker, hotkey, tray, settings, localization
Assets/       App icon
scripts/      Build and publish scripts
```

## License

0BSD. Use, copy, modify, and distribute freely. No attribution required.

Made with help from AI.
