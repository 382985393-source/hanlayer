# 发布复核 · v1.0.1

社区许可 1.0 / Community License 1.0 · 托盘「关于与许可」和 --about 显示原作者信息。旧版许可见 NOTICE.md。

Use the tray’s About & licenses item or --about for attribution. See NOTICE.md for the prior terms.

| 项目 | 内容 |
| --- | --- |
| 仓库名 | hanlayer |
| 简介 | 汉幕 HanLayer · 为 Windows 版 GitHub Copilot 桌面应用提供离线简体中文标签，支持托盘暂停和恢复英文。Unofficial Simplified Chinese UI overlay for the GitHub Copilot app on Windows, built with C# and Windows UI Automation. |
| Topics | github-copilot, copilot-app, chinese-localization, zh-cn, simplified-chinese, localization, windows, windows-11, ui-automation, overlay, csharp, dotnet-framework, winforms, offline |

## SEO

保留 GitHub Copilot 桌面版汉化、简体中文、Windows、Simplified Chinese、localization、UI overlay 和 Windows UI Automation。新增中文本地化、Windows 11、覆盖层和 WinForms 主题，便于识别适用系统和开发技术。仓库和应用使用独立名称。排除完整翻译、官方语言包和尚未支持的应用。中英文 README 及版本说明明确适用的客户端构建。

## 安全

确认系统组件、读取范围、普通用户权限、离线构建步骤和测试命令。自动检查覆盖词条、模拟布局、点击穿透、窗口操作条件、候选筛选和构建匹配。检查工具只读公共源码清单，默认不执行目标程序。没有对所有真实页面、主题和缩放组合做验证。便携程序未签名。

## 隐私

首次发布仅使用独立历史和项目署名。检查作者与提交者、全部待推送文件、文档、图标、词条、打包清单及文件元数据。原客户端、日志、用户截图、配置和私有目录均不分发。项目联系地址由维护者在发布页单独管理。

## 每次升级

1. 比较功能增删。逐项核对仓库名、简介、Topics、双语 README 与版本说明，记录关键词调整理由。
2. 审核变更、依赖、权限、联网、构建和每个待发文件。在干净目录运行 `.\Build.ps1 -Test`，执行[兼容性检查](compatibility.md)。
3. 使用 Python 3.9 或更高版本运行 `python tools/check_release.py`。创建源码包时指定仓库外的新路径，如 `python tools/check_release.py ../source.zip`。工具只处理允许清单，必须另行比较所有 Git 跟踪文件。
4. 检查平台公开身份、历史、提交元数据、路径、日志和归档。独立解压重建。便携包仅包含经测试的本项目程序、许可证及使用说明，核验摘要，不放入原客户端。每项检查及未测范围均须记录。任一项未通过时暂停发布。
