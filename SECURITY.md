# 安全与隐私 · Security

Use HanLayer only with trusted software. Pause the overlay to inspect original prompts before sensitive actions. The distribution is unsigned. Run it as a standard user. If private vulnerability reporting is available, use it for sensitive reports. Do not publish screenshots, credentials or private data in issues.

## 助手的访问范围

- 普通用户运行。只在当前 Windows 会话查找名为 github 的进程，读取进程映像路径，检查固定磁盘上的文件名、产品名、版本、长度与 SHA-256。没有匹配、候选进程不可读或存在多个匹配时拒绝运行。文件校验只用于限制兼容构建，不能证明本机进程从未遭到修改。
- 只在已选窗口的 Web 文档内查询可访问性控件。缓存可见文本、按钮、菜单、标签页、组合框和窗口的名称、类型、位置及可见性等属性。可见正文、子控件或仓库名称有可能一起进入内存。不会请求 ValuePattern 或 TextPattern，查询条件排除编辑框、标为密码的控件和屏外控件。无法为应用错误标记的敏感内容提供隔离保证。
- 通过窗口绘图接口读取标签边缘的背景色，绘制可穿透的独立窗口。不会保存屏幕图像、记录控件文字、注入进程、模拟输入、写入目标文件或注册开机启动项。
- 手动启动或点击托盘可以请求显示、还原目标窗口。静默模式不请求前台。相同会话的其他进程可能触发具名事件，导致助手暂停状态改变或退出。不要把覆盖文字当成安全提示。处理权限、账户、付款或删除前请退出助手核对原文。
- 助手没有网络客户端、日志上报、遥测、自动安装或自更新代码。原客户端及操作系统服务独立运行。

## 构建与更新

先检查源码和构建脚本。在干净、可信、对其他用户不可写的目录构建。构建脚本会执行刚编译的图标生成器，指定 `-Test` 还会运行离线测试。不要从未知来源获取二进制文件。更新兼容构建时，独立验证官方来源、发布者签名和版本，再复核文件摘要、控件过滤和界面布局。不要通过禁用校验来兼容新版本。

## 报告风险

如果托管平台已启用私密漏洞报告，请使用该入口提供版本和最小模拟复现。若未启用，请仅请求维护者提供私密渠道。不要公开漏洞细节、个人资料、真实仓库名、屏幕截图、日志或访问凭据。
