# 3D 模型渲染

本文基于 `1.5.0` 版本还原的 C# 代码（`Assembly-CSharp.dll`）、反编译 Lua 脚本与最终版本 AssetBundles（着色器 GLES3 反编译片段与材质），整理游戏的卡通渲染着色器体系、光照阴影、后处理管线及画质分级机制。角色模型资产结构、模块化换装、表情/物理驱动与武器动作详见 [character-model.md](character-model.md)。

## 概要

| 项         | 实现                                                                                                                                                        |
|------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 渲染管线   | Unity 2019.4 Built-in Forward 渲染 + 自研后处理框架 `SeanLib.PostProcessV2`（支持 `Unity` / `ZBuffer` / `MRT` 三种数据源管线）                              |
| 角色着色器 | `Lapis/Character/*` 共 14 个着色器，采用 Half-Lambert + Smoothstep 阶梯漫反射、`_ShadeTex` 暗部染色/AO、多形态高光、菲涅尔边缘光与单 Pass 扩展双像素光      |
| 描边方案   | 独立 `OUTLINE` Pass（`Cull Front`），裁剪空间按 `gl_Position.w` 等宽法线外扩 + 屏幕宽高比补偿；顶点色 `R` 控宽、`G` 控深度偏移；头发改用 `TANGENT` 平滑法线 |
| 面部与眼部 | 面部用 `dot(L, HeadUp)` 与 `_MaskTex.a` 控制额头刘海阴影、`_MainTex.a` 驱动腮红；眼部按顶点色 `R` 区分虹膜与高光层，支持 UV 旋转与正弦闪烁 HDR 高光         |
| 阴影方案   | 双轨切换：高画质启用实时 ShadowMap（Fallback `Lapis/Character/ShadowCaster`）；关闭实时阴影时回退至 `GeometricShadowCast` 脚底几何投影                      |
| 画质分级   | Lua 层按 4 档（`Ultra`/`High`/`Medium`/`Low`）联动 `Shader.globalMaximumLOD`（`400`/`300`/`200`/`100`）、蒙皮骨骼数、贴图 Mip 降级与后处理开关              |

## 整体渲染架构

```mermaid
flowchart TB
    subgraph Lua["Lua 控制层 (assets/lua)"]
        GS["DlgGraphicSetting / PageSetting\n(4档画质 / ShaderLOD / 阴影 / 后处理开关)"]
        SceneLua["SceneBase / SceneMainStage / SceneFight*\n(场景加载 / SceneEnvironment 绑定)"]
    end

    subgraph CS_Actor["3D 角色与场景管理 (Assembly-CSharp)"]
        Env["Oz.Graphics.SceneEnvironment\n(Batch / Rendering / Shader / Shadow / Light)"]
        Avatar["Oz.ActorModule.AvatarSystem\n(SkeletonSystem + Skinning/AttachablePart)"]
        Expr["ExpressionAnimator + EyeDirection\n(BlendShapes + MPB 腮红/刘海影/眼高光)"]
        Spring["Physical.RuntimeOpt + SpringJobMgr\n(JobSystem 并行弹簧骨)"]
    end

    subgraph Forward["Built-in Forward 渲染阶段"]
        Shadow["ShadowCaster Pass / GeometricShadowCast"]
        CharPass["Lapis/Character/*\n(BASE Pass + OUTLINE Pass / 双 Pass 半透)"]
        ScenePass["Lapis/Scene/* & Object/*\n(Lightmap / Crystal / Metal / Mirror / VLB / Instanced)"]
    end

    subgraph PostFX["自研后处理管线 (SeanLib.PostProcessV2)"]
        DS["DataSource Pipline\n(Unity / ZBuffer / MRT)"]
        BFX["BuiltinFX\n(Bloom / Blur+DOF / Color / Vignette / Glow / ToneMapping)"]
        Comp["FinalCompose (Uber Shader) → FXAA / SMAA"]
        UI3D["GetRT2UIRawImage / PutGlobalTexture2RawImage"]
    end

    GS -->|" globalMaximumLOD / QualitySettingUtil / GlobleSetting "| Forward
    GS --> PostFX
    SceneLua --> Env
    Env -->|" 全局 _SceneRim / _RimColor / PIXELLIGHT1-2 "| CharPass
    Env -->|" Raycast + 曲线 _Value "| Shadow
    Env -->|" SettingsProfile "| PostFX
    Avatar --> CharPass
    Expr -->|" MaterialPropertyBlock "| CharPass
    Spring -->|" TransformAccessArray "| Avatar
    Shadow --> CharPass --> DS
    ScenePass --> DS
    DS --> BFX --> Comp
    Comp -->|" 主屏输出 "| Screen["Framebuffer"]
    Comp -.->|" RenderTexture "| UI3D
```

## 角色着色器体系（`Lapis/Character/*`）

> 贴图通道约定（`_MainTex`/`_ShadeTex`/`_SpecularTex`/`_FeatureTex`/`_MaskTex`）与顶点属性复用（`COLOR.rg`/`TANGENT`/`UV1`）见 [character-model.md](character-model.md#贴图通道与顶点属性约定)。

### 着色器清单

| 着色器名                                                     | 队列 / RenderType                        | SubShader LOD 档位      | 核心特性                                                                                                                              |
|--------------------------------------------------------------|------------------------------------------|-------------------------|---------------------------------------------------------------------------------------------------------------------------------------|
| `Lapis/Character/Face`                                       | `Geometry` / `Opaque`                    | `300 / 200 / 100`       | 头顶方向光影 + `_MaskTex.a` 刘海影 + `_CheekColor` 腮红 + 边缘光 + 描边                                                               |
| `Lapis/Character/Eye`                                        | `AlphaTest` / `TransparentCutout`        | `300 / 100`             | 顶点色双层渲染；高光层按 `_RotAng + _Amplitude * sin(_Time.w * _Period)` 旋转闪烁并输出 HDR `_Brightness`                             |
| `Lapis/Character/Brow`                                       | `Geometry` / `Opaque`                    | `300 / 100`             | 眉毛专用轻量着色器（支持 `PIXELLIGHT1/2`，无描边）                                                                                    |
| `Lapis/Character/Hair`                                       | `Geometry` / `Opaque`                    | `300 / 200 / 0`         | Half-Lambert 阶梯漫反射 + Smoothstep 高光带 + 边缘光 + `TANGENT` 平滑法线描边                                                         |
| `Lapis/Character/Body Base Opaque / Cutout / Transparent`    | `Geometry` / `AlphaTest` / `Transparent` | `400 / 300 / 200 / 100` | 基础服装/皮肤着色器：标量 `_Ramp` + Blinn-Phong 阶梯高光 + 边缘光；Transparent 版为双 Pass 先背后面                                   |
| `Lapis/Character/Body Feature Opaque / Cutout / Transparent` | `Geometry` / `AlphaTest` / `Transparent` | `400 / 300 / 200 / 100` | 进阶服装着色器：`_FeatureTex` 四通道控制 + `_SpecularTex` + 各向异性高光（`ANISOMODE_KAJIYAKAY_T` / `ANISOMODE_CIRCLE`）+ `_Emission` |
| `Lapis/Character/Body Feature Sparkle` / `... Transparent`   | `Geometry` / `Transparent`               | `400 / 300 / 200 / 100` | 演出服亮片着色器：`_FeatureTex.g` 遮罩 + UV 空间 3×3 网格哈希程序化闪烁亮片（`_SparkleParam`）                                        |
| `Lapis/Character/Enemy`                                      | `Geometry` / `Opaque`                    | `300 / 200 / 100`       | 敌方着色器：独立 `_SpecularRamp` + `MODE_DISSOLVE`（消融）与 `MODE_DITHER`（半透抖动）                                                |
| `Lapis/Character/ShadowCaster`                               | `Opaque`                                 | `80`                    | 统一 Fallback 阴影投射 Pass（`Cull Off`）                                                                                             |

> 注：所有角色着色器片元输出 `SV_Target0.w = 1.0 - _Color.w`。

### 核心着色公式（基于 GLES3 反编译）

1. **卡通阶梯漫反射（Body / Hair / Enemy）**：

   $$t = \text{smoothstep}\!\left(\frac{\text{Ramp}}{2},\; 1 - \frac{\text{Ramp}}{2},\; \frac{\mathbf{N}\cdot\mathbf{L} + 1}{2}\right), \qquad m = \min(t,\; \text{ShadeTex}.a)$$

   $$\mathbf{C}_{\text{diff}} = \text{lerp}(\text{MainTex}.rgb \cdot \text{ShadeTex}.rgb,\; \text{MainTex}.rgb,\; m)$$

   当默认 `_Ramp = 0.95` 时，明暗过渡带集中在 `[0.475, 0.525]`，形成锐利二次元赛璐璐边界；启用实时阴影（`SHADOWS_SCREEN`）时，阴影衰减进一步参与暗部混合。

2. **面部专用光照与腮红（`Face`）**：
    * 腮红: $`\mathbf{C}_{\text{base}} = \text{lerp}(\text{MainTex}.rgb,\; \text{CheekColor}.rgb,\; (1 - \text{MainTex}.a)\cdot \text{CheekPower})`$。
    * 阴影不使用常规 $`\mathbf{N}\cdot\mathbf{L}`$ 以避免面部硬边畸变，而是取角色头部世界空间上方向 $`\mathbf{U}_{\text{head}}`$
      与主光点积 $`u = \sqrt{\max((\mathbf{L}\cdot\mathbf{U}_{\text{head}})\cdot 0.5 + 0.5,\; 0)}`$，结合额头遮罩 $`f = \text{smoothstep}(0, 1, (\text{ForeheadShade} - \text{MaskTex}.a)\cdot 20)`$ 叠压二次暗色
      `ShadeTex.rgb²` 并取 $`\min(u, (1 - f)\cdot \text{ShadeTex}.a)`$。

3. **边缘光（Rim Light）**：

   $$r = \text{saturate}\!\left((1 - \text{saturate}(\mathbf{N}\cdot\mathbf{V}))^{\text{RimParam}.z}\cdot \text{RimParam}.y + \text{RimParam}.x\right)\cdot \text{RimParam}.w \cdot \max(\mathbf{N}\cdot\mathbf{L}, 0)$$

   $$\mathbf{C}_{\text{rim}} = \text{lerp}(\mathbf{C}_{\text{diff}},\; \text{RimColor}.rgb,\; \text{SceneRim}) \cdot r$$

   其中 `_SceneRim` 与 `_RimColor` 由 `Oz.Graphics.ShaderSettings` 全局下发。

4. **高光与程序化亮片**：
    * **Body Base / Enemy**：Blinn-Phong $`(\max(\mathbf{N}\cdot\mathbf{H}, 0.01))^{\text{Shininess}\times 128}`$ 经 `_Ramp` / `_SpecularRamp` 做 Smoothstep 阶梯化。
    * **Body Feature**：通过 `ANISOMODE_KAJIYAKAY_T` / `ANISOMODE_CIRCLE` + `_AnisoOffset` 实现织物/金属各向异性高光，并叠加 `_Emission * _FeatureTex.a`。
    * **Body Feature Sparkle**：在片元内按 `_SparkleParam = (resolution, size, frequency, strength)` 对 UV 网格做 3×3 邻域哈希点距判定，结合屏幕空间坐标 `screenPos.x` 与 $`\mathbf{N}\cdot\mathbf{L}`$
      驱动正弦闪烁，实现视角/动作变化时的演出服亮片反射。
    * **Eye 高光层**：当 `in_COLOR0.r != 0` 时，绕 UV 中心 `(0.5, 0.5)` 旋转 $`\theta = \text{RotAng} + \text{Amplitude}\cdot\sin(\text{Time}.w \cdot \text{Period})`$ 采样 `_MainTex.a`，经
      `_MainTex.a * _HighLight - in_COLOR0.r + 0.5 < 0` 裁剪后直接输出 HDR `_Brightness`（默认 `2.0`，配合 Bloom 产生星光感）。

5. **单 Pass 扩展双像素光（`PIXELLIGHT1` / `PIXELLIGHT2`）**：
   为避免移动端 ForwardAdd 多 Pass 翻倍 DrawCall，`LightSettings` 在主 Pass 中通过全局关键字注入最多 2 盏额外光源：
    * `P_Light{1,2}_col` = `light.color * light.intensity`
    * `P_Light{1,2}_pos` = 方向光时为 `(forward.xyz, -1)`，点光源时为 `(position.xyz, range)`；着色器以 `pos.w < 0` 分支计算方向光或带距离衰减的点光。

6. **描边 Pass（`OUTLINE`）**：
   ```glsl
   // 顶点着色器核心逻辑（Cull Front）
   vec2 clipNormal = normalize((Projection * View * vec4(normalOrTangent, 0.0)).xy);
   vec2 offset = clipNormal * gl_Position.w;               // 乘 w 保持屏幕空间等宽
   // 依据 unity_CameraInvProjection 计算宽高比 aspect，短轴缩放补偿避免拉伸
   offset *= in_COLOR0.r * _Outline * 0.003;               // 顶点色 R 控制粗细
   gl_Position.xy += offset;
   gl_Position.z  += clamp(1.0 - in_COLOR0.g, 0.0, 1.0) * 0.0007; // 顶点色 G 深度退让
   ```
   片元着色器以 `UV1` 采样 `_MainTex`，输出 `_MainTex.rgb * lerp(1, _OutlineColor.rgb, _OutlineColor.a) * _Color.rgb * _LightColor0.rgb`。

7. **半透明服饰双 Pass 排序**：
   `Body * Transparent` 在 LOD 400/300 下拆分两 Pass 解决裙摆/薄纱自遮挡错乱：
    * `Pass 0 (BACK)`：`Cull Front`、`ZWrite Off`、`Blend SrcAlpha OneMinusSrcAlpha`
    * `Pass 1 (FRONT)`：`Cull Back`、`ZWrite On`、`Blend SrcAlpha OneMinusSrcAlpha`

### 4 档 Shader LOD 退化策略

| `Shader.globalMaximumLOD` | 漫反射与阴影                                     | 高光与边缘光                                             | 像素扩展光      | 描边 Pass | 半透明服饰 Pass                                             |
|---------------------------|--------------------------------------------------|----------------------------------------------------------|-----------------|-----------|-------------------------------------------------------------|
| `400`（Ultra）            | 逐像素 + 实时阴影                                | 完整（Blinn-Phong / Aniso / Sparkle + Rim）              | `PIXELLIGHT1/2` | 开启      | 双 Pass（Back → Front）                                     |
| `300`（High）             | 逐像素 + 实时阴影                                | Body Base 裁剪高光与 Rim；Face/Hair/Feature 保留核心效果 | `PIXELLIGHT1/2` | 开启      | 双 Pass（Back → Front）                                     |
| `200`（Medium）           | 退化为逐顶点 `N·L`，关闭实时阴影                 | 裁剪                                                     | 关闭            | 关闭      | 退化为单 Pass `Cull Off`（Feature Transparent 保留双 Pass） |
| `100`（Low）              | 无 `_ShadeTex` 纯贴图乘光色（`DisableBatching`） | 裁剪                                                     | 关闭            | 关闭      | 单 Pass 无光照                                              |

## 场景环境、阴影与特殊材质

### `Oz.Graphics.SceneEnvironment` 场景环境控制器

每个 3D 场景挂载 `SceneEnvironment`，在 `Awake` / `OnEnable` / `Update` / `LateUpdate` 中统一接管：

* **静态合批（`BatchSettings`）**：`AutoBatching` 开启时对 `StaticRoot` 调用 `StaticBatchingUtility.Combine`。
* **环境光与雾（`RenderingSettings`）**：写入 Unity `RenderSettings`（默认 `AmbientMode.Trilight` 梯度环境光 + 线性/指数雾）。
* **全局边缘光（`ShaderSettings`）**：设置全局 `_SceneRim` / `_RimColor`。
* **自定义像素光（`LightSettings`）**：每帧同步最多 2 盏 `PixelLights` 至 `PIXELLIGHT1/2` 关键字与全局向量。
* **双轨阴影系统（`ShadowSettings` + `GeometricShadowCast`）**：
    * 当实时阴影开启（`QualitySettingUtil.GetShadows() == true`）且未勾选 `ForceGeometryShadow` 时，清空场景中所有 `GeometricShadowCast` 的网格与材质，由 Unity 实时 ShadowMap（
      `QualitySettings.shadowDistance`，默认 `15f`，离开场景复原为 `12f`）渲染。
    * 当实时阴影关闭或强制启用几何影时，在 `LateUpdate` 中向下射线检测地面高度 `worldHeight`（距离 `10f`），按角色离地高度归一化 $`h = \text{Clamp01}((y - \text{worldHeight}) / \text{MaxHeight})`$ 采样
      `ScaleCurve`、`OffsetCurve`、`AlphaCurve`，通过 `MaterialPropertyBlock` 写入 `_Value = (scale, offset, alpha, 0)` 并将投影面片置于 `worldHeight + 0.01f`。

### 场景、物件与舞台专用着色器

| 类别           | 代表着色器                                                              | 用途与机制                                                                                                                      |
|----------------|-------------------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------|
| 场景光照贴图   | `Lapis/Scene/LightMapOpaque / CutOut / Transparent`、`Non-lightmap*`    | 预烘焙 Lightmap 场景（默认 `FORCENOSHADOWCASTING`），可选 `FEATURE_LIGHTING` 开启实时光/边缘光，同样具备 `300/200/100` LOD 降级 |
| 特殊物件       | `Lapis/Object/Crystal`、`Metal`、`Mirror`                               | 视差高度贴图 + CubeMap 反射水晶；环境反射金属；平面镜面反射（`_ReflectionTex`）                                                 |
| 舞台体积光     | `VolumetricLightBeam/Beam` / `Beam_Level1`（`VLB.VolumetricLightBeam`） | 演唱会/舞台聚光灯光束（带深度软混合与 3D 噪声），受画质面板 `VolumetricLight` 开关控制                                          |
| 集群与顶点动画 | `SeanLib/Instanced/Base                                                 | CutOut                                                                                                                          |Blend|BlendDepth`、`SeanLib/AnimMapShader`、`ClusterAnimShader` | 舞台观众席/荧光棒等大批量物件的 GPU Instancing 与顶点动画贴图（VAT，`_AnimMap` + `_AnimLen`）渲染 |
| 屏幕抓帧       | `Screen/SeanGrabPass`、`Special/LyleGrabPass`                           | 扭曲/折射类特效的屏幕缓冲采样                                                                                                   |

## 自定义后处理管线（`SeanLib.PostProcessV2`）与 UI 3D 渲染

`SceneBase:Create()` 在主相机 `[Predeploy]/Camera` 上自动挂载 `SeanPostProcessLayer`，并支持通过 `VolumeMachine` 与 Timeline（`PostProcessClip` / `PostProcessMixer`）按镜头动态插值参数：

1. **数据源管线（`PiplineSetting.piplineType`）**：
    * `UnityPipline`（`SOURCE_UNITY`）：复用 Unity 原生相机缓冲，支持 `AllowHDR` / `AllowMSAA`。
    * `ZBufferPipline`（`SOURCE_ZBUFFER`）：关闭 MSAA，通过 `SetTargetBuffers` 输出独立 `_ColorTexture`（支持 `ARGBHalf` HDR）与全局 `_DepthTexture`，支持 `resolutionScale` 缩放渲染分辨率。
    * `MRTPipline`（`SOURCE_MRT` + `MRT_COLORHDR`）：关闭 MSAA 与 Unity HDR，通过 MRT 同时输出 `_ColorTexture`、`_ColorHDRTexture`（由 `BeforeForwardOpaque` CommandBuffer 清空）与 `_DepthTexture`。
2. **后处理链路与合并**：
    * `Bloom`：最多 8 级降/升采样金字塔，支持防闪烁（`PrefilterAntiflicker`）、镜头污渍贴图（`m_DirtTex`）与 `MRTPrefilter`。
    * `Blur`：基于 `_DepthTexture` 计算弥散圆（`DOF_COC`）实现景深模糊（`Hidden/Sean/BuiltIn/DepthOfFiled` + `Hidden/Sean/BuiltIn/Blur`）。
    * `FinalCompose`（`Hidden/Sean/BuiltIn/FinalCompose`）：Uber Pass 一次性合成 `_BloomTex`、`_BlurTex`、`_DepthOfFieldCoc`、`_LutTex`（色彩分级）、`_BCG`（亮度/对比度/伽马）、`_Coeffs`（ToneMapping）、
      `_VignetteTex` 与 `_GlowTex`。
    * **抗锯齿（`AntiAilasing`）**：后处理阶段可选 `BuiltinFXAA`、`FXAA` 或带预计算查表纹理（`GlobalSean_AreaTexture` / `SMAATables`）的 `SMAA`。
3. **UI 内嵌 3D 模型渲染**：
   通过 `GetRT2UIRawImage`（读取 `ProcessBuffer.ScreenCapRT` 并按 `RawImage` 尺寸动态同步相机 `aspect`）及 `PutGlobalTexture2RawImage`（直接绑定主相机 `SeanPostProcessLayer.OutputRT()`）将 3D 相机画面输出至
   uGUI `RawImage`。

## 画质分级与性能控制

Lua 层 `DlgGraphicSetting.lua`（首次按设备分级初始化）与 `PageSetting.lua`（玩家手动设置）将画质划分为 4 档，各档位对应渲染参数如下：

| 预设档位          | `Shader.globalMaximumLOD`                            | 骨骼蒙皮权重 (`SkinWeights`) | 贴图 Mip 降级 (`MasterTextureLimit`) | 分辨率档位 | 实时阴影         | HDR (`ARGBHalf`) | Bloom | 景深 (DOF/Blur) | 抗锯齿 (AA) | 体积光 (`VolumetricLight`) |
|-------------------|------------------------------------------------------|------------------------------|--------------------------------------|------------|------------------|------------------|-------|-----------------|-------------|----------------------------|
| **Ultra（最高）** | `400`                                                | `FourBones` (4)              | `0`（原分辨率）                      | 高         | 开               | 开               | 开    | 开              | 开          | 开                         |
| **High（高）**    | `300`                                                | `FourBones` (4)              | `0`（原分辨率）                      | 中         | 关（回退几何影） | 开               | 开    | 关              | 关          | 开                         |
| **Medium（中）**  | `200`                                                | `TwoBones` (2)               | `1`（1/2 尺寸）                      | 中         | 关（回退几何影） | 关               | 开    | 关              | 关          | 关                         |
| **Low（低）**     | `100`（面板预设对应 `200`+低分辨率，手动可切 `100`） | `OneBone` (1)                | `2`（1/4 尺寸）                      | 低         | 关（回退几何影） | 关               | 关    | 关              | 关          | 关                         |

* 分辨率缩放由 `SeanLib.PostProcessV2.GlobleSetting.SetResolution(percent)` 基于 `OriginResolution` 等比调用 `Screen.SetResolution`；帧率独立支持 `30` / `60` FPS 切换；HDR 额外校验
  `SystemInfoUtil.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf)`。
