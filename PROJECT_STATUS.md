# 项目状态

2026-12-20 · 0.1.3.1 将魔导机械修理材料（10373）排除在雇员同款蓝字和背包描框之外，保留价格提醒。Release 构建和完整离线回归通过，包括多堆修理材料、两种雇员列表、背包描框和价格状态。游戏显示待验收。

[安装包](https://raw.githubusercontent.com/Momikk/UndercutKing/7db2f055f8a81a243291b62464c5e141bf0c7623/dist/UndercutKing-0.1.3.1.zip) · [清单](dist/UndercutKing-0.1.3.1.manifest.json)

## 上一版本

更新于 2026-12-10。版本 0.1.3.0 将原生界面依赖升级到 KamiToolKit 3.0.46，使用官方源码提交 `282fd169e444337a252e20e77dc54649165d866a`。基于套装之王已验收的迁移树，按国服 Dalamud API 15 独立构建压价之王的程序集和节点共享键。历史补丁及迁移结果见[迁移记录](docs/kamitoolkit-migration.md)。

已适配关闭过程中的标题保护、旧窗口释放后重开、窗口分配释放后卸载工具库，以及设置控件静默同步。冷启动继续等待 Daily Routines 与精确的 `/pdr` 登记，最多 60 秒。Windows 游戏版本兼容性、市场报价和 IPC 沿用 0.1.2.5 的代码和契约。

Release 构建通过，0 个警告、0 个错误。通过 21 项原生 UI 离线检查以及完整价格和库存回归，其中包括 22 项启动检查、19 项模特挂牌及部分报价兼容检查。离线检查使用合成节点、模拟的窗口释放及源码约束。游戏冷启动、实际设置控件、快速复开、高亮与开窗热重载待实机验收。

## 发布交接

- 安装包提交 `2118b4612d20b57e6487e15a97dbad3259a524c0`。
- [固定 ZIP](https://raw.githubusercontent.com/Momikk/UndercutKing/2118b4612d20b57e6487e15a97dbad3259a524c0/dist/UndercutKing-0.1.3.0.zip)。SHA-256 为 `6fd00ba4241c872ad68bce1a382ce23717f32067f21cc9070195834802710241`。
- [发布清单](dist/UndercutKing-0.1.3.0.manifest.json)与[专用插件链](repo.json)包含相同的发布条目。统一库链由协调会话同步。
