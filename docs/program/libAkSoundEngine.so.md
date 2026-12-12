# libAkSoundEngine.so

## 概要

| 项     | 值                                                                                                                                             |
|--------|------------------------------------------------------------------------------------------------------------------------------------------------|
| 功能   | Audiokinetic **Wwise 2019.2.5**（build `7349`，Unity 集成 `2019.2.5.1831`）官方未修改的 Android **Profile** 运行时库，含 SWIG C# 绑定层（`CSharp_*`） |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                                                     |
| 工具链 | NDK `r17c`（build `4988734`，arm64 API 21 / armv7 API 14）、`GCC: (GNU) 4.9.x 20150123 (prerelease)`；arm64 为 BFD `ld`，armv7 为 `GNU gold 1.12`；未混淆、已 strip、未加壳 |
| 依赖   | `libOpenSLES.so`、`libandroid.so`、`liblog.so`、`libdl.so`、`libz.so`、`libstdc++.so`、`libm.so`、`libc.so`                                    |
| 使用   | `SoundManager.Initialize()` 加载 `WwiseInitializer/WwiseGlobal`（`AkInitializer`）初始化引擎与 `AK::Comm`；`AkBankManager` 经 P/Invoke 加载 `SoundBanks/*.bnk` |

## 文件

| 版本            | ABI           | 大小（字节） | SHA-256                                                            |
|-----------------|---------------|-------------:|--------------------------------------------------------------------|
| `1.0.3`–`1.5.0` | `arm64-v8a`   | 4,239,504    | `EF617CC487D79E68E5B70190C01236B96E3058B6EAA21CD2904F9ED6EDA4773F` |
| `1.0.3`–`1.5.0` | `armeabi-v7a` | 2,917,184    | `C77BF44857663AAF9B04ABA5A836A1A95F76803192F5ABF57A3034F6695B9006` |

* **与官方基线一致**：全 7 个游戏版本、双 ABI 均逐字节相同，且与官方 `WwiseUnityIntegration 2019.2.5.1831` 的 Android `Profile` 预编译库 SHA-256 完全一致，**无任何游戏侧定制修改**。
* **构建配置**：Wwise `2019.2.5`（`CSharp_GetMajorMinorVersion` = `0x07E30002`，`CSharp_GetSubminorBuildVersion` = `0x00051CB5`，SoundBank 版本 `135`），采用 **Profile** 配置（非 `AK_OPTIMIZED`）。与 Release 相比，Profile 保留了 353 条告警串、`AKDEBUG` 日志、断言钩子及完整 `AK::Comm` Profiler 通信模块。
* 除特别注明外，下文地址均为 `arm64-v8a` 的 ELF 虚拟地址；内部符号名已结合同版本官方 `Debug` 库的 `.symtab` 核对确认。

### 文件结构

以 `1.5.0 arm64-v8a`（4,239,504 字节 = `0x40b090`，Build ID `9fe59fd840daba990fee072b38e28ee727e90d8e`）为例：

| 节             | 虚拟地址   | 文件偏移   | 大小       | 说明                                                               |
|----------------|------------|------------|------------|--------------------------------------------------------------------|
| `.dynsym`      | `0x29a8`   | `0x29a8`   | `0x8c28`   | 1495 项动态符号（1331 定义 / 161 导入 / 3 空与节符号）             |
| `.plt`         | `0x4bd40`  | `0x4bd40`  | `0x1220`   | 外部导入函数跳板                                                   |
| `.text`        | `0x4cf60`  | `0x4cf60`  | `0x26274c` | Wwise 引擎、SWIG 绑定、Vorbis/Opus 解码器、`rpmalloc`、`libzip`    |
| `.rodata`      | `0x2af6b0` | `0x2af6b0` | `0xbc11a`  | 353 条带 C++ 签名的告警串、Monitor 错误表、Bank 错误消息           |
| `.eh_frame`    | `0x37ee48` | `0x37ee48` | `0x6fe68`  | 异常展开表                                                         |
| `.init_array`  | `0x3ff250` | `0x3ef250` | `0x718`    | 227 个常规静态构造函数（含 19 个内建插件注册构造）                 |
| `.fini_array`  | `0x3ff968` | `0x3ef968` | `0x8`      | 析构入口 `0x4d220`                                                 |
| `.data.rel.ro` | `0x3ff970` | `0x3ef970` | `0x120f0`  | 虚表、字符串指针表与只读重定位数据                                 |
| `.data`        | `0x413000` | `0x403000` | `0x7930`   | 已初始化全局状态与日志回调指针（`0x413070`）                       |
| `.bss`         | `0x41a940` | `0x40a930` | `0x17c70`  | `JavaVM*`（`0x41b3f0`）、`g_bSoundEngineInitialized`（`0x430fd8`）、`AK::g_uAltValues`（`0x4310e0`）、`g_pAKPluginList`（`0x4311b8`） |

* **`e_entry` 说明**：`arm64-v8a` 的 `e_entry = 0x4cf60` 指向 `.text` 首地址，属 GNU BFD `ld` 在 `-shared` 且无 `_start` 时的默认回退值，并非加壳入口。
* **`armeabi-v7a` 对照**（2,917,184 字节 = `0x2c8340`，Build ID `d65ee28457794b4dda37048dbf3642407675f688`）：`e_entry = 0x0`，含 `.interp`（`"/system/bin/linker"`）与 `.ARM.exidx`（`0x1ec470`）；关键节为 `.text` `0x274f8`（`0x1c2e18`）、`.rodata` `0x1fb5e0`（`0xbaba4`）、`.init_array` `0x2c1118`（`0x38c`，同为 227 项）、`.data` `0x2c2000`（`0x6d08`）、`.bss` `0x2c8d40`（`0x9d14`，`g_pAKPluginList` = `0x2d1e78`）。

## 导出

双 ABI 的 `.dynsym` 均为 1495 项（arm64：1331 定义 / 161 导入；armv7：1330 定义 / 164 导入），已定义符号主体为 1072 个 SWIG `CSharp_*` 绑定、82 个 C++ mangled 符号（含 `_ZN2AK4Comm*`）、47 个 `libzip`、44 个 `opus_*_AK` 与 22 个 `rpmalloc` 符号。下表仅列与集成及安全评估直接相关的关键符号（armv7 地址保留 Thumb 最低位标志）：

| arm64      | armv7      | 符号                                  | 签名                                              | 功能                                              |
|------------|------------|---------------------------------------|---------------------------------------------------|---------------------------------------------------|
| `0x5b0ec`  | `0x3246d`  | `JNI_OnLoad`                          | `jint JNI_OnLoad(JavaVM *, void *)`               | 缓存 `JavaVM*`，返回 `JNI_VERSION_1_6`            |
| `0x5d678`  | `0x33dd9`  | `CSharp_AK_SOUNDBANK_VERSION_get`     | `AkUInt32(void)`                                  | 返回 `135`                                        |
| `0x6b098`  | `0x3c819`  | `CSharp_GetMajorMinorVersion`         | `AkUInt32(void)`                                  | 返回 `0x07E30002`（`2019.2`）                     |
| `0x6b09c`  | `0x3c81d`  | `CSharp_GetSubminorBuildVersion`      | `AkUInt32(void)`                                  | 返回 `0x00051CB5`（subminor `5` / build `7349`）  |
| `0x6ac1c`  | `0x3c4b5`  | `CSharp_Init`                         | `AkUInt32(AkInitializationSettings *)`            | 引擎初始化入口（转调 `0x5b650`）                  |
| `0x6ac24`  | `0x3c4bd`  | `CSharp_InitCommunication`            | `AkUInt32(AkCommunicationSettings *)`             | `AK::Comm` 通信模块初始化（转调 `0x5b894`）       |
| `0x6ac28`  | `0x3c4c1`  | `CSharp_Term`                         | `void(void)`                                      | 引擎终止                                          |
| `0x62ef4`  | `0x37419`  | `CSharp_LoadBank__SWIG_0`             | `int(const char *, AkBankID *)`                   | 带初始化保护的 SoundBank 加载入口                 |
| `0x6ac40`  | `0x3c4d9`  | `CSharp_LoadFilePackage`              | `AkUInt32(const char *, AkUInt32 *)`              | 加载 `.akpk` 文件包（本作未使用）                 |
| `0x6ac50`  | `0x3c4e9`  | `CSharp_LoadAndDecodeBank`            | `int(const char *, ...)`                          | 解码 Bank 并落盘（Decoded Bank 模式）             |
| `0x610a0`  | `0x36001`  | `CSharp_RegisterPluginDLL__SWIG_0`    | `int(const char *, const char *)`                 | 动态 `dlopen` 加载外部 Wwise 插件库               |
| `0x65fa8`  | `0x394ed`  | `CSharp_StartProfilerCapture`         | `int(const AkOSChar *)`                           | 启动本地 Profiler 采集并写盘                      |
| `0xe7eb0`  | `0x95419`  | `ak_rpmalloc_thread_verify_integrity` | `int(void)`                                       | `rpmalloc` 线程缓存/空闲链表完整性校验            |
| `0x4311b8` | `0x2d1e78` | `g_pAKPluginList`                     | `AK::PluginRegistration *`                        | 静态插件注册链表头                                |
| `0x264124` | `0x1a406d` | `opus_get_version_string_AK`          | `const char *(void)`                              | 内置 Opus 解码器版本                              |
| `0x2a9890` | `0x1e4bd9` | `zip_fopen_index_encrypted`           | `struct zip_file *(struct zip *, zip_uint64_t, zip_flags_t, const char *)` | 内置 `libzip` 接口（用于 APK/OBB 读取） |

### JNI

`JNI_OnLoad` 不调用 `RegisterNatives`，库内亦无 `Java_*` 导出方法，仅缓存 `JavaVM*` 供原生侧反向反射调用 Android/Unity API：

| arm64     | armv7     | 方法                          | 说明                                                               |
|-----------|-----------|-------------------------------|--------------------------------------------------------------------|
| `0x5b0ec` | `0x3246d` | `JNI_OnLoad(JavaVM *, void *)` | 将 `JavaVM*` 写入 `.bss:0x41b3f0` 并返回 `0x10006`（`JNI_VERSION_1_6`） |

原生侧反向 JNI 调用路径：
* **Android 资产 I/O 初始化**（`0x5aff4` → `0x58a64`）：通过 `JavaVM*` 获取 `com/unity3d/player/UnityPlayer.currentActivity`，调用 `Activity.getAssets()` 并经 `AAssetManager_fromJava` 初始化 APK/OBB 音频文件流。
* **动态插件路径解析**（`0x1ec7cc`）：当调用方未指定插件目录时，反射读取 `Activity.getApplicationInfo().nativeLibraryDir` 拼接 `lib<name>.so`。

## 加固

无自研加固或反分析机制，仅具备常规 ELF 编译防护：

* **无壳与无反调试**：无 `.kcniceway` 段、无 `.init_array` 自解密、无字符串加密与控制流混淆；未发现 `ptrace`/`TracerPid`/Frida/Root 检测（库内唯一 `/proc` 访问是 `ak_rpmalloc` 读取 `/proc/meminfo`）。本库亦不在 [libklabniceway.so](libklabniceway.so.md) 的 4 库 ELF 校验名单内。
* **常规 ELF 防护**：Full RELRO（`PT_GNU_RELRO` + `DF_1_NOW`，armv7 另含 `DF_BIND_NOW`）、NX 栈、栈保护（`__stack_chk_fail`）、arm64 含 `__FD_SET_chk`（FORTIFY）、无 `DT_RPATH`/`DT_RUNPATH`、无 AArch64 BTI/PAC；已 strip `.symtab`，保留 `.dynsym`。
* **Profile 构建信息暴露**：完整保留 1072 个 `CSharp_*` 导出符号、353 条带 C++ 参数签名的告警串及 `AKASSERT: %s. File: %s, line: %d` 日志（Release 构建均已移除）。

## 功能点

### C# 绑定与初始化保护

托管侧 `AkSoundEnginePINVOKE` 经 P/Invoke 调用 1072 个 SWIG 生成的 `CSharp_<API>__SWIG_n` 包装函数。每个业务入口均检查初始化标志 `g_bSoundEngineInitialized`（`.bss:0x430fd8`）：

```c
if (g_bSoundEngineInitialized /* 0x430fd8 */) {
    return real_api(...);
}
__android_log_print(4, "AKDEBUG",
    "Wwise warning in AK::SoundEngine::LoadBank(...): "
    "AkInitializer.cs Awake() was not executed yet. ...");
return 2; // AK_Fail
```

* `0x430fd8` 在 `AK::SoundEngine::Init`（`0x112504`）成功后置 1，在 `Term`/初始化失败清理路径（`0x10c1a8`）清零。
* `CSharp_Init_0`（`0x5b650`）依次初始化内存管理器、Stream Manager、Android I/O（`0x5aff4` → `0x574b0`）、SoundEngine（`0x112504`）与 Music Engine（`0x7e6fc`）。
* 初始化时将 `AkInitSettings.pfnAssertHook`（偏移 `+0x50`）绑定到 `0x5aa04`，仅将断言格式化后经 `AKDEBUG`/Monitor 回调输出，**不会中止进程**。

### SoundBank 加载、版本兼容与头异或（`AK::g_uAltValues`）

`LoadBank` 系列最终进入 `CAkBankMgr::LoadBankPre`（`0x1246fc`）→ `CAkBankMgr::ProcessBankHeader`（`0x11f060`）：

1. 读取 8 字节块头，校验前 4 字节为 `'BKHD'`（`0x44484B42`），否则返回 `7`（`AK_InvalidFile`）。
2. 读取 20 字节 `AkBankHeader`；若 `AK::g_uAltValues`（`.bss:0x4310e0`，16 字节）首字非零，则对前 16 字节（版本、BankID、语言 ID、反馈标志，不含末尾 `dwProjectID`）执行逐字段异或。该变量为 Wwise 内建的 Bank 头混淆预留机制，在官方预编译库中恒为 0 且无写入点，永不触发。
3. 校验 Bank 版本号：

   | 版本号范围    | 判定与行为                                                                                     |
   |---------------|------------------------------------------------------------------------------------------------|
   | `== 135`      | 正常接受，按块解析 `BKHD`/`STMG`/`HIRC`/`STID`/`DATA`/`PLAT`/`ENVS`/`INIT`/`DIDX`，未知块按声明长度跳过 |
   | `118`–`134`   | 置 `bIsOldVersion = 1`，进入 **Media-Only 兼容模式**：仅允许 `DIDX` 与 `DATA` 块，遇到 `HIRC` 等任意其余块立即返回 `64`（`AK_WrongBankVersion`） |
   | `< 118` 或 `> 135` | 返回 `64`（`AK_WrongBankVersion`）并上报版本不兼容错误                                        |

解析过程仅做结构与截断校验，无签名或摘要认证。实测游戏全量 1,040 个 `.bnk` 均为明文、版本 `135`（无 `.akpk`），详见 [Wwise-SoundBank.md](../assets/Wwise-SoundBank.md)。

### 通信与 Profiler 模块（`AK::Comm`）

由于打包了 Profile 配置，引擎完整包含并实际启用了 Wwise Authoring 局域网调试通道（Release 配置下 `CSharp_InitCommunication` 直接返回 `AK_NotImplemented`）：

```mermaid
flowchart LR
    A["AkWwiseInitializationSettings<br/>.InitializeSoundEngine() (IL2CPP 0x1cbe500)"] -->|"无条件调用 (0x1cbe708)"| B["CSharp_InitCommunication (0x6ac24 → 0x5b894)<br/>→ AK::Comm::Init (0xf7da4)"]
    B --> C["CommunicationCentral::Start (0xf82b8)"]
    C --> D["DiscoveryChannel::Init (0xf86dc)<br/>UDP bind :24024"]
    C --> E["CommandChannel / NotificationChannel<br/>BaseChannel::StartListening (0xfa5d8)<br/>TCP bind :0 + listen (内核分配临时端口)"]
    D -.->|"收到 UDP 24024 发现广播<br/>DiscoveryChannel::Process (0xf885c)"| F["BaseChannel::GetPort (0xfa72c)<br/>→ AkSocket::GetPort (0xf9544, getsockname)<br/>回填实际临时 TCP 端口并应答"]
```

* **游戏侧配置**：`wwiseinitializer.bdl` 中 Android 平台的 `AkWwiseInitializationSettings` 配置为 `BasePath=SoundBanks`、`StartupLanguage=Japanese (JP)`、`SampleRate=48000`、`SamplesPerFrame=1024`、`MonitorQueuePoolSize=65536`；`CommsSettings` 为 `DiscoveryBroadcastPort=24024`、`CommandPort=0`、`NotificationPort=0`、`InitializeSystemComms=1`、`PoolSize=262144`。
* **动态端口暴露**：`AK::Comm::Init`（`0xf7da4`）允许命令/通知端口为 `0`；`BaseChannel::StartListening`（`0xfa5d8`）直接对其执行 `bind(0)` + `listen()` 获取内核分配的临时 TCP 端口。当收到局域网 UDP `24024` 发现请求时，`DiscoveryChannel::Process`（`0xf885c`）经 `BaseChannel::GetPort`（`0xfa72c`）检测到配置端口为 `0` 后，调用 `AkSocket::GetPort`（`0xf9544` → `getsockname()`）读取实际绑定的临时端口并写入应答包。因此局域网内的 Wwise Authoring 可直接发现并连接运行中的游戏客户端，属随包发布的调试暴露面。
* 此外，`_ZN2AK4Comm*` 系列符号以 default 可见性导出，进程内代码可直接通过 `dlsym` 启停通信模块。

### 插件注册表与动态插件加载

`.init_array` 中 19 个构造函数向 `g_pAKPluginList`（`0x4311b8`）注册 **21 个**内建静态插件（`company = 0`，Audiokinetic；节点大小 `0x70`，含 `next`/`type`/`company`/`pluginID`/`create`/`createParam`），符号名均经官方 `Debug` 库核实：

| 类型         | 已注册插件 ID → 符号 / 名称                                                                                                                               |
|--------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------|
| Codec (`1`)  | `4` = Vorbis（`AkVorbisDecoderRegistration`）；`19` = Ogg Opus（`AkOggOpusDecoderRegistration`）；`20` = WEM Opus（`AkWemOpusDecoderRegistration`）        |
| Source (`2`) | `100` = Sine；`101` = Silence；`102` = Tone Generator；`200` = Audio Input                                                                                |
| Effect (`3`) | `105` = Parametric EQ、`106` = Delay、`108` = Compressor、`109` = Expander、`110` = Peak Limiter、`115` = Matrix Reverb、`118` = RoomVerb、`125` = Flanger、`129` = Meter、`138` = Harmonizer、`139` = Gain、`171` = Reflect |
| Sink (`7`)   | `174` = Default Sink（`DefaultSinkRegistration`）；`181` = Dummy / No Output Sink（`DummySinkRegistration`）                                              |

* **游戏资源实测**：扫描全量 1,040 个 `.bnk` 的 `HIRC` 块，全部 41,187 个 Sound 对象均使用内建 Codec `4`（Vorbis）；效果器仅引用 5 种内建 Effect（`105` ×1、`108` ×1、`110` ×1、`118` ×3、`139` ×1），**未引用任何外部动态插件**。
* **动态插件接口**：`CSharp_RegisterPluginDLL`（`0x610a0` → `0x1ec7cc`）支持在未传路径时通过 JNI 取 `nativeLibraryDir` 拼接 `lib<name>.so`，再 `dlopen(..., RTLD_NOW)` 并查找 `g_pAKPluginList` 完成注册（找不到符号返回 `7`，`dlopen` 失败返回 `66`）。本作 APK 未打包任何独立 Wwise DSP 插件库。

### 运行时基础组件（内存、I/O 与日志）

* **内存分配**：内置 `rpmalloc`（导出 `ak_rpmalloc*` / `ak_rpaligned_*`），含空闲链表完整性校验函数 `ak_rpmalloc_thread_verify_integrity`（`0xe7eb0`）。
* **音频流 I/O**：结合 `AAssetManager` 与内置 `libzip` 读取 APK/OBB 内嵌音频资源，并支持通过标准 POSIX I/O 加载持久化目录下载的 `.bnk`。
* **日志与监控**：原生调试日志固定通过 `__android_log_print(4, "AKDEBUG", ...)` 输出；托管侧 `SoundManager.Initialize()` 虽以 `ErrorLevel_All` 注册了 `AkCallbackManager.SetMonitoringCallback`，但回调 `SoundManager.MonitoringCallback`（RVA `0x2EE60A8`）为空实现。

## 引用

* [SoundManager.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/SoundModule/SoundManager.cs)：`Initialize()` 加载 `WwiseInitializer/WwiseGlobal` 并注册空的 `MonitoringCallback`；`LoadBank()`/`LoadBankAsync()`/`UnloadBank()` 转调 `AkBankManager`。
* [Launcher.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Launcher.cs)：退出时调用 `AkSoundEngine.Term()`。
* [EditorEnviroment.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/EditorEnviroment.cs)：编辑器环境下为对象补充 `AkInitializer`。
* [WwiseStubs.cs](../../com.klab.lapis-1.5.0/Scripts/Stubs/WwiseStubs.cs)：`AkInitializer`、`AkSoundEngine`、`AkCallbackManager` 等托管层桩声明。
* `assets/asset-latest/AssetBundles/assets/products/resources/wwiseinitializer.bdl`：`AkInitializer` 预制体与 `AkWwiseInitializationSettings` 多平台配置。
* [Wwise-SoundBank.md](../assets/Wwise-SoundBank.md)：`SoundBanks/` 目录 1,040 个 `.bnk` 的来源、事件名哈希与结构说明。
* [APK.md](APK.md)、[libklabniceway.so.md](libklabniceway.so.md)：原生库总览与外壳校验范围。

## 待探究

* [ ] 真机环境下确认 `AK::Comm` 监听的 UDP `24024` 与临时 TCP 端口在局域网内的实际连通性（是否受设备侧网络权限或防火墙策略限制）。
