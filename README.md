# 汉幕 HanLayer · Windows 版 GitHub Copilot 桌面端汉化助手

[English guide](README.en.md) · [版本记录](CHANGELOG.md) · [社区许可 1.0](LICENSE) · [安全与隐私](SECURITY.md)

## 怎样让 GitHub Copilot 桌面版的菜单显示中文？

汉幕 HanLayer 在 Windows 11 x64 上为匹配的菜单和控件叠加简体中文标签。例如，原来的 “Pull requests” 会显示为「拉取请求」。从托盘暂停中文即可查看原文。

**先核对兼容性**　目前支持 Windows 11 x64 上 GitHub Copilot 桌面版 1.8.0 的一个已核验构建。只给匹配到的控件加中文标签。

[核对支持的构建](docs/compatibility.md) · [下载 Windows x64 便携版 v1.0.1](https://github.com/382985393-source/hanlayer/releases/tag/v1.0.1)

![汉幕在示例菜单中切换英文原文与简体中文标签](https://raw.githubusercontent.com/382985393-source/hanlayer/41f5151d7c7c71ceb856ace8b16cf78c69f8fc54/docs/demo/hanlayer-zh.gif)

[查看静态图](https://github.com/382985393-source/hanlayer/blob/41f5151d7c7c71ceb856ace8b16cf78c69f8fc54/docs/demo/cover-zh.png) · *图中使用汉幕 v1.0.1 绘制的模拟控件。客户端构建、缩放与主题会影响实际显示。*

### 同样是 1.8.0，为什么我的客户端没有中文？

汉幕 v1.0.1 只核验过 GitHub Copilot 桌面版 1.8.0 的一个构建。先按[兼容性说明](docs/compatibility.md)核对文件，再运行 `HanLayer.exe --check`。请保留当前客户端，等待对应构建得到支持。

### 能翻译聊天内容、GitHub 网页或编辑器插件吗？

汉幕用本机词表匹配短标签，不翻译聊天内容。GitHub 网站、GitHub Desktop、编辑器插件和命令行都不在适用范围内。

### 不修改 Copilot 客户端，能随时切回英文吗？

可以。汉幕只在匹配的控件上叠加中文。右键托盘里的「中」，暂停中文即可对照英文原文。退出汉幕后，GitHub Copilot 桌面客户端仍会运行。

### 菜单汉化需要联网吗？为什么有些选项还是英文？

汉幕 v1.0.1 用本机词表精确匹配 394 条短标签，无需在线翻译。输入框、长提示和未匹配的动态文字会保留原文。遇到标签错位，先暂停中文再核对操作。

汉幕在本机读取控件名称和位置，中文标签不拦截点击。需要 .NET Framework 4.8 或更高的 4.x 版本。汉幕由社区独立开发，与 GitHub 和 Microsoft 无隶属或背书关系。请从官方渠道安装原客户端，不要为适配而降级。

| 英文控件 | 显示为 | 英文控件 | 显示为 |
| --- | --- | --- | --- |
| New | 新建 | Pull requests | 拉取请求 |
| Automations | 自动化 | Customize | 自定义 |
| Projects | 项目 | No sessions yet | 暂无会话 |

## 第一次使用

1. 在本仓库 **Releases** 中下载 `HanLayer-1.0.1-windows-x64.zip`，解压到自己的本地目录。需要源码请选 Source code。
2. 启动一个受支持的 GitHub Copilot 桌面客户端，再双击 `HanLayer.exe`。用普通用户权限运行。
3. 托盘出现「中」图标。右键可暂停中文、重新显示中文或退出。退出助手后，客户端继续运行。

便携版未做数字签名。先用 `Get-FileHash .\HanLayer-1.0.1-windows-x64.zip` 核对发布页上的 SHA-256。若环境不允许未签名程序，请遵循系统或组织安全策略。

## 实际能翻译什么

内置 **394 条**短标签，涵盖部分侧栏、菜单、选项和会话设置。Windows UI Automation 提供可见控件的名称和位置，汉幕使用本地词表精确匹配。没有在线翻译、遥测或后台下载。

- 词条数量与具体页面的命中数量不同。输入框、长提示、许多动态文本和未识别页面保持英文。
- 仅针对上述桌面应用。GitHub 网站、GitHub Desktop、微软的其他 Copilot 应用、编辑器插件和命令行均不在当前支持范围内。
- 控件重名、快速滚动、DPI 或主题切换可能造成错位。**授权、付款、删除或提交前，请先暂停并核对原文。**

## 诊断和命令行

在程序所在目录打开 PowerShell，运行以下命令。检查不会显示或切换窗口。

~~~powershell
$p = Start-Process -FilePath .\HanLayer.exe -ArgumentList '--check' -PassThru -Wait
$p.ExitCode
~~~

| 结果 | 处理方式 |
| --- | --- |
| 0 | 已找到唯一兼容的客户端，可以启动汉幕 |
| 4 | 本次 Windows 会话中未发现目标进程，请先打开客户端 |
| 6 | 未匹配已适配构建。请保留原版，等候适配 |
| 7 | 有多个匹配进程，请保留一个客户端实例 |
| 8 | 无法读取候选进程，请核对两个应用的运行用户 |
| 2 / 5 | 参数无效或检查异常 |

使用 `HanLayer.exe --attach` 静默附加，使用 `HanLayer.exe --english` 退出同一会话中的汉幕。二者都不会关闭原客户端。

## 从源码构建

在可信的全新本地目录中解压源码。检查构建脚本与源文件后，用 Windows PowerShell 5.1 在项目根目录执行以下命令。系统需包含 .NET Framework 4.x 的 64 位编译器、WPF 组件和微软雅黑字体。

~~~powershell
.\Build.ps1 -Test
~~~

产物位于 `bin\HanLayer.exe`。无需下载 NuGet 包。测试使用合成布局和模拟命令，不启动客户端。

## 反馈与参与

在 Issues 中提供客户端版本、缩放比例、主题和最小模拟示例即可。请勿上传真实对话、仓库列表、账号、日志或含隐私的截图。敏感问题见 [安全说明](SECURITY.md)。联系渠道见版本发布页。

如果汉幕帮你更快看懂菜单，欢迎点 **Star**。欢迎提交经过测试的[适配建议](docs/compatibility.md)与[词条修正](docs/lexicon.md)。

[社区许可 1.0](LICENSE)适用于本项目原创部分。产品名称仅用于标识兼容对象，相关商标属于各自权利人。

## 许可与署名

**v1.0.1 · 源码可见**　[社区许可 1.0](LICENSE) · [版权与历史 MIT 声明](NOTICE.md)

个人使用、学习、修改、企业内部自用和免费分享均免费。收费转售、换皮销售、随收费产品打包或提供付费 SaaS 须事先取得书面商业授权。官方增值服务可单独收费。请在本仓库 Issues 索取私下联系方式，勿公开敏感信息。

请在托盘菜单的「关于与许可」或 `--about` 查看署名。修改版须保留原项目名、可见版权署名、许可及声明，说明修改并标注非官方，不得冒用名称或 Logo。既有 MIT 授权与第三方条款不变。
