# 项目状态

更新于 2026-12-04，当前版本 0.1.2.2。

## 已完成

冷启动（PluginLoadReason.Boot）基础加载结束后异步观察公开 InstalledPlugins/IsLoaded 中的 DailyRoutines。DR 已加载立即放行，缺失、禁用或加载失败时最多等待 60 秒。手动启用、重载及更新直接初始化。等待及初始化任务只启动一次，卸载时取消并等待任务退出，再清理已初始化的资源。

KamiToolKit 初始化完成后才创建原生设置窗口并注册 Highlighter 的 PostDraw/PreFinalize、BagOverlay.Draw、DTR 与窗口/命令入口。KamiToolKit 自身异步关闭窗口回调注册前增加取消检查。NativeReader.SelectString 继续承担基础雇员采集，与 KamiToolKit.FireCallback 独立。

日志包含 `DailyRoutines is loaded`、`DailyRoutines wait reached 60 seconds` 或 `non-boot load` 放行原因，以及 `UndercutKing native UI initialization completed`。

## 已验证

Release 构建和 ZIP 打包通过，0 错误。9 项延后初始化/取消/超时/手动启用检查、7 项原生 UI 生命周期检查及完整既有回归通过。60 秒测试使用虚拟单调时间。NuGet 漏洞信息服务无法连接产生 2 项 NU1900 警告。

安装包源码提交 `bbb78a3dd9e32aa6a6a480aca45476020fef066c` 已推送 GitHub。以下固定下载地址成功下载，SHA-256 与本地 ZIP 一致。

https://raw.githubusercontent.com/Momikk/UndercutKing/bbb78a3dd9e32aa6a6a480aca45476020fef066c/dist/UndercutKing-0.1.2.2.zip

## 发布交接与下一步

`dist/UndercutKing-0.1.2.2.manifest.json` 提供完整发布清单和双语 Changelog。统一库链由协调会话集中同步，本会话仅发布压价之王仓库。

真实游戏冷启动并发兼容性、实际 60 秒等待、手动启用及卸载中取消表现待协调会话验收。本次没有执行游戏操作，也没有修改 DR 或游戏设置。当前无构建或发布阻塞。
