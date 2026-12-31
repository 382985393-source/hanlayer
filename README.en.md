# HanLayer · Chinese labels for the GitHub Copilot desktop app on Windows

[简体中文](README.md) · [Changes](CHANGELOG.md) · [Community License 1.0](LICENSE) · [Security](SECURITY.md)

## How can I display GitHub Copilot desktop menus in Simplified Chinese?

HanLayer overlays Chinese labels on matching menus and controls in the GitHub Copilot desktop app on Windows 11 x64. For example, “Pull requests” appears as “拉取请求”. Pause the overlay in the system tray to see the original wording.

**Check compatibility first.** Supports one verified build of the GitHub Copilot app 1.8.0 on Windows 11 x64. Only matching controls get Simplified Chinese labels.

[Check the supported build](docs/compatibility.md) · [Download the portable Windows x64 build · v1.0.1](https://github.com/382985393-source/hanlayer/releases/tag/v1.0.1)

![Sample menus switching between English and Simplified Chinese labels](https://raw.githubusercontent.com/382985393-source/hanlayer/41f5151d7c7c71ceb856ace8b16cf78c69f8fc54/docs/demo/hanlayer-en.gif)

[View the still image](https://github.com/382985393-source/hanlayer/blob/41f5151d7c7c71ceb856ace8b16cf78c69f8fc54/docs/demo/cover-en.png) · *These sample controls use the HanLayer v1.0.1 renderer. The appearance in the app depends on the build, scale and theme.*

### Why are the labels missing even though I have version 1.8.0?

HanLayer v1.0.1 supports one verified build of GitHub Copilot desktop 1.8.0. Compare the file with the [compatibility notes](docs/compatibility.md) and run `HanLayer.exe --check`. Keep your current client if the build does not match.

### Does HanLayer translate chat messages or editor extensions?

No. HanLayer matches short control labels against a local dictionary. Chat messages, the GitHub website, GitHub Desktop, editor extensions and the command line are outside its scope.

### Can I switch back to English without changing the Copilot app?

Yes. HanLayer draws a separate overlay. Right-click the tray icon marked 中 and pause Chinese labels to see the English controls. Closing HanLayer leaves the GitHub Copilot desktop app running.

### Does the overlay work offline, and why are some menus still in English?

HanLayer v1.0.1 uses a local dictionary of 394 short labels. Only exact matches get an overlay. Text fields, long prompts and unmatched dynamic text keep their original wording. Pause the overlay if a label appears out of place.

HanLayer uses Windows UI Automation and a local dictionary. The overlay passes clicks through to the original controls.

## Before you start

- Windows 11 x64, .NET Framework 4.8 or a later 4.x runtime, and Microsoft YaHei UI.
- One verified Windows build of the **GitHub Copilot app 1.8.0**. A different executable with the same version number may be rejected. Keep your client up to date and wait for support if the check fails.
- HanLayer is an independent community project. GitHub and Microsoft do not sponsor or endorse it. Install the original desktop client separately from its official distributor.

## Run the portable version

1. Download `HanLayer-1.0.1-windows-x64.zip` from **Releases**. The executable is unsigned. Check the ZIP with `Get-FileHash .\HanLayer-1.0.1-windows-x64.zip` and compare its SHA-256 with the published value. Follow your system's software policy.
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

[Community License 1.0](LICENSE) covers the original HanLayer code and translations. Product names identify compatibility. Trademarks belong to their respective owners.

If HanLayer helped you read the menus, you can **Star** the repository to find it again.

## License and attribution

**v1.0.1 · Source available** · [Community License 1.0](LICENSE) · [Attribution and prior MIT notice](NOTICE.md)

Personal use, learning, modification, internal business use and free sharing are free of charge. Paid resale, rebranding for sale, bundling with a paid product and paid SaaS require a separate written commercial license. Optional official services may cost extra. Use this repository’s Issues to request a private contact channel. Do not post sensitive information.

See About & licenses in the tray menu or `--about` for attribution. Modified versions must retain the original name, visible copyright credit, license and notices, describe changes and be labeled unofficial. Do not impersonate the project or misuse its name or logo. Prior MIT grants and third-party terms remain unchanged.
