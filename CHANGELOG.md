# 更新记录 · Changelog

## v1.0.0 · 2026-12-29

汉幕首个公开版为 Windows 11 x64 上的 GitHub Copilot 桌面应用提供部分简体中文界面标签。

- 394 条精确匹配词条，支持暂停、恢复和退出。原客户端、安装目录及用户设置保持不变。
- 校验当前会话、文件名、产品、版本、文件长度与 SHA-256。新增检查结果，区分未启动、不兼容、多实例和不可读。
- 保留会话正文区域和未匹配的系统提示，遇到未识别模态窗口时暂停显示。
- 包含离线构建、模拟绘制测试、窗口筛选、兼容判断和源码包检查。

HanLayer adds a local Simplified Chinese UI overlay for one verified Windows build of the GitHub Copilot app 1.8.0. Includes a portable executable, build instructions, a read-only compatibility check and offline tests.

Known limits include partial coverage, layout drift and differences across themes and DPI settings. Other apps and builds are not supported in this release.
