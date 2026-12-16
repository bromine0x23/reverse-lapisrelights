# Lapis Re:LiGHTs 模型浏览器

纯网页的《ラピスリライツ》模型查看器：模型直接由游戏 AssetBundle 解包导出为 glTF，
使用 three.js 重建游戏中的卡通着色（`Lapis/Character/*`），无需 Unity 运行时。

![预览](preview.jpg)

## 功能

- **场景**：在默认展台与游戏 3D 场景之间切换，支持调整朝向、位置、高度和亮度；「仅显示场景」隐藏角色并扩大缩放范围。
- **舞台演出**：按游戏曲目播放灯光、粒子和道具动画，支持暂停、拖动时间轴、从头播放和分项开关。
- 25 位角色；**头部 / 发型 / 服装 / 武器 / 头饰 / 面部（上/下）/ 腰部 / 背部** 可按槽位自由组合
- 每位角色约 25 套服装、3 把武器（来自 `CharacterRole.WeaponAvatarList`，共 68 件唯一武器）、35 个头饰，以及面部 / 腰部 / 背部配件
- 槽位内容来自游戏参数数据库（`CharAvatarListData` + `AvatarData`），不依赖第三方预设组合
- 还原游戏 `Lapis/Character/*` 卡通渲染管线（详见 `../../docs/logic/rendering.md`）：
  - Half-Lambert + `_Ramp` Smoothstep 阶梯漫反射，`_ShadeTex.a` 烘焙 AO 按 `min(ramp, ao)` 推向暗部染色而非黑灰乘暗；
  - 边缘光按游戏公式 `clamp(y * pow(1 - N·V, z) + x, 0, 1) * w * max(N·L, 0)` 计算，支持 `_SceneRim` / `_RimColor` 全局染色与 `_FeatureTex.b` 遮罩；
  - 支持头发 Smoothstep 高光、服装各向异性高光（`ANISOMODE_*`）、演出服 3×3 网格哈希程序化亮片（`Sparkle`）、单 Pass 自定义像素光（`PIXELLIGHT1`）及 4 档 `Shader LOD`（`400/300/200/100`）；
  - 半透明服饰在 LOD 400/300 下采用 `Cull Front (ZWrite Off)` → `Cull Back (ZWrite On)` 双 Pass 排序；
  - 眼部支持基于 `_RotAng` / `_Amplitude` / `_Period` / `_HighLight` / `_Brightness` 的旋转闪烁高光，表情预设同步驱动 `eyeHighlight` 与 `EyeL_01`/`EyeR_01` 瞳孔缩放（`eyeScale`）；
  - 双轨阴影切换：实时 `ShadowMap` 与 `GeometricShadowCast` 脚底几何投影（Blob Shadow）。
- 反向外扩描边（Inverted Hull）：**屏幕空间等宽 + 宽高比补偿**，片元按 `_MainTex * mix(1, _OutlineColor.rgb, _OutlineColor.a) * _Color * _LightColor` 染色；支持顶点色 `R`（宽）/ `G`（深度退让）与头发 `TANGENT` 平滑法线（旧导出 GLB 自动回退）。
- 脸部 BlendShape 表情滑块（眨眼、嘴型、眉毛），支持组合
- **表情预设**：从每个角色的 `FAC_*`（`human.bdl`）读取 23–45 个表情，名称来自
  `eFaceExpression`，可切换口型（闭口 / 半开 / 张口），并联动腮红与额头阴影；
  切换按 `transitionDuration`（0.1–0.5 s）过渡，并按 `BlinkCurve` 自动眨眼
  （表情页的「自动眨眼」开关可整体关闭）
- **面部视角**按钮（右侧面板底部）：按 `Bip001_Head` → `Head_End` 求头部中心与高度，
  自动把相机移到脸前并关闭自动旋转，不同身高与体型参数都适用
- 描边 / 线框 / 骨骼 / 自动旋转与「重置视角」「面部视角」固定在右侧面板底部，
  切换子菜单时始终可见
- 「外观」页包含部件搭配、体型调节和模型信息，默认展开部件搭配。体型初始值来自角色 `SCL_*`（`ScaleSettings`），可调节身高比例、颈/头骨骼缩放、胸部 BlendShape，并支持重置
- **动作**：把游戏内 Humanoid 动画离线烘焙成骨骼轨道（当前 289 条：通用 / 互动 / 好感），
  按分类与关键字选择，支持播放 / 暂停 / 循环 / 速度 / 进度拖动；切换动作与关闭时
  有 0.22 s 交叉淡入，头发、帽子等挂件会随头部骨骼一起运动
- 骨骼显示、线框、自动旋转
- 渲染页实时调节：主光源方位 / 高度 / 强度 / 环境光，明暗过渡、阴影色、局部阴影、边缘光，描边宽度、曝光；右上角「重置」恢复默认值

## 运行

```shell
cd apps/model-viewer
python tools/dev_server.py 8765
# 打开 http://127.0.0.1:8765/
```

任意静态服务器即可（例如 `python -m http.server 8765`）；`dev_server.py`
额外提供 `POST /__shot` 截图接口，便于自动化视觉回归。

## 场景预览

在 `apps/model-viewer` 下使用安装了 `tools/requirements.txt` 依赖的 Python：

```shell
python tools/export_scenes.py                  # 导出主界面、舞台和战斗场景
python tools/export_scenes.py --stages         # 仅追加或更新全部演出舞台
python tools/export_scenes.py --battles        # 仅追加或更新全部本地战斗场景
python tools/export_scenes.py bg202 bg302_mix  # 按预制体名追加或更新
```

刷新页面，打开右侧「场景」页。列表按主界面 → 舞台 → 战斗排列，组内按资源编号排序。
「重置」恢复当前场景的初始站位与亮度；选「默认展台」退出场景。切换角色会保留场景。

舞台覆盖 `scene_stage` 下的 8 个目录，每个目录保留一个预制体。选择器按演唱组合标注舞台：
用时间轴 `MUSIC_####` 的编号匹配 `SongSubtitleData.Bank` 的 `MUSIC_CD_####`，
再由 `SongSubtitleData.Team → CharacterTeam.ID` 查得组合名。
下表中的中文布景描述仅用于辨认场景。

| 目录 | 演唱组合 | 预制体 | 布景 |
| --- | --- | --- | --- |
| BG301 | supernova | `bg301` | 彩窗礼堂 |
| BG302 | IV KLORE | `bg302_mix` | 水晶时钟，玻璃地板用半透明材质近似 |
| BG303 | 未匹配 | `bg303` | `BG303_all` 未绑定贴图，使用受光白模 |
| BG304 | この花は乙女 | `bg304` | 灯笼楼阁；`bg304_11` 是单独的装饰部件 |
| BG305 | シュガーポケッツ | `bg305` | 旋转木马 |
| BG306 | Sadistic★Candy | `bg306` | 糖果乐园 |
| BG307 | Ray | `bg307` | 金色乐谱 |
| BG2004 | LiGHTs | `bg2004` | 暮色城堡 |

战斗场景按本地 `scene_battle` 目录收录，排除独立特效与道具。当前资源包共 35 个目录、
89 个场景（约 0.96 GiB），其中 63 个可匹配 `BattleStage` 的 `SessionSceneId`、
`MainSceneId` 或 `BossSceneId`。另有 `BG0023_01b`、`BG201` 两条引用缺少本地场景预制体。
`BG3001` 预览启用默认隐藏的布景组，蒙皮布景按绑定姿势静态展示。

导出器从 `sceneassets/scene_*/<目录>/prefab.bdl` 读取场景预制体，
把启用的静态网格、主贴图、烘焙光照贴图和天空盒立方体贴图写入 `models/scenes/<名称>.glb`，
并更新 `models/scenes.index.json`。浏览器按需加载场景文件。
光照使用第二套 UV（缺失时回退到第一套）近似还原。
部分布景仅制作了原镜头可见的区域，转到背面或拉远时可能看到空白。

### 舞台演出

旧版静态舞台需要重新运行 `python tools/export_scenes.py --stages` 后刷新页面。
选中舞台后，在「舞台演出」下选择曲目。演出时钟独立于角色动作，默认循环播放。
可暂停后拖动时间滑块查看某一帧；例如 BG304 / `MUSIC_0010` 的升降台在 50.4 秒开始上升，
BG305 / `MUSIC_0012` 可以观察旋转木马和气球，BG306 / `MUSIC_0006` 可查看动物和糖果特效。

| 数据 | 用途 |
| --- | --- |
| `BattleStage.MainSceneId → SceneData.Resource`、`BattleStage.LiveTimeLine → TimelineData.Path` | 从 MasterData 匹配 15 条曲目时间轴（0001–0013、0028、0029）。BG303 仅预览灯具。 |
| `battle/song/music_*/timeline.bdl` | `Light Track` 驱动角色与场景染色；`VFX Light Track` 驱动灯组显隐、位置、角度和颜色；`Eff Track` / `Eff Light Track` 驱动舞台机关及特效。 |
| `VolumetricLightBeam`、`SimpleProjector` | 按预制体参数绘制渐隐光锥与地面光斑。 |
| `ParticleSystem`、`ParticleSystemRenderer` | 读取发射率、爆发、形状、寿命、速度、重力、颜色、透明度和贴图，用固定种子重建可拖动的粒子。 |
| `AnimatorController`、场景材质 | 读取可绑定的道具动画片段、主贴图和遮罩滚动参数。 |

导出器按相对路径 CRC32 绑定轨道，将关键帧与灯具、粒子参数嵌入 GLB。浏览器直接采样
`StreamedClip` 三次曲线。灯光混合、体积光、粒子和投影为实时近似；未模拟完整的 Unity
粒子模块、Animator 状态机、后处理、演出相机、音乐与群舞。曲目选择只控制布景演出。

## 数据来源

角色与可用部件全部来自 `MasterData`：

| 表 | 用途 |
| --- | --- |
| `CharacterRole` | 角色 ID、名称、`ActorID`、`CharAvatarListID`，以及所属组合 `Team` 与组内顺序 `StandOrder` |
| `CharacterTeam` | 组合名称（多语言表）与 `TeamOrder`，用于侧边栏分组与排序 |
| `ActorData` | 角色短名（`ScaleSettingsAsset`）、`DefaultAvatars`（默认部件） |
| `CharAvatarListData` | 该角色可用的 `AvatarData` ID 列表（普通部件） |
| `AvatarData` | 部件槽位（`Head` / `Hair` / `Body` / `Weapon` / `Ornament` / `FaceUp` / `FaceDown` / `Waist` / `Back`）与资源路径 |
| `AvatarAsset` | 通用部件的按角色路径覆盖 |
| `Language`（`JP/master_data_lang.sqlite3`） | 角色名、服装/头饰显示名 |

部件归属规则（`tools/build_parts_catalog.py`）：一条 `AvatarData` 记录只要满足下列任一条件
就归入该角色，且不受 ID 段限制：

1. 在该角色的 `CharAvatarListData` 或 `ActorData.DefaultAvatars` 中；
2. 生效资源路径位于 `avatars/<角色目录>/` 下（例如剧情/活动服装
   `Ava_Chl_001`，ID `20027022/20027024/20027029`）；
3. 资源名以 `ava_<角色>_` / `hum_<角色>_` 开头（含 `ALL` 目录下的按角色变体）；
4. `AvatarAsset` 为该角色显式映射了路径（共享部件，如通用头饰、背包、尾巴）。

> 角色 ID 段内、但资源路径指向**其他角色目录**的记录会被忽略——例如 LiGHTs 五人的
> `1050302` 等 `Ava_Alp_R001`（学院の制服）别名，它们与各自的
> `Ava_<角色>_Suit_R001` 完全重复。只有 `CharAvatarListData` 明确列出或
> `AvatarAsset` 显式映射时才会采用其他角色目录的资源。

`ALL` 目录下既没有 `AvatarAsset` 映射、也不属于任何 `CharAvatarListData` 的记录
（如 `Ava_All_Suit_003` 紅茶ウサギ、`Ava_All_Bac_701` ウサギバッグ）视为**共享部件**，
全部角色都能选用；其 `_L` / `_R` / 数字后缀的替代网格会被跳过
（游戏本身只列出基础资源）。

此外，还有少量**只存在于 AssetBundle、没有 `AvatarData` 记录**的剧情/废弃部件
（如 `Ava_Tia_Hat_Eve001`、`Ava_Sal_Suit_Ur002`、`Ava_All_Face_601`）。
`build_parts_catalog.py` 会扫描 `avatars/<角色>/`（以及 `asset-latest`）中未被引用的包，
读取包内 `AvatarSetting` 的名字，按名字族（`suit`/`hat`/`vis`/`mask`/`face`/`tail`/`bac`）
推断槽位，并按目录或 `Ava_<角色>_` 前缀归属到角色；这类条目没有数字 ID，
界面只显示标签（`--no-orphans` 可跳过扫描）。

因此 `AvatarData` 中未列入 `CharAvatarListData` 的部件也会出现
（例如 `Ava_Lin_Suit_R002` / ID `1030106`、`Ava_Chl_Suit_029`、
`Ava_Ash_Suit_031`、`Ava_Tsu_Suit_Ur003`）。
仅接受可玩角色与 `ALL`/`BASE` 资源目录，怪物/NPC 记录不会进入列表。

**槽位内排序**（示例：リネット）：

- **角色专用**（`lin/` 目录）在前：`human`（素颜/默认发型）→ R → SR → SSR →
  UR → 活动（`eve`）→ 其他（纯数字，如 `ava_lin_032`）；
  同一系列内按版本号升序（`r001` → `r002`），且角色自己的部件优先于借用
  其他角色的同系列部件；
- **通用**（`all/` 目录）在后，按组号升序（`ava_all_002` → `ava_all_003` → …）；
- `base/` 目录的共享部件放在最后。

无 `AvatarData` ID 的扫描部件按所在组别参与排序，同一组内排在有 ID 的部件之后。

> 排序依据的是 **AssetBundle 所在目录**；列表里的 `(专用)` / `(通用)` 标签依据的是
> **该部件是否被多个角色使用**（`ava_all_*` 或被多个角色引用 → 通用）。两者是不同维度：
> 例如 `ava_lin_suit_r002` 放在 `lin/` 的专用区，但它同时被ユエ使用，所以标为通用。

**按 AssetBundle 去重**：一个 `.bdl` 里通常放着同一件物品的全部适配版本
（共享版 + 各角色的 `_1` / `_2` / `_L` / `_R` 变体），所以同一角色的同一槽位
只保留**每个 bundle 一个条目**。冲突时按优先级保留：
默认部件 > `CharAvatarListData` 中的部件 > 角色专用资源名 > 较小的 `AvatarData.ID`。
例如ティアラ的「夏の少女」帽子会保留 `Ava_Tia_Hat_044_1`，其他角色没有专属版时
才使用 `Ava_All_Hat_044`。

**通用 / 角色专用标识**：角色专有的部件在 `parts[*]` 里带 `"specific": true`；
不写该字段就是通用件（资源名为 `ava_all_*` / `hum_all_*`，或被多个角色引用，
包括 `m01` 的共享部件）。

槽位下拉列表的显示名格式为：

```
<AssetBundle 名>[ - AvatarData 名] (通用|专用)
```

例如 `ava_chl_suit_sr001 - 蒼薔薇のドレス (专用)`、
`ava_all_bac_701 - ウサギバッグ (通用)`、
`ava_tia_hat_eve001 (专用)`（没有 `AvatarData` 名称的部件省略中间段）。
`human`（素顔 / デフォルトヘア）这类共用的头部包会补上固定名称，
便于区分。

**部件名字（`parts[*].name`）的来源与修正**：

- 普通部件：`AvatarData.Name` 文本 ID → `MasterData/JP` 的 `Language` 表（日文名）；
- 头部 / 发型默认件：`素顔` / `デフォルトヘア`；
- 没有 `AvatarData` 记录的剧情/残留包：空字符串（下拉只显示 bundle 名）；
- 通用モブ（`m01`）：`generic_character()` 里的固定名。

所有这些名字集中写在 **`models/parts.names.csv`**（UTF-8 BOM，可直接用 Excel / WPS
打开编辑），列：

| 列 | 说明 |
| --- | --- |
| `key` | 部件 key（主键，不要改） |
| `name` | 显示名（可编辑；空字符串表示只显示 bundle 名） |
| `dir` | 分组：`all`（共享）或角色代号（`alp`、`tia`、`m01`…），即 `models/parts/<dir>/` |
| `bundle` | 所属 AssetBundle（参考用，构建时忽略） |

共 1727 行，按 `dir`、`key` 排序。改完后重跑 `build_parts_catalog.py` 就会写回
`models/characters/*.json`，**不需要重新导出 GLB**。缺失的 key 会按上述规则自动
补全；只有部件增删或表头变化时才会重写整个 CSV，日常改名字不会动你的排版。

仍未纳入的只有无法判定归属的内容：`Slot=Temp` 的剧情道具、`avatars/prop`、
NPC 面部，以及只有辅助包（`materials`/`textures`/`models`、无 `AvatarSetting`）的残留包。

角色列表按组合分组，顺序与 `../../docs/data` 一致：
LiGHTs → IV KLORE → この花は乙女 → シュガーポケッツ → Sadistic★Candy →
supernova → Ray。分组名与组内顺序直接取自 MasterData 的
`CharacterTeam.TeamOrder` 与 `CharacterRole.StandOrder`（`tools/build_parts_catalog.py`
写入 `manifest.json` 的 `teams` 与 `characters[].team`），不额外硬编码；
角色条目只显示角色名与三字母代号，不显示部件数量。

列表最后额外追加了 **`avatars/m01`（通用モブ模型）**：它没有 `CharacterRole` 记录，
由 `generic_character()` 读取该目录下的 `human.bdl`（`Hum_M01_Face_00` /
`Hum_M01_Hair_00`）与 `ava_m01_suit_r001.bdl` 组成，使用 `SCL_M01000`
体型参数。它归入一个合成的「其他」组合（`name: 其他`，`order: 999`，写在
`manifest.json` 的 `teams` 里），部件标记为「通用」——这样分组逻辑与其他角色完全一致。

由于使用 `m01` 的 NPC actor 本身就是用通用 `Ava_All_*`（如 `10001502` →
`Ava_All_Suit_015`）配置外观的，该角色还会自动获得 **`all/` 目录下的通用部件**：
按 bundle 各取一个基础资源（跳过 `_L` / `_R`），包括 `Ava_All_Suit_*` 服装、
`Ava_All_Hat_*` 头饰、`Ava_All_Bac_*` 背包、`Ava_All_Tail_*` 尾巴、
`Ava_All_Vis_*` 眼镜/面罩等（当前 服装 30 / 头饰 24 / 背部 14 / 腰部 5 / 面部 6）。

资源目录支持回退：主目录缺少的包会到 `assets/asset-latest`（最终清单中被移除的
资源集合）中查找，可用 `LAPIS_ASSETS_EXTRA_DIRS` 指定其他目录。

## 表情数据

「表情」页的预设来自游戏的脸部数据，而不是手工枚举：

| 数据 | 位置 | 作用 |
| --- | --- | --- |
| `FAC_<角色>000` | `actors/avatars/<角色>/human.bdl` | `facialData[]`：每个表情的 BlendShape 权重、腮红、额头阴影、眨眼、眼部参数 |
| `expressioneventdata.bdl` | `actors/settings/expressioneventdata.bdl` | 脚本使用的表情 id 与英文名 |
| `eFaceExpression` | Assembly-CSharp 枚举 | 完整 id→名称表（补齐 `ANXIETY` / `SMILE_ALL` / `happy5` 等只在表情数据里出现的 id） |

`models/manifest.json` 只保存索引与公共表：`teams`、`slotOrder`、`expressions`
（id→名称）以及 `characters[]`（`short` / `label` / `team` / `file`）。
每个角色的槽位、`blendData`、体型与眨眼设置，以及它引用的部件表放在
`models/characters/<short>.json`，查看器选中角色时再按 `file` 加载。
文件里的 `slots` 只是部件 key 数组，`dir` / `bundle` / `name` / `specific` 集中在
`parts` 表；Unity 资源路径单独放在只供导出使用的 `models/parts.index.json`
（`{"assets": {"<key>": "<asset>"}}`，查看器不加载）。表情的可选参数
（`cheek` / `forehead` / `eyeHighlight` / `eyeScale`）只在非零时写入，
`available` 也只在缺件时出现。

每个表情由若干 `blendData` 组成：`parts` 是 `eFacialParts`
（1 `BROW`、2 `EYE`、4/5/6 `MOUTH_OPEN`/`HALFCLOSE`/`CLOSE`），`shapeId` 是
`A`–`J`，对应脸部网格里的 `browA..F` / `eyeA..F` / `mouthA..H`。

查看器的处理方式：

- 眉毛与眼睛始终套用；嘴型按「口型」选择器只取 `MOUTH_*` 中的一套（默认闭口）。
  未选预设时用默认表情（`USUALLY`）的嘴型，所以口型选择器任何时候都有效；
- `cheekPower` → `_CheekPower`：Shader 用**脸部主贴图的 A 通道**做腮红遮罩
  （`(1 - a) * _CheekPower` 向 `_CheekColor` 混合）；
- `foreheadShade` → `_ForeheadShade`：用 `_MaskTex.a` 作为额头区域，阈值决定该区域
  按 `_ShadeTex` 阴影色加深的程度；
- **表情切换**按 `transitionDuration`（0.1–0.5 s）对眉 / 眼 / 嘴权重和
  `cheekPower` / `foreheadShade` 做线性过渡；
- **自动眨眼**：`blink=1` 的表情按 `BlinkDuration`（0.3 s）与 `BlinkCurve`（1→0→1）
  驱动 `eyeA` + `eyeB`（左右眼闭合），间隔在 `BlinkInterval`（3 s）上按
  `BlinkThreshold` 随机；未选预设时使用默认表情（`USUALLY`）的眨眼开关；
- `eyeHighlight` → 驱动眼部着色器 `_HighLight = 1 - eyeHighlight`，`eyeScale` → 缩放 `EyeL_01`/`EyeR_01` 骨骼（`max(1 - eyeScale, 0.001)`），与表情切换同步平滑过渡。

表情数量因角色而异（TIA 45、LIN 37、YUE 18），共 689 条；下拉框只列出该角色
`facialData` 里实际制作的表情。`expressioneventdata.bdl` 只用来补名字：游戏运行时
遇到本角色没有的表情会直接忽略（`ExpressionAnimator.Play` 的 `TryGetValue` 失败
即返回），所以不会为了"补全"去借用其他角色的数据。

切换部件后会重新套用当前表情，切换角色则重置为默认。

## 动作烘焙

游戏的动作全部是 Unity Humanoid（Mecanim muscle clip），没有可直接读取的骨骼曲线，
因此用 `tools/unity-baker`（Unity 2019.4.40f1c1，与游戏的 2019.4.26f1c1 同 minor）
在编辑器里加载 `actors/skeletons.bdl` 的 `Skl_Std` 骨架与 `Skl_Std_ModelAvatar`，
逐帧采样后写成量化二进制。查看器只读取烘焙结果，不需要 Unity。

```shell
# 默认烘焙 通用 / 互动 / 好感（common + favor + favor/like，289 条）
python tools/bake_animations.py

# 追加其他分类（battle / battle-session / theme-scene / story / dance）
python tools/bake_animations.py --category battle --category dance --merge
```

脚本用 `--unity` 或环境变量 `UNITY_2019_4` 指定编辑器；资源目录同其他工具
（`LAPIS_ASSETS_DIR`）。烘焙工程只包含一个 Editor 脚本
（`tools/unity-baker/Assets/Editor/AnimationBaker.cs`），`Library/` 等缓存已忽略。

采集细节：

- **骨架**：`skeletons.bdl` 的 `Skl_Std`（51 根 Human 骨骼映射到 `Bip001*`）。
  与导出的部件骨架逐骨骼对比，绑定姿势误差 < 0.05°；
- **采样**：`AnimationClipPlayable` + `PlayableGraph` 手动求值，30 fps；
- **通道**：仅保存 `Bip001`（Hips）的局部位移；其余骨骼只有旋转（Humanoid 语义），
  逐帧四元数按 `1/32767` 量化为 int16，并保证相邻帧符号连续；
- **坐标**：与模型导出相同的 Unity→glTF X 镜像（`(x, -y, -z, w)` / `(-x, y, z)`）。

输出：

```
models/
  animations.index.json  # fps / bones / clips[]，file 相对于 animations/
  animations/
    other/*.bin          # 通用（actor/common）
    favor/*.bin          # 互动（actor/favor）
    favor_like/*.bin     # 好感（actor/favor/like）
```

每个 `.bin` 为小端：`LPAN` + `u32 version` + `u32 frames` + `u32 bones` +
`u32 posCount` + `f32 length` + `u32 fps`（28 字节头），随后是
`frames × bones × int16[4]` 的四元数，最后是 `frames × posCount × f32[3]` 的根位移。
查看器在选中动作时才按需加载对应的 `.bin`。

`clips[].oneshot` 为 `true` 表示首帧与末帧姿势差异明显（超过 15° 或根位移超过 5 cm），
属于一次性动作；查看器选中它时会自动关闭「循环」，播完停在末帧。

查看器行为：

- 每个部件都带一份骨架，动作按骨骼名同时套用到所有可动部件；
- 脸部 / 头发 / 挂件属于刚体附件：不直接套用骨骼动画，而是用参考骨架
  `Bip001_Head` 的世界变换差值驱动其根节点（`_updateAnchoredRoots`），避免二次变换；
- 表情、口型、眨眼、体型缩放与动作互不影响，可以叠加。

## 导出模型

模型体积较大，默认不纳入版本库；在本地执行一次导出即可：

```shell
# 需要 UnityPy、numpy、Pillow
.venv/Scripts/pip install -r apps/model-viewer/tools/requirements.txt

# 1) 生成槽位清单（models/manifest.json）
.venv/Scripts/python apps/model-viewer/tools/build_parts_catalog.py

# 2) 导出部件（全部；可用 --character/--slot 缩小范围）
.venv/Scripts/python apps/model-viewer/tools/export_parts.py --workers 5

# 3) 重新标记可用性（导出后）
.venv/Scripts/python apps/model-viewer/tools/build_parts_catalog.py
```

资产目录由 `LAPIS_ASSETS_DIR` 环境变量指定（默认
`assets/asset-202210111325-2-9d49b56a1f`），见仓库根目录 `.env`。

索引集中在 `models/` 根目录。已有导出只需将 `animations/index.json` 和
`scenes/index.json` 分别移至根目录并改名为 `animations.index.json` 和
`scenes.index.json`，无需重新导出二进制资源。

```
models/
  manifest.json          # 索引：teams / slotOrder / 表情名称表 / 角色索引（含 file）
  animations.index.json  # 烘焙动作索引（fps / bones / clips）
  scenes.index.json      # 场景 ID -> 分组
  parts.index.json       # 仅导出用：部件 key -> Unity 资源路径（查看器不加载）
  parts.names.csv        # 可手工编辑（Excel）：key/name/dir/bundle，重跑 build_parts_catalog 生效
  characters/
    <代号>.json          # 每个角色的槽位表、表情数据、体型/眨眼设置与部件资源表
  parts/
    <目录>/               # 部件所在 avatars 目录：all/ 或角色代号（alp、tia、m01…）
      <部件名>/           # 如 all/ava_all_bac_017、alp/hum_alp_face_00
        model.glb        # 单个部件的骨骼/蒙皮/BlendShape/贴图
        model.json       # 材质、Shader 参数、贴图索引、统计信息
  animations/
    other/ favor/ favor_like/  # 按分类存放的 *.bin 骨骼轨道，按需加载
  scenes/
    <场景 ID>.glb        # 场景模型和贴图
```

部件目录取自资源路径（`Actors/Avatars/<目录>/...`），因此共享部件都在 `all/`，
角色专用部件在各自的代号目录（如 `alp/`、`tia/`）；目录字段写在角色清单的
`parts[].dir` 与槽位条目里，查看器据此拼出 `models/parts/<dir>/<key>/model.glb`。

每个部件 GLB 都带一份与 `Skl_Std` 对齐的骨架；挂件（帽子、眼镜等）按
`AvatarSetting.m_Dummy` 锚定到对应骨骼。查看器同时加载多个部件即可自由组合。

## 目录

```
index.html          页面结构
styles.css          UI 样式
js/app.js           渲染循环、相机、灯光、角色切换与槽位 / 体型 UI
js/resources.js     GLB 资源回收（几何、骨架、材质、纹理和位图）
js/face.js          表情、眨眼、口型与形态滑块
js/animation-panel.js  动作选择、播放控件与装备姿态联动
js/spring.js        弹簧骨骼模拟与风力
js/scenes.js        3D 场景加载、烘焙光照、站位预设与资源释放
js/stage-show.js    演出时钟、曲线采样、灯色与道具动画
js/stage-fx.js      体积光束、光斑和粒子渲染
js/model.js         部件加载、材质重建、描边、表情、动作姿态与挂件跟随
js/animation.js     动作索引、二进制轨道解码、播放 / 淡入 / 根位移
js/shaders.js       卡通着色 / 描边 Shader
vendor/three/       three.js r187（本地化，无 CDN 依赖）
tools/
  lapis_assets.py         AssetBundle 读取、CAB 索引、跨包引用解析
  lapis_gltf.py           极简 GLB 写入器
  export_avatar.py        单个部件导出（骨骼、蒙皮、BlendShape、贴图）
  build_parts_catalog.py  从 MasterData 生成槽位清单
  export_parts.py         批量导出部件
  export_scenes.py        场景预制体导出与索引生成
  stage_show.py           舞台曲目匹配、灯具、粒子及动画轨道导出
  bake_animations.py      调起 Unity 批量烘焙 Humanoid 动作
  unity-baker/            Unity 2019.4 烘焙工程（Assets/Editor/AnimationBaker.cs）
  dev_server.py           静态服务器 + 截图接口
```

## 导出实现要点

- **骨架**：每个部件都锚定到 `Skl_Std` 的标准骨架（`Reference` 层级），
  挂件通过 `m_Dummy`（如 `Head_Point`）挂到对应骨骼；缺少辅助骨骼时创建
  等价的 identity 锚点。
- **绑定姿势**：`Mesh.m_BindPose` 转成 glTF `inverseBindMatrices`，同时做
  Unity（左手）→ glTF（右手）的 X 镜像与三角形绕序翻转。
- **UV 通道**：服装类 Shader 采样第二套 UV（Unity `uv2` → glTF `TEXCOORD_1`），
  脸/头发/眼睛/眉毛使用第一套 UV；无 UV1 的挂件自动回退。
- **贴图**：主色 / 阴影 / Mask / 高光 / Feature 全部内嵌在 GLB 中，查看器通过
  `GLTFLoader.parser.getDependency('texture', index)` 取回并绑定到自定义 Shader。
- **透明 / Cutout**：`*Transparent` 材质启用混合，`*Cutout` 按 `_Cutoff` 丢弃片元。
- **顶点色与切线**：导出器保留 `COLOR_0`（normalized `UNSIGNED_BYTE` VEC4：描边宽/Z 退让及眼部高光层标记）与 `TANGENT`（头发平滑法线描边及各向异性高光），查看器对不含这两项的旧 GLB 自动回退兼容。
- **体积优化**：`WEIGHTS_0` 以 normalized `UNSIGNED_BYTE` 存储（每顶点 4 字节，权重和
  保持为 1），索引在顶点数 < 65536 时用 `UNSIGNED_SHORT`；GLB 材质不再写
  `extras.lapis`，`model.json` 只保留查看器读取的材质表、统计与 `type` / `dummy`。

## 回归抽查

每次改动部件加载、材质、骨架或动作后，随机抽 6–8 个角色，覆盖：

- 共享服装 / 角色专用服装 / 通用头饰；
- 面部、发型、腰部与背部挂件；
- 不同体型（`ScaleSettings`）与表情；
- 通用 / 互动 / 好感动作各一条。

截全身图并拼成 contact sheet，检查穿模、贴图、描边、挂件跟随与动作叠加。
最近的抽查截图保留在 `.shots/`。

## 已知差异

- 未实现敌方消融/抖动（`MODE_DISSOLVE` / `MODE_DITHER`）以及脸部特效（`ExpressionEffectSettings` 的 75 个 Emote 预制体）。
- 现有预导出 GLB 若早于本次导出器升级，不含 `COLOR_0` / `TANGENT`；重新运行 `export_parts.py` 可启用完整顶点色描边权重、眼部双层高光与头发切线描边。
- 动作只包含已烘焙的 Humanoid 分类（`common` / `favor` / `favor_like`）；
  敌人、相机、剧情等分类尚未烘焙，非 Humanoid（`enemy`）动画需要单独的骨骼采样方案。
- 动作按 30 fps 采样；弹簧骨骼（头发 / 衣摆模拟）仍以绑定姿势呈现，无物理模拟。
- 部分服装的法线/描边在极端视角下会有轻微穿帮。

## 致谢

- 资源格式与解包备忘参考 [bromine0x23](https://bromine0x23.github.io/lapis-datamine-notes/)、
  [Lostpig/Lapis_Dance_Player](https://github.com/Lostpig/Lapis_Dance_Player)。
