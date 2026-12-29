# 更新记录 · Changelog

## v1.0.1 · 2026-12-29 · 许可与署名 / License and attribution

- 汉幕采用社区许可 1.0，源码可见。原项目署名见托盘菜单的「关于与许可」或 --about。
- 个人及企业内部使用、学习、修改和免费分享均免费。收费转售、收费捆绑、换皮销售及付费 SaaS 需另行书面商业授权。可选官方增值服务可收费。
- 修改版保留署名和许可，须标注非官方。旧版 v1.0.0 和更早版本仍按 MIT 授权，第三方条款不变。仅更新许可、署名及配套发布文件。
- Windows x64 免安装版未签名。原有兼容范围不变。

- HanLayer adopts the source-available Community License 1.0. See About & licenses in the tray menu or --about for attribution.
- Personal use, internal business use, study, modification and free sharing are free. Paid resale, paid bundles, rebranding for sale and paid SaaS require a separate written commercial license. Optional official services may cost extra.
- Keep notices and credit, and mark modified versions unofficial. Releases through v1.0.0 retain MIT terms. Third-party terms are unchanged. Only licensing, attribution and related release files changed.
- Unsigned portable build for Windows x64. Compatibility is unchanged.

## v1.0.0 · 2026-12-29

汉幕首个公开版为 Windows 11 x64 上的 GitHub Copilot 桌面应用提供部分简体中文界面标签。

- 394 条精确匹配词条，支持暂停、恢复和退出。原客户端、安装目录及用户设置保持不变。
- 校验当前会话、文件名、产品、版本、文件长度与 SHA-256。新增检查结果，区分未启动、不兼容、多实例和不可读。
- 保留会话正文区域和未匹配的系统提示，遇到未识别模态窗口时暂停显示。
- 包含离线构建、模拟绘制测试、窗口筛选、兼容判断和源码包检查。

HanLayer adds a local Simplified Chinese UI overlay for one verified Windows build of the GitHub Copilot app 1.8.0. Includes a portable executable, build instructions, a read-only compatibility check and offline tests.

Known limits include partial coverage, layout drift and differences across themes and DPI settings. Other apps and builds are not supported in this release.
