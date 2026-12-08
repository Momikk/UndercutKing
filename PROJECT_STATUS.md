# 项目状态

更新于 2026-12-08，当前发布版本 0.1.2.5。

## 已完成

REST 和游戏内高亮竞争报价均排除明确模特挂牌。REST 只过滤 onMannequin=true，null/缺失的旧字段继续参与。API 15 游戏挂牌使用 OnMannequin。两条路径均按原始 100 条边界判断完整性，游戏分包全部到齐才发布。

Universalis v2 批量查询逐项保留有效报价。显式 unresolvedItems、缺失和格式异常项保留已有缓存；只有合理失败项进入原有退避重试，显式未解析项不立即重排。缺少价格或 HQ 必需字段转换为单项解析失败。数据时间继续使用 Unix 毫秒上传时间。

## 已验证

新增 19 项离线兼容检查通过，包括模特过滤、旧字段、原始响应条数、游戏行情分包、真实空结果、HTTP 200 部分返回、必需字段缺失、旧缓存保留、工作线程仅补查失败项及实际 30 秒失败退避。游戏行情使用隔离公开模型夹具，正式 Release 使用真实 API 15。完整既有价格、库存、IPC、启动、429 与限流检查通过。

Release 编译和打包 0 错误，2 项 NU1900 为 NuGet 漏洞信息服务连接失败。ZIP 内版本与双语 Changelog 已核对，程序集与本地 Release 输出一致。固定线上 ZIP 下载成功且 SHA-256 匹配。

统一库链 pluginmaster.json 仅替换 UndercutKing 发布字段，README 仅更新对应版本行；回读确认版本、双语说明和下载地址与发布清单一致。库链提交 814754e04bc8dd089d395c4ad6aa7880f5625c33，README 提交 6bdcd05b5b585d955507d6096cf13de971c02162。

## 发布与下一步

安装包源码提交为 4628f302210a4b9280fe7e32589bb3e4b0ebc4a5。

https://raw.githubusercontent.com/Momikk/UndercutKing/4628f302210a4b9280fe7e32589bb3e4b0ebc4a5/dist/UndercutKing-0.1.2.5.zip

完整清单位于 dist/UndercutKing-0.1.2.5.manifest.json。真实游戏模特竞价、在线部分响应及持续后台使用待验证，本次未操作游戏或发起 Universalis 实时行情请求。

启动继续使用公开 DR IsLoaded 与精确 /pdr 就绪检测，冷启动 60 秒超时独立放行，后台 Toolkit 异步服务解析及原生框架线程注册。相关真实冷启动验收状态沿用此前记录，本次只做离线回归。
