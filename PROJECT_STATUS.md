# 项目状态

更新于 2026-12-04，当前发布版本 0.1.2.3。

## 已完成

保留 0.1.2.2 的 DR 冷启动等待机制。PluginLoadReason.Boot 在基础加载结束后最多等待 DailyRoutines.IsLoaded 60 秒，已就绪立即放行；手动启用、重载和更新直接进入初始化。窗口、高亮、背包描框、DTR 与设置入口仍在放行及 Toolkit 完成后注册。

修正服务解析的线程边界。NativeUiStartup 显式 Task.Run，在默认调度器启动。KamiToolKit 使用公开 CreateAsync<Services>().ConfigureAwait(false) 解析服务，并异步读取配置。Framework.Run 仅包住原生回调/窗口注册。保留一次性启动、取消检查和卸载时等待已开始任务收尾。没有更改 DR 或游戏。

## 故障依据与验证边界

用户报告 0.1.2.2 热更新与冷启动冻结，日志停在界面初始化附近。静态源码显示 Framework.Run 内的 Toolkit 同步 Create<T> 调用 t.Wait，存在自锁路径。缺少动态线程栈，0.1.2.3 尚未在游戏中验收，不能据此宣称真实冻结已经消除。

13 项启动检查通过，包含不泵消息同步上下文下的服务异步等待、默认调度器与源代码线程边界，以及既有 DR 等待/超时/取消和手动启用检查。7 项原生 UI 生命周期检查及完整既有回归通过。Release 构建和打包 0 错误，4 项 NU1900 来自 NuGet 漏洞服务连接失败。

本地未提交的纯回退草案已按本次授权还原至 17b3913 基线后实施真实修复。未发布的同版本 ZIP 已由真实修复 Release 构建覆盖。正式 ZIP 已检查版本、双语 Changelog、主程序集和 Toolkit 程序集与本地 Release 输出一致。线上固定 ZIP 已下载且 SHA-256 匹配。

## 发布与交接

安装包源码提交为 94e42ee233afa6a5c3d0aba6d68a6009cbdeca31。

https://raw.githubusercontent.com/Momikk/UndercutKing/94e42ee233afa6a5c3d0aba6d68a6009cbdeca31/dist/UndercutKing-0.1.2.3.zip

清单为 dist/UndercutKing-0.1.2.3.manifest.json，包含固定安装和更新 URL 及双语说明。统一库链由协调会话集中同步，此会话仅推送 UndercutKing 自己的 GitHub 仓库。

下一步由协调会话验证真实冷启动及热更新，重点查看放行原因、KamiToolKit 初始化日志和 UndercutKing native UI initialization completed。当前无构建或发布阻塞。
