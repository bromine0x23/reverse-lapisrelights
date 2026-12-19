# 成就数据

> 数据来源：`assets/MasterData/master_data.sqlite3`（核心表 `TaskListData`、`TaskData`、`PVPAchievement`、`m_platform_achievement`）、`assets/MasterData/JP/master_data_lang.sqlite3`（`Language`），任务分类枚举核验自反编译脚本 `InfoTask.lua`。

## 概览与成就体系

游戏成就体系由 **游戏内成就任务**、**PVP 最高排名成就** 与 **Google Play 平台成就** 三部分构成：

```mermaid
flowchart LR
    ACH["成就体系"]
    ACH --> INGAME["游戏内成就<br>TaskListData (Type=7)<br>16 组 / 73 条"]
    ACH --> PVP["PVP 排名成就<br>PVPAchievement<br>6 档 / 合计 3,250 輝聖石"]
    ACH --> PLAT["平台成就<br>m_platform_achievement<br>32 条 (7 大维度)"]
    INGAME --> TD["TaskData (2,023 条任务主表)"]
```

| 体系 | 数据表 | 条目数 | 奖励总额 / 作用 |
| --- | --- | --- | --- |
| **游戏内成就** | `TaskListData (Type=7)` → `TaskData` | **73** 条（16 个成就链） | 合计 輝聖石×6,210、フロラ×3,044,000、6 组组合收集纪念道具 |
| **PVP 排名成就** | `PVPAchievement` | **6** 档（8000 名 → 第 1 名） | 历史最高排名突破奖励，拿满合计 **輝聖石×3,250** |
| **平台成就** | `m_platform_achievement` | **32** 条（7 类指标） | 映射至 Google Play Games 成就 Key（`CgkI-qChzbcFEAIQ*`），无游戏内道具奖励 |

> 区分说明：`TaskListData` 另有 `Type=1`（主线/常驻里程碑，38 组 418 条，覆盖主线普通/困难通关、等级、送礼、好友、卡牌稀有度与 25 角色好感度）、`Type=2/3`（日常/周常）、`Type=4`（限时课题）、`Type=6`（公会）、`Type=8`（战令）、`Type=9`（共斗）、`Type=10`（小课堂）、`Type=15`（时空）等；本文聚焦 `Type=7` 专属成就、PVP 成就与平台成就。

## 一、游戏内成就明细（`TaskListData.Type = 7`，73 条）

涵盖累计登录（`10`）、友情徽章（`11`）、フロラ消费（`12`）、6 大主线组合收集（`30~35`，不含 Ray）、輝聖石消费（`37`）、AR 体验（`38`）及 5 大公会幻境迷宫（`50, 80~83`）。其中累计登录 365/500 天因日服仅运营 322 天（2021-12-14 ~ 2022-10-31）在停运前无法达成。

| 组 ID | 任务 ID | 成就名 | 条件类型 (`Type`) | 达成条件 | 奖励 |
| --- | --- | --- | --- | --- | --- |
| `10` | `10080001` | 継続は力・1 | `TotalLogin` | 合計で1日ログインする | 輝聖石×10、フロラ×2,000 |
| `10` | `10080002` | 継続は力・2 | `TotalLogin` | 合計で3日ログインする | 輝聖石×30、フロラ×5,000 |
| `10` | `10080003` | 継続は力・3 | `TotalLogin` | 合計で7日ログインする | 輝聖石×50、フロラ×10,000 |
| `10` | `10080004` | 継続は力・4 | `TotalLogin` | 合計で15日ログインする | 輝聖石×100、フロラ×20,000 |
| `10` | `10080005` | 継続は力・5 | `TotalLogin` | 合計で30日ログインする | 輝聖石×150、フロラ×50,000 |
| `10` | `10080006` | 継続は力・6 | `TotalLogin` | 合計で66日ログインする | 輝聖石×200、フロラ×80,000 |
| `10` | `10080007` | 継続は力・7 | `TotalLogin` | 合計で100日ログインする | 輝聖石×250、フロラ×100,000 |
| `10` | `10080008` | 継続は力・8 | `TotalLogin` | 合計で180日ログインする | 輝聖石×300、フロラ×150,000 |
| `10` | `10080009` | 継続は力・9 | `TotalLogin` | 合計で365日ログインする | 輝聖石×400、フロラ×200,000 |
| `10` | `10080010` | 継続は力・10 | `TotalLogin` | 合計で500日ログインする | 輝聖石×500、フロラ×300,000 |
| `11` | `10050001` | フレンドシップ・1 | `FriendCoinGet` | 友情バッジを10枚獲得する | フロラ×10,000 |
| `11` | `10050002` | フレンドシップ・2 | `FriendCoinGet` | 友情バッジを20枚獲得する | フロラ×10,000 |
| `11` | `10050003` | フレンドシップ・3 | `FriendCoinGet` | 友情バッジを50枚獲得する | フロラ×10,000 |
| `11` | `10050004` | フレンドシップ・4 | `FriendCoinGet` | 友情バッジを100枚獲得する | フロラ×20,000 |
| `11` | `10050005` | フレンドシップ・5 | `FriendCoinGet` | 友情バッジを200枚獲得する | フロラ×20,000 |
| `11` | `10050006` | フレンドシップ・6 | `FriendCoinGet` | 友情バッジを500枚獲得する | フロラ×20,000 |
| `11` | `10050007` | フレンドシップ・7 | `FriendCoinGet` | 友情バッジを1,000枚獲得する | フロラ×50,000 |
| `11` | `10050008` | フレンドシップ・8 | `FriendCoinGet` | 友情バッジを2,000枚獲得する | フロラ×50,000 |
| `11` | `10050009` | フレンドシップ・9 | `FriendCoinGet` | 友情バッジを5,000枚獲得する | フロラ×50,000 |
| `12` | `10050101` | フロラは大事・1 | `SpecificItemCostNum` | 10,000フロラを消費する | フロラ×2,000 |
| `12` | `10050102` | フロラは大事・2 | `SpecificItemCostNum` | 20,000フロラを消費する | フロラ×5,000 |
| `12` | `10050103` | フロラは大事・3 | `SpecificItemCostNum` | 50,000フロラを消費する | フロラ×10,000 |
| `12` | `10050104` | フロラは大事・4 | `SpecificItemCostNum` | 100,000フロラを消費する | フロラ×20,000 |
| `12` | `10050105` | フロラは大事・5 | `SpecificItemCostNum` | 200,000フロラを消費する | フロラ×50,000 |
| `12` | `10050106` | フロラは大事・6 | `SpecificItemCostNum` | 500,000フロラを消費する | フロラ×100,000 |
| `12` | `10050107` | フロラは大事・7 | `SpecificItemCostNum` | 1,000,000フロラを消費する | フロラ×200,000 |
| `12` | `10050108` | フロラは大事・8 | `SpecificItemCostNum` | 2,000,000フロラを消費する | フロラ×500,000 |
| `12` | `10050109` | フロラは大事・9 | `SpecificItemCostNum` | 5,000,000フロラを消費する | フロラ×500,000 |
| `12` | `10050110` | フロラは大事・10 | `SpecificItemCostNum` | 10,000,000フロラを消費する | フロラ×500,000 |
| `30` | `10040026` | LiGHTs参上！ | `SpecificRoleCollect` | LiGHTs全員と知り合う | 輝聖石×30、LiGHTs×1 |
| `31` | `10040027` | supernova参上！ | `SpecificRoleCollect` | supernova全員と知り合う | 輝聖石×30、supernova×1 |
| `32` | `10040028` | IV KLORE参上！ | `SpecificRoleCollect` | IV KLORE全員と知り合う | 輝聖石×30、IV KLORE×1 |
| `33` | `10040029` | この花は乙女参上！ | `SpecificRoleCollect` | この花は乙女全員と知り合う | 輝聖石×30、この花は乙女×1 |
| `34` | `10040030` | Sadistic★Candy参上！ | `SpecificRoleCollect` | Sadistic★Candy全員と知り合う | 輝聖石×30、Sadistic★Candy×1 |
| `35` | `10040031` | シュガーポケッツ参上！ | `SpecificRoleCollect` | シュガーポケッツ全員と知り合う | 輝聖石×30、シュガーポケッツ×1 |
| `37` | `10050201` | 特別クラス運営・1 | `SpecificItemCostNum` | 輝聖石を100個消費 | 輝聖石×30 |
| `37` | `10050202` | 特別クラス運営・2 | `SpecificItemCostNum` | 輝聖石を200個消費 | 輝聖石×50 |
| `37` | `10050203` | 特別クラス運営・3 | `SpecificItemCostNum` | 輝聖石を500個消費 | 輝聖石×50 |
| `37` | `10050204` | 特別クラス運営・4 | `SpecificItemCostNum` | 輝聖石を1,000個消費 | 輝聖石×100 |
| `37` | `10050205` | 特別クラス運営・5 | `SpecificItemCostNum` | 輝聖石を2,000個消費 | 輝聖石×100 |
| `37` | `10050206` | 特別クラス運営・6 | `SpecificItemCostNum` | 輝聖石を5,000個消費 | 輝聖石×100 |
| `37` | `10050207` | 特別クラス運営・7 | `SpecificItemCostNum` | 輝聖石を10,000個消費 | 輝聖石×200 |
| `37` | `10050208` | 特別クラス運営・8 | `SpecificItemCostNum` | 輝聖石を20,000個消費 | 輝聖石×200 |
| `37` | `10050209` | 特別クラス運営・9 | `SpecificItemCostNum` | 輝聖石を50,000個消費 | 輝聖石×200 |
| `37` | `10050210` | 特別クラス運営・10 | `SpecificItemCostNum` | 輝聖石を100,000個消費 | 輝聖石×500 |
| `37` | `10050211` | 特別クラス運営・11 | `SpecificItemCostNum` | 輝聖石を200,000個消費 | 輝聖石×500 |
| `37` | `10050212` | 特別クラス運営・12 | `SpecificItemCostNum` | 輝聖石を500,000個消費 | 輝聖石×500 |
| `38` | `10030010` | まるで魔法みたい | `ARNum` | ARモードを1回使う | 輝聖石×10 |
| `50` | `10090001` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 星の迷宮難易度1のクエストをクリア | 輝聖石×50 |
| `50` | `10090002` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 星の迷宮難易度2のクエストをクリア | 輝聖石×50 |
| `50` | `10090003` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 星の迷宮難易度3のクエストをクリア | 輝聖石×50 |
| `50` | `10090004` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 星の迷宮難易度4のクエストをクリア | 輝聖石×50 |
| `50` | `10090005` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 星の迷宮難易度5のクエストをクリア | 輝聖石×100 |
| `80` | `10090006` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 狭間の迷宮難易度1のクエストをクリア | 輝聖石×50 |
| `80` | `10090007` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 狭間の迷宮難易度2のクエストをクリア | 輝聖石×50 |
| `80` | `10090008` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 狭間の迷宮難易度3のクエストをクリア | 輝聖石×50 |
| `80` | `10090009` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 狭間の迷宮難易度4のクエストをクリア | 輝聖石×50 |
| `80` | `10090010` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 狭間の迷宮難易度5のクエストをクリア | 輝聖石×100 |
| `81` | `10090011` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | ガラスの迷宮難易度1のクエストをクリア | 輝聖石×50 |
| `81` | `10090012` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | ガラスの迷宮難易度2のクエストをクリア | 輝聖石×50 |
| `81` | `10090013` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | ガラスの迷宮難易度3のクエストをクリア | 輝聖石×50 |
| `81` | `10090014` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | ガラスの迷宮難易度4のクエストをクリア | 輝聖石×50 |
| `81` | `10090015` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | ガラスの迷宮難易度5のクエストをクリア | 輝聖石×100 |
| `82` | `10090016` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 謎の迷宮難易度1のクエストをクリア | 輝聖石×50 |
| `82` | `10090017` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 謎の迷宮難易度2のクエストをクリア | 輝聖石×50 |
| `82` | `10090018` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 謎の迷宮難易度3のクエストをクリア | 輝聖石×50 |
| `82` | `10090019` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 謎の迷宮難易度4のクエストをクリア | 輝聖石×50 |
| `82` | `10090020` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 謎の迷宮難易度5のクエストをクリア | 輝聖石×100 |
| `83` | `10090021` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 霧の迷宮難易度1のクエストをクリア | 輝聖石×50 |
| `83` | `10090022` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 霧の迷宮難易度2のクエストをクリア | 輝聖石×50 |
| `83` | `10090023` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 霧の迷宮難易度3のクエストをクリア | 輝聖石×50 |
| `83` | `10090024` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 霧の迷宮難易度4のクエストをクリア | 輝聖石×50 |
| `83` | `10090025` | 幻境挑戦 | `ClubMirrorPassStageDifficult` | 霧の迷宮難易度5のクエストをクリア | 輝聖石×100 |

## 二、PVP 历史最高排名成就（`PVPAchievement`，6 档）

玩家首次刷新 PVP 历史最高排名时，按所跨区间的步长（`Number`）累计发放輝聖石：

| ID | 排名区间 | 计奖步长 | 单次奖励 | 区间满额奖励 |
| --- | --- | --- | --- | --- |
| `1` | 第 1 ~ 10 名 | 每提升 1 名 | 輝聖石×100 | 輝聖石×1,000 |
| `2` | 第 11 ~ 100 名 | 每提升 1 名 | 輝聖石×10 | 輝聖石×900 |
| `3` | 第 101 ~ 400 名 | 每提升 1 名 | 輝聖石×2 | 輝聖石×600 |
| `4` | 第 401 ~ 1,000 名 | 每提升 2 名 | 輝聖石×1 | 輝聖石×300 |
| `5` | 第 1,001 ~ 3,000 名 | 每提升 10 名 | 輝聖石×1 | 輝聖石×200 |
| `6` | 第 3,001 ~ 8,000 名 | 每提升 20 名 | 輝聖石×1 | 輝聖石×250 |

## 三、Google Play 平台成就（`m_platform_achievement`，32 条）

| ID | 平台成就 Key | 统计维度 (`category`) | 目标值 (`score`) | 备注 |
| --- | --- | --- | --- | --- |
| `1` | `CgkI-qChzbcFEAIQJQ` | `count_login` (累计登录天数) | 3 | - |
| `2` | `CgkI-qChzbcFEAIQAQ` | `count_login` (累计登录天数) | 10 | - |
| `3` | `CgkI-qChzbcFEAIQAg` | `count_login` (累计登录天数) | 50 | - |
| `4` | `CgkI-qChzbcFEAIQAw` | `count_login` (累计登录天数) | 100 | - |
| `5` | `CgkI-qChzbcFEAIQBA` | `count_login` (累计登录天数) | 283 | 283 天里程碑 |
| `6` | `CgkI-qChzbcFEAIQBQ` | `cleared_main_chapter` (主线关卡首通) | 关卡 `10107`（Your Lights） | - |
| `7` | `CgkI-qChzbcFEAIQBg` | `cleared_main_chapter` (主线关卡首通) | 关卡 `10521`（オルケストラ） | - |
| `8` | `CgkI-qChzbcFEAIQBw` | `cleared_main_chapter` (主线关卡首通) | 关卡 `11021`（ひっきーだけど・2） | - |
| `9` | `CgkI-qChzbcFEAIQCA` | `cleared_main_chapter` (主线关卡首通) | 关卡 `11520`（悲しみは突然に） | - |
| `10` | `CgkI-qChzbcFEAIQCQ` | `cleared_main_chapter` (主线关卡首通) | 关卡 `12018`（歌声は煌びやかに） | - |
| `11` | `CgkI-qChzbcFEAIQCg` | `count_pvp_win` (PVP 累计胜场) | 5 | - |
| `12` | `CgkI-qChzbcFEAIQCw` | `count_pvp_win` (PVP 累计胜场) | 20 | - |
| `13` | `CgkI-qChzbcFEAIQDA` | `count_pvp_win` (PVP 累计胜场) | 50 | - |
| `14` | `CgkI-qChzbcFEAIQDQ` | `count_pvp_win` (PVP 累计胜场) | 100 | - |
| `15` | `CgkI-qChzbcFEAIQDg` | `count_roles` (解锁角色数) | 6 | - |
| `16` | `CgkI-qChzbcFEAIQDw` | `count_roles` (解锁角色数) | 10 | - |
| `17` | `CgkI-qChzbcFEAIQEA` | `count_roles` (解锁角色数) | 15 | - |
| `18` | `CgkI-qChzbcFEAIQEQ` | `count_roles` (解锁角色数) | 20 | - |
| `19` | `CgkI-qChzbcFEAIQEg` | `count_roles` (解锁角色数) | 25 | - |
| `20` | `CgkI-qChzbcFEAIQEw` | `count_ur` (拥有 UR 卡牌数) | 5 | - |
| `21` | `CgkI-qChzbcFEAIQFA` | `count_ur` (拥有 UR 卡牌数) | 10 | - |
| `22` | `CgkI-qChzbcFEAIQFQ` | `count_ur` (拥有 UR 卡牌数) | 20 | - |
| `23` | `CgkI-qChzbcFEAIQFg` | `count_ur` (拥有 UR 卡牌数) | 30 | - |
| `24` | `CgkI-qChzbcFEAIQFw` | `count_ur` (拥有 UR 卡牌数) | 50 | 全服实装 UR 仅 37 张，停运前不可达成 |
| `25` | `CgkI-qChzbcFEAIQGA` | `count_card_flowers` (卡牌累计开花次数) | 1 | - |
| `26` | `CgkI-qChzbcFEAIQGQ` | `count_card_flowers` (卡牌累计开花次数) | 5 | - |
| `27` | `CgkI-qChzbcFEAIQGg` | `count_card_flowers` (卡牌累计开花次数) | 10 | - |
| `28` | `CgkI-qChzbcFEAIQGw` | `count_card_flowers` (卡牌累计开花次数) | 20 | - |
| `29` | `CgkI-qChzbcFEAIQHA` | `count_card_flowers` (卡牌累计开花次数) | 30 | - |
| `30` | `CgkI-qChzbcFEAIQHQ` | `cleared_boss_lives` (特定关卡 / Boss Live 通关) | 关卡 `10107`（Your Lights） | - |
| `31` | `CgkI-qChzbcFEAIQHg` | `cleared_boss_lives` (特定关卡 / Boss Live 通关) | 关卡 `10919`（Butterfly） | - |
| `32` | `CgkI-qChzbcFEAIQHw` | `cleared_boss_lives` (特定关卡 / Boss Live 通关) | 关卡 `69111`（knockin' on baby） | - |
