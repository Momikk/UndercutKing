# 项目状态

更新于 2026-12-04，当前发布版本 0.1.2.4。最终等待上限为 60 秒。

## 已完成

冷启动提前放行必须同时满足公开 InstalledPlugins 中内部名 DailyRoutines 的 IsLoaded=true，以及公开 ICommandManager.Commands.Keys 存在 Ordinal 精确匹配的 /pdr。只出现命令子串、只有插件加载标志或只有命令时继续等待。只做短小的公开状态读取，从开始等待起单调计时 60 秒，到期独立初始化。

基础 LoadAsync 返回后，冷启动等待任务使用本插件生命周期取消源。进入 Start 前已取消的加载调用仍被尊重，入口未取消时不继承加载器在返回后触发的默认超时。手动启用、重载及更新直接初始化，并保留调用方取消行为。

保留 0.1.2.3 的后台 Task.Run/default scheduler、CreateAsync<Services>().ConfigureAwait(false)、原生注册的框架调度、显示门控、一次性初始化与卸载取消清理。

## 已验证

Release 构建打包 0 错误，2 项 NU1900 来自 NuGet 漏洞信息服务连接失败。22 项启动检查、7 项原生 UI 生命周期与完整既有回归通过。检查覆盖错误放行、延迟注册、50 秒就绪、60 秒边界、加载超时 token 不误取消冷启动、卸载及手动取消和服务解析线程边界。

最终 ZIP 内版本为 0.1.2.4，中英文 Changelog 均为 60 秒，主程序集及 Toolkit 程序集与本地 Release 输出一致。线上固定 ZIP 成功下载并通过 SHA-256 一致性核验。

## 发布交接

安装包源码提交为 8d2ab6af20b06fe9ea4f491b75ac31e7c3262c79。

https://raw.githubusercontent.com/Momikk/UndercutKing/8d2ab6af20b06fe9ea4f491b75ac31e7c3262c79/dist/UndercutKing-0.1.2.4.zip

清单为 dist/UndercutKing-0.1.2.4.manifest.json。协调会话负责统一库链同步。本会话仅修改和推送 UndercutKing 仓库，没有操作已打开的游戏。

待验证事项为最终 0.1.2.4 的真实冷启动放行和等待计时。协调会话此前观察到旧条件在 DR 已加载但 /pdr 缺失时提前放行，此版本收紧了门槛；不能据此判断 DR 自身加载健康。没有新的实机验收结果。

日志原因是 DailyRoutines is loaded and /pdr is registered、DailyRoutines /pdr wait reached 60 seconds 或 non-boot load，完成日志为 UndercutKing native UI initialization completed。
