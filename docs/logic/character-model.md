# 角色模型与动作

[[_TOC_]]

本文基于 `1.5.0` 版本还原的 C# 代码（`Assembly-CSharp.dll`）、MasterData 与最终版本 AssetBundles，整理角色 3D 模型的资产结构、运行时装配与物理、面部表情驱动，以及武器模型与持握动作机制。着色器与渲染管线见 [rendering.md](rendering.md)，角色体型参数表见 [Characters.md](../data/Characters.md)。

---

## 1. 模型资产与网格规格

游戏角色采用 **骨架与部件解耦** 的模块化打包方式（`AssetBundles/assets/products/resources/actors/`），典型角色（以 Tiara `tia` + UR 服装为例）与敌方模型规格如下：

| 资产包                      | 网格部件                                                         | 顶点数 / 三角面 | 骨骼数       | BlendShapes       | 顶点属性通道                                        | 贴图与压缩格式                                                                             |
|-----------------------------|------------------------------------------------------------------|-----------------|--------------|-------------------|-----------------------------------------------------|--------------------------------------------------------------------------------------------|
| `actors/skeletons.bdl`      | 基础人形骨架（`Skl_Std`，75 根标准骨骼）+ `GeometricShadowCast` | —               | 75（共享）   | 0                 | —                                                   | —                                                                                          |
| `avatars/tia/human.bdl`     | `face_GEO`                                                       | 1,877 / 2,700   | 1            | 14（眼 6 + 口 8） | `Pos, Norm, Tan, Color, UV0, UV1, BlendI`           | `Face_00` (`1024²` ASTC 6x6)<br>`Face_00d` (`512²` ASTC 6x6)<br>`Face_00b` (`512²` Alpha8) |
| `avatars/tia/human.bdl`     | `brow_GEO`                                                       | 96 / 120        | 1            | 6（`browA..F`）   | `Pos, Norm, Tan, UV0, UV1, BlendI`                  | 共用 `Face_00`                                                                             |
| `avatars/tia/human.bdl`     | `eye_GEO`                                                        | 134 / 160       | 2（左/右眼） | 0                 | `Pos, Norm, Tan, Color, UV0, BlendI`                | `Eye_00` (`512²` ASTC 6x6)                                                                 |
| `avatars/tia/human.bdl`     | `hair_GEO`                                                       | 2,860 / 3,532   | 71           | 0                 | `Pos, Norm, Tan, Color, UV0, BlendW4, BlendI4`      | 共用 `Face_00`/`00d` + `Face_00s` (`512²`)                                                 |
| `ava_tia_suit_ur001.bdl`    | `Suit_Ur001_GEO1`（2 SubMesh：`_FC` Cutout / `_FT` Transparent） | 14,184 / 18,955 | 103          | 0                 | `Pos, Norm, Tan, Color, UV0, UV1, BlendW4, BlendI4` | 主贴图 `1024²`；`d`/`s`/`f` 均 `512²` ASTC 6x6                                             |
| `enemies/en0001/models.bdl` | `EN0001_GEO`（3 套换色材质共享单网格）                           | 1,039 / 543     | 7            | 0                 | `Pos, Norm, Tan, UV0, BlendI`                       | 主贴图与 `d` 图均 `512²` ASTC 6x6                                                          |

### 贴图通道与顶点属性约定

- **贴图通道**：
  - `_MainTex`：RGB 为固有色；面部 A 通道兼作腮红蒙版（`1 - A`）；Cutout/Transparent 服装 A 通道为透明度；眼部 A 通道为高光形状。
  - `_ShadeTex`（后缀 `d`）：RGB 为暗部相乘染色（`MainTex * ShadeTex`），A 通道为烘焙环境光遮蔽（AO）。
  - `_SpecularTex`（后缀 `s`）：RGB 为高光颜色，A 通道为高光指数（`A * 128`）。
  - `_FeatureTex`（后缀 `f`）：`R` = Ramp 软硬过渡（`0` 软 / `1` 硬）、`G` = 各向异性或亮片蒙版、`B` = 边缘光蒙版、`A` = 自发光蒙版。
  - `_MaskTex`（后缀 `b`，`Alpha8`）：面部额头刘海阴影蒙版。
- **顶点属性复用**：
  - `COLOR.r`：描边粗细权重（眼部网格复用为虹膜 `0` / 高光层非 `0` 标记）；`COLOR.g`：描边深度退让权重（`1 - G` 越大越向后推 Z，防止面部五官描边穿插）。
  - `TANGENT.xyz`：在 `Lapis/Character/Hair` 描边 Pass 中存储平滑法线以消除发梢断边。
  - `UV1`：描边 Pass 采样 `_MainTex` 颜色时使用 `TEXCOORD1`（敌方着色器除外，使用 `TEXCOORD0`）。
- **网格导出边界情况**：
  - **单骨骼隐式权重**：Unity 2019.4 对每顶点仅受单骨骼影响的网格会省略 Channel 12（`BlendWeights`），仅保留 Channel 13（`BlendIndices`，`dim = 1`），解析时需赋予隐式权重 `1.0`（典型案例：`wea_hammer_001`/`004`、`wea_twoguns_001` 等 24 个武器网格）。
  - **SubMesh 数多于材质数**：个别资产的 Mesh SubMesh 数超过 `SkinnedMeshRenderer.m_Materials` 长度（如 `wea_twoguns_003` 为 3 SubMesh / 2 Material），按 Unity `Renderer` 行为需跳过越界 SubMesh，避免导出无效空材质。

---

## 2. 运行时装配与物理驱动

- **模块化换装（`Oz.ActorModule`）**：
  - `AvatarFactory` 加载 `AvatarSetting`（`ScriptableObject`），按 `eAvatarType`（`Skinning` / `Attach`）构建 `SkinningAvatarPart` 或 `AttachableAvatarPart`。
  - `AvatarSystem.PutOn` 以位掩码 `Slot` 卸载冲突部位（`(part.Slot & slot) >= 1`）。
  - `SkinningAvatarPart.Equip` 将部件额外骨骼合并入 `SkeletonSystem` 并重定向 `SkinnedMeshRenderer` 骨骼引用，对名称含 `BREAST_GEO` 的网格应用体型缩放（`ApplyBreastScale`），同时挂载 `SpringSetting` 物理参数与 `HeelSetting` 高跟鞋脚踝角度/高度补偿。
- **体型参数（`ScaleSettings`）**：由各角色 `human.bdl` 提供根节点等比缩放（`scaleRatio`）、局部骨骼缩放（`Bip001_Head`、`Bip001_Neck`）与胸部 BlendShape 权重（详表见 [Characters.md](../data/Characters.md#模型参数scalesettings)）。
- **材质隔离**：`AvatarSystem.SetMaterialProperty` 与表情系统统一经由 `MaterialPropertyBlock` 修改单角色参数，避免触发材质实例化破坏合批。
- **并行弹簧骨物理（`Physical.RuntimeOpt` / `SpringJobMgr`）**：头发、裙摆与配饰使用自定义弹簧骨系统，运行时由 `SpringJobMgr` 将 `SpringBoneJob`（动力学解算）与 `ApplySpringBoneResultJob`（写回 `TransformAccessArray`）串联调度至 Unity Job System 并行执行。

---

## 3. 面部表情与视线驱动

- **表情混合（`Oz.ActorModule.ExpressionAnimator`）**：
  - 由 `FaceState` 统一描述单组表情，每帧 `ApplyChanges()` 同步驱动三类通道：
    1. **BlendShapes**：写入 `brow_GEO`（眉形）与 `face_GEO`（眼形叠加自动眨眼插值 `m_EyeBlinkRate`、口型 `MouthBlendOpen/HalfClose/Close` 及 `ActorLipSync` 语音口型）。
    2. **面部材质参数**：通过 `MaterialPropertyBlock` 写入 `face_GEO` 的 `_CheekPower` 与 `_ForeheadShade`。
    3. **眼部控制**：联动 `EyeDirection.SetHighlight`（写入 `eye_GEO` 的 `_HighLight`）与 `SetEyeScale`（缩放 `EyeL_01`/`EyeR_01` 骨骼实现瞳孔收缩）。
- **视线与高光追踪（`EyeDirection`）**：在 `CustomLateUpdate()` 中以 `Head_PartsRooT_EXJ` 为基准旋转/偏移 `EyeL_01`、`EyeR_01` 注视目标，并根据 `highlightTargetObject` 相对方向动态更新眼部高光属性。

---

## 4. 武器模型与持握动作

### 4.1 数据来源与资源组织

可操作角色（25 人）的武器配置由 MasterData 与 AssetBundle 两层关联：

```text
CharacterRole.WeaponAvatarList / PersonalWeapon
  └─> AvatarData (ID -> AssetPath, WeaponAnimController)
        ├─ 模型: actors/avatars/wea/<type>/<wea_name>.bdl  (AvatarSetting, m_Type = skinning)
        └─ 动作: actors/animations/actor/battle/wea_change.bdl  (Ani_Nor_<Type>_Idle001 / Start001)
```

- **同包多皮肤**：部分 `.bdl` 内打包多个武器皮肤（如 `wea_sword_001`/`002`、`wea_hammer_001`/`004`），需按 `AvatarData` 的武器 key（而非 bundle 名）区分。
- **渲染管线**：武器主体使用角色同款着色器（如 `Lapis/Character/Body Feature Opaque`），附带特效网格使用 `Lapis/Effect/*`（含宝石表层 `Lapis/Effect/Special/Gem/Gem(AlphaBlend)` 等）。

### 4.2 武器类型与动作映射

共 **15 类武器、68 个武器外观**，覆盖全部 25 名可操作角色：

| 类型目录 (`wea/<type>`) | 外观数 | 持握待机动作 (`wea_change.bdl`) | 使用角色 | 关键驱动骨骼（非 `Bip001`） |
| --- | :---: | --- | --- | --- |
| `book` | 5 | `Ani_Nor_Book_Idle001` | LIN, YUE | `Bone005`（书本根）及书页链 `Bone003..028` |
| `bouquet` | 5 | `Ani_Nor_Bouquet_Idle001` | LAV, RAT | `LeftHand_Point`、`RightHand_Point`、`WeaponRoot1` |
| `bow` | 3 | `Ani_Nor_Bow_Idle001` | TSU | `LeftHand_Point`、`Bone_bow01`、`Bone_bow_trigger` |
| `claw` | 5 | `Ani_Nor_Claw_Idle001` | SAL, CHA | `Bone_R_chain01` 等链条骨骼 |
| `fan` | 6 | `Ani_Nor_Fan_Idle001` | EMI, YUZ | `RightHand_Point`、`Weapon_Root` |
| `flight` | 7 | `Ani_Nor_Flight_Idle001` | GAR, KAE, MAR | `RightHand_Point`、`Wand_Root`、`Flight_Root` |
| `guitar` | 3 | `Ani_Nor_Guitar_Idle001` | NAD | `Weapon_Root`、`Weapon_hand`、`Bone_guitar` |
| `hammer` | 5 | `Ani_Nor_Hammer_Idle001` | ALP, LUC | `RightHand_Point`、`Weapon_Root`、`main`、`left`、`right` |
| `knightsword` | 3 | `Ani_Nor_KnightSword_idle001` | ASH | `RightHand_Point`、`Weapon_Root`、`Weapon_KnightSword` |
| `pan` | 3 | `Ani_Nor_Pan_Idle001` | MIL | `Bone_Pan001`、`Bone_Pan003` |
| `sickle` | 3 | `Ani_Nor_Sickle_Idle001` | CHL | `WeaponRoot`、`WeaponRotate` |
| `sticksword` | 3 | `Ani_Nor_StickSword_Idle001` | CAM | `RightHand_Point`、`WeaponRoot`、`StickMiddle`、`StickEnd` |
| `sword` | 8 | `Ani_Nor_Sword_Idle001` | TIA, FIO, ELI | `RightHand_Point`、`WeaponRoot`、`Bone_Sword_01..04` |
| `twoguns` | 3 | `Ani_Nor_TwoGun_Idle001` | ROS | `LeftHand_Point`、`RightHand_Point`、`Bone_L/R_chain*` |
| `usp` | 6 | `Ani_Nor_Usp_Idle001` | ANG, ANL | `Wea_Usp_001_root`、`Bone029`、`Bone031`、`Point001..006` |

> 映射规则：`AvatarData.WeaponAnimController` 命名形如 `Wea_<Type>_<NNN>_Controller`，一般对应 `Ani_Nor_<Type>_Idle001`；例外为 `KnightSword`（小写 `idle001`）与 `TwoGuns`（单数 `TwoGun`）。

### 4.3 武器骨骼挂载层级

所有武器部件均声明为 `skinning`，运行时与角色共用同一套 `Reference/` 骨骼层级，自带骨骼分三种挂载形式：

```text
Reference/
 ├─ Bip001/.../Bip001_R_Hand/RightHand_Point/    # 右手挂点（含手内微调偏移）
 │    ├─ Weapon_Root / WeaponRoot                # 扇子、吉他、细剑、剑、锤、骑士剑等
 │    └─ Wand_Root                               # flight 魔杖部分
 ├─ Bip001/.../Bip001_L_Hand/LeftHand_Point/     # 左手挂点（弓、双枪、花束等）
 └─ <独立根骨骼>                                  # 直接挂在 Reference/ 下，不跟随手掌
      ├─ Bone005                                 # 魔法书（悬浮于身前）
      ├─ Flight_Root                             # flight 浮游物（纸人/玩偶等）
      └─ Wea_Usp_001_root                        # 针筒及其软管骨骼链
```

### 4.4 动画资产差异与混合曲线还原

| Bundle | Clip 命名 | 曲线类型 | 用途与注意事项 |
| --- | --- | --- | --- |
| `actors/animations/actor/battle/wea_change.bdl` | `Ani_Nor_<Type>_Idle001`<br>`Ani_Nor_<Type>_Start001` | **Humanoid 肌肉曲线（135–142 条）+ Generic Transform 曲线（15–42 条）** | 角色完整持握待机/出场动作，同时驱动人形姿态、手部挂点偏移与武器骨骼 |
| `actors/animations/actor/battle/wea_show.bdl` | `Ani_Wea_<Type>_*` | **纯 Generic 武器曲线（0 条肌肉曲线）** | 仅用于武器展示叠加层；直接喂给 Humanoid `Animator` 会退化为零肌肉蹲姿（`Bip001.y ≈ -0.048`） |

编译后的 AssetBundle `AnimationClip` 将 Generic 曲线路径编译为 **CRC32 哈希**，离线烘焙与还原需注意：

1. **合并武器骨骼树后再 `Animator.Rebind()`**：仅用 `Skl_Std`（75 根骨骼）烘焙会丢弃所有武器专属骨骼的 Generic 曲线；需在烘焙前将对应武器目录所有 `.bdl` 的 `Reference/` 子树合并至 `Skl_Std` 后再 `Rebind()`，由 Unity 运行时原生解析 CRC32 路径。
2. **多骨骼位移轨道（不仅限 `Bip001`）**：`RightHand_Point`、`LeftHand_Point`（手内微调，约 1–3 cm）与武器根骨骼（`Bone005`、`Weapon_Root`、`Flight_Root`、`Wea_Usp_001_root` 等）均含关键 `localPosition` 动画，缺省会导致握持偏移或武器错位。
3. **同类型不同皮肤的绑定态差异（如 `wea_flight_003`）**：`wea_flight_001` 中 `Wand_Root` 绑定态为 `(0, 0, 0)`，而 `wea_flight_003` 为 `(0.009, -0.377, 1.165)`，`Ani_Nor_Flight_Idle001` 显式将其驱动至 `(0, 0, 0)`。烘焙时需在主采样后用独立 `PlayableGraph` 哨兵探测（避免污染主图 Write Defaults），凡被曲线覆写的武器/挂点骨骼均强制导出位移轨道。
4. **切换动作/角色时的状态还原**：切回 75 根标准动作或切换角色时，需将不再受当前动作控制的武器骨骼与手部挂点还原至绑定态，并停止原角色的自动武器持握动作。
