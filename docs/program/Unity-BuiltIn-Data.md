# Unity 内置启动数据（`assets/bin/Data/`）

> 本文以 **1.5.0**（`com.klab.lapis-1.5.0/output/apktool/assets/bin/Data/`）为样本，基于 UnityPy 与二进制结构静态解析。

## 概要

APK 内 `assets/bin/Data/` 共 **241 个文件**、总计 **43,208,215 B**（约 41.2 MB），承担 Unity `2019.4.26f1c1` 引擎启动参数、IL2CPP 元数据、16 个内置场景框架及 `Resources/`
预置资产的承载；游戏主体内容（立绘、3D 模型、剧情、Lua 脚本等）则通过热更 AssetBundle 加载，详见 [assets/README.md](../assets/README.md)。

| 类别                                                     | 文件数 | 大小（字节） | 说明                                                                                                                                                                                                   |
|----------------------------------------------------------|-------:|-------------:|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `hash32`（32 位十六进制命名）                            |    179 |   24,513,938 | `Resources/` 与内置场景引用的序列化资产包（共 8,407 个对象，含 7,282 个 `MonoBehaviour`、32 个自定义 Shader、75 张 `Texture2D`、69 个 `Sprite`）                                                       |
| `Managed/*`                                              |     23 |   13,062,033 | 加密元数据 `game.dat`（11,748,252 B）、4 个托管程序集资源 `.dat`（`Grpc.Core`、`Newtonsoft.Json`、`System.Memory`、`mscorlib`）及 18 个 Mono BCL 配置文件（`etc/mono/*`，含 311,984 B `browscap.ini`） |
| `unity default resources`                                |      1 |    3,705,092 | Unity 引擎内置默认资源                                                                                                                                                                                 |
| `globalgamemanagers*`                                    |      2 |    1,013,264 | 引擎全局配置（`545,348` B）与托管脚本/XR 资产索引（`467,916` B）                                                                                                                                       |
| `Resources/unity_builtin_extra`                          |      1 |      584,464 | Unity 内置扩展着色器与默认材质                                                                                                                                                                         |
| `level0`–`level15`                                       |     16 |      234,520 | 16 个内置场景序列化数据                                                                                                                                                                                |
| `sharedassets0`–`15.assets`                              |     16 |       78,631 | 对应 16 个场景的共享资产表                                                                                                                                                                             |
| 其他（`boot.config`、`*.resource`、`UnitySubsystems/*`） |      3 |       16,273 | 启动配置、原始资源流与 ARCore 子系统清单                                                                                                                                                               |

## 启动与构建配置

### `boot.config` 与 `UnitySubsystemsManifest.json`

`boot.config`（149 B）配置了引擎最早期的运行时开关与构建时间戳：

```ini
wait-for-native-debugger=0
vr-enabled=0
hdr-display-enabled=0
androidStartInFullscreen=1
androidRenderOutsideSafeArea=1
buildDate=637970402206791590
```

- `buildDate` 为 .NET Ticks（自 `0001-01-01` 起每 100 ns 计 1），换算为 **UTC `2022-08-25 16:03:40.679`**（JST `2022-08-26 01:03:40`），即 1.5.0 发行包构建时间。
- `UnitySubsystems/UnityARCore/UnitySubsystemsManifest.json` 声明了 `UnityARCore 1.0.0` 子系统（`libraryName: "UnityARCore"`，输入 `ARCore-Input`）。

### `globalgamemanagers` 核心管理器

`globalgamemanagers` 共包含 18 个全局管理器对象，关键配置汇总如下：

| 管理器             | 关键配置与结论                                                                                                                                                                                                                                                                                                                                                           |
|--------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `BuildSettings`    | `m_Version = 2019.4.26f1c1`、`hasPROVersion = true`、`isNoWatermarkBuild = true`；**图形 API 仅启用 OpenGL ES 3.0**（`m_GraphicsAPIs = [11]`，无 Vulkan/GLES2）；`enabledVRDevices = []`；`preloadedPlugins = ["libnative-lib", "libbacktrace-native", "libcrashpad_handler"]`（印证 [libnative-lib.so](libnative-lib.so.md) 随 Backtrace 插件一并被标记为预加载原生库） |
| `PlayerSettings`   | 原始大小 684 B，含 `Klab`、`1.5.0`、`public.app-category.games`；因 Unity 中国版 `2019.4.26f1c1` 扩展字段与上游 `2019.4.26f1` TypeTree 存在布局偏移，标准 TypeTree 解析会在末尾数组处越界                                                                                                                                                                                |
| `GraphicsSettings` | `m_CustomRenderPipeline` 为空（使用 **Built-in Render Pipeline**，非 URP/SRP）；`m_LightsUseLinearIntensity = false`；`m_AlwaysIncludedShaders` 共 32 个（均为 Unity 标准内置/隐藏 Shader）；`m_PreloadedShaders = 0`                                                                                                                                                    |
| `QualitySettings`  | 仅保留 1 档 `Default`（`pixelLightCount = 1`、`shadows = 2`、`shadowResolution = 2`、`textureQuality = 0`、`antiAliasing = 0`、`vSyncCount = 0`、`lodBias = 0.7`、`skinWeights = 4`、`asyncUploadBufferSize = 4`）；实际机型画质分档由代码侧与 GDevice 配置动态调整                                                                                                      |
| `PhysicsManager`   | 重力 `(0, -9.81, 0)`、`m_DefaultSolverIterations = 6`、**`m_AutoSimulation = false`**（关闭自动物理步进）、`m_AutoSyncTransforms = true`                                                                                                                                                                                                                                 |
| `AudioManager`     | `m_DisableAudio = false`（虽然业务音频全部走 Wwise，但 Unity 内置音频未在构建期关闭），`m_DSPBufferSize = 1024`、`m_RealVoiceCount = 32`                                                                                                                                                                                                                                 |
| `TimeManager`      | `Fixed Timestep = 0.02`、`Maximum Allowed Timestep = 0.3333`、`Maximum Particle Timestep = 0.03`、`m_TimeScale = 1.0`                                                                                                                                                                                                                                                    |
| `TagManager`       | 自定义 Tag：`Head`、`Body`；自定义 Layer：`8: Actor`、`9: Effect`、`10: Reflection`、`11: RT`、`12: VirtualCamera`、`13: ARDistance`；Sorting Layer 仅 `Default`                                                                                                                                                                                                         |
| `MonoManager`      | 共索引 `3,608` 个脚本引用、声明 `107` 个托管程序集名                                                                                                                                                                                                                                                                                                                     |

### 启动期自动回调（`RuntimeInitializeOnLoadManager`）

引擎在首场景加载前后按阶段自动触发 16 个类的静态初始化方法（全部来自引擎/插件层，无游戏自有业务类）：

| 触发时机                | 注册类（按执行顺序）                                                                                                                                                                                                                  |
|-------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `SubsystemRegistration` | `ARCoreCameraSubsystem`、`ARCoreFaceSubsystem`、`ARCoreImageTrackingProvider`、`ARCorePlaneProvider`、`ARCoreRaycastSubsystem`、`ARCoreReferencePointSubsystem`、`ARCoreSessionSubsystem`、`ARCoreXRDepthSubsystem`、`AtlasUtilities` |
| `AfterAssembliesLoaded` | `XRGeneralSettings`、`BurstRuntime`                                                                                                                                                                                                   |
| `BeforeSplashScreen`    | `XRGeneralSettings`、`MetadataInjector`                                                                                                                                                                                               |
| `AfterSceneLoad`        | `CinemachineStoryboard`、`CinemachineCore`、`UpdateTracker`                                                                                                                                                                           |

### `globalgamemanagers.assets` 与 `ResourceManager`

- **`globalgamemanagers.assets`**（3,601 对象）：包含 `3,596` 个 `MonoScript`、`1` 个 `PreloadData`、`1` 个 `Material`、`1` 个 `Shader`，以及 `XRGeneralSettings` / `XRManagerSettings` 两个
  `MonoBehaviour`。
    - 值得注意的是，`MonoScript` 表中仍残留多个测试程序集定义：`UnityEngine.TestRunner.dll`（110）、`Unity.UI.Tests.dll`（68）、`Unity.Burst.Tests.UnitTests.dll`（58）、
      `Backtrace.Unity.Tests.Runtime.dll`（36）。
- **`ResourceManager`**（244 项 `Resources/` 路径映射）：

| 路径前缀                                           | 条目数 | 典型内容                                                                                                                     |
|----------------------------------------------------|-------:|------------------------------------------------------------------------------------------------------------------------------|
| `uiversioncontrol/*`                               |    153 | UI 版本控制/资源映射配置                                                                                                     |
| `<root>`（顶层）                                   |     47 | `akwwiseinitializationsettings`、`appconst`、`dotweensettings`、`arcoresettings`、`arkitsettings`、后处理/渲染纹理等         |
| `shaderlib/*`                                      |     13 | 自定义内置着色器库（与 179 个 `hash32` 文件中的 32 个 Shader 对应，含 `Sean/BuiltIn/*`、`Hidden/Colorful/*`、`Jigbox/*` 等） |
| `default/*`                                        |     12 | 默认 UI Prefab（`charactercell`、`setting`）与 `timelines/music_0002..0012` 等 10 条默认 Timeline                            |
| `fonts & materials/*`                              |      8 | TMP 默认字体 `LiberationSans SDF` 及材质                                                                                     |
| `preventstripcode/*`                               |      5 | 防止 IL2CPP Managed Stripping 裁剪的占位资产                                                                                 |
| `shaders/*` / `sprite assets/*` / `style sheets/*` |      6 | 辅助着色器与 TMP 默认样式表                                                                                                  |

## 内置场景结构（`level0`–`level15`）

`BuildSettings.scenes` 共登记 16 个场景，可分为 **启动引导、空壳占位、战斗预部署、视觉小说 UI、AR** 五类：

|      索引 | 场景路径                                      | 对象数 | 根 GameObject                                                      | 角色与关键组件                                                                                                                                                                                                                            |
|----------:|-----------------------------------------------|-------:|--------------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
|  `level0` | `Assets/Products/Scenes/Start.unity`          |     31 | `Launcher`, `Camera`, `Directional Light`, `EventSystem`, `Canvas` | **唯一启动入口**：`Launcher` 挂载 `Oz.Framework.Launcher`、`DownloadManager`、`CoroutineManager`；子/同级对象挂载 `FingerGestures` 手势套件（`FingerDownDetector`/`FingerUpDetector`/`ScreenRaycaster`/`TapRecognizer`/`DragRecognizer`） |
|  `level1` | `Assets/Products/Scenes/Login.unity`          |      8 | `Camera`                                                           | 登录空壳场景（UI 由 Lua + 热更 AB 动态加载）                                                                                                                                                                                              |
|  `level2` | `Assets/Products/Scenes/MainStage.unity`      |      3 | *无*                                                               | 主界面纯占位场景                                                                                                                                                                                                                          |
|  `level3` | `Assets/Products/Scenes/Battle.unity`         |    203 | `Directional Light`, `[Predeploy]`                                 | 战斗预部署场景：7 组 `CinemachineVirtualCamera`、`CinemachineDollyCart/SmoothPath`、`SeanPostProcessLayer`、`CinemachineBrainEventListener`、`AkGameObj`                                                                                  |
|  `level4` | `Assets/Products/Scenes/SceneNovel.unity`     |    536 | `TapController`, `EntoryPoint`, `Directional Light`, `EventSystem` | 唯一预置完整 UI 的剧情视觉小说场景：`Jigbox.Components.{TextView,RaycastArea,BasicButton}`、`Parallel.View.Graphic.FullOutline`                                                                                                           |
|  `level5` | `Assets/Products/Scenes/Scenario.unity`       |      4 | *无*                                                               | 剧情纯占位场景                                                                                                                                                                                                                            |
|  `level6` | `Assets/Products/Scenes/Empty.unity`          |      7 | `Camera`                                                           | 过渡/清场空壳场景                                                                                                                                                                                                                         |
|  `level7` | `Assets/Products/Scenes/Chapter.unity`        |      7 | `Camera`                                                           | 章节空壳场景                                                                                                                                                                                                                              |
|  `level8` | `Assets/Products/Scenes/FightBoss.unity`      |    336 | `Directional Light`, `[Predeploy]`                                 | Boss 战预部署场景（19 个 `CinemachineTargetGroup`、5 组虚拟相机、8 个 `ReferenceObject`）                                                                                                                                                 |
|  `level9` | `Assets/Products/Scenes/FightNormal.unity`    |    323 | `Directional Light`, `[Predeploy]`                                 | 常规战斗预部署场景（13 组虚拟相机、14 个 `ReferenceObject`）                                                                                                                                                                              |
| `level10` | `Assets/Products/Scenes/FightBoss222.unity`   |    250 | `[Predeploy]`, `Directional Light`                                 | 特殊 Boss 战预部署场景：除 5 组虚拟相机与 `ActorRefObj` 外，额外预置 5 组 `VLB.VolumetricLightBeam` / `VolumetricDustParticles`（体积光束）                                                                                               |
| `level11` | `Assets/Products/Scenes/AR.unity`             |     13 | `EventSystem`, `ReferenceRoot`, `AREnviroment`                     | AR 场景，挂载 `ReferenceRoot` 与 `Oz.Graphics.SceneEnvironment`                                                                                                                                                                           |
| `level12` | `Assets/Products/Scenes/Communication.unity`  |      4 | *无*                                                               | 通讯/聊天纯占位场景                                                                                                                                                                                                                       |
| `level13` | `Assets/Products/Scenes/Call.unity`           |      4 | *无*                                                               | 语音通话纯占位场景                                                                                                                                                                                                                        |
| `level14` | `Assets/Products/Scenes/SkillViewer.unity`    |    107 | `[Predeploy]`                                                      | 技能预览预部署场景（6 组虚拟相机：`Char/Boss/Monster` × `GameView/FaceView`、`SeanPostProcessLayer`、`AkGameObj`）                                                                                                                        |
| `level15` | `Assets/Products/Scenes/PlayerBirthday.unity` |      3 | *无*                                                               | 玩家生日纯占位场景                                                                                                                                                                                                                        |

> 注：`level3`/`level4`/`level10` 中存在少量 `m_Script` 指向 `0:0`（丢失脚本引用）的 `MonoBehaviour`，属场景编辑期移除脚本后的序列化残留。

## 引用

- [APK.md](APK.md)：APK 整体目录结构与 `assets/` 汇总。
- [global-metadata.dat.md](global-metadata.dat.md)、[libUnityPlugin.so.md](libUnityPlugin.so.md)：`Managed/Metadata/game.dat` 解密流程。
- [libil2cpp.so.md](libil2cpp.so.md)、[libnative-lib.so.md](libnative-lib.so.md)：`BuildSettings.preloadedPlugins` 与托管/原生组件对应关系。
- [Launcher.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Launcher.cs)：`level0`（`Start.unity`）核心启动组件还原源码。
