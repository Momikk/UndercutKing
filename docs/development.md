# 开发与验证

## 构建

需要 .NET 10 SDK 与 API 15 的 Dalamud 开发程序集。

```powershell
.\build.ps1
dotnet run --project tests/PriceRules.Tests.csproj -c Release
```

脚本优先使用 XIVLauncherCN，或通过 `DALAMUD_HOME` 指定开发程序集目录。产物位于 `UndercutKing/bin/Release/`，SDK 生成的安装 ZIP 为 `UndercutKing/bin/Release/UndercutKing/latest.zip`。完整源代码包含 tests、scripts、许可和构建配置。

`scripts/check-signatures.py` 只读检查本机国服游戏文件，确认两条 Hook 特征在 .text 中唯一匹配。游戏更新可能改变内部结构或签名；静态匹配和编译通过不等同于游戏内验证。

## KamiToolKit

0.1.3.0 使用 [KamiToolKit 3.0.46](https://www.nuget.org/packages/KamiToolKit/3.0.46)，固定到[官方发布任务](https://github.com/MidoriKami/KamiToolKit/actions/runs/48471135741/job/148895350543)对应的源码提交 [`282fd169e444337a252e20e77dc54649165d866a`](https://github.com/MidoriKami/KamiToolKit/tree/282fd169e444337a252e20e77dc54649165d866a)。仓库使用此版本源码面向国服 API 15 独立构建 `UndercutKing.KamiToolKit.dll`。安装包须包含主 DLL、依赖清单、构建输出中的依赖与原生资源，以及 `licenses/KamiToolKit-AGPL-3.0.txt`。本地补丁及历史版本对照见[迁移记录](kamitoolkit-migration.md)。

## 验证记录

构建、价格判断回归测试、静态签名检查及安装包核对见 [validation.md](validation.md)。实机交互的验证状态以该记录为准。

原生窗口和节点操作在框架线程执行。关闭与卸载需要等待原生分配释放。先运行 Release 构建，再执行离线生命周期检查。

```powershell
dotnet run --project tests-native-ui/NativeUiLifecycle.Tests.csproj -c Release
```

项目专用插件链为 https://raw.githubusercontent.com/Momikk/UndercutKing/main/repo.json 。发布时由版本清单同步更新该文件，统一插件库由协调会话汇总。
