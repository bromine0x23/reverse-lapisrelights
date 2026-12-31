# Java 层自有代码与 C# ↔ Java 桥接

> 本文以 **1.5.0** 为样本，基于 `TargetApk.zip`（`classes.dex`）反编译源码与 `com.klab.lapis-1.5.0/Scripts/` 还原的 C# 代码交叉核对。

## 概要

脱壳挂载 `TargetApk.zip` 后，除 Google / Firebase / Unity / Twitter / AppsFlyer / UniWebView 等第三方 SDK 外，游戏自有及定制 Java 代码集中在 4 个包：

| Java 包               |       类数 | 定位与 C# 对应侧                                                                                                                                                  |
|-----------------------|-----------:|-------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `com.targetapk`       |          1 | `MyApplication` 空壳（仅 `super.onCreate()`），供脱壳后重建 `Application` 实例                                                                                    |
| `com.klab.jackpot.*`  | 57（顶级） | KLab Jackpot SDK：Activity 生命周期分发、环境检测处罚、设备/存储/内存/电池/リセマラ ID、权限、Play Billing 3.0.0、OkHttp 传输、本地通知、Deep Link、签名/资产摘要 |
| `com.gbase.gdevice.*` |  6（顶级） | GDevice `2.0.1.3` 机型硬件采集与画质分档（对应 `GDeviceU3DInterface` → `SystemInfoUtil`）                                                                         |
| `com.mason.photo`     |  2（顶级） | `PhotoHelper`：DCIM 相册路径拼接与包安装检测（对应 `LineSupport`）                                                                                                |

跨层通信分为四条通道：

1. **C# → Java 正向调用**：经 `AndroidJavaClass` / `AndroidJavaObject` 调用静态方法（`Jackpot` 侧大多通过 `MainThreadDispatcher.SendAndWait` 或 `JniAttachSection` 保障 JNI 线程附着）。
2. **Java → C# 异步接口回调（`AndroidJavaProxy`）**：底层走 Unity `bitter.jnibridge.JNIBridge`，共 4 个自有接口（`Listener`、`PermissionListener`、`BillingListener`、`NetworkListener`），C#
   侧均经 `MainThreadDispatcher.Post` 切回主线程派发事件。
3. **Java → C# 消息推送（`UnityPlayer.UnitySendMessage`）**：自有代码仅 3 处调用，分别投递至场景常驻对象 `NotificationReceiver` 与 `PlatformMessageReceiver`。
4. **Native ↔ Java 反向 JNI**：[libjackpot-core.so](libjackpot-core.so.md) 实现 `JackpotActivityCallback.isSuBinaryPresent()`，并在生成 V2 资产日志时反向回调 `SignGenerator` /
   `AssetsDigestGenerator`。

---

## Activity 生命周期、反射回调与环境检测

### 继承链与 `meta-data` 反射分发

主入口继承链为 `FirebaseMessagingActivity` → `JackpotActivity` → `UnityPlayerActivity`（并实现 `InstanceHolder`）：

```mermaid
flowchart TD
    A["FirebaseMessagingActivity<br/>onCreate: 清理旧 UnityPlayer → checkPlayServices()<br/>onNewIntent: 转发至 MessageForwardingService"] --> B["JackpotActivity<br/>维护 mActivityClasses 与 InstanceHolderImpl"]
    B --> C["默认回调: JackpotActivityCallback"]
    B --> D["扫描 AndroidManifest meta-data<br/>值 == 'com.klab.jackpot.JackpotActivityProxy'"]
    D --> E["反射加载 key 对应类:<br/>notification.ActivityCallback<br/>platformmessage.ActivityCallback"]
    B --> F["onCreate / onNewIntent / onResume / onStop<br/>统一 invokeMethod 静态分发"]
```

- **权限状态机**：`JackpotActivity` 处理 3 个请求码：`REQUEST_PERMISSION_FIRST`（`10001`）、`REQUEST_PERMISSION_FINAL`（`10002`）与系统设置页返回 `REQUEST_SETTINGS`（`10003`），结果统一转发给
  `PermissionRequest` 单例（通过 `InstanceHolder` 暂存生命周期状态）。
- **`JackpotUnityPlayer`**：`JackpotActivity.onCreate()` 检查 `meta-data` 键 `com.klab.jackpot.UseJackpotUnityPlayer`，1.5.0 清单未声明该键，故未启用。

### `JackpotActivityCallback` 环境检测与处罚

`JackpotActivityCallback` 静态代码块直接执行 `System.loadLibrary("jackpot-core")`。每次 `onResume()` 时：

1. 检查 `ApplicationInfo.FLAG_DEBUGGABLE`（`flags & 2`），同步设置 `Jackpot.Log` 开关；若为 `debuggable` 则跳过检测。
2. 否则执行 `finishIfInappropriateEnvironmentSuspected()`，检测以下 4 项（任一命中即触发）：
    - `Debug.isDebuggerConnected()`
    - `Build.PRODUCT.equals("google_sdk")` 或 `Build.PRODUCT.equals("sdk")`
    - `private static native boolean isSuBinaryPresent()`（由 [libjackpot-core.so](libjackpot-core.so.md) 实现）
3. **处罚动作**：调用 `mUnityPlayer.pause()` 暂停引擎 → 用全黑 `FrameLayout` 覆写 `setContentView` → 启动 `ToastTask` 持续显示 `R.string.bootup_stopped` 10 秒 →
   `Handler.postDelayed(..., 10000L)` 取消 Toast 并调用 `activity.finish()`。

---

## KLab Jackpot 六大桥接模块

| 模块          | Java 入口                                                           | C# 对应类                                                                                                                         | 回调通道与目标                                                                                                  | 核心能力与实现要点                                                                                                                                                                                                |
|---------------|---------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **平台基础**  | `com.klab.jackpot.UnityBridge`                                      | [AndroidPlatform.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/AndroidPlatform.cs)                               | `AndroidJavaProxy`: `com.klab.jackpot.Listener.onReceived(id, kind)`                                            | 磁盘剩余空间（`StatFs`，KB）、内外持久化/缓存路径（写入 `__verify_write` 目录探测可写性）、Locale/TimeZone/OS 版本、电池状态/电量/温度/电压、Toast、`LaunchApp(url, pkg)`、内存统计、リセマラ ID                  |
| **动态权限**  | `com.klab.jackpot.UnityPermissionBridge`                            | [AndroidRequestPermission.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/AndroidRequestPermission.cs)             | `AndroidJavaProxy`: `PermissionListener`（`Granted` / `Denied` / `NeedExplain(kind, perm)`）                    | `startRequestPermission`（请求码 `10001`）、二次请求 `requestPermission`（`10002`）、`openSettings`（`10003`）、`finish` 清理 `InstanceHolder`                                                                    |
| **内购支付**  | `com.klab.jackpot.billing.UnityBridge`                              | [GoogleInAppBilling.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/Billing/GoogleInAppBilling.cs)                 | `AndroidJavaProxy`: `BillingListener`（12 个成功/失败方法，JSON 载荷由 C# `MiniJSON` 解析）                     | 封装 Play Billing `3.0.0`（`BillingService` 单例）；`queryInventory`/`consume`/`acknowledge`/`queryPurchases` 均经 `runOnUiThread` 调度，支持 4 种订阅按比例换购模式                                              |
| **HTTP 传输** | `com.klab.jackpot.network.UnityBridge`                              | [HttpClientAndroid.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/Network/HttpClientAndroid.cs)                   | `AndroidJavaProxy`: `NetworkListener`（`notifyReceived` 等）；进度由 C# 协程每帧轮询 `get*CurrentBytes(taskId)` | 封装 OkHttp（`DownloadClient`/`DownloadFileClient`/`UploadClient`），按 GUID `taskId` 管理并发连接与取消                                                                                                          |
| **通知系统**  | `com.klab.jackpot.notification.UnityBridge` + `ActivityCallback`    | [AndroidNotification.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/Notification/AndroidNotification.cs)          | `UnitySendMessage("NotificationReceiver", "OnLaunchedWithNotification" / "OnReceiveNotification", json)`        | 本地单次/按周重复通知增删查；`isEnabledNotificationByUser()` 通过反射调用 `AppOpsManager.checkOpNoThrow(OP_POST_NOTIFICATION)`；`ActivityCallback` 在 `onCreate`/`onNewIntent` 提取带标记的 Intent extras 推送 C# |
| **Deep Link** | `com.klab.jackpot.platformmessage.UnityBridge` + `ActivityCallback` | [PlatformMessageSetting.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/PlatformMessage/PlatformMessageSetting.cs) | `UnitySendMessage("PlatformMessageReceiver", "OnLaunchWithUrlScheme", url)`                                     | `ActivityCallback` 校验 Intent scheme 匹配清单注册项后，将 URL 持久化至 `SharedPreferences("com.klab.jackpot.platformmessage")` 并推送 C#；C# 可经 `getLastOpenUrlString()` 主动读取                              |

### 关键实现细节与边界核查

- **リセマラ（刷初始）识别 ID**：`UnityBridge.getResemaraDetectionId(listener)` 实例化 `ResemaraDetectionIdentifierRequest` 并启独立线程获取 Google Advertising ID（GAID），计算
  `MD5(gaid + packageName)`（32 位小写十六进制），经 `Listener.onReceived(id, kind)` 回传（`kind == 0` 成功，`1..5` 对应 GMS 不可用/断连等异常，C# 侧映射为空串）。
- **内存统计单位不一致**：`UnityBridge.getUsedMemory()` 返回 `Debug.MemoryInfo.getTotalPss()`（单位 **KB**），而 `getFreeMemory()` / `getTotalMemory()` 返回
  `ActivityManager.MemoryInfo.availMem` / `totalMem`（单位 **Bytes**）；C# 侧 `AndroidPlatform` 均统一除以 `1024.0`，导致 `GetUsedMemory()` 返回 MB 而其余两者返回 KB。
- **签名与资产摘要辅助类**：`SignGenerator`（API ≥ 28 取 `signingInfo.getSigningCertificateHistory()[0]`，低版本取 `signatures[0]`）与 `AssetsDigestGenerator`（流式读取 `AssetManager`
  ）均支持 `0=md5`、`1=sha1`、`其他=sha256` 小写十六进制摘要，专供 [libjackpot-core.so](libjackpot-core.so.md) 反向 JNI 调用。
- **`CertificateValidator`**：封装了基于默认 `HostnameVerifier` + 默认 `X509TrustManager` 的 RSA 证书链校验（`validate(Object[] rawCertificates, String host)`），在 Java、C#
  与原生库中均无调用方，确认为 Jackpot SDK 未启用的随包组件。
- **C# 侧模拟器检测**：除 Java 侧 `JackpotActivityCallback` 外，C# `AndroidPlatform.GetInvalidDeviceProperties()` 还直接经 `AndroidJavaObject("android.os.Build")` 检查 `BRAND`/
  `DEVICE`/`FINGERPRINT`/`HARDWARE`/`MANUFACTURER`/`MODEL`/`PRODUCT`（含 `generic`/`goldfish`/`vbox86`/`Genymotion` 等常见特征）。

---

## GDevice 机型分档桥接（`com.gbase.gdevice`）

游戏在启动期（`Launcher.cs` → `SystemInfoUtil.GDeviceU3DInterfaceInit()` → [GDeviceU3DInterface.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/GDeviceU3DInterface.cs)）初始化
GDevice SDK `2.0.1.3`（`com.gbase.gdevice.GDeviceInterface`），并通过 `SystemInfoUtil.GDeviceU3DInterfaceDeviceLevelResult()` 暴露给 Lua 层获取机型画质档位。

```mermaid
sequenceDiagram
    participant CSharp as GDeviceU3DInterface (C#)
    participant GD as GDeviceInterface (Java)
    participant BG as 后台线程 (EquipmentPO / FileUtil)
    CSharp ->> GD: setDeviceGpuInfo(SystemInfo.graphicsDeviceName)
    CSharp ->> GD: init(applicationContext)
    GD ->> BG: 启动线程读取 assets/device_url_info_config.json
    Note over BG: URL 为占位值 "http:abcd"
    BG ->> BG: gbase_okhttp3 请求线上配置（4s 超时 / 立即失败）
    BG ->> BG: onFailure 自动回退读取本地<br/>assets/device_hardware_info.json & device_level.json
    BG ->> BG: 按项目自定义表 → 通用 CPU/GPU 表 → EMUI 降档表计算 m_strResult
    GD ->> GD: 主线程 while 循环 Thread.sleep(20) 阻塞等待解析完成
    CSharp ->> GD: getDeviceLevelResult()
    GD -->> CSharp: 触发 EventSubmit.sendReport("16","00","00","01") 并返回 m_strResult
```

- **本地回退生效机制**：APK 内 `assets/device_url_info_config.json` 仅填占位值 `{"device_level":"http:abcd","device_hardware_info":"http:abcd"}`，因此每次初始化都会在 `gbase_okhttp3`
  请求失败后回退解析随包内置的 `device_hardware_info.json`（11 KB）与 `device_level.json`（18 KB）。
- **分档优先级**：`FileUtil.getLevelResult()` 按 `cpu` 或 `gpu` 依次查找 `*_comparative_table_proj_custom[projectId]` → `cpu_comparative_table` / `gpu_comparative_table`，最后检查
  `device_level_demotion_table`（针对低于 `borderOS` 的华为 EMUI 设备自动降档）。
- **`assets/supplierconfig.json` 核查**：该文件（仅填 `vivo.appid = 100215079`）在全包 Java（`TargetApk.zip`）与 C# 代码中均为 **0 引用**，属国内 MSA OAID SDK 的构建残留文件。

---

## 其他轻量桥接与残留核查

- **LINE 截图分享（`LineSupport` ↔ `com.mason.photo.PhotoHelper`）**：[LineSupport.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/LineSupport.cs) 先通过
  `NativeGallery.SaveImageToGallery`（`com.yasirkula.unity.NativeGallery`）将截图存入相册 `LapisGallery`，再调用 `PhotoHelper.GetPhotoAlbumPath("LapisGallery", filename)` 拼接
  `DCIM/LapisGallery/<filename>` 路径，最后经 `Jackpot.Platform.LaunchApp("line://msg/image/file://...", "jp.naver.line.android")` 拉起 LINE。
- **`OzSDKManager` 桥接置空**：[OzSDKManager.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/OzSDKManager.cs) 保留了渠道 SDK 字段（`ajc_SDKCall`）与接口壳，但日服 1.5.0 构建中所有
  `_Platform*` 原生桥接方法均已编译为空桩，仅保留 `GetMemeryInfo()`（转调 `Jackpot.Platform.GetFreeMemory()`）、`SaveToAlbum()`（转调 `NativeGallery`）与 `HasPermissionForPhotoGallery()`
  （转调 `UnityEngine.Android.Permission`）。

## 引用

- [APK.md](APK.md)：APK 清单组件、`meta-data` 声明、`TargetApk.zip` 包分布与加密封装总表。
- [libjackpot-core.so.md](libjackpot-core.so.md)：`isSuBinaryPresent()` 实现以及对 `SignGenerator` / `AssetsDigestGenerator` 的反向 JNI 调用。
- [Unity-BuiltIn-Data.md](Unity-BuiltIn-Data.md)：`Start.unity` 启动引导与 `Launcher` 初始化入口。
