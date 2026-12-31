# 分析结论

> 除特别注明外，以下组件版本均以 **1.5.0**（`versionCode 699`，`com.klab.lapis`）实证核对为准。

## 依赖组件版本

### 平台与引擎

| 组件             | 版本                                           | 备注 / 依据                                                                                                     |
|------------------|------------------------------------------------|-----------------------------------------------------------------------------------------------------------------|
| Android          | `minSdk 21` / `targetSdk 31` / `compileSdk 31` | `1.0.3`–`1.2.0` 为 `targetSdk 30`                                                                               |
| Android NDK      | `r19`（`5232133`，`clang 8.0.2`）              | `libil2cpp.so` / `libunity.so` 构建工具链                                                                       |
| Unity            | `2019.4.26f1c1`（Unity 中国版）                | Built-in Render Pipeline、OpenGL ES 3.0、IL2CPP 元数据版本 `24`（内置 `zlib 1.2.11`、`mbedTLS`、`FMOD` 未启用） |
| Unity Splash SDK | `3.3.0`（`versionCode 3300`）                  | `com.unity3d.splash`，随中国版引擎打包，未启用                                                                  |
| Unity Swappy     | `1.0.3`（`0x10003`）                           | Android Game SDK 帧同步器（内置于 `libunity.so`）                                                               |
| libcurl          | `7.52.0-DEV`                                   | 静态链入 `libunity.so`（配合 `mbedTLS`）                                                                        |

### 脚本、音频与数据存储

| 组件           | 版本                                                             | 备注 / 依据                                                                |
|----------------|------------------------------------------------------------------|----------------------------------------------------------------------------|
| tolua          | C# `1.0.7.386` / runtime `1.0.8.584`                             | `libtolua.so` 定制版（含 `.luaniceway` 自解密壳与私有字节码格式）          |
| LuaJIT         | OpenResty `luajit2` `2.1.0-beta3`                                | 基线提交 `0fe9339b`                                                        |
| Lua C 扩展库   | CJSON `2.1.0` / LPeg `0.10` / LuaSocket `3.0-rc1` / MIME `1.0.3` | 编入 `libtolua.so`，另含 `lua-protobuf`（`protoc-gen-lua`）与 `lua-struct` |
| CString        | `1.0.0.0`                                                        | `CString.dll`，tolua 配套零 GC 字符串池                                    |
| Wwise          | `2019.2.5`                                                       | `libAkSoundEngine.so`（SoundBank 版本 `135`）                              |
| SQLite         | `3.28.0`                                                         | `libklbsqlite3.so`（定制只读透明解密 VFS `klb_vfs`）                       |
| libUnityPlugin | `1.0.1`                                                          | `1.3.0+` 新增，IL2CPP `game.dat` 元数据解密插件                            |

### 网络、序列化与游戏中间件

| 组件                      | 版本                                  | 备注 / 依据                                                                                                                                  |
|---------------------------|---------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------|
| gRPC                      | `2.24.0-dev`（`Grpc.Core` `2.0.0.0`） | `libgrpc_csharp_ext.so`（官方 `grpc_unity_package.2.24.0-dev`，内嵌 `BoringSSL`）                                                            |
| Google.Protobuf           | `3.8.0`                               | `Google.Protobuf.dll`                                                                                                                        |
| Newtonsoft.Json           | `8.0.0`                               | `Newtonsoft.Json.dll`                                                                                                                        |
| SharpZipLib               | `0.86.0.518`                          | `ICSharpCode.SharpZipLib.dll`                                                                                                                |
| DOTween                   | `1.2.055`                             | `DOTween.dll`                                                                                                                                |
| Spine (`spine-unity`)     | `3.8.75`                              | `spine-unity.dll`                                                                                                                            |
| Unity.Burst.Unsafe        | `4.0.5`                               | 配合 `lib_burst_generated.so`（仅 `SpringBone` 物理作业启用）                                                                                |
| GDevice                   | `2.0.1.3`                             | `com.gbase.gdevice`，机型硬件采集与画质分档                                                                                                  |
| Anti-Cheat Toolkit (ACTk) | 编入 `ACTk.Runtime`                   | 仅启用 `SpeedHackDetector` 与局部 `ObscuredTypes`                                                                                            |
| Backtrace Unity / Native  | `1.3.0+` 引入                         | 替代 `1.0.3`–`1.2.0` 的 **SmartBeat**（`libSmartBeatNdk.so`），含 Crashpad                                                                   |
| UniWebView                | 未暴露版本串                          | `com.onevcat.uniwebview`（Kotlin，135 类）+ `UniWebViewInterface.cs`                                                                         |
| Cinemachine               | 未暴露版本串                          | `Cinemachine.dll`，战斗/演出虚拟相机                                                                                                         |
| Unity 官方 UPM 包         | —                                     | `Unity.Timeline`、`Unity.TextMeshPro`、`Unity.Mathematics`、`Unity.Notifications.Android`、`Unity.XR.ARFoundation` / `ARCore` / `Management` |
| NativeGallery             | 未暴露版本串                          | `NativeGallery.Runtime.dll` + `com.yasirkula.unity`，相册读写                                                                                |
| 场景/渲染/UI 插件         | —                                     | `FingerGestures`（手势）、`SuperScrollView`（循环列表）、`Volumetric Light Beam`（体积光束）、`SeanLib`（自定义后处理框架）                  |
| 残留托管 SDK              | —                                     | `Poco`（网易 UI 自动化测试框架）、`TPNSPush`（腾讯移动推送 C# 封装）                                                                         |

### 平台服务与第三方 SDK

| 组件                 | 版本                                                                                                             | 备注 / 依据                                     |
|----------------------|------------------------------------------------------------------------------------------------------------------|-------------------------------------------------|
| Google Play Billing  | `3.0.0`                                                                                                          | `com.android.billingclient`                     |
| Google Play Games    | Unity `0.9.57` / Native `libgpg` `3.8.275480`                                                                    | `play-services-games 16.0.0`                    |
| Google Play Services | `base/basement 17.4.0`、`tasks 17.2.0`、`auth 16.0.1`、`ads-identifier 17.0.0`                                   | `*.properties`                                  |
| Firebase             | C++ SDK `6.16.0` / `common 19.3.1`、`analytics 17.5.0`、`messaging 20.2.4`、`iid 20.2.3`、`installations 16.3.3` | `libFirebaseCppApp-6_16_0.so` 与 `*.properties` |
| ARCore               | `min_apk_version 190412000` / `UnityARCore 1.0.0`                                                                | `optional`，未强制依赖                          |
| AppsFlyer            | Android SDK `6.2.0` / Unity Plugin `6.2.3` / OAID `6.1.2`                                                        | `com.appsflyer`                                 |
| Twitter Kit          | `3.1.1`                                                                                                          | `com.twitter.sdk.android.*`                     |

### Android / Java 生态库

| 组件                    | 版本                                                                                                     | 备注 / 依据                                                             |
|-------------------------|----------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------|
| Kotlin stdlib           | `1.4.10`                                                                                                 | `kotlin.KotlinVersion.CURRENT`                                          |
| AndroidX                | `appcompat 1.2.0`、`core 1.3.0`、`fragment 1.1.0`、`activity 1.0.0`、`lifecycle-runtime/viewmodel 2.1.0` | `META-INF/androidx.*.version`                                           |
| OkHttp / Okio           | OkHttp `3.11.0` / Okio                                                                                   | `okhttp3`、`okio`（另含 GBase 内嵌分支 `gbase_okhttp3` / `gbase_okio`） |
| Retrofit2               | 未暴露版本串                                                                                             | `retrofit2`（`classes2.dex`，85 类，Twitter Kit 等依赖）                |
| Fastjson / Gson         | Fastjson `1.2.58` / Gson                                                                                 | `com.alibaba.fastjson`、`com.google.gson`                               |
| Picasso                 | 未暴露版本串                                                                                             | `com.squareup.picasso`（81 类），图片加载                               |
| Dagger / `javax.inject` | 未暴露版本串                                                                                             | 第三方 SDK 内部依赖注入                                                 |
| PhotoHelper             | `1.0`                                                                                                    | `com.mason.photo`，DCIM 相册路径与包安装检测                            |
| Google DataTransport    | `2.2.0`                                                                                                  | `transport-{api,runtime,backend-cct}.properties`                        |

## 游戏程序

见 [program/](program/README.md)

## 游戏资源

见 [assets/](assets/README.md)

## 游戏数据

见 [data/](data/README.md)

## 游戏逻辑

见 [logic/](logic/README.md)
