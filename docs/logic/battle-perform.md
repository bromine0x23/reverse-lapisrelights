# 战斗演出与表现层

> 本文基于 `assets/lua/luajit64-decompile/gameperform/`（46 脚本）与 `ui/page/pagefight/`（53 脚本）静态分析整理。

## 概要

表现层以全局单例 `GamePerform`（`GP`）为中枢，与确定性逻辑核 [battle-logic.md](battle-logic.md) 通过**事件总线 + 分阶段消息录制队列**彻底解耦：逻辑层瞬间演算并抛出细粒度战报，表现层按动画、弹道与
Timeline 时序异步消化。

```mermaid
flowchart LR
    GL["GameLogic<br/>Event:Fire('GameRecording', msg)"] --> GM["GameMessage<br/>按 '阶段-改变' 打包 StageRecord* 入队"]
    GM -- " 队首 Excute() / 结束回调 ExcuteEnd() " --> STAGE["StageRecord*<br/>NormalBattleMgr / BossBattleMgr"]
    STAGE --> GP["GamePerform (GP)<br/>50+ 中文事件映射至表现方法"]
    GP --> SCENE["UnitActor / Bullet / TimeLineUtility<br/>LiveUtility / CameraUtility / FloatTipUtil"]
    UI["PageFight / DlgUIOperator / EventDeal"] -- " PlayerOperator / PlayerCard / ReqTargetChange<br/>SetAutoOperator / GiveUpGame " --> GL
```

### 控制机制（倍速、跳过、暂停、自动）

| 控制项         | 实现入口与核心规则                                                                                                                                                                                                                                                    |
|----------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **倍速**       | `GP:SetGameSpeedMode` 持久化至 `KEY_FIGHT_SPEED_MODE`，经 `BattleConfig.TimeScaleActive` 修改 `Time.timeScale`（`One=1`、`Default=1.2`、`Fast=1.4`、`Extreme=2`）。**特例**：Boss 战 Live 播放期间及 `TimelineData.DisableTimeScale == 1` 的 Timeline 强制锁定 `1x`。 |
| **跳过**       | 分两层：① 全局自动跳过：`CellBtnSkip` 切换 `GP.SkipTimelineMode`，`TimeLineUtility` 直接跳过 CutIn/技能/合奏 Timeline 并补齐显隐状态；② 单次点击跳过：`TimeLineBase` 打开 `DlgUISkipTimeline`，点击派发 `eventSkipTimeLine` 停播技能语音并 `Skip()`。                 |
| **暂停**       | `BattleConfig.TimeScaleZero` 提供 `timeScale=0` 接口但设置菜单未调用；`DlgBattleSetting` 通过隐藏操作 UI 并临时关停 `GP.AutoMode` 阻断推进；局部暂停用于冻结 Buff（`UnitActor:PauseAnim`）与 Boss Live 切场（`LiveUtility:PauseLive`）。                              |
| **自动与手势** | `GP:SwitchAutoMode` 在 `OPERATOR_WAIT` 派发 `SetAutoOperator`（Replay 禁用）；`EventDeal.lua` 接管 `Tap` 射线点选敌方切换锁定目标，及 Boss Live 双击（`<0.3s`）隐藏/恢复 UI。                                                                                         |

---

## 阶段消息状态机（`stagemsgs/`）

`GameMessage:CreateStageRecord(msg)` 将 `EnumFight.GameState` 路由至对应阶段处理器（`OPERATOR_WAIT` 与 `DEBUG` 期间消息不入队，直接 `DoMsgAction` 实时响应）：

| `GameState`                      | 映射处理器                     | 核心演出流程                                                                                                                      |
|----------------------------------|--------------------------------|-----------------------------------------------------------------------------------------------------------------------------------|
| `INIT`                           | `StageRecordBase`              | 加载 `FightNormal`/`FightBoss` 场景并准备创建单位                                                                                 |
| `READY`                          | `StageReady`                   | 执行初始化消息，`GP:CreateTimeLine()` 实例化并 Rebind 全部 Timeline                                                               |
| `READY_END` / `NEWWAVE`          | `StageNewWave`                 | 两阶段均走 `StageNewWave`（`StageReadyEnd.lua` 未被实例化）。第 1 波弹 `DlgUIFirstHand` 并播 Center 开场 Timeline，随后切主镜头   |
| `APPEAR_SKILL`                   | `StageAppearSkill`             | 开场技/被动演出，按 `GP.FightMode` 委派 `NormalBattleMgr` 或 `BossBattleMgr`                                                      |
| `NORMAL`                         | `StageNormal`                  | 打开信息/操作 UI；对 `"单位-buff即将生效"` 按 `uniqueId` 排序，以 `0.5s` 间隔分批结算 DOT/Buff 与死亡（死亡追加 `0.2s`）          |
| `OPERATOR_WAIT`                  | `StageRecordBase`              | PVP 切镜头并播 `DlgUIRoundTip`，解锁 `DlgUIOperator` 与 `DlgUIBattleInfo` 等待输入                                                |
| `PLAYER_CARD` / `PLAYER_SESSION` | `StageDoCard` / `StageSession` | 卡牌技能、合奏选球及敌方行动均委派 `NormalBattleMgr` 或 `BossBattleMgr` 按 `"行动开始"` 拆解执行（`StageEnemyAction.lua` 为空壳） |
| `GAMEOVER`                       | `StageRecordBase`              | 触发 `GP:PlayGameOver`（Boss 战先 `PauseLive`），播胜负 Timeline 与 BGM，PVE 开 `DlgUIResult`，PVP 延迟 `1.5s` 请求结算           |

### 普通战 vs Boss 战演出架构差异

| 维度               | 普通战（`normalbattle/`，4 文件）                                                                                   | Boss 战（`bossbattle/`，7 文件）                                                                                                                  |
|--------------------|---------------------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------|
| **舞台常态**       | 双方 3D 模型同场对垒；PVP 切换阵营时播 `DlgUIRoundTip`、切 `EnablePVPCamear` 与双方出入场特效                       | 默认运行 `LiveUtility` 演唱会演出（我方 5 人跳 Live，Boss 隐藏，`1x` 速，开启 Live 灯光）                                                         |
| **行动调度**       | `NormalBattleMgr` 按 `"行动开始"` 顺序执行 `NormalBattleAction`                                                     | `BossBattleMgr` 拆分为 `heroActions` 与 `bossActions`，先播全员 Hero，再播 Boss，末尾 `BossToLive()` 切回 Live                                    |
| **合奏 / CutIn**   | 多球同色播 `DlgUICutInSession` + `TimeLine:PlayCutIn`（4 站位、锤武器优先置首）                                     | ① 连续非合奏单球合并前置 `BossBattleNSCutIn`（暂停 Live → 切 Boss 镜头与灯光 → 显露 Boss）；② 合奏播 `Session{1-4}P` Timeline + `Session{1-4}PFx` |
| **攻击与受击节奏** | 远程连发错峰 `0.5s`；近战经 `MoveCurveHelper` 往返并切近战镜头；受击时间 `Hit_f[mutIdx] * skillTime + 弹道飞行时间` | `BossBattleSufferMgr` 支持 `Timing`（Boss 攻击/增益卡）与 `Interval`（Hero 攻 Boss 固定 `0.35s` 或按 `effTime / hitCount` 均分跳字）              |

---

## 表现对象与视听驱动

- **单位表现（`object/unit/`）**：
    - `FightTeam.lua` 管理双阵营、召唤物（`_GetNewLocation()` 左右均衡分配 1~5 号位）与 `CenterUnit`，每帧驱动位移。
    - `UnitActor.lua` 组装 3D 模型、武器（`PutOnWeapon`/`TakeOffWeapon`）、口型（`ActorLipSync`）、弹簧骨限位与点击碰撞体；近战由 `MoveCurveHelper` 4 条曲线插值往返；死亡区分己方（`Weak`
      虚弱态）与敌方（`Die` 动画 + `DieFxs` + `MaterialAnimator` 消融隐藏）。
    - `UnitOwnBuff.lua` / `UnitOwnSkill.lua` 维护特效生命周期与冻结暂停；`UnitVocal.lua` 按伤害占比/暴击/克制分级播报受击语音（3s 防刷屏冷却）并联动 `DlgUIMsgBoxs` 字幕与口型。
- **弹道（`object/Bullet.lua`）**：基于对象池复用，支持匀速直线（`Track == "None"`，`dist <= 0.3` 引爆）与抛物线（`Track == "Parabola"`，`Vector3.Slerp` 插值），起止点按骨骼 `TargetSlot` 计算。
- **Timeline 与 Live（`timeline/`）**：
    - `TimeLineUtility.lua` 缓存 `TimeLineBase`，通过 `ReferenceRoot:SetDynamicName("Model/Actor " .. i, GUID)` + `SceneTimelineRebinder:Rebind()` 动态绑定角色，并按 `enter`/`exit`
      配置表统一控制场景、灯光、相机、武器、IK 与体型缩放（`SCL_Normal`/`SCL_LoLi`）。
    - `LiveUtility.lua` 以 `DirectorUpdateMode.Manual` 驱动 `IsLive == 1` 的 Timeline，通过 `PlayWithLipSync` 同步舞步/口型/音乐，并支持 `MuteLyricTrack` 切换歌词轨显隐。
- **飘字、相机、预热与掉落**：
    - `FloatTipUtil.lua` 预建 19 种飘字对象池（1.1s 回收），以位掩码组合 `dot/phy/mag/mix/cri/strong/weak/shieldbreak` 映射预制体。
    - `CameraUtility.lua` 调度 `[Predeploy]/CameraGrp/` 下 `CM Monster`/`CM Boss`/`CM PVP`/`CM Damage *`/`CM Skill *` 虚拟相机，近战动态更新 `TargetGroup`，震屏由 `ImpluseSource` 触发。
    - `PrewarmUtility.lua` 在 `Cache()` 预加载 80+ 通用图集与角色/技能/Buff 图标存入 `Sprites`（注：`BattleConfig.FxCache`/`FxPrewarm` 为空桩，粒子未实际预热）。
    - `DropGroupTool.lua` 处理鞭尸掉落：触发特效 `93003`、记录 `GP.DropGroupList` 随结算上报，并将光球从 3D 坐标投影到 UI `DOMove` 飞入右上角计数器。

---

## 技能预览器与战斗 UI 协作

- **技能预览器（`skillviewer/`）**：`SkillViewer`（全局 `SV`，由 `SceneSkillViewer` 初始化）复用 `TimeLineUtility` 与 `UnitVocal`，构造时临时劫持 `BattleConfig.FxAlloc`/`TimeScale` 脱离
  `GP` 依赖；`Npc`（继承 `UnitActor`）与 `NpcSkill` 支持即时加载角色/Boss Timeline 并在正前方 `Z+6` 模拟受击特效。`SimulateFight.lua` 为内置战局 JSON 的纯逻辑无头压测脚本。
- **战斗 UI（`ui/page/pagefight/`）**：
    - `PageFight.lua` 统一管理 20+ 子面板（`DlgTable`）、Spine 动画池与返回键路由；
    - `DlgUIOperator` 承载 `CellRoleIcon`（头像/血条/选球）、`CellSlotIcon`（4 槽位合奏轮盘）、`CellCardIcon`（3 张手牌），根据 `GameChageStage` 切换交互态并向逻辑层派发操作；
    - `DlgUIBattleInfo` 显示回合/波次、全队 MP/护盾条、敌方血条与怒气刻度（`DlgUIEnemyInfo`/`DlgUIEnemyBossInfo`）、自动/跳过/倍速/鞭尸计数；`DlgHeadTip` 预建 18 个 3D 锚点挂接锁定圈、Buff
      UI 与飘字；
    - `DlgUIAuto` 专供 Boss 战一键隐藏 UI 并开启 Live 歌词赏析。

## 引用

- `assets/lua/luajit64-decompile/gameperform/GamePerform.lua`、`GameMessage.lua`、`stagemsgs/`、`object/unit/UnitActor.lua`、`timeline/TimeLineUtility.lua`
- [battle-logic.md](battle-logic.md)：上游确定性逻辑核与事件源
- [character-model.md](character-model.md)、[rendering.md](rendering.md)、[audio-system.md](audio-system.md)：模型、后处理与 Wwise 音频底座
