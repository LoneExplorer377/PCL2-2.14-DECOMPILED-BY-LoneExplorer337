# PCL2 2.99.1.1 本地修复版（基于 2.14.0.0 反编译源码）

> 本仓库是 **Plain Craft Launcher 2（PCL2）2.14.0.0 经 ILSpy 反编译、并系统修复后可以编译（且可运行）的源码**。
> 未修改的原始反编译输出在 [`raw-decompiled`](../../tree/raw-decompiled) 分支。
>
> 当前构建报告版本 **2.99.1.1**（VersionCode 419）。它是基于上述反编译源码选择性合入官方 2.99.1.1 缺陷/安全修复的本地版本，**不是官方 2.99.1.1 的完整功能同步**；未移植官方更新流程和更新功能。

> **制作**：反编译、全部修复、文档由 **DSH**（DeepSeek Harness 编码智能体，模型 **DeepSeek-V4.1-Flash-1017**）完成；项目维护者与需求方为 **LoneExplorer337**。

## 编译

```
cd src
dotnet build -c Release
```

| 项目 | 值 |
| --- | --- |
| 目标框架 | .NET Framework 4.8（`net48`，WPF + WinForms，`LangVersion 14.0`） |
| 构建环境 | Windows + .NET SDK 11.0.101（提供 C# 14 编译器）；NuGet 需要能拉到 `Microsoft.NETFramework.ReferenceAssemblies 1.0.3`（本机未装 4.8 引用程序集时靠它） |
| 依赖 | `src/libs/` 内 18 个 DLL（上游程序内嵌的第三方库，已随仓库提供，无需另下） |
| 最终实测结果 | **0 个错误 / 256 个警告 / 83.96 秒**（2026-12-20 更新版本号后，使用 `dotnet build -c Release --no-incremental` 完整重编） |
| 产物 | `src/bin/Release/net48/Plain Craft Launcher 2.exe`（**5,948,928 字节**，**单文件**：13 个依赖库已内嵌为资源，运行时由 `AppDomain.AssemblyResolve` 从 `PCL.Resources` 直接加载）；SHA-256 `D4D237AB99FF1D48B425D3FD3CE818F991030AF71EC6E02BA51040860375A817`。最终 Release 的 `.exe.config`、`.pdb` 也随本次提交附带，均可由上面的 `dotnet build -c Release` 重新生成。 |
| 自动验证 | 用更新后的测试工具加载本次 Release EXE：21 项断言全部通过，覆盖版本元数据、版本占位符、参数替换并发隔离、FreeType 替换、Fabric API 兼容与安全默认值等；未对本版重新执行完整的真实界面启动/下载测试。 |

## 相对原始反编译输出做了什么

### 一、让它能编译（约 800 处机械修复）

| # | 问题 | 处理 |
| --- | --- | --- |
| 1 | XAML 限定 `clr-namespace:PCL;assembly=Plain Craft Launcher 2` 导致 MC1000 | 去掉 `;assembly=...` |
| 2 | VB `WithEvents` 属性与 XAML 生成字段冲突（CS0102/CS0111，1636+98 条） | 818 个属性改写为 `Hook_X(value)` + 构造函数里调用 |
| 3 | 标记编译器重复生成 `_CreateDelegate`（CS0111） | 删除 48 处源码副本 |
| 4 | 27 个 `VB$AnonymousDelegate_N` 被 ILSpy 整类丢弃（CS0246） | 用 `ilspycmd -il -t` 取 IL 签名后重建声明 |
| 5 | `JToken.op_Implicit(...)` / `OneOf<,>.op_Implicit(...)` 显式调用（CS0571，116 处） | 改为强制转换；接口泛型转换经 `OneOfHelper.From` 绕开 C# 限制 |
| 6 | VB 宽松委托转换：0 参 lambda 绑到带参委托（CS1593，32 处） | 按委托签名补参数 |
| 7 | 嵌套类型缺失（`ManagedFile`/`HashMethod`/`ChildrenAction`/`RefAction<T>`） | 补 `using` 别名与限定名 |
| 8 | VB 允许未赋值局部变量（CS0165，15 处） | 显式初始化；闭包自引用改为 `new C((C)null)` |
| 9 | `__ldtoken(<PrivateImplementationDetails>…)` 静态数组（CS0103） | 反射解出原始数组值后写显式初始化 |
| 10 | 枚举与整数混用（CS0266/CS0030）、`TaskExtensions` 歧义（CS0104）、`Main` 解析歧义（CS0119）等 | 逐点改写 |
| 11 | VB Module → C# `static class`（CS1106）、类型名等于成员名（CS0542） | `ModBase`/`ModMain` 改 static；`Validate` 类改名 `ValidateBase` |

### 二、两处「能编译但运行必崩」的失真（关键）

1. `((BaseLogger)this).Format(...)`：IL 里是非虚调用 `call`，ILSpy 写成 C# 的 `((Base)this).X`，而 C# 按虚派发 → 调用自身重写 → **无限递归栈溢出**（实测 `0x800703E9`）。改为 `base.Format(...)`。
2. `this.InputDelegate = (Func<object>)(object)InputDelegate;`：VB 的宽松转换没有 cast，C# 对值类型泛型实例化必定抛 `InvalidCastException`（实测启动即 XamlParseException）。字段改为 `Delegate` 类型后按原语义赋值/取回。

### 三、功能性改动（很小）

- **主题全部解锁**：`ModSecret.ThemeCheckOne` 直接返回 `true`（原版按赞助等级/隐藏主题记录判定）。
- **删除赞助界面**：`关于` 页的「赞助者」卡片（40 余 KB 的内联名单 + 生成/输入土豆码按钮）、系统设置的识别码/土豆码按钮、个性化页的赞助提示面板与主题解锁覆盖层；`关于` 与 `特别鸣谢` 两张卡片保留原样。
- **删除主题的悬浮描述**（8 条 ToolTip）。

以上为仓库原有改动。2026-12-19 另完成了以下定制：

- **首次启动界面**：移除首次“协议授权”协商弹窗和“快照版使用说明”欢迎弹窗；移除启动页蓝色快照版提示条；关于页、版本日志及更新相关历史文案不再显示启动器“快照版”标识，当前日志与关于页显示 `2.99.1.1`（`ModBase.VersionDisplay`）；2026-12-20 的版本号更新见下节。
- **“更多”页面**：删除“反馈”和“新功能投票”两个选项，以及对应隐藏设置、事件和弹窗入口；错误报告改为普通提示/日志诊断，保留崩溃与环境诊断本身。
- **“设置 → 其他 → 启动器”**：删除“启动器更新”“启动器公告”“检查更新”控件，以及关于页检查更新按钮、`--update` 入口和相关错误建议。移除自动更新、公告拉取、更新下载/替换/重启与公告动作；旧更新/公告设置键被忽略，不再触发更新。保留 `ServerConfig.json` 读取仅用于联机的 EasyTier 配置，不再请求 `notice.cfg` / `notice.json`。
- **文字与兼容**：导出整合包时“PCL 启动器程序”直接打包当前正在运行的定制 exe，不再从服务器下载新版启动器；相关错误提示不再把用户引向检查更新或下载新版 PCL。Minecraft 的“正式版更新提示”“测试版更新提示”、快照版本识别/下载/启动逻辑保留；“更新”一词在 Minecraft 和 Mod 语境下仍可能出现。遥测开关未改。


## 2026-12-20：参考官方 2.99.1.1 的缺陷与安全修复

本节为选择性回移，不是把本仓库整体替换为官方新版；修复仅落在已有反编译工程能适配的路径上。

- **下载完整性**：按预期剩余字节数动态读取，并在成功合并前检查 EOF，拒绝截断或超出声明大小的响应；不完整内容不会被当作成功下载。
- **安全**：默认开启登录相关下载证书验证；修改敏感设置前确认；旧版 FreeType 库按官方修订版本和 SHA-1 替换，缓解 Minecraft2Shell 漏洞；修正参数转义回调的静态捕获和 `version_indie` 提前求值。
- **兼容与可靠性**：按指定游戏版本查询 Modrinth 项目实际加载器；Fabric API 支持元数据与前缀通配版本；mrpack 识别小写 `fileName`；取消加载输入不再被视为失败；已删除版本目录不再导致扫描报错。
- **界面与资源**：启动/登录后的参数刷新、刷新按钮提示、主页预设 URL、披风中文译名；版本号、版本代码和 User-Agent 等统一读取版本常量。
- **明确不包含**：官方自动更新、增量补丁、更新签名、更新检查、更新公告及相关界面，也没有采用“禁用 Minecraft 下载”的开发者门槛。完整取舍与未自动验证项见交付的 v47/v48 报告。

## 与其它仓库的关系

| 仓库 | 内容 |
| --- | --- |
| 本仓库 `main` | 反编译 + 修复后的**可编译**源码（本文件所在分支） |
| 本仓库 `raw-decompiled` | **未修改**的 ILSpy 原始输出（不可编译，仅作对照） |
| [PCL-SERVER-BY-LoneExplorer337](https://github.com/LoneExplorer377/PCL-SERVER-BY-LoneExplorer337) | 在本源码基础上继续改造的成品：服务端模式、下载页客户端/服务端切换、插件页、界面缩放、品牌化，并附带 `REPORT.md`（17 节逆向报告）与 Release |

## 已知限制

- 源码来自反编译，变量名/控制流与原作者实际代码不完全一致（ILSpy 输出，非官方源码）。
- 编译期仍以 `src/libs/` 里 18 个 DLL 作为引用，但 csproj 中 13 个引用均已设 `<Private>false</Private>`，输出目录不再复制它们（单文件运行）。`.exe.config` 可选，只放 .NET 4.8 声明与 Newtonsoft 绑定重定向。
- 不含上游原始可执行文件与作者的构建脚本；仓库附带的 Release exe/config/pdb 是由本仓库源码编译的定制版本。
- 当前版本报告为 2.99.1.1 / VersionCode 419，内部 `BuildType` 为 `Release`；`VersionDisplay` 仅显示 `2.99.1.1`，不带官方新版的前缀。该版本号表示本地维护版本，并不意味着已包含官方 2.99.1.1 的全部功能；仍无启动器更新链路。

## 免责声明

1. 本仓库内容来自对公开分发程序的**反编译**，用于互操作研究、技术学习与兼容性修复。
2. Plain Craft Launcher 2 的著作权归原作者 **Meloong-Git** 与 **成都瓜皮龙科技有限公司** 所有（软件著作权登记号 2020SR0875133）。本仓库**不主张**对上述代码的任何著作权。
3. 按「现状」提供，不含任何担保；使用后果由使用者自行承担。
4. 若权利人认为本仓库内容不妥，请通过 Issue 联系，将立即删除。
