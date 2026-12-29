# 兼容性 · Compatibility

| 客户端 / Client | 平台 / Platform | 产品版本 / Product version | 文件大小 / Bytes |
| --- | --- | --- | --- |
| GitHub Copilot app | Windows 11 x64 | 1.8.0 | 675609888 |

文件名为 `github.exe`。版本号相同不一定代表构建相同。适配表位于 [Labels.cs](../src/Labels.cs) 的 `Target.Supported`。此构建的 SHA-256 为

~~~text
85CFF8C1C1C391E89ECE2BB72FEE33A2E3E908C0224B868E9D348F48D30FE9C6
~~~

Use `--check` for a read-only check. The app checks a running process from the current Windows session, a fixed local drive, file name, product name, version, length and SHA-256. The hash restricts compatibility. It does not verify the entire runtime or the integrity of a running process.

## 增加构建时

1. 从官方渠道取得客户端，独立核对发布者签名、产品名、版本、文件大小和 SHA-256。不要上传客户端、安装器或个人路径。
2. 为已验证构建单独增加一条记录。不要按版本前缀、文件名或窗口标题放宽校验。不得要求用户降级或关闭安全设置。
3. 用模拟数据核对窗口、文档节点、词条和几何布局。覆盖会话正文、输入区、密码框、模态窗口、明暗主题、缩放、遮挡及退出行为。
4. 记录支持和未测范围，检查更新后的构建号与说明一致。其他软件需要单独的窗口范围和布局规则，添加文件摘要本身不会使它兼容。

The original client, logos, screenshots and installation files are not included. For new builds, verify the official publisher and the controls independently. Use synthetic test cases and keep the matching rules strict.
