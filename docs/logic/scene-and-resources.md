# 资源热更、加载与场景流转

> 本文基于 C# 还原源码（`Launcher.cs`、`Oz.GameKit.Version`、`Oz.GameFramework.Runtime.{Resource,Download}`、`Oz.Framework.SceneModule`）与 Lua 源码（
> `manager/{SceneMgr,ResourceMgr}.lua`、`scene/Scene*.lua`）整理。

## 概要

客户端从 `Start.unity`（`level0`）启动，由 C# `Launcher` 依次完成 **13 个核心单例装配 → `VersionControl` 8 态热更新 → `ResourceManager` 清单与 AB 加载器初始化 → 启动 Lua 虚拟机（
`Main.lua`）**，随后进入 Lua `SceneMgr` 驱动的 15 个业务场景流转。

---

## 启动与版本热更新管线（`Launcher` → `Oz.GameKit.Version`）

### 1. 启动装配顺序

1. **`Launcher.Awake()`**：设 `DontDestroyOnLoad`、常亮（`sleepTimeout = -1`）、日志过滤为 `Exception`，挂载 13 个常驻单例（`ResourceManager`、`EffectManager`、`EventListenerManager`、
   `TimerManager`、`SceneManager`、`SoundManager`、`UIManager`、`NetworkManager`、`OzSDKManager`、`BackKeyListener`、`OptionalDownload`、`ClickEffect`、`LuaManager`）并初始化
   `BackTraceKcSupport`。
2. **`Launcher.Start()`**：初始化支付/AppsFlyer/推送 → 异步加载 `Resources/UIVersionControl/PanelVersionControl` 挂入 `POPUP` 层 → 启动 `VersionControl` 状态机 → 启动 ACTk
   `SpeedHackDetector`（命中弹窗触发 `Launcher.Restart()` 重载 `level0`）。
3. **`Launcher.OnComplete()`**：同步 `ResVersion` → `new KcAssetBundlesManifest(manifest)` 初始化 `ResourceManager` → 初始化 Wwise `SoundManager`、`ClickEffect` 与
   `SqliteUtil.LoadSqlite()` → 启动 `LuaMgr.StartMain()`（从 `StreamingAssets/icon-show.png` 提取 `LuaDesKey` → `DoFile("Main.lua")`）。

### 2. 热更新状态机（`VersionControl`）

`AppConst.AssetBundleMode == false` 时直达 `Complete`；正式包沿以下 8 态流转（`StateCheckExtractKc`、`StateCheckUpdateKc`、`StateUpdateResourcesKc` 为项目定制子类）：

```mermaid
flowchart LR
    EXT_CHK["CheckExtract (1)<br/>比对内置与本地 manifest.xml<br/>ExtractMode 提取 Init 包"] -->|Success| EXT["ExtractResources (2)<br/>拷贝至 persistentDataPath<br/>写 forceupdate 标记"]
    EXT_CHK -->|Failed/无需提取| FETCH["FetchVersion (0)<br/>gRPC FetchVersion()<br/>取 LuaVersion 与 SqliteKey1~3"]
    EXT -->|Success| FETCH
    FETCH -->|Success| UPD_CHK["CheckUpdate (3)<br/>拉取 CDN manifest.xml<br/>计算 UpdateList / DeleteList"]
    UPD_CHK -->|Success| UPD["UpdateResources (4)<br/>gRPC 取签名 URL → 4并发下载<br/>MasterData 解压 & 删 forceupdate"]
    UPD_CHK -->|SkipToDelete| CLN["CleanResources (5)<br/>删除旧文件及 .hash"]
    UPD -->|Success| CLN
    CLN -->|Success| DONE["Complete (6)<br/>回调 Launcher.OnComplete()"]
    FETCH & UPD_CHK & UPD -->|Cancel| QUIT["Quit (7)"]
```

### 3. 差异计算、断点下载与可选分包

- **`manifest.xml` 差异计算（`StateCheckUpdateKc`）**：`PackageManifest` 包含 `AssetBundleInfo`、`MasterDataInfo`、`SoundBankInfo` 三类条目。生成 `UpdateList` 时跳过带
  `ePackageFlag.optional` 标记的可选包，其余逐项核对 `persistentDataPath` 下文件存在性与 `.hash`（缺失时 `CalcFileHash` 实时重算）；存在 `forceupdate` 标记时即使版本号相同也强制核对。旧清单中已被
  CDN 移除的条目进入 `DeleteList`。
- **签名 URL 与并发下载（`DownloadManager` + `DownloadExecutor`）**：
    - `UseSecrityAsset == true` 时收集 `ShortHash` 经 gRPC `SendPackUrlRequest` 获取带签名的下载链接（`UseUrlCompress` 开启时 `InflaterInputStream` 解压）；
    - `DownloadManager` 维护 **4 个并发 `DownloadExecutor`**，每任务默认自动重试 3 次（插回队首）；
    - **断点续传与校验**：临时文件为 `persistentDataPath/{SHA1(Uri.AbsolutePath)}.temp`（1 MB 写缓冲），续传时发送 `Range: bytes={tempLen}-{size}`。**关键细节**：仅在续传完成（
      `m_IsResume == true`）且 `CheckSum` 非空时校验 `.temp` 哈希（失败报错 `"Check hash failed"` 且不自动重试）；MasterData 下载后调用 `KlabVfs.Deflate` 解包。
    - **网络切换保护**：`StateUpdateResources.Update()` 检测到 Wi-Fi 切换至移动网络时取消在途任务并弹出确认窗，利用 `m_FinishedPackageName` 跳过已完成包。
- **按需可选下载（`OptionalDownload`）**：通过 `OptionalDownloadGroup` 管理运行期分包下载，先校验 `.hash` 或 `ePackageFlag.local` 过滤已存在包；`isFirst == true` 支持取消当前队并插队优先下载；同样监测
  Wi-Fi 断开并挂起等待续传。

---

## AssetBundle 资源管理体系（`Oz.GameFramework.Runtime.Resource` + `ResourceMgr.lua`）

### 1. 路径映射与加载管线

- **路径规约**：`PathUtility.ResourcePathToBundlePath("dir/name")` 拼为 `"Assets/Products/Resources/dir/name"`，取末 `/` 前小写串为 `assetBundleName`，后段小写为 `assetName`；
  `KcAssetBundlesManifest` 映射至 `persistentDataPath + info.Name`。
- **同步加载（`LoadSync`）**：查 `AssetsCacher` 命中则 `IncRef`；未命中则加载 AB 并 `LoadAssetSync`（若结果为 `null` 立即卸载 AB 并**回退至 `Resources.Load`**）。
- **分组批量异步加载（`BeginSubmit` / `SubmitCache` / `EndSubmit`）**：Lua 侧将同一批请求压栈归入 `RequestGroup`，`Prepare()` 按 `(path, type)` 合并重复请求；`ResourceManager.Update()`
  并发协程上限在**切场预载期为 4**（`OnSceneLoaded`），**加载完成后降为 1**（`OnResourceLoaded`）以降低运行期卡顿。

### 2. 依赖 AB 双引用计数、流式解密与 LRU 缓存

- **双引用计数（`AssetBundleRef`）**：启动时预加载全部 `ePackageFlag.local` 包。每个 AB 独立维护直接引用 `RefCount`、被依赖计数 `DepCount` 与 `AllDependenciesLoaded` 标志；加载时按
  Manifest 预展开的依赖表递增各依赖 `DepCount`；仅当 `RefCount == 0 && DepCount <= 0` 时调用 `Bundle.Unload(unloadAll)` 并释放流句柄。
- **流式解密（`AssetBundleStream` ↔ [libLapis.so](../program/libLapis.so.md)）**：`encKey != 0` 时以 `AssetBundle.LoadFromStream(new AssetBundleStream(path, Open, encKey))` 装载，每次
  `Read()` 按 `blockSize = |key % 10| + 1` 计算文件偏移对齐点与起始块号，调用 `_Lapis_Decrypt` 原地按 LCG 密钥流异或，实现任意随机 `Seek`/`Read` 与整包解密等价。
- **LRU 缓存与全量卸载（`AssetsCacher`）**：`AppConst.LRUEnable` 开启时切场设为容量 20（`SetLRUCacher(1, 20)`），`AssetRef` 归零后暂存 LRU 链表，淘汰时才卸载对应 AB；关闭时归零即卸载。
  `UnloadAll(false)` 清理全部非 `DontDisposeOnUnloadAll` 资产。

---

## 场景切换与生命周期管理（`SceneMgr.lua` + `scene/` + `SceneModule`）

### 1. 内置 16 场景（`level0`–`15`）与 15 个 Lua 场景映射

C# `SceneModule.SceneManager` 仅为 `UnityEngine.SceneManagement.SceneManager` 薄封装，Lua `SceneMgr` 按 `"Scene/Scene" .. sceneName` 动态加载场景控制器：

| Unity 内置场景                                            | Lua 场景类                                      | 定位与职责特征                                                                                                                    |
|-----------------------------------------------------------|-------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------|
| `level0` `Start.unity`                                    | *无（C# `Launcher`）*                           | 冷启动与重启入口                                                                                                                  |
| `level1` `Login.unity`                                    | `SceneLogin`                                    | 登录、选服、创角（`PageLogin` 接管 BGM）                                                                                          |
| `level2` `MainStage.unity`                                | `SceneMainStage`                                | 主大本营（1,836 行）：按 `ThemeManager` 动态装教室/主题场景与 5 席位角色、`VirtualCameras` 切换、手势互动、`isWaiting` 等网包就绪 |
| `level5` `Scenario.unity`                                 | `SceneScenario`                                 | 剧本演出（`ScenarioKit` 驱动、`autoHideLoading = true`）                                                                          |
| `level6` `Empty.unity`                                    | `SceneEmpty`                                    | 全空占位场景（**实际切场不经此场景中转**）                                                                                        |
| `level7` `Chapter.unity`                                  | `SceneChapter`                                  | 章节/关卡选择入口                                                                                                                 |
| `level8` `FightBoss.unity`                                | `SceneFightBoss`                                | Boss 战 + Live 演出双场景/双方向光切换（预载 `SessionScenePrefab`）                                                               |
| `level9` `FightNormal.unity`                              | `SceneFightNormal`                              | 常规/PVP 战斗（预载 `BossScenePrefab`，管理出生点与波次 BGM）                                                                     |
| `level11` `AR.unity`                                      | `SceneAR`                                       | AR 拍照（`ARMode_Free` / `ARMode_Foundation`，多点触控与 `ARDistance` 射线层）                                                    |
| `level12` `Communication.unity`                           | `SceneCommunication`                            | 角色聊天/话题通讯（复用 `ScenarioKit`，隐藏主相机）                                                                               |
| `level13` `Call.unity`                                    | `SceneCall`                                     | 语音/视频来电（`from == 2` 直入 `PagePhone`，否则进通话记录列表）                                                                 |
| `level14` `SkillViewer.unity`                             | `SceneSkillViewer`                              | 技能/动作预览调试（6 台近景/战局相机）                                                                                            |
| `level15` `PlayerBirthday.unity`                          | `ScenePlayerBirthday`                           | 玩家生日组合祝福（背景 `BG503`，按 2~5 人编队排位与景深聚焦）                                                                     |
| `level3`/`4`/`10`（`Battle`/`SceneNovel`/`FightBoss222`） | *无对应 Lua*                                    | 历史/测试遗留内置场景                                                                                                             |
| *未内置*                                                  | `SceneBase`、`SceneFittingRoom`、`SceneSession` | `SceneBase` 为场景基类（加载 `SceneData.Resource`、挂 `SeanPostProcessLayer`、延迟 1s 卸 `LastBank`）；后两者为旧接口遗留脚本     |

### 2. 场景切换 5 阶段完整时序

核心事件桥接位于 C# `LuaManager.Start()` 订阅的 `sceneUnloaded` 与 `sceneLoaded`，切场直接 `LoadSceneMode.Single` 异步加载目标场景，**不经过 `Empty.unity` 过渡**：

```mermaid
sequenceDiagram
    participant Lua as SceneMgr (Lua)
    participant CS as SceneManager / LuaManager (C#)
    participant Res as ResourceManager / GC
    Lua ->> Lua: 1. LoadScene(): 开 Loading 遮罩 → Clear UI/Effect<br/>旧场景 OnUnRegisterEvent → OnDestroy → Destroy (延 1 帧)
    Lua ->> CS: 2. OnLoadScene(): 旧场景 OnPurge → Purge → OnEnd<br/>LoadSceneAsync(target, Single)
    CS ->> Res: 3. OnSceneUnloaded: RefreshDelegateMap → Lua Full GC<br/>UnloadAll(false) → Resources.UnloadUnusedAssets()
    CS ->> Lua: 全局 OnSceneUnloaded(): require 新场景 → OnInit(param)
    CS ->> Lua: 4. OnSceneLoaded(): SetMaxCoroutine(4)<br/>BeginSubmit → Cache() + OnCache() → EndSubmit (驱动进度条)
    Res -->> Lua: 5. OnResourceLoaded() (若 isWaiting 则等网包就绪后重入)<br/>SetMaxCoroutine(1) → Create() + OnCreate() + OnRegisterEvent()
    Lua ->> Res: System.GC.Collect() → 隐藏 Loading (autoHideLoading 或主 UI 控制)
```

## 引用

- [Launcher.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Launcher.cs)、`Oz/GameKit/Version/`、`Oz.GameFramework.Runtime.{Resource,Download}/`
- `assets/lua/luajit64-decompile/manager/{SceneMgr,ResourceMgr}.lua`、`scene/Scene*.lua`
- [Unity-BuiltIn-Data.md](../program/Unity-BuiltIn-Data.md)、[manifest.md](../assets/manifest.md)、[libLapis.so.md](../program/libLapis.so.md)
