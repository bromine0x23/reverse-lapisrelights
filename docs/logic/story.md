# 剧情播放处理

本文基于 `1.5.0` 版本还原的 C# 代码（`Assembly-CSharp.dll`）与反编译 Lua 脚本，整理游戏剧情系统的整体架构、资源加载、Unity Timeline 扩展驱动机制、交互/分支/跳过逻辑，以及文本、语音口型、相机与存档实现。

## 概要

| 项 | 实现 |
|----|------|
| 核心引擎 | **Unity Timeline + 自研 `ScenarioKit` 模块化框架**（12 个 C# 子模块）+ Lua 场景外壳 |
| 资源组织 | 每节剧情打包为独立 Prefab（由 `StageData.StoryPrefabPath` / `PhoneCall` / `Topic` 指定），内置多条 `PlayableDirector`、本地化 JSON、口型 JSON 与 UI |
| 场景模式 | 统一复用 `ScenarioKit` 驱动三种形态：**3D 常规剧情**（`SceneScenario`）、**语音/视频通话**（`SceneCall`）、**SNS 聊天对话**（`SceneCommunication`） |
| 推进机制 | 基于 `TimeLine.Behaviour` + `TimeLine.Event` 的 `Await`/`Resume` 暂停等待模型，在对话或分支结束点暂停 `PlayableDirector`，等待点击或自动播放恢复 |
| 文本本地化 | `ScenarioLanguage` 载入随 Prefab 打包的 JSON 键值表，运行时将 `[USER_NAME]` 替换为玩家昵称 |
| 音频与口型 | `ScenarioSounds` 按剧本加载/卸载 Wwise SoundBank；`ActorLipSync` 读取预烘焙 `StoryLipSyncData` JSON 驱动角色口型 |
| 镜头与视频 | `ScenarioCamera` 托管 `CinemachineBrain` 动态绑定与 `Await` 时相机优先级锁定；`ScenarioVideo` 支持对话前后插播 `1280×720` 视频 |
| 分支与结算 | `Switch` / `SwitchController` 支持跨 Timeline 跳转，通过 Lua 回调 `OnSelectOption` 发起 `P90` 领奖；结束时走 `P43`（`RequestEndStage`）结算 |
| 存档格式 | `ScenarioSaveLoad` 将检查点列表序列化为 `Base64(GZip(UTF8(JSON)))`，用于聊天记录持久化与断点跳转 |

## 整体架构与场景模式

剧情系统以 **C# `ScenarioKit` 为执行内核、Lua `Scene*` 为业务外壳**：C# 负责资源异步装配、Timeline 播放控制、3D 演出与原生 UI；Lua 负责场景切换、网络结算、分支领奖、改名弹窗与历史记录渲染。

```mermaid
flowchart TB
    subgraph Lua["Lua 业务外壳"]
        S3D["SceneScenario.lua\n(3D 主线/活动/角色剧情)"]
        SCall["SceneCall.lua\n(语音通话 + PagePhone)"]
        SComm["SceneCommunication.lua\n(SNS 聊天 + PageCommunication)"]
    end

    subgraph Kit["C# ScenarioKit (Prefab 内置单例)"]
        BP["Blueprint\n(资源/角色异步装配 + 启动主时间线)"]
        TL["ScenarioTimelines\n(多条 PlayableDirector 管理 / Skip / GoTo)"]
        EV["ScenarioEvents & TimeLine.Event\n(OnAwait / OnResume / 信号总线)"]
        LUA["ScenarioLua / PhoneScenarioLua\n(C# ↔ Lua 桥接)"]
        UI["ScenarioUI\n(DialogController / SwitchController / TimelineController)"]
        RES["ScenarioActors / Camera / Sounds /\nLanguage / SaveLoad / ActorLipSync"]
    end

    subgraph Engine["Unity 运行时"]
        PD["PlayableDirector & Oz.Timeline 轨道\n(Dialog / Switch / Expression / IK / Sound / ...)"]
        WW["Wwise SoundEngine"]
        CM["CinemachineBrain"]
    end

    S3D & SCall & SComm -->|"实例化 StoryPrefab"| Kit
    LUA <-->|"Call / Invoke"| S3D & SCall & SComm
    BP --> RES & TL
    TL --> PD
    PD -->|"OnAwait / OnDialog* / OnSwitch"| EV
    EV --> UI & RES
    RES --> WW & CM
```

### 三种剧情模式对比

| 模式 | Lua 场景与面板 | C# Lua 桥接类 | 表现与交互特点 |
|------|----------------|---------------|----------------|
| **3D 常规剧情** | `SceneScenario` | `ScenarioLua` | 完整 3D 场景与角色演出；使用 Prefab 内置 `UIDialogPannel`、`UISwitchPannel`、`UICG`、`UIChapterPannel`、`UIHistory`、`ScenarioVideo` |
| **手机通话** | `SceneCall` + `PagePhone` | `PhoneScenarioLua` | 复用 `ScenarioKit` 时间线与语音，通过 `GetCurDialog` / `GetAnswer` 将对话与选项转发给 Lua 手机界面 |
| **SNS 聊天** | `SceneCommunication` + `PageCommunication` | `PhoneScenarioLua` | 同上，额外使用 `ScenarioSaveLoad` 读写 `infoTopic.pb.record` 存档串，支持聊天历史回放 |

## 加载与播放生命周期

以常规 3D 剧情 `SceneScenario` 为例，从进入场景到结算退出的完整链路如下：

```mermaid
sequenceDiagram
    autonumber
    participant Lua as SceneScenario.lua
    participant Kit as ScenarioKit
    participant BP as Blueprint
    participant RM as ResourceManager
    participant PD as PlayableDirector ("Main")

    Lua->>RM: OnCache(): SubmitCache(StoryPrefabPath)
    Lua->>Kit: OnCreate(): InstantiatePrefab(SceneStoryPrefab)
    Kit->>Kit: Start() → Init() 按序初始化 12 个子模块
    Note over Kit: Lua → Events → manualItem → Objects → Cameras →<br/>Language → UI → Actors → Sounds → Timelines → saveLoad → Blueprint
    Kit->>BP: Blueprint.Init() (Loadtiming == start)
    BP->>Lua: Loading(true)
    BP->>RM: Begin() 批量请求 ObjectRefs(Actor/Prefab) 与 AvatarCache
    RM-->>BP: onFinishAll()
    Note over BP: 1. ActorFactory.Build() + DefaultController<br/>2. 按 loli 字段应用 Scale_Loli / Scale_Normal<br/>3. 禁用 HeelUpdate，绑定场景引用对象<br/>4. ReferenceRoot.CollectRefrence()
    BP->>Lua: Loading(false)
    BP->>BP: CreateSceneComplete(): 全部 SceneTimelineRebinder.Rebind()
    BP->>BP: 派发 LoadAssetsComplate → 等待 1 帧 (waitOneFrame)
    BP->>PD: Play(saveData): 无存档则启动 MainTimeline ("Main")
    PD-->>Kit: 播放至 flag.end 片段 → 派发 OnComplete
    Kit->>Lua: EndScenario() → RequestEnd()
    Lua->>Lua: 发 P43 (RequestEndStage) 结算奖励 & RecordPlayStory → 返回 MainStage
```

* **角色装配细节**：`Blueprint.LoadAssets()` 识别 `RefType == "ActorRefObj"` 的引用项，将其 `AssetPath` 反序列化为 JSON `ScenarioActors.actorParam`（含 `actorId`、`defaultAvator`、`avatas`、`loli`），调用 Lua `ActorUtil.BuildActorFactory` 创建角色；`AvatarCache` 中的换装 ID 则通过 `ActorUtil.BuildAvatarFactory` 预缓存。
* **绑定恢复**：`CreateSceneComplete()` 遍历 `rebinders` 执行 `SceneTimelineRebinder.Rebind()`，将运行时动态实例化的角色/场景对象重新绑定到各 Timeline 轨道上，随后等待 1 帧确保组件初始化完成后再启动 `Main` 时间线。

## Timeline 扩展与轨道体系

### `Await` / `Resume` 阻塞推进机制

原生 Unity Timeline 为连续时间轴；游戏在 `TimeLine` 命名空间中通过 `TimeLine.Behaviour` 与全局信号中心 `TimeLine.Event` 扩展出“片段结束即暂停等待”的状态机：

1. **内部状态流转**：`Create (0) → Start (1) → Play (2) → Pause (3) → Stop (4) → Destroy (5)`。
2. **自动暂停（`OnAwait`）**：当片段播放越过 `clipInfo.end`（`IsLate == true`）进入 `OnBehaviourPause` → `PauseOnPlaying` 时，若 `Await == true`，则派发 `TimeLine.Event.Instace.OnAwait`，默认监听器 `DefaultAwait` 将该上下文加入 `Awaittings` 并调用 `director.Pause()`。
3. **恢复播放（`ResumeAwaiting`）**：玩家点击屏幕、自动播放条件满足或视频播完后，调用 `ResumeAwaiting(context)` 触发 `DefaultResume` 执行 `director.Resume()`。

### 核心剧本片段（`ScenarioClip` 子类）

| 片段类 | 关键字段 | 行为说明 |
|--------|----------|----------|
| `Oz.Timeline.Dialog` | `ActorId`、`NameKey`、`Textkey`、`PlayVoice`、`StrHeadIcon`、`DelayStart`、`Flag`、`video0`/`video`、`CallStart`/`CallEnd`、`IgnoreSkip` | 核心对话片段；`Flag` 为位掩码：`none (0)`、`input (1)`、`end (2)`、`noSkip (4)` |
| `Switch` | `NameKey`（默认 `"[USER_NAME]"`）、`List<Case>`（`CaseKey`、`timeline`、`GotoDialogID`、`PrizeId`）、`PriorityCamera` | 分支选项片段；支持切换并跳转到指定 `PlayableDirector` 及目标对话 ID，并携带奖励 ID |
| `ScenarioControlClip` | `PlayTimeLine`、`ApplyOnPlay`、`ApplyOnPause`、`SectionName`、`CoverName` | 流程控制片段；触发嵌套子时间线（`ScenarioTimeline.Play(end)` 播完自动恢复父线）、切换场景节点显隐、展示章节/遮罩层 |
| `ScenarioClipLua` | `LuaData` | 在时间线指定时刻执行内嵌 Lua 脚本逻辑 |

### 自定义演出轨道（`Oz.Timeline`）

| 分类 | 轨道类 | 作用 |
|------|--------|------|
| 剧情控制 | `ScenarioTack`、`DialogTack`、`EventMarker` | 对话、分支、流程控制与自定义事件标记 |
| 表情与视线 | `ExpressionTrack`、`EyeBlinkTrack`、`EyeTargetTrack`、`HeadTargetTrack` | 角色表情混合、眨眼、眼球注视与头部朝向 |
| 语音口型 | `LipSyncTrack2`、`VowelPlayableTrack` | 时间轴口型动画与元音口型权重混合 |
| 角色与物理 | `ActorStateTrack`、`AvatarTrack`、`IKTrack`、`SpringBoneTrack` | 角色状态、运行时换装、肢体 IK（Goal/Hint/BodyOffset）与头发/衣物物理开关 |
| 音频与渲染 | `SoundTrack`、`LightTrack`、`MaterialPropertyBlockTrack` | Wwise 音效触发、灯光混合、材质颜色/浮点/向量属性动态修改 |

## 对话推进、自动播放、跳过与分支

### 对话片段三阶段回调（`DialogController`）

1. **`OnDialogStart`**（`OnBehaviourPlay` 触发）：
   * 停止所有角色当前口型（`ExpressionAnimator.LipSyncVoice.OnEnd()`）；
   * 派发 `OnRefreshDialogData(data, -1f)` 预载文本但隐藏字符（`VisibleLength = 0`）；若文本为空则隐藏对话面板并将 `RuntimeAwait = false`；
   * 非空对话写入 `UIHistory`（随后由 Lua `SceneScenario:Lua_UpdateHistoryLine` 渲染头像、姓名与文本）；
   * 若配置了 `CallStart`，调用对应 Lua 函数。
2. **`OnDialogPlay`**（`ProcessFrame` 在 `frameCount >= 2 && localTime > DelayStart` 时触发一次）：
   * 派发 `OnRefreshDialogData(data, 0f)`，启动 `UIDialogPannel` 逐字打字机（步进速率 `CurrentPercent += Time.deltaTime * 0.5f`，`>= 0.98f` 显示等待角标 `MarkLeft`）；
   * 若配置 `PlayVoice`，查找对应角色设置 `LipSyncVoice.SetData(PlayVoice)` 并调用 `ScenarioSounds.PlayVoice`；
   * 非 `flag.input` 片段派发 `NewCheckPoint` 写入存档点；若含 `video0` 则触发 `OnAwait` 播前视频。
3. **`OnDialogEnd`**（`PauseOnPlaying` 触发）：
   * 若 `Flag` 包含 `flag.end`，派发 `ScenarioKit.Events.OnComplete`；
   * 若配置 `CallEnd`，调用对应 Lua 函数。

### 交互控制逻辑

* **点击推进（`DialogController.ToNextDialog`）**：
  * 防误触保护：`currentDialog.Time01 < 0.1f` 或 `(!Await && IgnoreSkip)` 时忽略点击；
  * 播放点击音效（默认 `PLAY_SE_110_0001`）；若处于 `Await` 则调用 `ResumeAwaiting` 继续时间线，否则将 `director.time` 跳至 `clipInfo.end - 0.1` 并派发 `Percent = 1f` 立刻显示全文。
* **自动播放（`TimelineController`）**：
  * 仅当 **`AutoPlaying && AnimEnd && SoundEnd && DialogEnd`** 全部为真时自动触发 `OnClickDialog`：
    * `AnimEnd`：场景中所有活跃角色的 `Animator.GetBool("IdleState") == true`；
    * `SoundEnd`：无语音或 Wwise `VoiceChange(false)` 回调完成；
    * `DialogEnd`：对话片段到达 `OnAwait`（且无待播视频）。
  * `SceneScenario` 通过 `PlayerPrefs["SceneScenario.Auto"]` 与 `SceneScenario.savedName` 按玩家名记忆自动播放开关。
* **跳过与结束（`ScenarioTimelines.Skip` / `ToEnd`）**：
  * `Skip()` 调用 `ToNextSwitch()` 顺序扫描所有 `ScenarioLines`，定位下一个带有 **`flag.end` 或 `flag.noSkip`** 标记的 `Dialog`，直接将 `director.time` 跳转至其起点并停止语音；
  * 若后续无可跳停靠点（或点击 `SkipAll`），则通过 `ScenarioLua.Call("ToEnd", { summary })` 弹出剧情概要确认框（`SceneScenario:ToEnd`）：若该关卡存在未领取的分支奖励（`ChapterMgr.StoryAwardList`），在概要末尾追加提示；新手第 `10003` 关且未改名时先弹出 `PageGenName`，确认后执行 `TimelineController.toEnd()` 跳至时间线末尾（`duration - 0.5`）触发正常结算。
* **分支选择（`SwitchController.OnSelect`）**：
  * 选中 `Switch.Case` 后恢复相机优先级，若目标 `_timeline` 存在则播放/恢复并跳转至 `GotoDialogID` 起点；
  * 将玩家选择记入 `UIHistory`（`actorId = -1`）与 `CheckPoint`（`flag = 1`、`PrizeId`）；
  * 回调 Lua `SceneScenario:OnSelectOption({ PrizeId, DialogId })`：若该选项含奖励且尚未领取，则发送 **`P90_Request`（`RequestAnswerReward`）** 向服务端领奖，好感度类奖励（`itemid == 506`）触发界面右上角 `friendHit` 弹窗动画，其余道具弹出 `DlgStoryAward`。

## 文本、音频口型、相机、视频与存档

* **文本本地化（`ScenarioLanguage`）**：从 Prefab 绑定的 `TextAsset` 反序列化 `LanguageData { Key[], Value[] }` 为字典；`Init()` 时调用 Lua `GetUserName` 写入 `"[USER_NAME]"` 键，后续 `Get(key)` 统一执行 `text.Replace("[USER_NAME]", userName)`。
* **Wwise 音频与口型（`ScenarioSounds` & `ActorLipSync`）**：
  * `ScenarioSounds.Init()` 加载剧本配置的 `Banks` 列表，`Dispose()` 卸载；`PlayVoice` 注册 Wwise `AK_EndOfEvent` 回调（`voiceend`）以驱动 `VoiceChange` 事件；`StopVoice()` 同时重置所有角色的元音口型（`ResetVowelInfo`/`ResetVowel`）。
  * `ActorLipSync` 解析 `LipJson`（`StoryLipSyncData`），将每帧时间乘以 `LipSync.PositionToSecond` 换算为秒；查询时通过 `PlayVoice.Substring(5)` 剥离 Wwise 事件前缀（如 `"PLAY_"`）匹配口型曲线。
* **相机管理（`ScenarioCamera`）**：
  * 监听 `CinemachineBrain.m_CameraActivatedEvent`，自动解析新激活虚拟相机上 `ScenarioCameraPostion` 的 `Follow`/`LookAt` 场景引用；
  * 在 `OnAwait` 或 `OnSwitch` 时调用 `Priority()` 将当前虚拟相机的 `Priority` 临时提升至 `1000` 并置顶，防止暂停期间镜头被其他轨道抢占；`OnResume` 或 `OnSelect` 时调用 `UnPriority()` 恢复原优先级。
* **内嵌视频（`ScenarioVideo`）**：监听 `TimeLine.Event.OnAwait`，当 `DialogBehaviour.Time01 <= 0.5f` 且存在 `video0`（对话前视频）或 `Time01 > 0.5f` 且存在 `video`（对话后视频）时，调用 `Kit.Sounds.StopAll()`，创建 `1280×720` `RenderTexture` 交由 `VideoPlayer` 播放，结束后通过 `loopPointReached` 恢复时间线。
* **剧情存档（`ScenarioSaveLoad`）**：
  * 监听 `NewCheckPoint` 收集 `{ Line, DialogID, flag, TextKey, Actorid, PrizeId }` 列表；
  * `Save()` 编码链路：`JsonUtility.ToJson(SaveData)` → `UTF-8` → `SharpZipLib GZip` 压缩 → `Base64` 字符串；
  * `Load(json)` 逆向解码后取最后一个 `CheckPoint`，调用 `Kit.Timelines.GoTo(Line, DialogID, toEnd: true)` 恢复进度；`GetSaveString` / `LoadLanguageGetSaveString` 用于将存档还原为可读历史记录。

## 引用

* C# 剧情框架与模块：
  * [ScenarioKit.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioKit.cs)、[ScenarioFramework.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioFramework.cs)、[Blueprint.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Blueprint.cs)、[ScenarioTimelines.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioTimelines.cs)、[ScenarioTimeline.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioTimeline.cs)
  * [ScenarioUI.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioUI.cs)、[DialogController.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/DialogController.cs)、[UIDialogPannel.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/UIDialogPannel.cs)、[TimelineController.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/TimelineController.cs)、[UIControlls.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/UIControlls.cs)
  * [Switch.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Switch.cs)、[SwitchController.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/SwitchController.cs)、[ScenarioControlClip.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioControlClip.cs)、[ScenarioClipLua.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioClipLua.cs)
  * [ScenarioLanguage.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioLanguage.cs)、[ScenarioActors.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioActors.cs)、[ScenarioCamera.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioCamera.cs)、[ScenarioSounds.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioSounds.cs)、[ActorLipSync.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ActorLipSync.cs)、[ScenarioVideo.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioVideo.cs)、[ScenarioSaveLoad.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioSaveLoad.cs)
  * [ScenarioLua.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioLua.cs)、[ScenarioLua.ScenarioFunctions.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioLua.ScenarioFunctions.cs)、[PhoneScenarioLua.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/PhoneScenarioLua.cs)
* C# Timeline 扩展：
  * [Behaviour.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/TimeLine/Behaviour.cs)、[Event.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/TimeLine/Event.cs)、[Dialog.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Timeline/Dialog.cs)、[DialogBehaviour.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Timeline/DialogBehaviour.cs)、[flag.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Timeline/flag.cs)
* Lua 场景与界面：
  * [SceneScenario.lua](../../assets/lua/luajit64-decompile/scene/SceneScenario.lua)、[SceneCall.lua](../../assets/lua/luajit64-decompile/scene/SceneCall.lua)、[SceneCommunication.lua](../../assets/lua/luajit64-decompile/scene/SceneCommunication.lua)、[ScenarioKitLua.lua](../../assets/lua/luajit64-decompile/scenario/ScenarioKitLua.lua)、[DlgStoryDialog.lua](../../assets/lua/luajit64-decompile/ui/page/pagestory/DlgStoryDialog.lua)
* 相关文档：
  * [network.md](network.md)、[Wwise-SoundBank.md](../assets/Wwise-SoundBank.md)、[Lua.md](../assets/Lua.md)
