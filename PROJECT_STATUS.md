# 项目状态

2026-12-31 · 压价之王 0.1.4.1 默认开启最小化省电。旧配置中已保存的开关值优先。任务栏最小化和 DR 隐藏到托盘时可以暂停场景绘制，窗口还原时恢复。普通切后台按原设置限帧。项目的命令、IPC、启动条件和行情规则见原有文档。

## 验证与下一步

Release 构建、完整离线回归、12 项停绘检查及 21 项原生 UI 检查通过。使用相同场景控制源码进行授权限时实测，确认托盘停绘、后台可见恢复和再次隐藏，确认小笼包在停绘时完成多条改价且后续本轮流程结束。AutoRetainer 保持加载。测试组件与临时登记已清理。真实收派、过图及正式设置操作仍待验收，详见[验证记录](docs/validation.md)。

[固定 ZIP](https://raw.githubusercontent.com/Momikk/UndercutKing/03623ccd1a452c0f0f42ca07646909169047ee95/dist/UndercutKing-0.1.4.1.zip) · [清单](dist/UndercutKing-0.1.4.1.manifest.json) · [插件链](repo.json)

SHA-256 为 `6868614cb449b2de86686acee5197dfe60024bec913956bbbc939b563e08ccc4`。
