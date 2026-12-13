# APK

> 除特别注明外，本文以 **1.5.0**（`versionCode 699`）为准；结论基于静态分析（apktool 3.0.3、aapt2/apksigner 31.0.0、JADX 及 DEX/ZIP 解析脚本），未在真机动态执行。哈希均为大写 SHA-256。

## 概要

| 项 | 值 |
|---|---|
| 包名 / 应用名 | `com.klab.lapis` / `ラピライ` |
| 版本 | `1.5.0`（`versionCode 699`） |
| 文件 | `com.klab.lapis-1.5.0/data/com.klab.lapis.apk` |
| 大小 / 哈希 | `99,757,060` B / `499D048B07753EA3AA65CD16FF593CAF8B80EE4DFF53C1C599C6CA6664088EA0` |
| SDK | `minSdk 21`、`targetSdk 31`、`compileSdk 31` |
| ABI | `arm64-v8a`、`armeabi-v7a`（无 x86） |
| 引擎 | Unity `2019.4.26f1c1`（Unity 中国版），IL2CPP 元数据版本 24 |
| Application | 外壳 `org.hackcode.ProxyApplication`；隐藏代码 `com.targetapk.MyApplication` |
| 签名 | APK v1 / v2 / v3；`CN=lapis, O=KLab Inc.` |
| 分发形态 | bundletool 生成的 standalone APK，带 Play source stamp（`BNDLTOOL.*`、`stamp-cert-sha256`） |

APK 的 `classes.dex` **仅含 17 个外壳类**；真正的应用代码（8,788 个 `class_def`，含第三方库）经加密附加在 `classes.dex` 尾部，启动时由 [libklabniceway.so](libklabniceway.so.md) 解密为 `TargetApk.zip` 并通过 `DexClassLoader` 替换挂载。

## 包结构

1.5.0 APK 共 `906` 个 ZIP 条目，未压缩 `293,244,083` B，压缩后 `99,757,060` B。

| 条目 | 数量 / 未压缩大小 | 内容 |
|---|---:|---|
| `classes.dex` | 1 / 3,395,990 B | `21,216` B 外壳 DEX + `3,374,774` B 尾部载荷（密文 + 4 B 长度） |
| `resources.arsc` | 1 / 470,384 B | 二进制资源表（aapt2 统计 150 个 configuration） |
| `AndroidManifest.xml` | 1 / 25,248 B | 二进制清单 |
| `res/` | 524 / 1,750,720 B | AppCompat、通知模板、ARCore、Twitter、UniWebView 资源 |
| `assets/` | 252 / 43,830,468 B | Unity 启动数据、加密 `game.dat`、加密 `manifest.xml`、Wwise `Init.bnk` 等 |
| `lib/` | 48 / 243,447,180 B | 24 个 `.so` × 2 套 ABI（均以 Deflate 压缩存储，安装时解压落盘） |
| `META-INF/` | 34 / 225,333 B | `BNDLTOOL.*` 签名、AndroidX 版本文件、`*.kotlin_module` |
| 其他根条目 | 45 / 98,760 B | `kotlin/`、`okhttp3/`、`com/appsflyer/`、`generated-sources/`、Firebase/Play Services `*.properties`、`stamp-cert-sha256` |

### `classes.dex` 布局

```text
0                     21,216                         3,395,986   3,395,990
+----------------------+-------------------------------+-----------+
| 外壳 DEX (17 classes) | 加密载荷 (3,374,770 B)         | BE32 size |
+----------------------+-------------------------------+-----------+
                                                        0x00337EB2 = 3,374,770
```

- DEX 头部的 `file_size` 被改写为整个条目大小 `3,395,990`（`checksum` 与 `signature` 同步重算），`data_off + data_size` 与 `class_defs` 仍只覆盖前 `21,216` B。
- 末尾 4 字节为大端密文长度；解密算法为“逆序 + 按位取反 + 6 字节循环异或”，详见 [README.md](README.md) 与 [libklabniceway.so.md](libklabniceway.so.md)。
- 解密产物与 `com.klab.lapis-1.5.0/data/TargetApk.zip` 逐字节一致：`C207D75A9201CBCF88FAEA8E61AB08A9F7E5254B60D7EE4402A412CBB569CA23`。

### `TargetApk.zip`（隐藏代码归档）

非可安装 APK：不含 `AndroidManifest.xml`、`resources.arsc` 与 `res/`，仅包含真实 DEX 与少量原根目录资源。

| 条目 | 未压缩大小 | `class_def` | SHA-256 / 说明 |
|---|---:|---:|---|
| `classes.dex` | 8,771,140 B | 8,625 | `E5257F2E486088FF7F8629C6EA23629830555BECCE7480CF89359940B5B2E2EE`（游戏与第三方库主代码） |
| `classes2.dex` | 148,656 B | 163 | `52448FBEA2BDDACF28DD12D79F6C07500D6D8326A989216CBA4A50E5A22974D7`（`retrofit2` 85、`okio` 44、`org` 34） |
| 其他 37 个条目 | 75,470 B | — | `*.properties`、`kotlin/*.kotlin_builtins`、`com/appsflyer/internal/a-`/`b-`、`com/myjar/META-INF/MANIFEST.MF`（25 B） |
| 合计 | 8,995,266 B | 8,788 | ZIP 压缩后 `3,374,770` B |

## AndroidManifest.xml

| 项 | 值 |
|---|---|
| `package` / `installLocation` | `com.klab.lapis` / `preferExternal` |
| `application` | `org.hackcode.ProxyApplication`；`isGame="true"`；`fullBackupContent="@xml/appsflyer_backup_rules"` |
| `appComponentFactory` | `androidx.core.app.CoreComponentFactory` |
| `uses-feature` | `android:glEsVersion="0x30000"`；相机、加速度计、触摸屏均 `required="false"` |
| `queries` | `jp.naver.line.android`、`com.twitter.android` |
| 安全属性 | `debuggable`、`networkSecurityConfig`、`usesCleartextTraffic` 均未显式设置（沿用 targetSdk 31 默认值） |

### 组件

共 33 个组件：11 个 Activity、13 个 Service、8 个 Receiver、1 个 Provider。关键项如下：

| 类型 | 组件 | 作用 / 备注 |
|---|---|---|
| Activity | `com.klab.jackpot.notification.FirebaseMessagingActivity` | 入口 Activity；`exported="true"`、`singleTask`、`sensorLandscape` |
| Activity | `com.klab.jackpot.billing.PurchaseProxyActivity` | 内购代理 |
| Activity | `com.onevcat.uniwebview.UniWebViewFileChooserActivity` | WebView 文件选择 |
| Activity | `com.google.ar.core.InstallActivity` | ARCore 安装引导 |
| Activity | `com.android.billingclient.api.ProxyBillingActivity` | Play Billing `3.0.0` |
| Activity | `com.google.android.gms.auth.api.signin.internal.SignInHubActivity` | Google 登录 |
| Activity | `com.google.games.bridge.NativeBridgeActivity` | Google Play Games |
| Activity | `com.twitter.sdk.android.*`（Composer / OAuth / Login） | Twitter 登录与分享 |
| Service | `com.google.firebase.messaging.MessageForwardingService` | FCM 消息转发 |
| Service | `com.google.firebase.messaging.cpp.ListenerService` | Firebase C++ Messaging |
| Service | `com.klab.jackpot.notification.TimerNotificationService` | 本地定时通知 |
| Service | `org.hackcode.service.IsolatedService` | `isolatedProcess="true"`，跨进程 Magisk / Frida 检查 |
| Receiver | `com.unity.androidnotifications.UnityNotificationManager` | Unity Mobile Notifications |
| Receiver | `com.klab.jackpot.notification.{Local,Timer}NotificationReceiver` | 本地通知与时间/重启事件 |
| Receiver | `com.google.firebase.iid.FirebaseInstanceIdReceiver` | FCM 接收 |
| Provider | `com.google.firebase.provider.FirebaseInitProvider` | `authorities="com.klab.lapis.firebaseinitprovider"` |

主 Activity 的 `intent-filter`：

- `MAIN` + `LAUNCHER` / `LEANBACK_LAUNCHER`
- `VIEW` + `BROWSABLE`：`com.klab.lapis://`
- `VIEW` + `autoVerify="true"`：`https://lapis.onelink.me/6VBT`（AppsFlyer OneLink）

`application` 下的关键 `meta-data`：

| name | value |
|---|---|
| `unity.build-id` / `unity.builder` | `e3b5922a-99a4-4ed6-978f-1d6dd526c40f` / `anonymous` |
| `com.klab.jackpot.notification.ActivityCallback` | `com.klab.jackpot.JackpotActivityProxy` |
| `com.klab.jackpot.platformmessage.ActivityCallback` | `com.klab.jackpot.JackpotActivityProxy` |
| `com.google.android.gms.games.APP_ID` / `unityVersion` | `186724667514` / `0.9.57` |
| `com.google.ar.core` / `min_apk_version` | `optional` / `190412000` |
| `com.android.play.billingclient.version` | `3.0.0` |
| `com.android.stamp.source` / `type` | `https://play.google.com/store` / `STAMP_TYPE_STANDALONE_APK` |
| `com.android.vending.splits` / `derived.apk.id` | `@xml/splits0` / `1` |

> `JackpotActivityProxy` 仅是约定标记值，APK 内无同名类。`JackpotActivity` 遍历 `meta-data` 时，凡值为该标记的条目均将 **key 本身**作为回调类名反射加载（即 `notification.ActivityCallback` 与 `platformmessage.ActivityCallback`）。

### 权限

共声明 10 项权限：`INTERNET`、`ACCESS_NETWORK_STATE`、`ACCESS_WIFI_STATE`、`WRITE_EXTERNAL_STORAGE`、`CAMERA`、`WAKE_LOCK`、`com.android.vending.BILLING`、`com.google.android.finsky.permission.BIND_GET_INSTALL_REFERRER_SERVICE`、`com.google.android.c2dm.permission.RECEIVE`，以及自定义 `signature` 权限 `com.klab.lapis.permission.C2D_MESSAGE`。未声明 `READ_PHONE_STATE`、定位、通讯录等敏感权限。

## DEX 分层与加载

### 外壳 DEX

| 项 | 值 |
|---|---|
| 大小 | 整文件 `3,395,990` B；纯外壳 `21,216` B |
| `class_def` / 字符串 | 17（JADX 顶级类 6）/ 394 |
| 类清单 | `org.hackcode.{ProxyApplication,ProxyApplication$1/$2,ReflectUtils,BuildConfig,R,R$*}`、`org.hackcode.service.{IIsolatedService,IIsolatedService$Stub,IIsolatedService$Stub$Proxy,IsolatedService,IsolatedService$1}` |
| 哈希 | 整文件：`3686678A0B445A5A3A680BB479F57DEC12CA6F1686D822A81C8581E366235D4E`<br>21,216 B 外壳：`124DFB5B7B0C9F1F17DB231438A242EB5C20E64B8C734E670AC973E5FA12FAAE` |

`ProxyApplication.<clinit>` 依次加载 `libklabniceway.so`、`libassistant1.so`、`libassistant2.so`。`libklabniceway.so` 的 `JNI_OnLoad` 向 `ProxyApplication` 注册 4 个 native 方法（`start`、`niceway_start`、`get_target`、`mg_present`）。

```mermaid
flowchart TD
    A["ProxyApplication.&lt;clinit&gt;<br/>loadLibrary: klabniceway / assistant1 / assistant2"] --> B["attachBaseContext()"]
    B --> C{"isUIProcess()?"}
    C -- 否 --> Z["跳过脱壳"]
    C -- 是 --> D["get_target() & 校验 versionCode"]
    D -- "首次或版本变更" --> E["start(): 解密尾部载荷 → TargetApk.zip<br/>启动反调试线程 + 替换 LoadedApk.mClassLoader"]
    D -- "已解包且版本未变" --> F["niceway_start(): 启动反调试线程<br/>直接替换 LoadedApk.mClassLoader"]
    E --> G["onCreate(): 反射改写 className 为<br/>com.targetapk.MyApplication"]
    F --> G
    G --> H["LoadedApk.makeApplication() → onCreate()<br/>启动每 10s 隔离进程 checkMg0..29 轮询"]
```

- `DexClassLoader` 的 `parent` 设为外壳加载器的父级（`BootClassLoader`），因此隐藏代码与外壳类相互不可见；替换 `LoadedApk.mClassLoader` 后，`makeApplication()` 由新加载器实例化 `com.targetapk.MyApplication`。
- `checkMg0..29` 通过 Binder 调用 `IsolatedService.checkPresent(mainPid)`：先在 Java 层扫描 `/proc/self/mounts`（匹配 4 条 Magisk 路径），再调 native `mg_present(mainPid)`；命中则 `Process.killProcess`。完整协议与反调试细节见 [libklabniceway.so.md](libklabniceway.so.md)。

### 隐藏代码归档

`com.targetapk.MyApplication` 仅继承 `Application` 且 `onCreate()` 只调 `super.onCreate()`，作用仅为让 `makeApplication` 从新 `ClassLoader` 重建 `Application` 实例；真正初始化由 Unity / IL2CPP 的 `Launcher` 完成。

隐藏归档共 `8,788` 个 `class_def`（`classes.dex` 8,625 + `classes2.dex` 163；JADX 顶级类 5,699）。按顶层包分布：

| 顶层包 | `class_def` | 来源说明 |
|---|---:|---|
| `com` | 5,878 | `com.google` 4,253（GMS 3,268、Firebase、ARCore、Gson 等）、`com.unity3d` 369（UnityPlayer 141 + Unity 中国版 Splash 228）、`com.twitter` 302、`com.alibaba` 234（Fastjson）、`com.appsflyer` 224、`com.onevcat` 135（UniWebView）、`com.klab` 134、`com.android` 95（Billing 等）、`com.squareup` 81（Picasso）、`com.unity` 23、`com.gbase` 17、`com.yasirkula` 5、`com.example` 3、`com.mason` 2、`com.targetapk` 1 |
| `androidx` | 1,345 | AndroidX / AppCompat |
| `kotlin` | 854 | Kotlin stdlib |
| `gbase_okhttp3` / `gbase_okio` | 202 / 42 | GBase 内嵌 OkHttp / Okio 分支 |
| `okhttp3` / `okio` / `retrofit2` | 201 / 44 / 85 | 网络库（`okio` 与 `retrofit2` 在 `classes2.dex`） |
| `dagger` / `javax` | 50 / 6 | Dagger 与 `javax.inject` |
| `org` | 34 | `classes2.dex`：`org.fmod`（2 类，Unity 内置音频接口）、JetBrains 注解 |
| `net` | 22 | `net.codestage.actk`（Anti-Cheat Toolkit） |
| `android` / `backtrace` / `bitter` / `a` | 14 / 7 / 2 / 2 | 兼容类 / Backtrace / Unity `JNIBridge` / 混淆类 |

关键自有类（`com.klab.jackpot.*`）：

| 类 | 作用 |
|---|---|
| `JackpotActivity` | 继承 `UnityPlayerActivity`；按 `meta-data` 分发静态 Activity 回调并处理权限请求 |
| `JackpotActivityCallback` | 生命周期回调；`onResume()` 执行调试器 / 模拟器 / `su` 检查 |
| `notification.FirebaseMessagingActivity` | 主 Activity；继承 `JackpotActivity`，将新 Intent 转发至 `MessageForwardingService` |
| `UnityBridge` | C# 调用的设备、存储、电量、内存、语言、Toast、应用启动、リセマラ ID 桥 |
| `billing.{UnityBridge,BillingService}` | Play Billing `3.0.0` 封装（查询、购买、确认、消耗、按比例换购） |
| `network.UnityBridge` | OkHttp 下载/上传、进度与取消 |
| `notification.UnityBridge` | 本地通知增删查 |
| `platformmessage.UnityBridge` | 基于 `SharedPreferences` 存取 deep link URL |
| `SignGenerator` / `AssetsDigestGenerator` | 读取 APK 签名证书 / `AssetManager` 资源计算 MD5/SHA-1/SHA-256 摘要，供 `libjackpot-core.so` 反向 JNI 调用 |
| `CertificateValidator` | X.509 主机名 + 默认 `TrustManager` 校验（Java 与 C# 静态引用均为 0，属 SDK 随包类） |
| `ResemaraDetectionIdentifierRequest` | 计算 `MD5(GAID + packageName)` 用于リセマラ（刷初始）识别 |
| `InstanceHolderImpl` / `JackpotUnityPlayer` | Java 对象注册表；自定义 `UnityPlayer`（需 `com.klab.jackpot.UseJackpotUnityPlayer=true` 才启用，1.5.0 未声明） |

- **Java ↔ C# 桥接**：C# 经 `AndroidJavaClass` 调用上述 5 个 `UnityBridge`；通知回调走 `UnityPlayer.UnitySendMessage`，内购/网络等通过 `AndroidJavaProxy`（底层经 Unity 内置 `bitter.jnibridge.JNIBridge`）回传 C#。对应还原代码见 `com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/`。
- **`native` 声明统计**：隐藏 DEX 共 242 个 `native` 方法（含外壳 4 个共 246 个），绝大部分归属 UnityPlayer、ARCore、AppsFlyer、FMOD；**游戏自有仅 1 个**：`com.klab.jackpot.JackpotActivityCallback.isSuBinaryPresent()`，由 [libjackpot-core.so](libjackpot-core.so.md) 实现。

## 保护与检测

| 层 | 机制 | 实现与详细文档 |
|---|---|---|
| 外壳 | DEX 隐藏 | `classes.dex` 尾部逆序 + 取反 + 6 B XOR，`DexClassLoader` 挂载 `TargetApk.zip`（[README.md](README.md)） |
| 外壳 | 原生库自解密 | `libtolua.so`、`libLapis.so`、`libklabniceway.so` 在 `.init_array` 读取 `e_entry` 描述符并按 `key % 9` 取反 `.kcniceway` 段（[README.md](README.md)） |
| 外壳 | 反调试 / 反 Frida / 反 Magisk | `ptrace(PTRACE_TRACEME)`、`TracerPid`、调试端口（`23946`/`27042`）、`/proc/<pid>/maps`、线程/fd、14 条 `su` 与 4 条 Magisk 路径及隔离进程 `mg_present`（[libklabniceway.so.md](libklabniceway.so.md)） |
| 外壳 | 4 库 ELF 节完整性校验 | `libklabniceway.so` 解析 `libil2cpp.so`、`libc.so`、`libart.so`、`libklbsqlite3.so` 的 **ELF 节头表**（`SDK <= 28` 磁盘基线，`SDK >= 29` TOFU 内存基线）并每 5 秒核对（[libklabniceway.so.md](libklabniceway.so.md)） |
| 外壳 | 三方看门狗 | `libassistant1.so`、`libassistant2.so` 每 10 秒轮询自身、对方与 `libklabniceway.so` 可执行段字节和（[libassistant1.so.md](libassistant1.so.md)、[libassistant2.so.md](libassistant2.so.md)） |
| 应用 | 运行环境检查 | `JackpotActivityCallback.onResume()`（`debuggable == false` 时执行）：检查 `Debug.isDebuggerConnected()`、`Build.PRODUCT`（`google_sdk`/`sdk`）与 `isSuBinaryPresent()`；命中则暂停 Unity、黑屏、Toast 并 10 秒后退出 |
| 应用 | 变速检测 | `Launcher.Start()` 启用 ACTk `SpeedHackDetector`，命中弹窗并重启（`CodeHashGenerator` 随包但 C# 未调用） |
| 原生 | Root / 调试器 / 资产状态日志 | `libjackpot-core.so` 导出伪装名 `_KJACore_AssetStateLogAvailable`（Root）、`Subscribe`（`TracerPid` + 随机 canary，未调用）与 `GenerateV2`（`SignGenerator` 证书摘要 + 原生直读 `libjackpot-core.so` ⊕ `libil2cpp.so` 摘要，登录协议 `P1001_Request.binary_hash` 实际调用；[libjackpot-core.so.md](libjackpot-core.so.md)） |
| 签名 | APK 完整性 | v1 `MANIFEST.MF` 覆盖整份 `3,395,990` B 的 `classes.dex`，v2/v3 覆盖全包，直接篡改隐藏 DEX 会破坏签名 |

## 第三方组件

| 组件 | 包 / 类数 | 版本与证据 | 用途 |
|---|---:|---|---|
| Unity | `com.unity3d.player` 等 141 | `2019.4.26f1c1`（`globalgamemanagers`、DEX 字符串） | 引擎、UnityPlayer、Burst；另含内置 `bitter.jnibridge`（2）与 `org.fmod`（2，音频实际由 Wwise 承担） |
| Unity 中国版 Splash | `com.unity3d.splash` 228 | 随 Unity `2019.4.26f1c1` 的 `unity-classes.jar` 打包 | 启动屏/广告 SDK（无清单项、无 C# 引用） |
| Unity Mobile Notifications | `com.unity.androidnotifications` 23 | 清单 Receiver | 本地通知 |
| Google Play services | `com.google.android.gms` 3,268 | — | 登录、Games、Ads Identifier、Install Referrer |
| Firebase | `com.google.firebase` 等 | `firebase-common 19.3.1`（BuildConfig）+ `libFirebaseCppApp-6_16_0.so` | FCM、Analytics、Installations、DataTransport |
| Google Play Games | `com.google.android.gms.games` 477 | `unityVersion=0.9.57` + `libgpg.so` | 成就、排行榜、存档 |
| Play Billing | `com.android.billingclient` 79 | `3.0.0`（清单 `meta-data`） | 内购 |
| ARCore | `com.google.ar.core` 131 | `optional` + `libarcore_*`、`libarpresto_api.so`、`libUnityARCore.so` | AR 功能 |
| AppsFlyer | `com.appsflyer` 224 | `6.2.0`（BuildConfig） | 安装归因、OneLink deep link |
| Twitter Kit | `com.twitter.sdk` 302 | `3.1.1` | Twitter 登录与分享 |
| UniWebView | `com.onevcat.uniwebview` 135 | Kotlin（`uniwebview_release.kotlin_module`） | 应用内 WebView |
| Fastjson / Gson / Picasso | 234 / — / 81 | — | JSON 序列化与图片加载 |
| OkHttp / Okio / Retrofit2 | 201 / 44 / 85 | 标准版 + GBase 分支 | HTTP 网络请求 |
| Dagger / `javax.inject` | 50 / 6 | — | 依赖注入（第三方库内部使用） |
| GDevice | `com.gbase.gdevice` 17 | `SystemInfoUtil.GDeviceU3DInterfaceInit()` + `gbase_okhttp3`/`gbase_okio` | CPU/GPU/内存/模拟器/Root 分档与上报 |
| Anti-Cheat Toolkit | `net.codestage.actk` 22 | `Launcher` 调用 `SpeedHackDetector` | 变速检测（`CodeHashGenerator` 随包未调用） |
| Backtrace | `backtrace.io` 7 | `Launcher.BKClient` + `libbacktrace-native.so`、`libcrashpad_handler.so` | 崩溃 / ANR 上报（`libnative-lib.so` 为误打包的示例库） |
| NativeGallery / PhotoHelper | `com.yasirkula` 5 / `com.mason.photo` 2 | — | 相册选择与图片保存 |
| FPS / 权限插件 | `com.example.fps` 3 | 仅 `BuildConfig` / `Installation` | 帧率与内存监控、权限辅助 |

## `assets/` 与加密封装汇总

| 路径 | 数量 / 大小 | 内容 |
|---|---:|---|
| `assets/bin/Data/` | 241 / 43,208,215 B | Unity 启动数据：`level0`–`15`、`sharedassets0`–`15`、`globalgamemanagers*`、内置资源及哈希命名资源 |
| `assets/bin/Data/Managed/Metadata/game.dat` | 1 / 11,748,252 B | 加密 IL2CPP 元数据；`6F4CDC6E00F4BC660AE0BEB4DBF9FD47E31583E75144E814AFC9A02E5FD9A412` |
| `assets/bin/Data/Managed/Resources/*.dat` | 4 个文件 | `Grpc.Core`、`Newtonsoft.Json`、`System.Memory`、`mscorlib` 托管资源 |
| `assets/bin/Data/Managed/etc/mono/` | — | Mono BCL 配置文件（IL2CPP 构建保留） |
| `assets/manifest.xml` | 1 / 424,944 B | AES-CBC + GZIP + NRBF 加密资源清单，见 [manifest.md](../assets/manifest.md) |
| `assets/SoundBanks/Init.bnk` + `.hash` | 2 / 4,506 + 40 B | Wwise 初始化 Bank |
| `assets/device_{hardware_info,level,url_info_config}.json` | 3 / 11,001 + 18,251 + 71 B | GDevice 硬件频率表、CPU 分档表及占位 URL（`http:abcd`） |
| `assets/supplierconfig.json` | 1 / 136 B | 国内 OEM 渠道配置（仅填 `vivo.appid = 100215079`） |
| `assets/google-services-desktop.json` | 1 / 1,321 B | Firebase 桌面配置副本（`project_id`: `project-parallel-55387432`，项目号 `186724667514`） |
| `assets/icon-show.png` / `password-origin.png` | 2 / 136,480 + 25,265 B | 零散 UI 图片（后者实为 JPEG：`FF D8 FF E0`） |
| `assets/desc.txt` | 1 / 238 B | Wwise Unity Integration 的 `StreamingAssets` 占位说明 |

> `assets/bin/Data/` 仅用于启动与引导；游戏主体资源通过 AssetBundle 在线下载，见 [assets/README.md](../assets/README.md)。

### 加密与封装汇总

| 目标 | 位置 | 方案 | 解密入口 / 文档 |
|---|---|---|---|
| 真实 DEX | `classes.dex` 尾部 | 逆序 + 取反 + 6 B XOR | `TargetApk.zip`（[README.md](README.md)） |
| 自解密原生库 | `libtolua.so`、`libLapis.so`、`libklabniceway.so` | `.init_array` 按 `key % 9` 取反 `.kcniceway` | [README.md](README.md) |
| IL2CPP 元数据 | `assets/bin/Data/Managed/Metadata/game.dat` | RC4 + 标识符差分编码 | [libUnityPlugin.so.md](libUnityPlugin.so.md)、[global-metadata.dat.md](global-metadata.dat.md) |
| 资源清单 | `assets/manifest.xml` | AES-CBC + GZIP + NRBF | [manifest.md](../assets/manifest.md) |
| AssetBundle 流 | 下载/缓存资源 | `libLapis._Lapis_Decrypt` | [libLapis.so.md](libLapis.so.md) |
| LuaJIT 字节码 | AssetBundle 内脚本 | `libtolua` | [libtolua.so.md](libtolua.so.md)、[Lua.md](../assets/Lua.md) |

## 原生库

两套 ABI 各 24 个（共 48 个条目），下表为未压缩大小（`arm64-v8a / armeabi-v7a`，单位：字节）：

| 库 | 大小（arm64 / armv7） | 作用 / 文档 |
|---|---:|---|
| `libil2cpp.so` | 69,005,904 / 55,628,352 | 游戏 IL2CPP AOT 代码；[libil2cpp.so.md](libil2cpp.so.md) |
| `libunity.so` | 17,913,576 / 13,530,112 | Unity `2019.4.26f1c1` 引擎运行时；[libunity.so.md](libunity.so.md) |
| `libmain.so` | 6,424 / 18,468 | Unity JNI 引导；[libmain.so.md](libmain.so.md) |
| `lib_burst_generated.so` | 17,272 / 15,492 | Unity Burst 生成代码；[lib_burst_generated.so.md](lib_burst_generated.so.md) |
| `libgrpc_csharp_ext.so` | 23,694,960 / 21,967,400 | gRPC C# 原生扩展；[libgrpc_csharp_ext.so.md](libgrpc_csharp_ext.so.md) |
| `libAkSoundEngine.so` | 4,239,504 / 2,917,184 | Wwise `2019.2.5` 音频引擎；[libAkSoundEngine.so.md](libAkSoundEngine.so.md) |
| `libFirebaseCppApp-6_16_0.so` | 5,157,048 / 4,166,560 | Firebase C++ SDK `6.16.0` |
| `libFirebaseCppMessaging.so` | 121,040 / 94,752 | Firebase C++ Messaging |
| `libgpg.so` | 3,718,560 / 2,489,616 | Google Play Games C++ SDK |
| `libarcore_sdk_c.so` | 67,768 / 30,348 | ARCore C API |
| `libarcore_sdk_jni.so` | 134,688 / 51,512 | ARCore JNI |
| `libarpresto_api.so` | 529,576 / 295,312 | ARCore ArPresto 包装层 |
| `libUnityARCore.so` | 297,656 / 228,412 | Unity ARCore 集成 |
| `libbacktrace-native.so` | 1,485,240 / 1,099,736 | Backtrace 原生崩溃采集 |
| `libcrashpad_handler.so` | 2,917,440 / 2,563,384 | Crashpad 崩溃处理进程 |
| `libnative-lib.so` | 223,288 / 120,420 | Backtrace 面包屑/崩溃测试示例库（未加载）；[libnative-lib.so.md](libnative-lib.so.md) |
| `libUnityPlugin.so` | 2,923,304 / 1,908,576 | IL2CPP `game.dat` 解密插件；[libUnityPlugin.so.md](libUnityPlugin.so.md) |
| `libtolua.so` | 742,416 / 525,328 | tolua / LuaJIT 运行时与脚本解密；[libtolua.so.md](libtolua.so.md) |
| `libklbsqlite3.so` | 686,704 / 682,432 | SQLite `3.28.0`；[libklbsqlite3.so.md](libklbsqlite3.so.md) |
| `libLapis.so` | 78,840 / 25,592 | AssetBundle 流解密；[libLapis.so.md](libLapis.so.md) |
| `libjackpot-core.so` | 501,880 / 300,752 | Root/调试器检测与资产状态日志；[libjackpot-core.so.md](libjackpot-core.so.md) |
| `libklabniceway.so` | 156,688 / 78,864 | DEX 脱壳、ClassLoader 替换与反调试；[libklabniceway.so.md](libklabniceway.so.md) |
| `libassistant1.so` | 22,360 / 22,040 | 完整性看门狗；[libassistant1.so.md](libassistant1.so.md) |
| `libassistant2.so` | 22,360 / 22,040 | 完整性看门狗；[libassistant2.so.md](libassistant2.so.md) |

## 签名与完整性

经 `apksigner 31.0.0 verify --print-certs` 验证，v1 / v2 / v3 均通过；另含 Play source stamp：

| 方案 | 状态 | 说明 |
|---|---|---|
| v1 (JAR) | 通过 | `META-INF/BNDLTOOL.SF`、`META-INF/BNDLTOOL.RSA` |
| v2 / v3 | 通过 | 全包签名；v3 `minSdk=24`、`maxSdk=INT_MAX`，无 v3.1 / 密钥轮换 |
| v4 | 无 | 未随包提供 `.idsig` |
| Source stamp | 存在 | 根 `stamp-cert-sha256` = `3257D599A49D2C961A471CA9843F59D341A405884583FC087DF4237B733BBD6D` |

签名证书（全版本一致）：

| 项 | 值 |
|---|---|
| Subject / Issuer | `C=JP, ST=Unknown, L=Unknown, O=KLab Inc., OU=Unknown, CN=lapis` |
| SHA-256 | `71BCF4FE8D2349F28AEA9E204C72B1ECC1DD95A479B1CA7D0A5325236111BCAF` |
| SHA-1 / MD5 | `23534C83E649FA32F59397B5A1BD168B0D1C4000` / `685176ACC28559B64544DC9450813643` |
| 公钥 / 序列号 | RSA 2048 / `6E00B705B3917236` |
| 有效期 | `2021-09-28 05:54:16 UTC` → `2295-07-14 05:54:16 UTC` |

`META-INF/BNDLTOOL.*`、`stamp-cert-sha256`、`STAMP_TYPE_STANDALONE_APK` 与 `com.android.vending.splits` 表明该包为 **bundletool 由 AAB 生成并经 Google Play 加签 source stamp 的 standalone APK**。

## 版本对比

| 版本 | `versionCode` | `targetSdk` | APK 大小（字节） | 条目数 | 原生库/ABI | 外壳 `classes.dex` | `TargetApk.zip` | 真实 DEX `class_def`（dex1 / dex2） |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| `1.0.3` | 634 | 30 | 86,621,884 | 1,186 | 21 | 3,523,018 | 3,501,798 | 8,616 / 241（8,857） |
| `1.0.4` | 635 | 30 | 86,544,060 | 1,186 | 21 | 3,439,455 | 3,418,235 | 8,614 / 241（8,855） |
| `1.1.0` | 641 | 30 | 86,531,969 | 1,188 | 21 | 3,439,472 | 3,418,252 | 8,614 / 241（8,855） |
| `1.2.0` | 652 | 30 | 86,585,217 | 1,188 | 21 | 3,439,478 | 3,418,258 | 8,614 / 241（8,855） |
| `1.3.0` | 675 | 31 | 99,683,238 | 905 | 24 | 3,391,719 | 3,370,499 | 8,623 / 163（8,786） |
| `1.4.0` | 681 | 31 | 99,646,374 | 905 | 24 | 3,395,975 | 3,374,755 | 8,625 / 163（8,788） |
| `1.5.0` | 699 | 31 | 99,757,060 | 906 | 24 | 3,395,990 | 3,374,770 | 8,625 / 163（8,788） |

版本演进要点：

- **全版本不变量**：签名证书（`71BCF4…`）、外壳 DEX 17 个类与解密密钥均不变；实测全 7 个版本外壳 DEX 正文（偏移 `112..21,216`）**逐字节完全一致**，仅头部 `checksum` / `signature` / `file_size` 随尾部载荷重算。
- **`1.0.3`–`1.2.0`**：`targetSdk 30`，APK 内为明文 `global-metadata.dat`，随包带 `kotlin/*.kotlin_metadata` 与 `libSmartBeatNdk.so`；`classes2.dex` 另含 78 个 `okhttp3` 类。
- **`1.3.0`（大改版）**：升级 `targetSdk 31`；移除 289 个 `kotlin/*.kotlin_metadata`、`libSmartBeatNdk.so` 及明文 `global-metadata.dat`；新增加密 `game.dat` + `libUnityPlugin.so`，崩溃上报由 SmartBeat 切换至 Backtrace（新增 `libbacktrace-native.so`、`libcrashpad_handler.so`、`libnative-lib.so`）；`classes2.dex` 缩减为 163 类。
- **`1.4.0` → `1.5.0`**：条目结构仅新增 1 个 Unity 哈希资源（`assets/bin/Data/e931db9a0b3674a658c6cacea84d0ce0`），常规更新 `game.dat`、`globalgamemanagers*`、`assets/manifest.xml`、`libil2cpp.so` 与隐藏 DEX。

## 复现

```powershell
# 解包清单 / 资源 / 外壳 smali
apktool d data/com.klab.lapis.apk -o output/apktool --force

# 包信息与签名校验
aapt2 dump badging data/com.klab.lapis.apk
apksigner verify --verbose --print-certs data/com.klab.lapis.apk
```

提取隐藏代码归档（等价于 [UnpackTargetApk.java](../../toolkit-java/src/main/java/xyz/bromine0x23/lapisrelights/UnpackTargetApk.java)）：

```python
import struct

dex = open("classes.dex", "rb").read()
n = struct.unpack(">I", dex[-4:])[0]  # 1.5.0: 3,374,770
cipher = dex[-4 - n:-4]
KEY = [0x5E, 0x2F, 0x97, 0xCB, 0x65, 0xB2]
plain = bytes(KEY[i % 6] ^ (~cipher[len(cipher) - 1 - i] & 0xFF) for i in range(len(cipher)))
open("TargetApk.zip", "wb").write(plain)
```

> 使用 JADX 等工具分析真实应用代码时，可将 `TargetApk.zip` 复制为 `.apk` 后缀打开（仅用于类/方法级反编译，不含清单与资源）；清单与资源分析仍需以原始 APK 为入口。

## 引用

- [README.md](README.md)：DEX 加壳布局、解密算法与原生库通用自解密壳
- [libklabniceway.so.md](libklabniceway.so.md)、[libassistant1.so.md](libassistant1.so.md)、[libassistant2.so.md](libassistant2.so.md)：脱壳、ClassLoader 替换、反调试/反 Magisk 与看门狗互查
- [libjackpot-core.so.md](libjackpot-core.so.md)：Root/调试器检测与 `AssetStateLog` V1/V2
- [libil2cpp.so.md](libil2cpp.so.md)、[libUnityPlugin.so.md](libUnityPlugin.so.md)、[global-metadata.dat.md](global-metadata.dat.md)：IL2CPP 代码与 `game.dat` 解密
- [libLapis.so.md](libLapis.so.md)、[libtolua.so.md](libtolua.so.md)、[libklbsqlite3.so.md](libklbsqlite3.so.md)、[libnative-lib.so.md](libnative-lib.so.md)：资源/脚本/数据库与 Backtrace 示例库
- [manifest.md](../assets/manifest.md)、[assets/README.md](../assets/README.md)：资源清单、AssetBundle、MasterData、Wwise 与 Lua
- [Scripts/README.md](../../com.klab.lapis-1.5.0/Scripts/README.md)：IL2CPP 托管代码还原说明
- [UnpackTargetApk.java](../../toolkit-java/src/main/java/xyz/bromine0x23/lapisrelights/UnpackTargetApk.java)：隐藏代码归档离线提取工具

## 待探究

- [ ] `assets/google-services-desktop.json` 中 OAuth `certificate_hash`（`375f96ba68c9d952a5584ab6d20136903837fa91`）与发行包签名证书 SHA-1（`23534C83…`）不一致，推测为测试/上传密钥或桌面测试配置残留。
- [ ] `com.klab.jackpot.CertificateValidator` 在 Java 与 C# 静态分析中均无调用方，需确认是否仅为 Jackpot SDK 未启用的随包组件。
- [ ] 全文结论基于静态分析，未在真机动态观测反调试/反 Magisk 触发路径及 `ProxyApplication` 运行时替换行为。
