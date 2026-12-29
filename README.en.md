# HanLayer · 汉幕

[简体中文](README.md) · [Compatibility](docs/compatibility.md) · [Changes](CHANGELOG.md) · [Security](SECURITY.md)

HanLayer displays Simplified Chinese labels over matching menus in the GitHub Copilot app on Windows. It uses Windows UI Automation, a local dictionary and a click-through overlay. You can pause it from the system tray without restarting the client.

## Before you start

- Windows 11 x64, .NET Framework 4.8 or a later 4.x runtime, and Microsoft YaHei UI.
- One verified Windows build of the **GitHub Copilot app 1.8.0**. A different executable with the same version number may be rejected. Keep your client up to date and wait for support if the check fails.
- HanLayer is an independent community project. GitHub and Microsoft do not sponsor or endorse it. Install the original desktop client separately from its official distributor.

## Run the portable version

1. Download `HanLayer-1.0.0-windows-x64.zip` from **Releases**. The executable is unsigned. Check the ZIP with `Get-FileHash .\HanLayer-1.0.0-windows-x64.zip` and compare its SHA-256 with the published value. Follow your system's software policy.
2. Extract the ZIP, start one supported client and run `HanLayer.exe` as the same standard user.
3. Right-click the **中** tray icon. **暂停中文** pauses the overlay, **显示中文** resumes it and **退出并恢复英文** closes HanLayer. The original client keeps running.

## Scope and privacy

The dictionary has **394 exact labels** for parts of navigation, sessions and settings. For example, **New** becomes **新建** and **Pull requests** becomes **拉取请求**. Actual coverage depends on layout. The overlay leaves text inputs, many dynamic strings and unknown dialogs in English. It does not translate the GitHub website, GitHub Desktop, editor extensions, other Copilot products or command-line tools.

Visible control names may temporarily include private text. The application filters out edit controls, password fields and offscreen elements, samples background colors near labels and keeps matches in memory. It includes no translation service, telemetry, screenshot storage or automatic updater. The client handles its own network traffic.

Names can collide. Scrolling, display scaling and theme changes can move or obscure labels. **Pause HanLayer and check the original wording before approving permissions, making payments, deleting data or submitting work.**

## Build, test and diagnose

From a clean, trusted source directory in Windows PowerShell 5.1, inspect the scripts and run `.\Build.ps1 -Test`. The build uses the system .NET Framework x64 C# compiler, Windows Forms and WPF components. No package downloads are required. The synthetic tests do not launch the client. The result is `bin\HanLayer.exe`.

Run this in the folder containing the executable to check compatibility without activating a window.

~~~powershell
$p = Start-Process -FilePath .\HanLayer.exe -ArgumentList '--check' -Wait -PassThru
$p.ExitCode
~~~

| Exit code | Meaning |
| --- | --- |
| 0 | One verified match |
| 4 | No target process in the current session |
| 6 | Unsupported build |
| 7 | Multiple matching processes |
| 8 | A candidate could not be verified |
| 2 or 5 | Invalid argument or unexpected failure |

Use `--attach` to start quietly or `--english` to close this overlay in the current session. Neither command closes the desktop client.

Report issues using synthetic examples, the version, display scale and theme. Keep real conversations, private paths and screenshots out of public reports. See [Security](SECURITY.md) and the [translation guide](docs/lexicon.md).

[MIT](LICENSE) covers the original HanLayer code and translations. Product names identify compatibility. Trademarks belong to their respective owners.
