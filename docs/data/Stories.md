# 剧情数据

> 数据来源：`assets/MasterData/master_data.sqlite3`（核心表 `ChapterGroupData`、`ChapterData`、`StageData`、`StoryAward`、`CallData`、`TopicData`、`CallTopicAward`、`TimelineData`、`VideoData`）、`assets/MasterData/JP/master_data_lang.sqlite3`（`Language`）及 `assets/SoundBanks/VOX_*`；枚举核验自反编译脚本 `InfoChapter.lua`。

## 概览与体量统计

游戏剧情由 **关卡内 AVG 剧本（`StageData.StoryPrefabPath`）**、**好感度电话（`CallData`）**、**短信对话（`TopicData`）** 与 **过场动画视频（`VideoData`）** 四部分构成：

| 剧情分类 | 数据表 / 类型 | 章节数 | 实际话数（去重） | 剧情资源路径模式 | 对应语音包目录（文件数） |
| --- | --- | --- | --- | --- | --- |
| **主线剧情** | `ChapterData (Type=1)` | 21 幕（10 组） | **107** | `Story/S0-0_Scene` ~ `S9-11_Scene` | `VOX_MAN` (176) |
| **组合剧情** | `ChapterData (Type=2)` | 13 章（全 7 组合） | **84**（6 团×12 + Ray 12） | `Story/<team>0101_Scene` ~ `0206_Scene` | `VOX_UNT` (159) |
| **角色个人剧情** | `ChapterData (Type=3)` | 25 章（全 25 名角色） | **125**（25×5） | `Story/char_...` | `VOX_CHR` (127) |
| **卡牌个人剧情** | `ChapterData (Type=5)` | 123 章（与卡牌 1:1） | **123**（已实装 97 / 未实装 26） | `Story/card_...` | `VOX_CRD` (194) |
| **活动剧情** | `ChapterData (Type=4)` | 11 章（7 套独立 + 4 复刻） | **33**（含未上线花嫁/泳装各 5 话） | `Story/<event>1-1_Scene` ~ `1-5_Scene` | `VOX_EVT` (142) |
| **电话剧情** | `CallData` | - | **97**（好感 75 + 主线 22） | `Story/phonecall_*_Scene` + `*_language` | `VOX_MTL` (77) |
| **短信剧情** | `TopicData` | - | **72**（好感 50 + 主线 22） | `Story/phonesms_*_Scene` + `*_language` | `VOX_MTS` (35) |
| **过场动画视频** | `VideoData` | - | **25**（均绑定主线关卡） | `Videos/Scenario/...`、`Videos/Optional/...` | 内嵌音轨 |

> 注：`StageData` 中共有 617 条非空 `StoryPrefabPath`，扣除 125 条战斗关占位符 `test1_Scene`（组合战斗关 85 条 + 素材副本 40 条）与 4 期复刻活动重复引用的 20 条后，共 **472** 条有效剧情节点（对应 **450** 个唯一剧本路径）。

## 数据结构与关联关系

```mermaid
erDiagram
    ChapterGroupData ||--o{ ChapterData : "Chapter"
    ChapterData ||--o{ StageData : "StageID"
    CharacterRole ||--o{ ChapterData : "Role (Type=3)"
    CharacterTeam ||--o{ ChapterData : "Team (Type=2)"
    CharacterCard ||--|| ChapterData : "Card (Type=5)"
    StageData }o--o| CallData : "StageID"
    StageData }o--o| TopicData : "StageID"
    StageData }o--o| VideoData : "UnlockStageId"
    CharacterRole ||--o{ CallData : "RoleId (FavorLv 10/30/50)"
    CharacterRole ||--o{ TopicData : "RoleId (FavorLv 20/40)"
```

- **章节类型枚举（`ChapterFromType`）**：`1=main`（主线）、`2=comb`（组合）、`3=role`（角色）、`4=activity`（活动）、`5=card`（卡牌）、`6=mainhard`（主线困难 20 幕，无新增剧情）、`101/104=tower/towerhard`、`102=bosslive`、`105=GVG/活动附加`、`119=timespace`。
- **奖励与演出表**：
  - `StoryAward`（549 条）：剧情节点与章节通关奖励池（主要为金币 `501`、辉圣石 `502` 等）。
  - `CallTopicAward`（269 条）：电话与短信剧情分支对话选项的完成奖励映射（按 `GroupId` 哈希索引）。
  - `TimelineData`（384 条）：3D 演出与战斗/Live 过场 Timeline 路径、跳过/倍速控制及 Wwise 音效绑定。

## 一、主线剧情（第一部：序幕 + 第 1~20 幕）

`ChapterGroupData (Type=1)` 将 21 幕划分为 10 个大章（`Type=2` 为对应的 9 组 20 幕困难模式 `201~220`，不含序幕），共计 **107 话** 纯剧情节点（`StageData.Type = 2`）：

| 章节 ID | 所属大章 | 幕次 | 章节标题 | 总关卡数 | 剧情话数 | 剧本资源范围 |
| --- | --- | --- | --- | --- | --- | --- |
| `100` | 序章 魔術師召喚 | 序幕 | 魔女が歌う世界 | 4 | 3 | `S0-0_Scene` ~ `S0-2_Scene` |
| `101` | 第1章 異世界のアイドル | 第1幕 | 校内案内 | 7 | 3 | `S1-1_Scene` ~ `S1-3_Scene` |
| `102` | 第1章 異世界のアイドル | 第2幕 | 魔女と魔獣 | 10 | 3 | `S1-4_Scene` ~ `S1-6_Scene` |
| `103` | 第1章 異世界のアイドル | 第3幕 | 彼女たちの理由 | 15 | 4 | `S1-7_Scene` ~ `S1-10_Scene` |
| `104` | 第2章 特別クラスの日常 | 第4幕 | 魔法薬パニック！ | 17 | 4 | `S2-1_Scene` ~ `S2-4_Scene` |
| `105` | 第2章 特別クラスの日常 | 第5幕 | 歌という名の魔法 | 21 | 6 | `S2-5_Scene` ~ `S2-10_Scene` |
| `106` | 第3章 私の初恋を捧ぐ | 第6幕 | ロックフェス | 20 | 5 | `S3-1_Scene` ~ `S3-5_Scene` |
| `107` | 第3章 私の初恋を捧ぐ | 第7幕 | 大和撫子の恋歌 | 21 | 6 | `S3-6_Scene` ~ `S3-11_Scene` |
| `108` | 第4章 渚のButterfly | 第8幕 | 海合宿開始！ | 20 | 5 | `S4-1_Scene` ~ `S4-5_Scene` |
| `109` | 第4章 渚のButterfly | 第9幕 | 繭を破る羽ばたき | 20 | 5 | `S4-6_Scene` ~ `S4-10_Scene` |
| `110` | 第5章 迷宮シャノワール | 第10幕 | 鏡の中の迷宮 | 21 | 6 | `S5-1_Scene` ~ `S5-6_Scene` |
| `111` | 第5章 迷宮シャノワール | 第11幕 | 心のドアを開けて | 19 | 4 | `S5-7_Scene` ~ `S5-10_Scene` |
| `112` | 第6章 Vivid Memory | 第12幕 | クラスサバイバル | 20 | 5 | `S6-1_Scene` ~ `S6-5_Scene` |
| `113` | 第6章 Vivid Memory | 第13幕 | 凶乱の魔女、再び | 20 | 5 | `S6-6_Scene` ~ `S6-10_Scene` |
| `114` | 第7章 Rising Stars | 第14幕 | 超新星に挑め！ | 20 | 5 | `S7-1_Scene` ~ `S7-5_Scene` |
| `115` | 第7章 Rising Stars | 第15幕 | 光の道標 | 20 | 5 | `S7-6_Scene` ~ `S7-10_Scene` |
| `116` | 第8章 禁じられた魔法 | 第16幕 | 災厄の魔獣 | 20 | 5 | `S8-1_Scene` ~ `S8-5_Scene` |
| `117` | 第8章 禁じられた魔法 | 第17幕 | 真実 | 20 | 5 | `S8-6_Scene` ~ `S8-10_Scene` |
| `118` | 第9章 あなたの光に | 第18幕 | 離れ離れの星たち | 20 | 5 | `S9-1_Scene` ~ `S9-5_Scene` |
| `119` | 第9章 あなたの光に | 第19幕 | きみだけの華 | 18 | 3 | `S9-6_Scene` ~ `S9-8_Scene` |
| `120` | 第9章 あなたの光に | 第20幕 | 世界を照らす歌 | 18 | 3 | `S9-9_Scene` ~ `S9-11_Scene` |

## 二、组合剧情（`ChapterData.Type = 2`）

前 6 个组合各含 2 章（每章 6 战斗关 + 6 剧情话 = 12 话），Ray 含 1 章（13 战斗关 + 12 剧情话），合计 **84 话**（战斗关均填占位符 `test1_Scene`）。

| 章节 ID | 组合 | 章节标题 | 总关卡数 | 实际剧情话数 | 剧本资源范围 |
| --- | --- | --- | --- | --- | --- |
| `66101` | LiGHTs | 星のデュエット | 12 | 6 | `lights0101_Scene` ~ `lights0106_Scene` |
| `66102` | LiGHTs | 光が生まれた日 | 12 | 6 | `lights0201_Scene` ~ `lights0206_Scene` |
| `67101` | この花は乙女 | 心とりかえばや | 12 | 6 | `huaweiyinv0101_Scene` ~ `huaweiyinv0106_Scene` |
| `67102` | この花は乙女 | いざ、繚乱音女 | 12 | 6 | `huaweiyinv0201_Scene` ~ `huaweiyinv0206_Scene` |
| `68101` | IV KLORE | WORKING狂騒曲 | 12 | 6 | `ivklore0101_Scene` ~ `ivklore0106_Scene` |
| `68102` | IV KLORE | 都市伝説は歌う | 12 | 6 | `ivklore0201_Scene` ~ `ivklore0206_Scene` |
| `69101` | シュガーポケッツ | 夢の中の天使 | 12 | 6 | `sugarpockets0101_Scene` ~ `sugarpockets0106_Scene` |
| `69102` | シュガーポケッツ | Pastel Colors | 12 | 6 | `sugarpockets0201_Scene` ~ `sugarpockets0206_Scene` |
| `70101` | Sadistic★Candy | 雨上がりの七色 | 12 | 6 | `sadisticandy0101_Scene` ~ `sadisticandy0106_Scene` |
| `70102` | Sadistic★Candy | Rookie Angel | 12 | 6 | `sadisticandy0201_Scene` ~ `sadisticandy0206_Scene` |
| `71101` | supernova | 子猫潜入日記 | 12 | 6 | `supernova0101_Scene` ~ `supernova0106_Scene` |
| `71102` | supernova | 彼女たちの星座 | 12 | 6 | `supernova0201_Scene` ~ `supernova0206_Scene` |
| `72101` | Ray | 伝説の開幕 | 25 | 12 | `ray0101_Scene` ~ `ray0112_Scene` |

## 三、角色剧情、卡牌剧情与电话/短信

- **角色个人剧情（`Type=3`）**：全 **25 名角色**（含 Ray 5 人）每人 1 章 × 5 话 = **125 话**，固定在角色好感度 **Lv.10 / 20 / 30 / 40 / 50** 解锁。
- **卡牌个人剧情（`Type=5`）**：与 `CharacterCard` 严格 1:1 对应，共 **123 话**（已实装卡 97 话、未实装卡 26 话；其中 114 张卡配置 `CardChapterShow = 1`）。
- **好感度电话（`CallData`，97 条）与短信（`TopicData`，72 条）**：
  - 随好感度提升，全 25 名角色在 **Lv.10（电话）→ Lv.20（短信）→ Lv.30（电话）→ Lv.40（短信）→ Lv.50（电话）** 交替解锁，共 75 条电话 + 50 条短信；
  - 随主线推进额外触发 **22 条电话** 与 **22 条短信**（通过 `StageID` 绑定）；
  - 每条电话/短信独立配置场景 Prefab（`Path`）与多语言文本包（`LanguragePath`），首次阅读奖励辉圣石 ×50。

## 四、活动剧情（`ChapterData.Type = 4`）

共收录 **7 套独立活动剧本（33 话）**，其中 4 套在 2022 下半年复刻时直接复用原剧本路径；花嫁（`52121`）与泳装（`53121`）剧本已写入配置但活动未上线。

| 首发章节 ID | 复刻章节 ID | 活动主题 | 剧情话数 | 剧本资源范围 | 状态 |
| --- | --- | --- | --- | --- | --- |
| `50121` | - | 星夜密话（早期活动） | 3 | `xingyemihua_Scene` 等 | 早期遗留 |
| `51121` | `7751121` | 天空のお茶会 | 5 | `skylive1-1_Scene` ~ `skylive1-5_Scene` | 已实装 + 复刻 |
| `52121` | - | ウエディングお茶会（花嫁） | 5 | `wedding1-1_Scene` ~ `wedding1-5_Scene` | 未上线主题 |
| `53121` | - | 水着お茶会（泳装） | 5 | `swimsuit1-1_Scene` ~ `swimsuit1-5_Scene` | 未上线主题 |
| `54121` | `7754121` | クリスマスお茶会（圣诞） | 5 | `christmas1-1_Scene` ~ `christmas1-5_Scene` | 已实装 + 复刻 |
| `55121` | `7755121` | バレンタインお茶会（情人节） | 5 | `valentine1-1_Scene` ~ `valentine1-5_Scene` | 已实装 + 复刻 |
| `56121` | `7756121` | 桜のお茶会（樱花） | 5 | `sakura1-1_Scene` ~ `sakura1-5_Scene` | 已实装 + 复刻 |

## 五、剧情过场动画（`VideoData`，25 条）

全部 25 段过场视频均绑定主线序幕至第 20 幕的关键关卡，首次观看各奖励辉圣石 ×10（`{{502,10}}`）：

| ID | 视频标题 | 解锁关卡 (`UnlockStageId`) | 视频路径 (`Path`) |
| --- | --- | --- | --- |
| `1` | 異世界のライブ | `10001` | `Videos/Scenario/S0-1/Cart_Story_S0-1_1` |
| `2` | 異世界のライブ・2 | `10001` | `Videos/Scenario/S0-1/Cart_Story_S0-1_2` |
| `3` | 魔律結界 | `10104` | `Videos/Scenario/S1-2/Cart_Story_S1-2` |
| `4` | supernova | `10106` | `Videos/Scenario/S1-3/Cart_Story_S1-3_t4` |
| `5` | あなたを認めない | `10203` | `Videos/Optional/S1-5/Cart_Story_S1-5_1` |
| `6` | あなたを認めない・2 | `10203` | `Videos/Optional/S1-5/Cart_Story_S1-5_2` |
| `7` | ようこそ、先生！ | `10313` | `Videos/Optional/S1-10/Cart_Story_S1-10` |
| `8` | ようこそ、先生！・2 | `10313` | `Videos/Optional/S1-10/Cart_Story_S1-10-2` |
| `9` | 初授業は波乱模様 | `10401` | `Videos/Optional/S2-1/Cart_Story_S2-1_t1` |
| `10` | オルケストラ | `10521` | `Videos/Optional/S2-10/Cart_Story_S2-10_t1` |
| `11` | 恋を教えて？ | `10601` | `Videos/Optional/S3-1/Cart_Story_S3-1_t1` |
| `12` | 祝勝会は華やかに | `10721` | `Videos/Optional/S3-11/Cart_Story_S3-11_t3` |
| `13` | 男嫌いサキュバス | `10805` | `Videos/Optional/S4-2/Cart_Story_S4-2_t1` |
| `14` | 声色は高らかに | `10920` | `Videos/Optional/S4-10/Cart_Story_S4-10_t1` |
| `15` | 発明家、がんばる | `11019` | `Videos/Optional/S5-6/Cart_Story_S5-6_t1` |
| `16` | 黒猫、戦う | `11113` | `Videos/Optional/S5-9/Cart_Story_S5-9_t1` |
| `17` | サバイバル開始！ | `11210` | `Videos/Optional/S6-3/Cart_Story_S6-3_t3` |
| `18` | 天使の決断 | `11316` | `Videos/Optional/S6-9/Cart_Story_S6-9_t1` |
| `19` | 超新星 | `11405` | `Videos/Optional/S7-2/Cart_Story_S7-2_t1` |
| `20` | 悲しみは突然に | `11520` | `Videos/Optional/S7-10/Cart_Story_S7-10_t1` |
| `21` | 髪飾りの秘密 | `11619` | `Videos/Optional/S8-5/Cart_Story_S8-5_t2` |
| `22` | 独唱曲 | `11718` | `Videos/Optional/S8-9/Cart_Story_S8-9_t3` |
| `23` | 選抜クラス | `11801` | `Videos/Optional/S9-1/Cart_Story_S9-1_t2` |
| `24` | ティアラの答え | `11913` | `Videos/Optional/S9-8/Cart_Story_S9-8_t4` |
| `25` | 歌声は煌びやかに | `12018` | `Videos/Optional/S9-11/Cart_Story_S9-11_t2` |
