# 角色属性与战力计算

> 本文基于 `assets/lua/luajit64-decompile/databuilder/`（全部 16 脚本）、`gamelogic/util/AttributeUtil.lua`、`info/`（`AttributeAgent.lua`、`InfoRole.lua`、`InfoRoleCard.lua`）及
> `MasterData` `Config` 表核实整理。

## 概要

本作存在两条并行的角色属性装配管线，最终均向 [battle-logic.md](battle-logic.md) 输出同构的 11 维 `_unitData.attributes`：

1. **服务端校验管线（`databuilder/`）**：面向服务端无头重跑（`RunGame:ServerRun`），由 `BuilderMgr:BuildGameData` 从原始 Protobuf 装配角色、卡牌、装备、天赋、时装、羁绊与公会技能；客户端 UI
   与进战不直接调用该目录。
2. **客户端管线（`info/` + `FightDatas.lua`）**：以 `AttributeAgent` 为载体，串联 `InfoRole`、`InfoRoleCard`、`InfoAvatar`、`InfoTalent`、`TeamSystemAgent` 同时驱动 UI 面板显示与客户端进战快照。

```mermaid
flowchart LR
    PB["Protobuf 养成数据"] --> BM["BuilderMgr:BuildGameData"]
    BM --> RB["RoleBuilder<br/>基础 / 装备+时装+共鸣 / 天赋"]
    BM --> CB["CardBuilder<br/>限级 / 星级 / 开花 / 技能"]
    BM --> SB["CardBuilder (助战卡 × 5%)"]
    RB --> MERGE["GetAttribute() & GetBattleSkill()"]
    CB --> MERGE
    SB --> MERGE
    MERGE --> CP["CombatPowerMgr (战力)"]
    MERGE --> UNIT["Unit:SetPlayerData() → 战斗内 ModifyValue"]
```

---

## 属性体系与合成公式

### 11 维属性枚举（`Attribute.lua` & `AttributeAgent.lua`）

| 索引 | 英文键         | 显示名 / 战斗内名           | `AttributeAgent` ID | 类型      | 取整规则 (`ExchangeAttrValue`)    |
|-----:|----------------|-----------------------------|--------------------:|-----------|-----------------------------------|
|    1 | `Stamina`      | HP / 体能                   |                1000 | `Abs (1)` | `math.floor(v + 0.5)`（四舍五入） |
|    2 | `Defend`       | 防御 / 抵御                 |                1001 | `Abs (1)` | `math.floor(v + 0.5)`             |
|    3 | `Song`         | 物理 / 律能                 |                1002 | `Abs (1)` | `math.floor(v + 0.5)`             |
|    4 | `Will`         | 魔法 / 辉能                 |                1003 | `Abs (1)` | `math.floor(v + 0.5)`             |
|    5 | `Speed`        | 速度 / 速度                 |                1004 | `Abs (1)` | `math.floor(v + 0.5)`             |
|    6 | `Hit`          | 命中 / 命中率               |                1005 | `Per (2)` | 保留浮点                          |
|    7 | `Duck`         | 回避 / 闪避                 |                1006 | `Per (2)` | 保留浮点                          |
|    8 | `Crit`         | 会心率 / 暴击率             |                1007 | `Per (2)` | 保留浮点                          |
|    9 | `Bruise`       | 会心ダメージ / 暴击效果     |                1008 | `Per (2)` | 保留浮点                          |
|   10 | `CritResist`   | 会心抵抗率 / 暴击抵抗       |                1009 | `Per (2)` | 保留浮点                          |
|   11 | `BruiseDamage` | 会心ダメージ軽減 / 暴击减伤 |                1010 | `Per (2)` | 保留浮点                          |

### 乘加合成模型

- **`databuilder/`（单层乘加，`BuilderMgr.lua:19-44`）**：
  $$\text{Attr}[k] = \text{Ex}\Big(\text{Abs}[k] \times (1 + \text{Per}[k]) + \text{Extra}[k]\Big)$$
    - `Abs[k]` = 角色基础 + 装备区（含时装与卷轴共鸣） + 天赋属性 + 主卡属性（各项先经 `Ex` 取整）；
    - `Per[k]` = 角色系统被动技能节点之和；
    - `Extra[k]` = $\text{Ex}(\text{助战卡}[k] \times 5\%)$（`Config.JoinAttCombat = {5, 8, 10}` 取第 1 项）。
- **客户端 `AttributeAgent`（三层嵌套乘加，`AttributeAgent.lua:277-293`）**：
  $$\text{Total} = \Big(\big((\text{Base} + \text{BaseAdd}) \times (1 + M_1) + A_1\big) \times (1 + M_2) + A_2\Big) \times (1 + M_3) + A_3$$
  其中 L1 为角色被动技能 + BP 时装，L2 为前 4 维减益与助战卡 5%，L3 为战前激活 Buff。

### 进战属性映射（`Unit:SetPlayerData`）

- `最大生命 = ceil(Stamina * HealthToHPRatio(1.0) * (pvp ~= NONE ? PvPDefense(2.67) : 1))`
- `防御 = Defend`；`最大护盾 = 防御 * MaxShieldRatio(2.2)`；`护盾 = 防御 * IniShieldRatio(2.2)`
- `物理攻击 = Song * WillToAttackRatio(1.0)`；`魔法攻击 = Will * SongToAttackRatio(1.0)`
- 其余 7 维直接透传。

### 怪物属性公式（`AttributeUtil.lua`）

- **常规关卡怪**：直接读 `BattleStage[stageId].Attribute[idx]`。
- **召唤怪 / 按级生成怪（`GetMonsterAttri_`）**：取 $a=0.72, b=0.23, c=0.05$，基准规模与高阶成长因子为：
  $$S = \max(145.24\,lv + 573.9,\; 262.4\,lv - 7888.5,\; 402.92\,lv - 31591)$$
  $$G(lv) = \max(0.001(lv-150)+1, 1) \cdot \sqrt{\frac{\max(1.4,\; 1.4 + \frac{lv-100}{750})}{1.4}} \cdot \left(1 + \min\left(\frac{0.01\,lv}{25}, 0.2\right)\right)$$
    - **Boss（`Boss == 1`）**：$DEF_m = 1.2 c S$；$HPR_m = \min(1.2lv+18, 0.6lv+30, 0.01lv+38, 42) \cdot G(lv) \cdot 1.25$；$ATKR_m = \max(3.3 - 0.002lv, 2.9)$；$ATK_m = (aS/ATKR_m + cS)
      \cdot G(lv) \cdot \max(1.2 - 0.0008lv, 1)$。
    - **普通怪**：$DEF_m = 1.1 c S$；$HPR_m = \min(0.35lv+2, 0.08lv+3.3, 0.005lv+4, 6) \cdot G(lv) \cdot 1.25$；$ATKR_m = \max(3.3 - 0.0016lv, 3)$；$ATK_m = (aS/ATKR_m + cS) \cdot G
      (lv)$。
    - 最终 $\text{def} = DEF_m \cdot \text{DefAdd}$，$\text{maxHp} = \lceil 1.2(bS - DEF_m) \cdot HPR_m \cdot \text{HpAdd} \rceil$，$\text{phy/magAtk} = ATK_m \cdot
      \text{Phy/MagAtkAdd}$。

---

## 各养成维度加成来源

| 维度                   | 模块                            | 数据表 / 常量                                                                 | 计算逻辑                                                                                                                                                                                                                    |
|------------------------|---------------------------------|-------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **经验与等级**         | `LevelMgr`                      | `LevelConfig`、`FavorLevel`                                                   | 线性扫描累计经验表，遇首个大于当前经验的条目停止                                                                                                                                                                            |
| **卡牌等级/星级/开花** | `CardBuilder`                   | `CharacterCard`、`RoleCardLevelLimit`、`StarCardLevel`、`FlowerNum={3,4,5,6}` | 前 4 维：$\max_{j=1..6}(\text{LevelRatio}_j \cdot lv + \text{LevelConstant}_j) \times \text{StarAddLevelAttr}[star+1] + \text{StarAttribute}[star+1]$；`StarTalent[k]` 需 `star >= k-1`；开花按 `FlowerAtr[petal]/100` 乘算 |
| **装备强化/升品/附魔** | `EquipmentBuilder`              | `Equipment*`、`EquipmentUnlock={1,1,1,1,15,20}`                               | 按好感度解锁 6 槽；强化与升品逐项四舍五入后相加；附魔 `param=1` 为 Abs、`param=2` 为 Per（`/1000`）、`param=3` 为百分比项 Abs（`/1000`）                                                                                    |
| **卷轴共鸣与时装**     | `RoleBuilder`、`AvatarBuilder`  | `ScrollSetData`、`AvatarData`                                                 | 6 槽同类型卷轴达 `Number` 激活 Buff（系统技进装备区 Per，战斗技进技能表）；`databuilder` 将 `SkinAttList` 混入装备区 Abs                                                                                                    |
| **天赋树与技能**       | `TalentBuilder`、`SkillBuilder` | `SkillNode`、`AllSkills`                                                      | `RewardType==attri(1)` 累加至 `talentAttrs`；技能节点按 `system(2)`（进全局 Per）与 `battle(1)`（进战斗技）分流                                                                                                             |
| **羁绊与好感度**       | `BondageMgr`                    | `CharacterTeam`、`FavorLevel`                                                 | 好感度不直接加面板（控制装备槽解锁与 Cost 折扣）；同队上阵人数满足 `ActivatedRole[k]` 激活羁绊战斗技写入队伍技能列表                                                                                                        |

---

## 战力评分公式（`CombatPowerMgr.lua` & `InfoRoleCard.lua`）

`MasterData` `Config` 权重常量：`FightValueHPRatio = 1`、`FightValueDefRatio = 3`、`FightValueAtkRatio = 4`、`FightValueSkillAddPer = {0.2, 0.4, 0.6}`（对应主动技 1/2/3 级）。**仅前 4
维参与战力计算**（速度、命中、回避、暴击系均不计入）：

- **单槽位（角色+主卡+助战卡） / 单卡战力**：
  $$\text{CP} = \left\lceil \Big(\text{Stamina} \times 1 + \text{Defend} \times 3 + (\text{Song} + \text{Will}) \times 4\Big) \times (1 + k) \right\rceil$$
  其中 $k = \text{FightValueSkillAddPer}[\text{clamp}(\text{activeSkillLv}, 1, 3)] \in \{0.2, 0.4, 0.6\}$（无主动技时 $k=0$）。
- **纯属性战力**（`GetFightValueByAtt`）：不含 $(1+k)$，采用四舍五入。
- **编队总战力**（`GetTeamCombatPower` / `GetTeamCP`）：各出战槽位 $\sum \text{CP}_{\text{slot}}$ 直接求和。

---

## 双管线实现差异与已知源码瑕疵

对比服务端 `databuilder/` 与客户端 `info/` 发现若干实现分歧（及 `databuilder/` 遗留缺陷）：

| 对比项                  | `databuilder/`（服务端校验）                                                                                                                                                                                                       | `info/`（客户端 UI / 进战）                                                                                |
|-------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------|
| **卡牌等级上限**        | 仅受 `RoleCardLevelLimit` 限制                                                                                                                                                                                                     | 取 `min(StarCardLevel[star+1], RoleCardLevelLimit)`                                                        |
| **开花 / 助战作用范围** | 均作用于全 11 维；`FlowerAtr2` 未使用                                                                                                                                                                                              | 仅作用于前 4 维；开花叠加 `FlowerAtr2` 固定值                                                              |
| **时装与被动解析**      | 时装仅读 `SkinAttList` 并混入装备区吃附魔百分比；`SkillBuilder` 直接将 `Argus` 原值写 Per（未 `/100`）                                                                                                                             | 时装区分武器时装/BP 时装并读 `SkinAttListPer/1000`；`InfoTalent` 区分 `Argus/100`（Mul）与 `Argus1`（Add） |
| **源码瑕疵**            | `CardBuilder.lua:142` 大小写误写 `eAllSkillType.System`（应为 `.system`）；`BuilderMgr.lua:191` 拼写 `satgeId` 致公会战 `hpRate` 恒为 1；`BuilderMgr.lua:435` `teamFetter` 字段名不匹配；`BondageMgr.lua:65-70` 引用未定义全局变量 | `InfoPVP.lua:352` 误用 `GetConfigArgFloat("FightValueSkillAddPer")`（返回 `1.0` 而非数组）                 |

## 引用

- `assets/lua/luajit64-decompile/databuilder/BuilderMgr.lua`、`Attribute.lua`、`CombatPowerMgr.lua`、`CardBuilder.lua`、`RoleBuilder.lua`
- `assets/lua/luajit64-decompile/info/AttributeAgent.lua`、`InfoRole.lua`、`InfoRoleCard.lua`
- [battle-logic.md](battle-logic.md)、[Cards.md](../data/Cards.md)、[Characters.md](../data/Characters.md)
