# 音频系统

本文基于 `1.5.0` 版本还原的 C# 代码（`Assembly-CSharp.dll`）与反编译 Lua 脚本，整理游戏音频系统的引擎集成、音量总线、SoundBank 生命周期管理、BGM/语音/音效调度及各子系统接入逻辑。底层 Wwise 原生库与 `.bnk` 事件哈希分析详见 [libAkSoundEngine.so.md](../program/libAkSoundEngine.so.md) 与 [Wwise-SoundBank.md](../assets/Wwise-SoundBank.md)。

## 概要

| 项 | 实现 |
|----|------|
| 音频引擎 | **Audiokinetic Wwise 2019.2.5**（`libAkSoundEngine.so` + `AkBankManager` / `AkSoundEngine`） |
| 监听器挂载 | `Launcher.OnComplete()` 调用 `SoundManager.Initialize(UIManager.UICamera.gameObject)`，全局以 `UICamera` 为默认发声体与 `AkAudioListener` |
| 音量控制 | 4 条 Wwise RTPC 总线（`VOL_BGM_MASTER` / `VOL_MUSIC_MASTER` / `VOL_SE_MASTER` / `VOL_VOX_MASTER`，默认 `100`，持久化至 `PlayerPrefs`），Music/BGM 同步联动 `AudioListener.volume` |
| Bank 生命周期 | 按场景（延迟 1s 卸载）、页面 BGM（`InfoBGMEventMgr`）、语音（`InfoSoundEventMgr`）、战斗（引用计数 `BattleConfig`）与剧情/Timeline 分层管理 |
| 交互与冷却 | `BGM_0036` 内支持 `Set_Home` / `Set_Upgrade` 交互状态切换；界面语音 `1.5s` 冷却（`InfoSoundEventMgr`），战斗语音 `3s` 冷却（`UnitVocal`） |
| 口型联动 | 剧情语音通过 Wwise `AK_EndOfEvent` 回调驱动自动播放状态，配合 `ActorLipSync` 与 `VoiceVowel` 混合面部 BlendShape |
| 遗留实现 | 保留旧版 Unity `AudioClip` 封装 `Util/AudioPlayer.lua`（`MxAudioMgr`），正式版本已全面切换至 Wwise |

## 整体架构与初始化

```mermaid
flowchart TB
    subgraph Lua["Lua 业务调度层"]
        SM_Lua["SoundMgr.lua\n(默认以 UICamera 为发声体)"]
        BGM["InfoBGMEventMgr.lua\n(页面 BGM 映射 / 交互状态)"]
        VOX["InfoSoundEventMgr.lua\n(界面语音 1.5s CD / Bank 列表)"]
        BTL["BattleConfig & UnitVocal\n(战斗 Bank 引用计数 / 3s CD)"]
        UI_H["UIPanel:AddClick / PageSetting\n(点击音效 / 音量滑块)"]
    end

    subgraph CS["C# 音频封装与演出层"]
        SM_CS["Oz.Framework.SoundModule.SoundManager\n(Bank / Event / RTPC / Switch / Seek)"]
        SC["ScenarioSounds\n(剧情 Bank / 语音回调 / 口型重置)"]
        TL["Oz.Timeline.SoundPlayableBehaviour\n(Timeline 音效轨道)"]
        VV["VoiceVowel & ActorLipSync\n(元音 BlendShape 口型混合)"]
    end

    subgraph Wwise["Wwise 运行时 (libAkSoundEngine.so)"]
        WG["WwiseGlobal (AkInitializer)"]
        ABM["AkBankManager (SoundBanks/*.bnk)"]
        ASE["AkSoundEngine (OpenSL ES)"]
    end

    UI_H & BGM & VOX & BTL --> SM_Lua --> SM_CS
    SC & TL --> SM_CS
    SC --> VV
    SM_CS --> WG & ABM & ASE
```

* **初始化（`Launcher.OnComplete` → `SoundManager.Initialize`）**：
  1. 同步加载常驻 Prefab `WwiseInitializer/WwiseGlobal`（`DontDisposeOnUnloadAll = true`）并实例化，由其中的 `AkInitializer` 启动 Wwise 引擎；
  2. 注册全局监听回调 `AkCallbackManager.SetMonitoringCallback(ErrorLevel_All, MonitoringCallback)`（默认空实现，剧情进入时由 `ScenarioSounds` 临时接管错误级别 `2`）；
  3. 在 `UIManager.UICamera.gameObject` 上挂载 `AkGameObj`（`isEnvironmentAware = false`）与 `AkAudioListener`。
* **重启销毁（`Launcher.Restart`）**：先调用 `AkSoundEngine.Term()` 终止 Wwise，再执行 `AudioSettings.Reset(AudioSettings.GetConfiguration())` 复位 Unity 音频配置。

## C# 音频封装与音量总线（`SoundManager`）

`Oz.Framework.SoundModule.SoundManager` 封装全部 Wwise 常用接口并经 `SoundManagerWrap` 暴露给 Lua：

* **Bank 管理**：`LoadBank(name, decodeBank, saveDecodedBank)`、`LoadBankAsync`、`UnloadBank`（立即调用 `AkBankManager.DoUnloadBanks()`）、`DelayUnloadBank(name, delay)`（协程延迟卸载，避免切页淡出期间截断音频）。
* **事件与控制**：`PostEvent`（支持事件名或 `uint` ID，未传 `GameObject` 时回退到 `SoundManager.Instance.gameObject`；可选 `AkCallbackManager.EventCallback`）、`ExecuteActionOnEvent`（`0 = Stop`、`1 = Pause`、`2 = Resume`）、`SeekOnEvent`、`GetSourcePlayPosition`、`SetRTPCValue`、`SetSwitch`、`StopAll`。

### 音量总线与设置联动

| 方法 | Wwise RTPC / PlayerPrefs 键 | 默认值 | 附加行为与调用方 |
|------|-----------------------------|--------|------------------|
| `SetBGMVolume` / `GetBGMVolume` | `VOL_BGM_MASTER` | `100` | 同步 `AudioListener.volume = volume / 100f`（供底层/遗留调用） |
| `SetMusicVolume` / `GetMusicVolume` | `VOL_MUSIC_MASTER` | `100` | 同步 `AudioListener.volume = volume / 100f`（联动 `VideoPlayer` 等 Unity 原生音源）；`PageSetting:SliderMusicVolume` 调用 |
| `SetSoundVolume` / `GetSoundVolume` | `VOL_SE_MASTER` | `100` | `PageSetting:SliderSoundVolume` 调用；松手试听 `Play_SE_020_0002` |
| `SetVoiceVolume` / `GetVoiceVolume` | `VOL_VOX_MASTER` | `100` | `PageSetting:SliderVoiceVolume` 调用；松手试听 `Play_VOX_SYS_0010_0097`（进入设置页预载 `VOX_SYS_0010`） |

## SoundBank 生命周期与调度策略

不同模块采用差异化的 Bank 装卸载策略，避免内存泄漏或切换音频爆音：

| 层次 / 模块 | 加载时机 | 卸载策略 | 核心特点 |
|-------------|----------|----------|----------|
| **场景级**（`SceneBase`） | 场景 `Create()` 时按 `SceneData.Bank` 加载 | 切换新场景时 `DelayUnloadBank(LastBank, 1)` | 若 `SceneData.BGM == ""` 则调用 `SoundMgr.StopAll()` |
| **页面 BGM**（`InfoBGMEventMgr`） | `UIMgr.SwitchPanel` / `InsertPanel` 触发 `LoadBank(className)` | Bank 变化时对旧 Bank 与 `SceneBase.LastBank` 延迟 `1s` 卸载 | 映射 20+ 主界面至对应 `BGM_*`；同属 `BGM_0036` 时通过 `"Set_Upgrade"`（`PageRoleCardList`）与 `"Set_Home"`（其余主界面）触发 Wwise 交互音乐状态切换；`PageBosslive` 动态调用 `GetBankBGM()` |
| **界面语音**（`InfoSoundEventMgr`） | 业务显式调用 `LoadBank(infoBank)` 去重记入 `LoadBankList` | 退回时 `OnBack()` 逆序全量 `UnloadBank` | 管理 24 种 `enType`（`VocalCommon1..13`、`VocalCharaUp*`、`VocalDrawCard` 等），统一施加 **`1.5s`** 同类型冷却（`os.clock()`） |
| **战斗级**（`BattleConfig` & `UnitVocal`） | `BattleConfig.LoadSoundBank` 加载并累加引用计数 `soundBanks[name]` | 战后 `BattleConfig.UnloadAllBank()` 按计数循环调用 `UnloadBank` | 自动将 `"SE_Battle"` 规范化为 `"SE_BATTLE"`；`UnitVocal` 管理 14 类战斗语音（`Cutin`/`Start`/`Hit*`/`Recover`/`Atk`/`Die` 等），施加 **`3s`** 冷却 |
| **剧情 / Timeline / AR** | `ScenarioSounds.Init()`、`SoundPlayableBehaviour.OnGraphStart()`、`ARLiveDance` / `PlaySound` | `ScenarioSounds.Dispose()`、`OnGraphStop()`（先 `ExecuteActionOnEvent(Stop)` 再卸载） | 随 Prefab 或 Timeline 生命周期严格成对装卸载 |

### 常用 Bank 与事件常量（`Const/Path.lua`）

| 类别 | 典型 Bank 名 | 典型事件名 |
|------|--------------|------------|
| 通用 UI 音效 | `SE_UI` | `Play_SE_020_0001`（登录）、`0002`（点击）、`0003`（确认）、`0004`（取消）、`0005`（弹窗）、`0008`（提示）、`0009`（领奖）、`0010`（升级） |
| 界面 BGM | `BGM_0001`（登录）、`BGM_0002`/`0036`（主界面）、`BGM_0015`（试衣间）、`BGM_0041`（章节）、`BGM_0043..0045`（抽卡）、`BGM_0049`（通讯录）、`BGM_0050`（公会） | `Play_BGM_0036`、`Play_BGM_0043`、`Set_Home`、`Set_Upgrade` |
| 战斗音效与结算 | `SE_BATTLE`、`BGM_0007`、`BGM_0042` | `PLAY_SE_120_0101..0108`、`PLAY_SE_303_0001`、`Play_BGM_0042`（胜）、`Play_BGM_0047`（负） |
| 抽卡与系统语音 | `VOX_GCA`、`VOX_CDG_ALL`、`VOX_SYS_00<id>0`、角色 `VocalBank` | `Play_VOX_SYS_0010_0097` 等（命名规律见 [Wwise-SoundBank.md](../assets/Wwise-SoundBank.md)） |

## 玩法子系统接入与口型联动

* **UI 自动音效**：`UIPanel:AddClick(go, cb, sfxPath)` 自动附加一条 `PointerClick` 监听指向 `OnClickSoundEvent`，默认播放 `PATH_SFX_UI_CLICK`（`Play_SE_020_0002`），传 `"mute"` 静音；`UIMgr.AddPanel` 默认播放 `Play_SE_020_0005`，`UIMgr.ShowMsg` 播放 `Play_SE_020_0008`。
* **剧情语音与口型同步**：
  * `ScenarioSounds.PlayVoice(eventName)` 若已有语音在播则先 `StopVoice()`，随后以 `flags = 1`（`AK_EndOfEvent`）投递事件并绑定 `voiceend` 回调，派发 `Kit.Events.VoiceChange(isPlaying)` 供 `TimelineController` 判定自动播放；
  * 播放前由 `DialogController` 查 `ActorLipSync.Get(PlayVoice)`（剥离前 5 字符如 `"PLAY_"`）载入预烘焙口型数据，运行时由 `VoiceVowel.OnVoiceUpdate` 将当前元音权重累加至面部 `SkinnedMeshRenderer` 的 BlendShape，并将剩余权重 `1 - sum(weight)` 分配给常规表情口型；`StopVoice()` 时遍历所有角色调用 `ResetVowelInfo()` / `ResetVowel()` 复位嘴型。
* **Timeline 音频轨道（`Oz.Timeline.SoundTrack`）**：`SoundPlayableBehaviour` 在 `OnGraphStart` 加载 `bankName`，`ProcessFrame` 检测 `eventName` 变化后通过 `SoundManager.PostEvent(eventName, Launcher.Instance.gameObject)` 触发，`OnGraphStop` 停止事件并卸载 Bank。
* **遗留音频封装**：`Util/AudioPlayer.lua` 与 `MxAudioMgr` 为早期 Unity `AudioClip` 方案残留，当前仅在极少数遗留脚本（如 `PlayerCreate.lua`）中存在调用，不参与主线 Wwise 音频管线。

## 引用

* C# 音频与口型：
  * [SoundManager.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/SoundModule/SoundManager.cs)、[Launcher.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Launcher.cs)
  * [ScenarioSounds.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/ScenarioSounds.cs)、[PlaySound.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/PlaySound.cs)、[SoundPlayableBehaviour.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Timeline/SoundPlayableBehaviour.cs)、[VoiceVowel.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/VoiceVowel.cs)
* Lua 音频调度：
  * [SoundMgr.lua](../../assets/lua/luajit64-decompile/manager/SoundMgr.lua)、[InfoBGMEventMgr.lua](../../assets/lua/luajit64-decompile/info/InfoBGMEventMgr.lua)、[InfoSoundEventMgr.lua](../../assets/lua/luajit64-decompile/info/InfoSoundEventMgr.lua)、[Path.lua](../../assets/lua/luajit64-decompile/const/Path.lua)
  * [SceneBase.lua](../../assets/lua/luajit64-decompile/scene/SceneBase.lua)、[BattleConfig.lua](../../assets/lua/luajit64-decompile/gameperform/BattleConfig.lua)、[UnitVocal.lua](../../assets/lua/luajit64-decompile/gameperform/object/unit/UnitVocal.lua)、[PageSetting.lua](../../assets/lua/luajit64-decompile/ui/page/pagesetting/PageSetting.lua)、[AudioPlayer.lua](../../assets/lua/luajit64-decompile/util/AudioPlayer.lua)
* 相关文档：
  * [libAkSoundEngine.so.md](../program/libAkSoundEngine.so.md)、[Wwise-SoundBank.md](../assets/Wwise-SoundBank.md)、[story.md](story.md)、[ui-system.md](ui-system.md)
