# 项目状态

2026-12-31 · 压价之王 0.1.4.0 新增「后台限帧」中的最小化省电开关，默认关闭。任务栏最小化和 DR 隐藏到托盘时可以暂停场景绘制，窗口还原时恢复。普通切后台按原设置限帧。项目的命令、IPC、启动条件和行情规则见原有文档。

## 验证与下一步

Release 构建、完整离线回归、12 项停绘检查及 21 项原生 UI 检查通过。使用相同场景控制源码进行授权限时实测，确认托盘停绘、后台可见恢复和再次隐藏，确认小笼包在停绘时完成多条改价且后续本轮流程结束。AutoRetainer 保持加载。测试组件与临时登记已清理。真实收派、过图及正式设置操作仍待验收，详见[验证记录](docs/validation.md)。

[固定 ZIP](https://raw.githubusercontent.com/Momikk/UndercutKing/dd8fdb8ff31df1ffb076ebd1f6ce4d9023673ddf/dist/UndercutKing-0.1.4.0.zip) · [清单](dist/UndercutKing-0.1.4.0.manifest.json) · [插件链](repo.json)

SHA-256 为 `c2d43df772e9343a697485a8c44eb089947334911fe1ad6c73629520ad92b7f1`。
