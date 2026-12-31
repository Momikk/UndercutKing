# 更新记录

[中文 README](README.md) · [English README](README.en.md) · [验证记录](docs/validation.md)

## 0.1.4.1 — 2026-12-31

· 默认开启最小化省电，仅在游戏最小化或收进托盘时暂停 3D 绘制。

### English

· Enable power saving by default. Pause 3D rendering only when the game is minimized or hidden in the system tray.

## 0.1.4.0 — 2026-12-31

· 新增最小化省电选项，游戏最小化或收进托盘时暂停 3D 绘制，还原窗口后自动恢复。

### English

· Add an option to pause 3D rendering when the game is minimized or hidden in the system tray and resume it when the window is restored.

## 0.1.3.1 — 2026-12-20

· 魔导机械修理材料不再触发同款蓝字和背包蓝框。

### English

· Exclude Magitek Repair Materials from blue retainer and inventory highlights.

## 0.1.3.0 — 2026-12-10

· 更新原生界面组件。<br>
· 改善设置窗口反复开关和插件重载时的稳定性。

### English

· Update the native interface components.<br>
· Improve stability when reopening settings or reloading the plugin.

## 0.1.2.5 — 2026-12-08

· 比价时跳过模特挂牌。<br>
· 批量查价部分失败时，仍会更新已查到的报价。

### English

· Skip mannequin listings when comparing prices.<br>
· Update valid prices even when some lookups in a batch fail.

## 0.1.2.4 — 2026-12-04

· 启动时等 Daily Routines 就绪再加载界面。

### English

· Wait for Daily Routines to be ready before loading the plugin UI at startup.

## 0.1.2.3 — 2026-12-04

· 修复插件加载时可能卡住游戏的问题。

### English

· Fix a potential game freeze during plugin loading.

## 0.1.2.2 — 2026-12-04

· 启动时等待 Daily Routines 就绪再加载界面和高亮，最多等 60 秒。<br>
· 手动启用插件时立即加载。

### English

· Wait up to 60 seconds for Daily Routines before loading the interface and highlights at startup.<br>
· Load the plugin immediately when enabled manually.

## 0.1.2.1 — 2026-11-19

· 修复比价结果加载期间，遇到限流没有自动重试的问题。<br>
· 小笼包可以读取当前物品的比价重试状态。

### English

· Fix missing rate-limit retries while the price results are loading.<br>
· Let CyberCrabXiaoLongBao read the market search retry status for the current item.

## 0.1.2.0 — 2026-11-17

· 新增插件IPC

### English

· Add plugin IPC.

## 0.1.1.2 — 2026-11-17

· 新增插件IPC

### English

· Add plugin IPC.

## 0.1.1.1 — 2026-11-11

· 报价与其他卖家最低价相同的商品也会标记为被压价。

### English

· Mark listings matching the lowest competing price as undercut.

## 0.1.1.0 — 2026-11-10

· 适配 FFXIV 7.58。

### English

· Update for FFXIV patch 7.58.

## 0.1.0.26 — 2026-11-05

· Daily Routines 已加载时也可自动重试比价。

### English

· Keep automatic market search retries active while Daily Routines is loaded.

## 0.1.0.25 — 2026-11-01

· 新增比价自动重试功能。<br>
· Daily Routines 已加载时暂停本插件的自动重试。

### English

· Add automatic market search retries.<br>
· Pause the plugin’s automatic retries while Daily Routines is loaded.

## 0.1.0.24 — 2026-10-26

· 高亮优先级改为蓝色、红色、黄色，由高到低。

### English

· Set highlight priority to blue, then red, then yellow.

## 0.1.0.23 — 2026-10-25

· 服装模特的非卖展示品不再查价、计入压价数量或高亮。<br>
· 更新后打开一次雇员出售列表，即可识别展示品。

### English

· Exclude mannequin display-only items from price checks, undercut counts, and highlights.<br>
· Open the retainer sale list once after updating to identify display-only items.

## 0.1.0.22 — 2026-10-24

· 打开设置时默认显示「市场数据」。

### English

· Open settings on the Market Data tab by default.

## 0.1.0.21 — 2026-10-23

· 回收之王的粉色标记优先于蓝色高亮。

### English

· Give RecycleKing’s pink markers priority over blue bag highlights.

## 0.1.0.20 — 2026-10-18

· 移除「常用」和「价格状态」标签，设置保留四个分类。<br>
· 将颜色示例移到「雇员提示」页。

### English

· Remove the Common and Price Status tabs, leaving four settings categories.<br>
· Move the color samples to Retainer Highlights.

## 0.1.0.19 — 2026-10-18

· 颜色示例与实际高亮一致。<br>
· 缩小设置页的选项和分组间距。

### English

· Use the actual highlight colors in the samples.<br>
· Tighten spacing between options and groups in settings.

## 0.1.0.18 — 2026-10-18

· 设置说明统一为悬浮提示。<br>
· 修复设置选项文字被截断的问题。

### English

· Use hover tips for settings help.<br>
· Fix clipped option labels in settings.

## 0.1.0.17 — 2026-10-18

· 设置改为顶部标签。<br>
· 修复选项文字被截断的问题。<br>
· 帮助按钮显示「说明」。

### English

· Move settings tabs to the top.<br>
· Fix truncated option labels.<br>
· Label the help buttons.

## 0.1.0.16 — 2026-10-18

· 设置改用游戏原生窗口，分类放在左侧。<br>
· 将设置说明移到帮助提示里。<br>
· 单独显示价格明细。

### English

· Move settings into a native game window with categories in the sidebar.<br>
· Move settings explanations into help tips.<br>
· Give price details their own view.

## 0.1.0.15 — 2026-10-18

· 用蓝框标出背包中同时有 NQ 和 HQ 的物品。

### English

· Outline bag slots in blue for items present in both NQ and HQ.

## 0.1.0.14 — 2026-10-18

· 修复召唤雇员后压价数量没有更新的问题。

### English

· Fix stale undercut counts after summoning a retainer.

## 0.1.0.13 — 2026-10-17

· 召唤雇员后自动更新在售商品和压价数量，数据加载期间保留旧记录。

### English

· Refresh listings and undercut counts after summoning a retainer, keeping prior results while data loads.

## 0.1.0.12 — 2026-10-16

· 新增后台限帧，默认 20 帧，可在设置中调整。<br>
· 精简功能和安装说明。<br>
· 统一代码来源和第三方许可说明。

### English

· Add a configurable background frame cap, with a default of 20 FPS.<br>
· Simplify the feature and installation instructions.<br>
· Consolidate source credits and third-party license notices.

## 0.1.0.11 — 2026-10-15

· 高亮优先级改为红色、蓝色、黄色，由高到低。

### English

· Set highlight priority to red, then blue, then yellow.

## 0.1.0.10 — 2026-10-15

· 高亮背包里与当前雇员在售商品相同的道具。

### English

· Highlight bag items that the current retainer also has for sale.

## 0.1.0.9 — 2026-10-14

· 雇员总列表也会用蓝色标出有背包同款的雇员。

### English

· Show blue bag-match highlights in the retainer overview as well.

## 0.1.0.8 — 2026-10-14

· 用蓝色标出雇员出售列表中和普通背包物品相同的商品，NQ 和 HQ 一并匹配。<br>
· 新增独立的背包同款高亮开关，默认开启。<br>
· 背包同款的蓝色高亮优先于红色和黄色。<br>
· 蓝色高亮适配浅色和深色界面。

### English

· Highlight listings matching normal bag items in blue, regardless of quality.<br>
· Add a separate bag-match highlight toggle, enabled by default.<br>
· Give blue bag-match highlights priority over red and yellow.<br>
· Adapt blue highlights to light and dark themes.

## 0.1.0.7 — 2026-10-14

· 新增 Universalis 市场推送，已扫描的相关商品会自动补查报价。<br>
· 推送正常时默认每 15 分钟核对报价，推送不可用时查询间隔最多 5 分钟。<br>
· 遇到限流时暂停自动查询和手动刷新。<br>
· 设置中新增市场推送开关和查询状态。<br>
· 更新第三方依赖和许可说明。

### English

· Use Universalis market updates to refresh prices for matching scanned items.<br>
· Check prices every 15 minutes by default with push active, and at most five minutes apart otherwise.<br>
· Pause automatic queries and manual refreshes when rate-limited.<br>
· Add a market push toggle and query status to settings.<br>
· Update third-party dependency and license notices.

## 0.1.0.6 — 2026-10-14

· 修复报价有效期影响后台查询频率的问题。<br>
· 已扫描商品默认每 5 分钟后台更新，间隔可在 1 至 60 分钟内调整。<br>
· 报价过期或查价失败时自动重试。

### English

· Fix quote validity affecting the background polling interval.<br>
· Refresh scanned items every five minutes by default, with a configurable interval of one to 60 minutes.<br>
· Retry stale or failed price lookups automatically.

## 0.1.0.5 — 2026-10-14

· 确认没有被压价商品时，雇员列表会省略「(0)」。

### English

· Hide the “(0)” count in the retainer list when confirmed prices show no undercuts.

## 0.1.0.4 — 2026-10-14

· 雇员列表显示各雇员被压价的上架位数量。<br>
· 相同物品占用多个上架位时分别计数。<br>
· 报价待确认时显示「(N+)」或「(?)」，确认无压价时显示「(0)」。<br>
· 新增独立的雇员列表计数开关。

### English

· Show each retainer’s undercut listing count in the retainer list.<br>
· Count separate listings of the same item individually.<br>
· Show “(N+)” or “(?)” for incomplete prices and “(0)” when no listings are undercut.<br>
· Add a separate toggle for counts in the retainer list.

## 0.1.0.3 — 2026-10-14

· 改善红色和黄色高亮的可读性。<br>
· 新增自动、浅色和深色配色，并给高亮文字加描边。<br>
· 关闭高亮后恢复原有文字样式。

### English

· Make red and yellow highlights easier to read.<br>
· Add automatic, light, and dark palettes with outlines for highlighted text.<br>
· Restore original text styling when highlights are turned off.

## 0.1.0.2 — 2026-10-14

· 同一物品的 NQ 和 HQ 一起比价。<br>
· 默认报价有效期延长到两天，旧版配置也会更新。<br>
· 报价有效期改为按天设置，最多 30 天，可一键设为两天。

### English

· Compare NQ and HQ listings for the same item together.<br>
· Extend default quote validity to two days and update older configurations to match.<br>
· Set quote validity in days, up to 30, with a shortcut to reset it to two days.

## 0.1.0.1 — 2026-10-13

· 新增服务器信息栏压价计数。<br>
· 报价待确认时，计数会显示「N+」或「?」。<br>
· 点击计数可打开插件窗口，也可在设置中关闭计数。<br>
· 改价或市场报价变化后自动更新计数。

### English

· Add an undercut count to the server information bar.<br>
· Show “N+” or “?” while prices are unconfirmed.<br>
· Click the count to open the plugin, or hide it in settings.<br>
· Recalculate the count after listing prices or market quotes change.

## 0.1.0.0 — 2026-10-13

· 发布压价之王，适配 Dalamud API 15。<br>
· 在雇员出售列表和雇员列表高亮被压价或报价待确认的商品。<br>
· 支持 Universalis 自动查价和游戏内「比较价格」。<br>
· 新增当前雇员的报价查看与设置界面。<br>
· 保留 Critical_Impact 的 Allagan Market 来源声明，采用 AGPL-3.0-or-later。

### English

· Release UndercutKing for Dalamud API 15.<br>
· Highlight undercut listings and unconfirmed prices in the sale and retainer lists.<br>
· Support automatic Universalis lookups and the in-game Compare Prices feature.<br>
· Add a price view for the current retainer and a settings window.<br>
· Credit Critical_Impact’s Allagan Market as the upstream source for adapted code under AGPL-3.0-or-later.
