# 战斗逻辑内核

> 本文基于 `assets/lua/luajit64-decompile/gamelogic/`（`fight/` 39 脚本、`util/` 14 脚本及根入口脚本）静态分析整理。

## 概要

本作采用**客户端本地确定性结算 + 服务端无头重跑校验**架构：`gamelogic/` 为客户端（LuaJIT）与服务端（Skynet）共用的纯 Lua 战斗核，不依赖 Unity 引擎接口。

- **双端配置切换**：`ConfigTable.lua` 通过全局标志 `_G_LAPIS_SERVER` 区分运行环境——服务端经 `skynet/sharetable` 读取静态表，客户端通过 `require("luaData/...")` 从 MasterData 延迟加载。
- **事件驱动解耦**：`GameLogic:Fire(event, ...)` 将全部状态变更同步写入 `GameRecord` 并经 `Event.Instance` 派发，客户端由表现层 [battle-perform.md](battle-perform.md)
  异步消费，服务端则直接跳过表现层产出权威结算包。

| 入口文件                  | 关键函数                                          | 用途                                                                                                                                 |
|---------------------------|---------------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------|
| `RunGame.lua`             | `Run(vParam)` / `RunByJson(json)`                 | 客户端实战：初始化 `InfoBattleStage`、`GameBaseData`、`JobCheckingHelp`，装配 `GamePerform` 与 `GameLogic` 后启动                    |
| `RunGame.lua`             | `ServerRun(vParam)` / `ServerRunJson(json)`       | 服务端校验：强制 `PlayMode.Replay`，用服务端保存的 `battleSeeds[0..1]` 覆写随机种子重跑战斗，返回 `GetServerRet()` / `GetResponse()` |
| `RunGame.lua` / `Run.lua` | `TestRun` / `RunAllStage`                         | 无表现层自动跑图与回归测试脚手架                                                                                                     |
| `fight/FightDatas.lua`    | `FightDataUtil.GetStartData`                      | 组装初始快照（关卡、波次、模式、双随机种子、双方角色属性/技能、羁绊与公会技能）                                                      |
| `fight/GameLogic.lua`     | `Start` / `MarkGameOver` / `GameOver` / `BuyLive` | 战斗主控容器，持有 `Record`、`RunTime`、`UnitMgr`、`CMD`、`OperatorRecord`、`Result`、`ServerRet` 及对象池                           |

### 确定性随机数（`MTRandom.lua` & `RandomUtil.lua`）

纯 Lua 实现标准 32 位 MT19937（`N=624, M=397, MATRIX_A=0x9908B0DF`，全软件 32 位运算确保 Android LuaJIT 与服务端 Skynet 结果逐位一致）。`RandomUtil.Init(seed1, seed2)` 维护两条独立随机流：

1. **`MTRandom`（`randomSeed`）**：驱动全部战斗逻辑随机（暴击、闪避、抽球权重、抽牌、随机目标、Buff 概率与掉落触发判定）；`Random0_1()` 精度为 `0.01`（`random(0, 100) * 0.01`）。
2. **`MTRandom_Reward`（`randomSeedForReward`）**：专用于鞭尸额外掉落的分组权重抽取（`WeightHelper:GetIdx`），避免掉落随机污染战斗逻辑随机流。

---

## 核心对象模型（`fight/objectpool/`）

对象池 `GLObjectPool` 管理 `Unit`、`Damage`、`Skill`、`Buff` 4 类 `GLCacheableObject`（带侵入式链表指针 `__next` 与自增 `UID`）。

- **`ModifyValue`（`unit.bdl/ModifyValue.lua`）**：单位所有属性均为 `ModifyValue` 实例，实时计算 `Value = BaseValue * (1 + MulValue) + AddValue`。为防止内存修改，覆写元表 `__newindex` /
  `__index` 拦截 `BaseValue`，底层委托 C# [ObscuredUtils](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Utility/ObscuredUtils.cs)（ACTk `ObscuredDouble`）加解密存储。
- **`Unit`（`unit.bdl/Unit.lua`）**：
    - 玩家/PVP 单位由 `SetPlayerData` 将 11 维外部属性映射为战斗属性（详见 [character-attributes.md](character-attributes.md)）；
    - 常规怪物从 `BattleStage.Attribute` 读取，召唤怪经 `AttributeUtil.GetMonsterAttri_` 按级计算，额外维护 `等待回合` 与 `怒气`/`怒气阶段`；
    - `UnitSelector` 提供链式筛选（阵营/波次/存活/Buff 状态）与排序查询。
- **`Skill` & `SkillSelectTarget`**：每个技能按 `ActionKey` 实例化多个脚本（支持 `SkillScript` 函数表与 `SkillScript2` 状态类两种模式），内置 60+ 种目标选择策略。若配置
  `IsStackPower == 1`，手牌激活期间同阵营每次黄球行动使 `YellowBallStack` 叠加（上限 **5** 层），施法或死亡清牌时消耗归零。
- **`Buff` & `BuffPriority`**：
    - 叠加/覆盖：`MaxStack > 0` 时同 `TypeOrder` 调用旧 Buff 的 `Recover()` 续期叠层；否则按 `Value` 更大或同值且 `Round` 更长顶替；另支持 `BuffRule2`（免疫互斥）、`Uniquely == 1`（唯一覆盖）、
      `BuffRule1`（驱散指定组）。
    - 回合结算顺序：`Unit:UpdateBuff()` 按 `BuffPriority` 升序排列后**倒序遍历**（数值越大越先执行）：`Hot_Clear_Buff(100)` > `Dot_Bleeding(99)` > `Dot_Bleeding_Stack(98)` >
      `Dot_Buff(97)` > `Hot_Heal(96)` > `Hot_Heal_Attri(95)` > `Hot_ForceMp(94)` > `Hot_AddShield(93)` > `Hot_Buff(92)` > `Hot_Mp_Buff(91)` > `Hot_Mp_Reduce_Buff(90)` >
      `Hot_Shield_Buff(89)` > `Self_Destruct(88)` > `Death_Is_Coming(87)` > 其余(`0`)。
    - 生命周期挂在**施法者阵营**的 `GameTeamInfo.CastBuffs` 中，在对应阵营行动阶段调用 `RefreshRound()` 递减剩余回合。

---

## 回合调度与状态机（`gameruntime/`）

`EnumFight.GameState` 共定义 14 个状态，核心主循环由 `GameRunTime.lua` 驱动：

```mermaid
flowchart TD
    INIT["INIT (1)"] --> READY["READY (2)<br/>创建 Wave1, 初始化牌库与 Session 球<br/>等待 PickCard 选 3 张初始手牌"]
    READY --> READY_END["READY_END (3)"]
    READY_END --> APPEAR["APPEAR_SKILL (14)<br/>我方被动/C位/羁绊/公会技 + 敌方登场技"]
    APPEAR --> NORMAL["NORMAL (4)<br/>CurRound+1, 补满 3 张手牌, 刷新已行动角色球<br/>双方 ActionStart, 玩家 UpdateBuff & CastBuff-1"]
    NORMAL --> WAIT["OPERATOR_WAIT (6)<br/>等待玩家出牌或选球"]
    WAIT -- " PlayerCard " --> CARD["PLAYER_CARD (12)<br/>扣全队 MP, 释放主动卡牌"]
    CARD -- " 双方存活 " --> WAIT
    WAIT -- " PlayerOperator (1~4 球) " --> SESSION["PLAYER_SESSION (7)<br/>DoSession 按队伍行动序号降序执行"]
    SESSION -- " 玩家队 (默认序号=2) " --> P_ACT["PlayerAction (相邻同色合奏分组)"]
    SESSION -- " 敌方队 (默认序号=1) " --> E_ACT["敌方 CastBuff-1 → EnemyAction"]
    P_ACT --> CHK{"CheckAlive / RefreshWave"}
    E_ACT --> CHK
    CHK -- " 敌方清波且未达 MaxWave " --> NEWWAVE["NEWWAVE (5)<br/>CurWave+1, 刷下一波怪"] --> APPEAR
    CHK -- " 双方存活且未超 MaxRound " --> NORMAL
    CHK -- " 任一方全灭或超 MaxRound " --> OVER["GAMEOVER (11)<br/>支持 BuyLive 复活重置回合"]
```

### 核心战斗资源与机制

- **全队共享资源（`GameTeamInfo.lua`）**：
    - **MP**：全队共享，上限 `50`，初始 `0`（PVP 取 `PVPMpDefault`）；手牌上限 `3`，主动卡牌消耗全队 MP。
    - **护盾**：全队共享，`最大护盾 = Σ(存活成员最大护盾)`，`初始护盾 = Σ(成员初始护盾)`。
- **Session 选球与合奏（`GameRoundData.lua` & `SessionCheckingUtil.lua`）**：
    - 球色分红（`attack=1`）、蓝（`force=2`）、黄（`recover=3`），权重表 `SessionWeight[1..6]` 中 `1..3` 为普通球、`4..6` 为强化球（`IsPower=true`，触发 `SpecialAction` 大招；普通红球触发
      `ThumpAction`，普通蓝/黄球触发 `AttackAction`），单角色采用**无放回权重抽取**。
    - 每回合最多选 `4` 球，**相邻同色球自动合并为一组**（`#group ∈ [1, 4]`）：
        - 组内按与首球远程/近战一致优先排序；
        - 回复全队 MP：`SessionBonusMP[#group] + (蓝球 ? MPSessionGetMP[#group] : 0)`；
        - 基础倍率乘 `ActionRate[sessionType] * SessionRatio[#group]`；多球合奏（`#group > 1`）每次连击额外 `pct += 0.05 * curCombo`。
- **敌方行动与怒气**：敌方基于 `等待回合`（`BaseAttackRound`）行动，回合末递减至 0 后重置并选定下一技能；受击积攒怒气 `rcAngry = ceil(minusHp / 最大生命 * 100 * AngryPerHP)`，跨过
  `StageOfAngry` 阈值时触发升阶 Buff。
- **普通战 vs Boss 战在内核层的差异**：两者共用同一状态机，仅在 3 处数值/AI 有差异：① 召唤怪成长系数（`AttributeUtil.GetMonsterAttri_`）；② `Boss == 1` 怒气升阶后强制锁定对应阶段技能
  `StageSkillId[stageLevel]`（普通怪权重随机）；③ 鞭尸掉落加成阈值（`FightConst.whippedBossAddPR` vs `whippedMonsterAddPR`）。演出差异位于表现层 [battle-perform.md](battle-perform.md)。

---

## 伤害、治疗、护盾与 Buff 结算公式

### 标准伤害（`Unit:StdDamage` & `Unit:DealDamage`）

1. **闪避**：若 `GL:Random() >= hitRate - target.闪避`，直接闪避（伤害为 0）。
2. **双抗基础伤害**：
   $$\text{damageTotal} = \max\Big(\text{damagePhy} \cdot \min(1 - \text{物抗}, 1) + \text{damageMag} \cdot \min(1 - \text{魔抗}, 1),\; 1\Big)$$
3. **暴击**：若 `criChance - target.暴击抵抗 > GL:Random()`，则 `criticalMul = max(criMul - target.暴击减伤, 1)`，否则为 `1`。
4. **破防、克制与增减伤**：
   $$\text{base} = \max\Big(\max\big(\text{damageTotal} - \text{armor} \cdot (1 - \text{breakArmor}),\; 1\big) \cdot \text{jobMul} \cdot \text{criticalMul} \cdot \max(1 - \text{减伤}, 0) \cdot \max(1 + \text{增伤}, 0),\; 1\Big)$$
   $$\text{minusHp} = \left\lceil \text{base} \cdot \text{addAtkMul} \cdot (1 + \text{pct}) + \text{finalVal} \right\rceil$$
   （`ceil` 前派发 `"单位-即将结算伤害"`，吸收盾类 Buff 在此直接抵扣 `finalMinusHp`。）
5. **玩家全队护盾与破盾**：
    - 若全队 `Shield <= 0`（破盾态），伤害放大：`minusHp = ceil(minusHp * NoShieldMul)`；
    - 若未无视护盾（`!IgnorShield`）：`minusShield = ceil(min(playerShield, minusHp * ShieldConsumeRatio))`，扣除全队护盾（归零则标记 `BreakShieldState.BREAKING(2)`），实际扣血
      `minusHp = minusHp - minusShield`。

### DoT 与治疗

- **DoT 伤害**（无视防御/护盾/暴击/闪避）：
  $$\text{dotDmg} = \left\lceil \text{dot} \cdot (1 - \text{dot抵抗}) \cdot \text{dotMul} \right\rceil$$
- **治疗（`Unit:HealHp`）**：经 `"单位-即将受到治疗"`（禁疗置 0、流血乘 `max((10 - Stack) * 0.1, 0)`、增疗乘 `1 + Value`）与 `"单位-即将治疗目标"` 修正后，回复
  `clamp(floor(addVal), 0, maxHp - curHp)`。

### 技能与 Buff 脚本体系（`fight/script/`）

- `SkillScript.lua` / `SkillScript2.lua` 实现物/魔/混合伤害、多段 `Mut`、多目标衰减 `TargetMul`、血量/Debuff/引爆层数/护盾转伤、吸血、变球、召唤（敌方上限 3）、复活、自爆与即死等效果。
- `BuffScript.lua` / `BuffScriptStatic.lua` 涵盖 120+ 种状态：控场（睡眠受击必暴 `criChance=1000000` 并惊醒）、蓄力打断（`Stake_Force_Attack`）、标记叠满转控、吸收/免疫/反弹盾、免死/复活（
  `No_Dead`/`Im_Back`）、单挑嘲讽（`Force_Target_Single`）、封卡、禁盾/禁疗与全队分摊（`Group_Tank`）。

---

## 操作录播与服务端校验

### 离散操作记录（`GameOperatorRecord.lua`）

纯回合事件驱动，不记录帧号，仅持久化 5 类离散输入（`EnumFight.OperatorType`）：

| 类型       | 值 | 记录内容                                                          |
|------------|---:|-------------------------------------------------------------------|
| `PickCard` |  1 | `CardIds`（开局选定的 3 张手牌 SkillId）                          |
| `Session`  |  2 | `OperatorData`（1~4 个选球索引）、`Target`（锁定目标 `UniqueId`） |
| `Card`     |  3 | `OperatorData`（`{uniqueId, skillId}`）、`Target`                 |
| `BuyLive`  |  4 | `BoutId`（复活续关局 ID）                                         |
| `CMD`      |  5 | `CMDStr`（调试命令；`GameCMD.lua` 注册 40+ 条指令）               |

### 校验闭环

1. **客户端上报**：结算时除轻量摘要 `battleLogsLite = {isWin, round, ceil(remainHp), playerDeadCount, selfDestructCount}` 外，将 `OperatorRecord` 编码为
   `battlelogs = json.encode(operators)` 随结算协议上送；本地 `Result:CheckInfo()` 另汇总全员 `SumDamage + SumDamageTake` 作为校验码。
2. **服务端权威重跑**：`RunGame:ServerRunJson` 用服务端记录的初始配置与 `battleSeeds[0..1]` 覆写随机种子，以 `PlayMode.Replay` 顺序弹出 `operators` 无头重跑整场战斗，最终由
   `ServerResult:P300_response()` 输出 `{isWin, values, whipNum, bloodCost, bloodTeam, killMonsters}` 核验并发奖。

## 引用

- `assets/lua/luajit64-decompile/gamelogic/fight/GameLogic.lua`、`gameruntime/GameRunTime.lua`、`objectpool/unit.bdl/Unit.lua`
- [battle-perform.md](battle-perform.md)：战斗表现层与阶段消息消费机制
- [character-attributes.md](character-attributes.md)：外部 11 维属性装配与战斗属性映射
- [Skills.md](../data/Skills.md)、[Enemies.md](../data/Enemies.md)：技能与怪物配置数据表
