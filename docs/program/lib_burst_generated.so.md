# lib_burst_generated.so

## 概要

| 项     | 值                                                                                                                                                   |
|--------|------------------------------------------------------------------------------------------------------------------------------------------------------|
| 功能   | Unity Burst AOT 编译生成的原生作业库，承载角色动态骨骼（头发、裙摆、胸部）物理模拟的 3 个 `[BurstCompile]` 作业及 1 个运行时探针                     |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                                                           |
| 工具链 | Unity Burst AOT + NDK `r19`（build `5232133`）、Android clang `8.0.2`（LLVM `8.0.2svn`）、API 21；`armeabi-v7a` 使用 `GNU gold 1.12` 链接            |
| 依赖   | `libm.so`、`libdl.so`、`libc.so`（`arm64-v8a` 仅实际导入 `libc.so` 的 `__cxa_atexit`、`__cxa_finalize`；`armeabi-v7a` 另导入 `libm.so` 的 `floorf`） |
| 使用   | `libunity.so` 按需动态装载，经 `burst.initialize` 绑定引擎内部函数后，按方法签名 MD5 解析并调度执行                                                  |

## 文件

| 版本            | ABI           | 大小（字节） | SHA-256                                                            |
|-----------------|---------------|-------------:|--------------------------------------------------------------------|
| `1.2.0`–`1.5.0` | `arm64-v8a`   |       17,272 | `4C42A3D9C064E1AF1B42358643D6302E4C9B580CF693AD4A60854F4C86A0255F` |
| `1.0.3`–`1.1.0` | `arm64-v8a`   |       17,272 | `F62C863AA42BAA986CEC6AA2B7107C6DA2A2F53135075302856FB94B330025E4` |
| `1.5.0`         | `armeabi-v7a` |       15,492 | `FC6CFECAE5929C094AED7D62CF0FFB7B7FE7A4B483812F3385F74AF847441183` |
| `1.4.0`         | `armeabi-v7a` |       15,492 | `75DF3470615902533AC24B78FB37B72990791B40AEC72BDB97ADD7D5D54A07BB` |
| `1.3.0`         | `armeabi-v7a` |       15,492 | `F48F69021EBA9FB369553016C684E01F41FA9413B7C4AC2B1B63BA8F35EFD23F` |
| `1.2.0`         | `armeabi-v7a` |       15,492 | `638A95621AC48ECC08CCCB8BF8B38DF09DDBBB3573C21F89357FFF4D4B068816` |
| `1.1.0`         | `armeabi-v7a` |       15,492 | `B8ACA68094C0A1EDA345B5AE1EEE579D5CFD3269B04AD155A6FC8674D574765D` |
| `1.0.4`         | `armeabi-v7a` |       15,492 | `A78A7D08645D07E1744F56DECF79DD822D71D78D1D535D020BECF2429D7DE230` |
| `1.0.3`         | `armeabi-v7a` |       15,492 | `E2E9A022D7437B547A0C9CA461456FDFE1E09F9B530B6D4CF69980348A9F20EE` |

全部 7 个版本在逻辑上仅分两套代码：`1.0.3`–`1.1.0` 与 `1.2.0`–`1.5.0`。两者仅在 `SpringBoneJob` 的裙摆 Z 轴限位条件上存在一处改动（见下文）。

`armeabi-v7a` 同组内的 `.text` 逐字节一致；SHA-256 逐版本不同是因为 `GNU gold` 将含随机临时目录名的输出路径写入 `.gnu.version_d` 与 `.dynstr`（如 `1.5.0` 为
`/Users/kc-pazuran/Documents/lapiz_jp/lapiz-client-android/Temp/Burst/burst-aot33qxtjx6.yq7/lib_burst_generated.so`），并连带改变 `.note.gnu.build-id`。

### 文件结构

以 `1.5.0`、`arm64-v8a` 为例。除另有标注外，下文地址均为该样本的 ELF 虚拟地址。

| 节                    | 地址      | 大小     | 说明                                                                 |
|-----------------------|-----------|----------|----------------------------------------------------------------------|
| `.text`               | `0x6a0`   | `0x248c` | NDK CRT 样板与 7 个 Burst 导出函数                                   |
| `.rodata`             | `0x2b2c`  | `0x17b`  | `burst.initialize0` 查询的 8 个 Unity 内部函数名串                   |
| `.note.android.ident` | `0x2e00`  | `0x98`   | Android API 21、NDK `r19`（`5232133`）标识                           |
| `.fini_array`         | `0x13000` | `0x10`   | 指向 `__on_dlclose_late`（`0x6b0`）与 `__on_dlclose`（`0x6a0`）      |
| `.data`               | `0x131f0` | `0x8`    | `__dso_handle`                                                       |
| `.bss`                | `0x131f8` | `0x38`   | 7 个 Unity 内部函数指针槽（各 8 字节）                               |
| `.symtab`             | —         | `0x6f0`  | 保留符号表，含 `crtbegin_so.c`、`main`、`burst.init.module` 文件符号 |

`e_entry` 指向 `__on_dlclose`（`0x6a0`），用于卸载时调用 `__cxa_finalize(&__dso_handle)`。库内无 DWARF 调试节。

## 导出

下表列出全部 7 个导出函数，省略链接器生成的段边界符号（`__bss_start__`、`__bss_end__`、`_bss_end__`、`__end__` / `_edata`、`__bss_start`、`_end`）。地址按 ARM64 / ARMv7 排列，后者保留 Thumb
标志位。

| 地址                | 符号                               | 签名                                                                                                                    | 功能                                                                |
|---------------------|------------------------------------|-------------------------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------|
| `0x2b10` / `0x29bd` | `burst.initialize`                 | `void burst.initialize(void *(*resolve)(const char *))`                                                                 | 模块初始化入口，依次调用 `burst.initialize1` 与 `burst.initialize0` |
| `0x2a68` / `0x2915` | `burst.initialize0`                | `void burst.initialize0(void *(*resolve)(const char *))`                                                                | 通过引擎回调解析 Unity 内部函数并写入 `.bss`                        |
| `0x6e4` / `0x5f5`   | `burst.initialize1`                | `void burst.initialize1(void)`                                                                                          | 空桩，直接返回                                                      |
| `0x6dc` / `0x5f1`   | `8c2be93e18276203cbd918daa2748a10` | `bool fn(void)`                                                                                                         | 恒返回 `1`（Burst 启用探测桩）                                      |
| `0x6e8` / `0x5f9`   | `973521562986ee3420a103a198d7f434` | `void Execute(ApplySpringBoneResultJob *job, TransformAccessArray *arr, void *unused, JobRanges *ranges, int jobIndex)` | `ApplySpringBoneResultJob`：按父节点就绪标记回写骨骼旋转            |
| `0x7f8` / `0x6c9`   | `3392a4fb12d2fb1fac11f4523fd54c8e` | `void Execute(ApplySpringBoneEditorJob *job, TransformAccessArray *arr, void *unused, JobRanges *ranges, int jobIndex)` | `ApplySpringBoneEditorJob`：无条件回写骨骼旋转                      |
| `0x8d4` / `0x779`   | `42ea4af76ca8b61a5c4328c10f5762e8` | `void Execute(SpringBoneJob *job)`                                                                                      | `SpringBoneJob`：动态骨骼 Verlet 积分、碰撞解算与角度限位           |

## 加固

无。未加壳、未加密、未混淆，保留 `.symtab`。ELF 仅启用常规 `NX`，未启用 `RELRO` 与 AArch64 `BTI`/`PAC`。

## 功能点

### `burst.initialize`：引擎装载与内部函数绑定

`libunity.so` 在首次解析 Burst 委托时按需装载本库（以下引擎地址均指 `1.5.0`、`arm64-v8a` 的 `libunity.so`）：

```text
libunity.so :: sub_8d5770 (Burst 委托解析)
  ├─ 首次调用：dlopen("_burst_generated") → dlsym("burst.initialize")
  │    └─ burst.initialize(sub_8d4688)
  │         ├─ burst.initialize1()   // 空桩
  │         └─ burst.initialize0(sub_8d4688) → 解析 8 个内部函数并缓存至 .bss
  └─ sub_8d4f2c (格式化方法签名) → sub_4b9be8 (MD5) → sub_30f0bc (小写十六进制)
       └─ dlsym(handle, md5_hex) → 注册为原生作业入口
```

`sub_8d4688` 是引擎侧符号解析回调：以 `#dllimport:` 开头时按 `plugin|symbol` 查外部插件，否则在引擎内部函数表中按名查找。`burst.initialize0` 共查询 8 个名称；因编译产物中无中止路径，
`burst_abort` 的返回值被丢弃，其余 7 个函数指针依次存入 `.bss`：

| `.bss` 槽位（ARM64） | Unity 内部函数名                                                  | 用途                             |
|----------------------|-------------------------------------------------------------------|----------------------------------|
| —（未保存）          | `burst_abort`                                                     | Burst 异常中止回调               |
| `0x131f8`            | `UnityEngine.Jobs.TransformAccessArray::GetSortedToUserIndex`     | 取排序索引到用户索引的映射表     |
| `0x13200`            | `UnityEngine.Jobs.TransformAccessArray::GetSortedTransformAccess` | 取 `TransformAccess` 数组基址    |
| `0x13208`            | `UnityEngine.Jobs.TransformAccess::SetRotation`                   | 回写骨骼世界旋转                 |
| `0x13210`            | `UnityEngine.Quaternion::FromToRotation_Injected`                 | 计算两方向向量间的旋转四元数     |
| `0x13218`            | `UnityEngine.Quaternion::Inverse_Injected`                        | 四元数求逆（用于世界转局部旋转） |
| `0x13220`            | `UnityEngine.Quaternion::Internal_ToEulerRad_Injected`            | 四元数转欧拉角（弧度）           |
| `0x13228`            | `UnityEngine.Quaternion::Internal_FromEulerRad_Injected`          | 欧拉角（弧度）转四元数           |

### `SpringBoneJob`（`42ea4af76ca8b61a5c4328c10f5762e8`）

对应 `Assembly-CSharp` 中的 `SpringBoneJob : IJob`，负责逐帧解算角色头发、裙摆、胸部等弹簧骨物理。结构体布局（来自 IL2CPP 元数据并与反编译偏移核对一致）：

| 结构                            |   大小 | 关键字段偏移                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
|---------------------------------|-------:|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `SpringBoneJob`                 | `0x46` | `+0x00` `ColliderData`、`+0x10` `ColliderTransforms`、`+0x20` `BoneData`、`+0x30` `BoneTransforms`、`+0x40` `float td`、`+0x44` `bool IsRevant`、`+0x45` `bool SupportZLimit`                                                                                                                                                                                                                                                                                                                                             |
| `SpringBoneData`                | `0xc0` | `+0x00` `LocalPosition`、`+0x0c` `BaseLocalRotation`、`+0x1c` `BaseGlobalRotation`、`+0x2c` `ParentIndex`、`+0x30` `SiblingIndex`、`+0x32` `ColliderCount`、`+0x34` `BoneLength`、`+0x38` `BoneAxis`、`+0x44` `Radius`、`+0x48` `StiffnessForce`、`+0x4c` `DragForce`、`+0x50` `ExternalForce`、`+0x5c` `EffectForce`、`+0x68` `LowRotationLimit`、`+0x74` `HighRotationLimit`、`+0x80` `IsHair`、`+0x81` `IsSkirt`、`+0x82` `IsBreast`、`+0x84` `SkirtZLimit`、`+0xb8` `ColliderIndexBit`、`+0xbc` `enableRotationLimit` |
| `SpringBoneTransformBuffer`     | `0x64` | `+0x00` `IsSetted`、`+0x02` `ParentIndex`、`+0x10` `ParentRotation`、`+0x20` `Position`、`+0x2c` `Rotation`、`+0x3c` `LocalRotation`、`+0x4c` `PreviousTipPosition`、`+0x58` `CurrentTipPosition`                                                                                                                                                                                                                                                                                                                         |
| `SpringColliderData`            | `0x1c` | `+0x00` `Radius`、`+0x04` `Offset`、`+0x10` `SiblingIndex`、`+0x14` `SiblingRadius`、`+0x18` `CompareBit`                                                                                                                                                                                                                                                                                                                                                                                                                 |
| `SpringColliderTransformBuffer` | `0x40` | `+0x00` `Matrix4x4 GlobalMatrix`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |

主循环执行流程如下：

1. **迭代次数**：`IsRevant != 0` 时执行 40 次（`0x28`）以完成骨骼复位预热，否则执行 1
   次。由 [SpringManager.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Physical/RuntimeOpt/SpringManager.cs)（`UpdateJobSys`，RVA `0x152F7C0`；编辑器调试版
   `Physical.EditorDebug.SpringManager` 同构）经三条路径置为 `true`：① 根节点 `transform.position` 或 `rootTrs.position` 单帧位移超 `lengthLimitMax`（`1f`），即瞬移/切位；② `Paused` 属性由
   `true` 恢复为 `false`（`set_Paused`，RVA `0x152F700`）置位 `updateBone`；③ `CheckScaleChange()`（RVA `0x152FD20`）检测到 `transform.lossyScale.x` 变化超 `SCALE_CHANGE_SPLIT` 置位
   `updateBone`（后两条路径在 `!preventUpdateBone` 时执行 `RelevantBoneJob()` 并将 `IsRevant = true`）。
2. **父级变换与 Verlet 积分**：若 `ParentIndex >= 0`，由父骨 `Rotation` 与 `Position` 推算当前骨世界位置与基准旋转；否则直接沿用 `BoneTransforms` 中缓存的 `ParentRotation` 与
   `Position`。随后以 `CurrentTipPosition`、`PreviousTipPosition` 结合 `StiffnessForce * (baseRot * BoneAxis)`、`ExternalForce`、`EffectForce`、`DragForce` 和步长 `td` 进行 Verlet
   积分，并将末端距离归一化回 `BoneLength`。
3. **裙摆 Z 轴限位**：当满足启用条件且 `SupportZLimit == true` 时，将当前方向与 `BaseGlobalRotation` 的 Z 轴欧拉角差值归一化到 `[-180°, 180°]` 并截断至 `[-SkirtZLimit, +SkirtZLimit]`
   ，若发生截断则重算末端位置。
    - **版本差异（`1.1.0` → `1.2.0`）**：`arm64-v8a` 仅两字节不同：
      ```asm
      ; 1.0.3–1.1.0: if (!bone.IsHair && SupportZLimit)
      0xd88: ldrb w8, [x23, #0x80]
      0xdb0: cbnz w8, 0xee0
 
      ; 1.2.0–1.5.0: if (bone.IsSkirt && SupportZLimit)
      0xd88: ldrb w8, [x23, #0x81]
      0xdb0: cbz  w8, 0xee0
      ```
      早期版本误以 `!IsHair` 判定，会连带作用于非头发骨骼（如 `IsBreast`）；`1.2.0` 起修正为仅对 `IsSkirt` 生效。
4. **碰撞体解算**：当 `ColliderCount > 0` 时遍历碰撞体，仅处理 `(collider.CompareBit & bone.ColliderIndexBit) != 0` 的项，命中计数达 `ColliderCount` 即提前终止。根据骨骼与碰撞体是否含兄弟节点（
   `SiblingIndex >= 0`）分 4 条路径：
    - 仅当前骨 + 球体碰撞体：点球距离推离。
    - 仅当前骨 + 胶囊碰撞体（碰撞体含 `SiblingIndex`）：点线段最近点插值半径推离。
    - 兄弟骨线段 + 球体碰撞体：线段对球推离，同时修正本骨与兄弟骨末端。
    - 兄弟骨线段 + 胶囊碰撞体：线段对线段最近点推离；对非头发骨骼（`!IsHair`）额外执行三角形穿透检测与法向推离。
5. **旋转写回与头发欧拉角限位**：通过 `FromToRotation` 将 `BoneAxis` 对齐到新末端方向并写入 `Rotation`、`Position`、`CurrentTipPosition`。当 `enableRotationLimit && IsHair` 时，用
   `Inverse(ParentRotation) * Rotation` 求局部旋转，将 XYZ 欧拉角相对 `BaseLocalRotation` 截断到 `[LowRotationLimit, HighRotationLimit]`，若有变化则通过 `Internal_FromEulerRad` 更新
   `LocalRotation`、`Rotation` 和 `CurrentTipPosition`。

**ABI 实现差异**：角度归约使用 `floor((a - b) / 360.0f)`。`arm64-v8a` 直接编译为硬件指令 `frintm`，无需外部数学库调用；`armeabi-v7a` 因无对应指令，改为经 PLT 调用 `libm.so` 的 `floorf`。

### `ApplySpringBoneResultJob` 与 `ApplySpringBoneEditorJob`

两者均实现 `UnityEngine.Jobs.IJobParallelForTransform`，由 `TransformParallelForLoopStruct<T>.Execute` 驱动，按 `ranges` 分配的区间 `[start, end)` 遍历 `TransformAccessArray` 并通过
`TransformAccess::SetRotation` 将 `BoneTransforms[userIndex].Rotation`（`+0x2c`）写回场景节点：

```c
// 973521562986ee3420a103a198d7f434 (ApplySpringBoneResultJob)
SpringBoneTransformBuffer *b = &BoneTransforms[userIndex];
if (b->ParentIndex == -1 || BoneTransforms[b->ParentIndex].IsSetted) {
    TransformAccess_SetRotation(&transform, &b->Rotation);
    b->IsSetted = 1;
}

// 3392a4fb12d2fb1fac11f4523fd54c8e (ApplySpringBoneEditorJob)
SpringBoneTransformBuffer *b = &BoneTransforms[userIndex];
TransformAccess_SetRotation(&transform, &b->Rotation);
```

运行时版本（`ApplySpringBoneResultJob`）通过 `IsSetted` 保证父骨先于子骨应用旋转；编辑器调试版本（`ApplySpringBoneEditorJob`）将 `BoneTransforms` 声明为 `[ReadOnly]`，直接无条件写入。

### `8c2be93e18276203cbd918daa2748a10`：Burst 启用探针

函数体仅两条指令（ARM64：`mov w0, #0x1; ret`；ARMv7 Thumb：`movs r0, #0x1; bx lr`），为 Unity Burst 自动编入的常规探针桩，用于运行时确认 Burst AOT 代码已生效。

## 引用

* `libunity.so`：`sub_8d5770`（`0x8d5770`）负责装载 `_burst_generated`、调用 `burst.initialize(sub_8d4688)` 并按签名 MD5 解析原生函数指针。
* `libil2cpp.so`（`Assembly-CSharp`）：
    * `SpringJobMgr.AddJobAndSchedule`：统一注册并调度 `SpringBoneJob`、`ApplySpringBoneResultJob`、`ApplySpringBoneEditorJob`。
    * `Physical.RuntimeOpt.SpringManager`：运行时骨骼物理管理器，调度 `SpringBoneJob` 与 `ApplySpringBoneResultJob`。
    * `Physical.EditorDebug.SpringManager`：编辑器调试用骨骼管理器，调度 `SpringBoneJob` 与 `ApplySpringBoneEditorJob`。

全工程托管代码中仅上述 3 个结构体标注了 `[BurstCompile]`。

## 待探究

* [ ] `8c2be93e18276203cbd918daa2748a10` 对应的原始托管方法签名（对应类型疑似已在 IL2CPP Managed Stripping 阶段裁剪，未见于 `global-metadata.dat`）。
