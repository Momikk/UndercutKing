<p align="center">
  <img src="images/icon.png" alt="压价之王图标" width="128" />
</p>

<h1 align="center">压价之王 UndercutKing</h1>

<p align="center">用于查看 FFXIV 雇员商品压价情况的 Dalamud 插件。</p>

<p align="center"><strong>当前版本：0.1.4.1</strong></p>

<p align="center">
  <a href="CHANGELOG.md">查看更新记录</a> · <a href="docs/ipc.md">插件联动 IPC</a> · <a href="README.en.md">English README</a>
</p>

## 当前功能

- 高亮被压价的雇员商品
- 在雇员列表和信息栏显示被压价的商品数量
- 高亮背包里与当前雇员在售商品相同的道具（魔导机械修理材料除外）
- 标出背包里同时存在 NQ 和 HQ 的物品
- 自动从 Universalis 获取市场报价
- 自动重试被限流的游戏内市场查询
- 自动限制游戏在后台运行时的帧数
- 最小化或收进托盘时自动暂停 3D 绘制，还原窗口时恢复。默认开启，可在「后台限帧」中关闭

输入 `/uking` 或 `/undercutking` 可开关窗口。

## 安装方法

1. 输入 `/xlsettings`，进入 **插件 → 第三方插件**。
2. 添加以下库链，勾选启用并保存：

   ```text
   https://raw.githubusercontent.com/Momikk/DalamudPlugins/main/pluginmaster.json
   ```

3. 输入 `/xlplugins`，搜索 **压价之王** 或 **UndercutKing**，安装并启用。

## 问题反馈

如果你在使用中遇到问题，欢迎到 [GitHub Issues](https://github.com/Momikk/UndercutKing/issues) 提交反馈。

## 项目声明

压价之王是免费、开源的社区第三方插件，与 SQUARE ENIX、盛趣游戏及《最终幻想 XIV》官方无附属关系。

## 开源许可证

Copyright (C) 2026 Momikk；原作者贡献的版权归原作者所有。

本项目采用 **GNU Affero General Public License v3.0 或更新版本（AGPL-3.0-or-later）** 授权，完整条款见 [LICENSE.md](LICENSE.md)。

代码来源、修改记录及第三方许可见[来源声明](NOTICE.md)。
