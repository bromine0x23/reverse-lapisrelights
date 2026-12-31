# libunity.so

## 概要

| 项     | 值                                                                                                                                                                                                                    |
|--------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 功能   | Unity 中国特供版 `2019.4.26f1c1` 引擎核心原生运行时，提供渲染、资源加载（含内置 UnityCN AssetBundle AES-128-CTR 解密框架）、网络（`libcurl` + `mbedTLS`）与 JNI 桥接，并动态装载 `libil2cpp.so`                       |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                                                                                                                            |
| 工具链 | Android NDK `r19`（build `5232133`）、`Android clang 8.0.2`（`5058415`，另含静态链入第三方库的 `clang 5.0.300080` 与 `GCC 4.9.x`）；arm64：minSdk `21`（BFD `ld`），armv7：minSdk `19`（`gold 1.12`，Thumb-2 + NEON） |
| 依赖   | `libmain.so`、`libandroid.so`、`liblog.so`、`libz.so`、`libEGL.so`、`libm.so`、`libdl.so`、`libc.so`（arm64 导入 341 项，armv7 导入 383 项，其中 armv7 依赖 `libmain.so` 提供的 10 个 ARM EHABI 异常展开符号）        |
| 使用   | 由 [libmain.so](libmain.so.md) 的 `NativeLoader.load` 通过 `dlopen(..., RTLD_LAZY)` 装载并调用 `JNI_OnLoad`，卸载时由 `NativeLoader.unload` 调用 `JNI_OnUnload` 后 `dlclose`                                          |

## 文件

| 版本            | ABI           | 大小     | GNU Build ID                               | `.gnu_debuglink`（CRC32）         | SHA-256                                                            |
|-----------------|---------------|----------|--------------------------------------------|-----------------------------------|--------------------------------------------------------------------|
| `1.0.3`–`1.2.0` | `arm64-v8a`   | 17905384 | `d4bcc150756a201ecba700d602ff43988ea630e3` | `libunity.sym.so`（`0xa1f9fafd`） | `517EFAAA1710F256D55DE5E2F52F83D0EA29FABEC2917AA0AB990DCDCF1004AE` |
| `1.3.0`–`1.5.0` | `arm64-v8a`   | 17913576 | `e2a0f051b8261dcad283a3185f56a85abe3ca71b` | `libunity.sym.so`（`0x5f017600`） | `D0DF6DDD4BD8E2F37EAB847BC7C050D73C76976B84AFC59B5F0887AE9F9EB0C7` |
| `1.0.3`–`1.2.0` | `armeabi-v7a` | 13530112 | `a8c4d5dc2ac149880abc5ec3d2c42755221705bf` | `libunity.sym.so`（`0xaf286396`） | `590FE95069C3ABBD710EB2298A120D98A1C68213BFB9E437F0D314432AB2F1E6` |
| `1.3.0`–`1.5.0` | `armeabi-v7a` | 13530112 | `2d5d54f02557904cd612d17ed5f5056817067233` | `libunity.sym.so`（`0xef88df05`） | `218457BAE227CFAF21A41816424174C710D2A9E9E2F2EB5A23A99162840FC1E4` |

* 全 7 个版本的 `.note.unity` 均为 `"2019.4.26f1c1_d102cc46c633"`（type `1`）与 `0x00000001`（type `3`），均属官方 Unity 中国特供版预编译静态库按项目裁剪后链接的未魔改引擎库。
* **`1.2.0` → `1.3.0` 变更原因**：`1.3.0` 接入 Backtrace 崩溃上报 SDK，引入继承自 `CertificateHandler` 的 `BacktraceSelfSSLCertificateHandler`，触发 Unity Engine Code Stripping 在重新链接
  `libunity.so` 时保留了 `CertificateHandler` 原生桥接类（`sub_6e7b54`–`sub_6e7e68`、虚表 `.data.rel.ro:0x10e6898`）及配套 `ScriptingThread` 附着守卫（`sub_35f274`/`sub_35f394`），导致
  `arm64-v8a` `.text` 增加 `0x2650`（+15 个函数、总文件页对齐后 +8192 B），`armeabi-v7a` `.text` 增加 `0x460`（+8 个函数，未跨页对齐边界故文件总大小不变）。除特别注明外，下文地址均为
  `1.5.0` `arm64-v8a` 的 RVA。

### 文件结构

以 `1.5.0` `arm64-v8a`（17,913,576 字节 = `0x11155e8`）为例：

| 节                            | 虚拟地址    | 文件偏移    | 大小       | 说明                                                                    |
|-------------------------------|-------------|-------------|------------|-------------------------------------------------------------------------|
| `.note.gnu.build-id`          | `0x200`     | `0x200`     | `0x24`     | GNU Build ID                                                            |
| `.dynsym` / `.dynstr`         | `0xbc8`     | `0xbc8`     | `0x3007`   | 349 项动态符号（6 导出 + 341 导入）与字符串表                           |
| `.rela.dyn` / `.rela.plt`     | `0x3f28`    | `0x3f28`    | `0xac848`  | 动态重定位表（相对重定位 + PLT 外部调用重定位）                         |
| `.plt`                        | `0xb0770`   | `0xb0770`   | `0x1570`   | 外部导入函数跳板                                                        |
| `.text`                       | `0xb1ce0`   | `0xb1ce0`   | `0xcba418` | Unity 引擎主体（含 50,155 个 FDE 函数）、`libcurl`、`mbedTLS`、`Swappy` |
| `.rodata`                     | `0xd6c100`  | `0xd6c100`  | `0x173d7d` | 引擎只读数据、icall 名称、AES/SHA/Blowfish 常量表与跳转表               |
| `.eh_frame_hdr` / `.eh_frame` | `0xedfe80`  | `0xedfe80`  | `0x1d252c` | C++ 异常展开表                                                          |
| `.note.android.ident`         | `0x10b7384` | `0x10b7384` | `0x98`     | API `21`、NDK `r19`、build `5232133`                                    |
| `.init_array`                 | `0x10c78b8` | `0x10b78b8` | `0xcf8`    | 415 项常规 C++ 全局对象构造函数（无自解密/反调试构造器）                |
| `.fini_array`                 | `0x10c85b0` | `0x10b85b0` | `0x10`     | 常规 CRT 析构桩                                                         |
| `.data.rel.ro`                | `0x10c85c0` | `0x10b85c0` | `0x40458`  | 虚表与只读重定位对象（含 `CertificateHandler` 虚表 `0x10e6898`）        |
| `.dynamic`                    | `0x1108a18` | `0x10f8a18` | `0x240`    | `SONAME = libunity.so`，8 项 `DT_NEEDED`                                |
| `.got` / `.got.plt`           | `0x1108c58` | `0x10f8c58` | `0x2e50`   | 全局偏移表                                                              |
| `.data`                       | `0x110bab0` | `0x10fbab0` | `0x191e8`  | 静态数据与 8 组 `JNINativeMethod` 注册表（`0x1111ec0`–`0x1112480`）     |
| `.bss`                        | `0x1124cc0` | `0x1114c98` | `0xfe788`  | 运行时全局状态（含 AssetBundle 密钥槽、IL2CPP 函数指针表、Swappy 状态） |
| `.comment` / `.note.unity`    | —           | `0x1114c98` | `0x1cb`    | 编译器标识与 Unity 版本信息 `2019.4.26f1c1_d102cc46c633`                |
| `.gnu_debuglink`              | —           | `0x1114e63` | `0x14`     | `"libunity.sym.so"`（未随包提供）                                       |

* **`armeabi-v7a` 对照**（13,530,112 字节 = `0xce7400`，EABI5 硬浮点 Thumb-2 + NEON）：`.text` `0x3e020`（`0xaba176`）、`.ARM.exidx` `0xaf8198`（`0x48f10`）、`.rodata` `0xb410b0`（
  `0x160fe0`）、`.data.rel.ro` `0xcaff70`（`0x218e0`）、`.init_array` `0xcd1850`（`0x67c`，同样为 415 项）、`.data` `0xcd2000`（`0x14550`）、`.bss` `0xce7c40`（`0xb1220`），另含
  `.note.gnu.gold-version`（`gold 1.12`）。

## 导出

双 ABI 的 `.dynsym` 均仅导出 6 个符号（版本标签均绑定为 `libunity`）：

| arm64      | armv7      | 符号                       | 签名                                                                          | 功能                                                                               |
|------------|------------|----------------------------|-------------------------------------------------------------------------------|------------------------------------------------------------------------------------|
| `0x3e06a4` | `0x28ed51` | `JNI_OnLoad`               | `jint JNI_OnLoad(JavaVM *vm, void *reserved)`                                 | 缓存 `JavaVM *`（`0x118cc20`），向 8 个 Java 类注册 41 个 JNI 方法，返回 `0x10006` |
| `0x3e0880` | `0x28ee7d` | `JNI_OnUnload`             | `void JNI_OnUnload(JavaVM *vm, void *reserved)`                               | 注销上述 8 个 Java 类的全部原生方法并执行收尾清理（`sub_9af8b4`）                  |
| `0x1df300` | `0x11e551` | `UnitySendMessage`         | `void UnitySendMessage(const char *obj, const char *method, const char *msg)` | 向托管层 GameObject 异步投递消息                                                   |
| `0x3b896c` | `0x271d6d` | `UnitySwappy_version`      | `uint32_t UnitySwappy_version(void)`                                          | 返回 Android Game SDK Swappy 接口版本号 `0x10003`（`1.0.3`）                       |
| `0x3b8978` | `0x271d75` | `UnitySwappy_injectTracer` | `int UnitySwappy_injectTracer(void *tracer)`                                  | 向 Swappy 帧同步器（GLES / Vulkan）注入自定义追踪回调                              |
| `0x0`      | `0x0`      | `libunity`                 | —（版本定义占位对象）                                                         | GNU 符号版本定义节点 `VER_NDX=2`                                                   |

### JNI

`JNI_OnLoad`（`0x3e06a4`）依次调用 8 个注册函数，通过 `RegisterNatives` 绑定 41 个原生方法（无任何游戏定制安全/校验 JNI 接口）：

| 注册函数   | 目标 Java 类                                      | 方法数 | 主要方法（arm64 RVA）                                                                                                                                   |
|------------|---------------------------------------------------|--------|---------------------------------------------------------------------------------------------------------------------------------------------------------|
| `0x3e0730` | `com/unity3d/player/UnityPlayer`                  | 25     | `initJni`（`0x3dfb04`）、`nativeRender`（`0x3dfe18`）、`nativePause`/`nativeResume`、`nativeUnitySendMessage`（`0x3e02a4`）、输入法/事件/生命周期回调等 |
| `0x3e07a0` | `com/google/androidgamesdk/ChoreographerCallback` | 1      | `nOnChoreographer(JJ)V`（`0x8017c0`）                                                                                                                   |
| `0x3e0810` | `com/google/androidgamesdk/SwappyDisplayManager`  | 2      | `nOnRefreshRateChanged`（`0x804054`）、`nSetSupportedRefreshRates`（`0x803e78`）                                                                        |
| `0x3ddf84` | `com/unity3d/player/GoogleARCoreApi`              | 3      | `initializeARCore`（`0x3defdc`）、`pauseARCore`（`0x3df040`）、`resumeARCore`（`0x3df088`）                                                             |
| `0x3b2b10` | `com/unity3d/player/GoogleVrProxy`                | 3      | `initVrJni`（`0x3b2a44`）、`setVrVideoTransform`（`0x3b2804`）、`isQuiting`（`0x3b2a98`）                                                               |
| `0x3b2330` | `com/unity3d/player/Camera2Wrapper`               | 4      | `initCamera2Jni`（`0x3b22dc`）、`deinitCamera2Jni`、`nativeFrameReady`、`nativeSurfaceTextureReady`                                                     |
| `0x3d98f4` | `com/unity3d/player/HFPStatus`                    | 2      | `initHFPStatusJni`（`0x3d98a0`）、`deinitHFPStatusJni`（`0x3d98ec`）                                                                                    |
| `0x3dd1bc` | `com/unity3d/player/AudioVolumeHandler`           | 1      | `onAudioVolumeChanged(I)V`（`0x3dd168`）                                                                                                                |

## 加固

| 防护项            | `arm64-v8a` | `armeabi-v7a` | 说明                                                                               |
|-------------------|-------------|---------------|------------------------------------------------------------------------------------|
| NX 栈             | 启用        | 启用          | `PT_GNU_STACK` 仅 `RW`，无 `PF_X`                                                  |
| RELRO             | Partial     | Partial       | 含 `PT_GNU_RELRO`，未置 `BIND_NOW` / `DF_1_NOW`（GOT 延迟绑定仍可写）              |
| 栈保护            | 启用        | 启用          | 导入 `__stack_chk_fail`                                                            |
| FORTIFY           | 启用        | 未知/未导入   | arm64 导入 `__FD_SET_chk` 等检查符号；armv7（API 19）未见 `*_chk` 动态导入         |
| 符号裁剪          | 已 strip    | 已 strip      | 无 `.symtab`，`.gnu_debuglink` 指向未分发的 `libunity.sym.so`                      |
| BTI / PAC         | 未启用      | 不适用        | 无 AArch64 GNU property note                                                       |
| `RPATH`/`RUNPATH` | 无          | 无            | 均未声明                                                                           |
| KLab 加壳/混淆    | **无**      | **无**        | 无 `.kcniceway`/`.kclapisniceway` 自解密段、无 `e_entry` 劫持、无 O-LLVM、无反调试 |

* **外部完整性监控边界**：`libunity.so` **不在**游戏任何安全看门狗的校验名单内——[libklabniceway.so](libklabniceway.so.md) 的 4 库 ELF 可执行节校验仅覆盖 `libil2cpp.so`、`libc.so`、
  `libart.so`、`libklbsqlite3.so`；[libassistant1.so](libassistant1.so.md)/[libassistant2.so](libassistant2.so.md) 仅互锁监控 `libklabniceway.so`
  与彼此；[libjackpot-core.so](libjackpot-core.so.md) 的登录摘要仅对 `libjackpot-core.so ^ libil2cpp.so` 与 `Assembly-CSharp.dll` 取哈希。

## 功能点

本库作为未修改的 Unity `2019.4.26f1c1` 引擎主体，自身不包含 KLab 定制反作弊逻辑，但内置以下 4 类与安全机制直接相关的引擎能力与信任边界：

### Unity 中国版内置 AssetBundle 加密（`ArchiveFileDecryption`）

Unity 中国特供版（`f1c1`）在引擎层原生集成了基于 **AES-128-CTR + 半字节置换表** 的 UnityFS 归档加密机制，相关逻辑完整编译在 `libunity.so` 中：

```mermaid
flowchart LR
    A["托管/Lua: AssetBundle.SetAssetBundleDecryptKey(key)<br/>icall: UnityEngine.AssetBundle::SetAssetBundleKey"] --> B["sub_1a1424 → sub_32044c<br/>校验 len == 16，写入 .bss:0x11861b5"]
    B --> C["ArchiveStorageReader::Initialize (sub_31cf10)<br/>检测归档 flags bit 9 (0x200)"]
    C --> D["sub_31f734: AES-128-CTR (sub_3205e8 / sub_31f8dc)<br/>解密 16B 签名并核对 '#$unity3dchina!@'"]
    D --> E["AES-128-CTR 解密 16B 种子<br/>展开 16B index + 16B sub 表至 a0+0xb24"]
```

* **密钥注册（`sub_1a2510` → `sub_1a1424` → `sub_32044c`）**：
    * 注册 icall `UnityEngine.AssetBundle::SetAssetBundleKey`（`.rodata:0xd8d0d5` / armv7 `0xb5ff4a`），`sub_32044c` 按 `isEncrypt` 标志将 16 字节密钥写入 `.bss`（解密密钥
      `0x11861b5` + 有效标志 `0x11861c8`；加密密钥 `0x11861a1` + 标志 `0x11861b4`）；非空且长度不为 16 字节时报错
      `"AssetBundle %s Key length is wrong. It should be 16 bytes and now is %d"`。
* **归档校验与表展开（`sub_31cf10` → `sub_31f734`）**：
    * `ArchiveStorageReader::Initialize`（`0x31cf10`）检测归档头标志位 `((uint8_t *)a0)[0xa1] & 0x02`（即 `flags & 0x200`）。若已加密但 `sub_3205a4(0)` 返回空，报错
      `"The archive file is protected, but not key is provided"`。
    * `sub_31f734` 使用内置 `tiny-AES-c` 实现（AES S-box 位于 `.rodata:0xdb9d60`，密钥扩展 `sub_3205e8`，128 位大端计数器 CTR 加解密 `sub_31f8dc`）：
        1. 用 16 字节密钥与归档头携带的 16 字节 IV 解密 16 字节签名块，逐字节比对固定魔数 `"#$unity3dchina!@"`（`.rodata:0xdb9cfd` / armv7 `0xc56505`），失败则报错
           `"Try to decrypt a protected archive, but failed."`。
        2. 再用同一密钥解密 16 字节置换种子（`a3`），将高/低半字节展开为 `index[16]` 与 `sub[16]` 两张查找表，写入上下文 `a0 + 0xb24` 供后续块级解密使用。
* **游戏实际启用状态**：尽管 `libunity.so` 完整包含该引擎机制，且 `libil2cpp.so` 中存在托管包装 `AssetBundle.SetAssetBundleDecryptKey` 与 tolua 自动生成的导出包装
  `UnityEngine_AssetBundleWrap.SetAssetBundleDecryptKey`（`libil2cpp.so` RVA `0x140F404`），但核查 C# 还原代码以及全量扫描 1,104 份解密 Lua 字节码与反编译脚本（
  `assets/lua/luajit64-{decrypted,decompile}`，对 `SetAssetBundleDecryptKey` / `AssetBundleDecrypt` / `DecryptKey` 均为 **0 命中**）证实：C# 与 Lua 两侧均**未启用** UnityCN 加密（tolua
  包装仅为自动导出产物），游戏实际全部采用基于 `AssetBundleStream` + [libLapis.so](libLapis.so.md)（`_Lapis_Decrypt`）的自定义流式异或加密方案。

### TLS/HTTPS 与自定义证书校验（`libcurl` + `mbedTLS` + `CertificateHandler`）

* **静态密码与传输库**：`libunity.so` 静态链入 `libcurl/7.52.0-DEV`（UA：`UnityPlayer/2019.4.26f1c1 (UnityWebRequest/1.0, libcurl/7.52.0-DEV)`）与 `mbedTLS`（含 MD5/SHA-1 `0xe1f0a0`
  、SHA-256 `0xe1f13c`、SHA-512 `0xe1f240`、Blowfish `0xe62bac`/`sub_9a727c`、DHM/ECDH 及 X.509 解析），支撑 `UnityWebRequest` 的 HTTPS 通信。
* **自定义证书校验桥接（`1.3.0+` 新增保留）**：
    * `sub_833954` 缓存托管方法 `UnityEngine.Networking.CertificateHandler::ValidateCertificateNative` 至 `dat_11bff58[0]`。
    * `1.3.0` 起保留的原生类 `CertificateHandler`（构造 `sub_6e7b54`、析构 `sub_6e7e34`/`sub_6e7e44`、虚表 `.data.rel.ro:0x10e6898`）在 TLS 握手回调 `sub_6e7c20` 中：先经 `sub_35f274`
      将当前工作线程临时附着至脚本运行时，拷贝证书 DER 字节至托管 `byte[]`，再调用 `ValidateCertificateNative` 返回校验布尔值，最后由 `sub_35f394` 解绑线程。
    * **安全影响**：反编译 `libil2cpp.so` 中 `1.3.0+` 引入的唯一自定义实现 `Backtrace.Unity.Model.BacktraceSelfSSLCertificateHandler.ValidateCertificate`（RVA `0x1A25F10`）证实其函数体直接
      `return 1`（无条件接受任意服务端证书），仅用于 Backtrace 崩溃上报通道绕过自签名证书校验；游戏主业务网络请求未通过 `CertificateHandler` 实现 SSL Pinning。

### 动态装载 `libil2cpp.so` 与原生插件的信任边界

* **`libil2cpp.so` 装载链路**：`UnityMain` 初始化函数（`0x3ca8ac` / armv7 `0x27ece8`）拼装 `<nativeLibraryDir>/libil2cpp.so` 并调用 `LoadIl2Cpp`（`0x35a46c` / armv7 `0x22fd40`），以
  `dlopen(..., RTLD_NOW)` 装载并逐一 `dlsym` 绑定全部 229 个 `il2cpp_*` 导出（缓存于 `.bss:0x1188a50` 起、句柄存 `.bss:0x1189140`），详见 [libil2cpp.so.md](libil2cpp.so.md)。
* **无完整性校验**：`libunity.so` 在装载 `libil2cpp.so` 以及通过 `UnityPluginLoad` / `UnityPluginUnload`（`.rodata:0xdb365f`）装载原生插件时，均**不校验**目标 `.so` 的签名、哈希或来源路径；对
  `libil2cpp.so` 的完整性保护完全交由外部的 [libklabniceway.so](libklabniceway.so.md) 与 [libjackpot-core.so](libjackpot-core.so.md) 承担。

### `TracerPid:` 与 `/proc/self/maps` 的非反调试用途（防误判）

静态扫描 `libunity.so` `.rodata` 可检出 `"TracerPid:"`（`0xe3463a` / armv7 `0xbde8cc`）与 `"/proc/self/maps"`（`0xe493c8`），经反编译与交叉引用核实，两者均**不是**反调试或反 Frida 机制：

* **`sub_805afc`（`IsDebuggerAttached`）**：打开 `/proc/self/status` 解析 `"TracerPid:"` 后首个非空白字符是否为 `'1'`–`'9'`，并按 `clock_gettime(CLOCK_MONOTONIC)` 节流缓存至
  `dat_11ae458`。全库**唯一调用方**为 `sub_1cd73c`（`AssertMainThread`）：

```c
// arm64 0x1cd73c（简化还原）
void AssertMainThread(const char *funcName) {
    if (!IsMainThread()) {
        LogError("Function %s may only be called from main thread!", funcName);
        if (IsDebuggerAttached()) {           // sub_805afc: 读取 /proc/self/status → TracerPid
            LogRaw("DbgBreak: ");
            raise(SIGTRAP);                   // 5：仅在已附加调试器时触发断点便于开发排查
        }
    }
}
```

* **`sub_86cb00`（`"/proc/self/maps"`）**：仅构造短字符串对象 `"/proc/self/maps"` 供引擎内部内存/诊断例程使用，未包含 `"frida"`、`"xposed"`、`"magisk"` 等任何注入特征串或模块扫描逻辑。

## 引用

* [libmain.so.md](libmain.so.md)：`NativeLoader.load/unload` 装载/卸载 `libunity.so` 的完整时序，以及 armv7 下向 `libunity.so` 提供 10 个 ARM EHABI 异常展开符号的依赖关系。
* [libil2cpp.so.md](libil2cpp.so.md)、[libUnityPlugin.so.md](libUnityPlugin.so.md)：`libunity.so` 在 `UnityMain` 中动态装载 `libil2cpp.so`（`LoadIl2Cpp`）并进一步触发 `game.dat`
  解密的完整启动链。
* [libLapis.so.md](libLapis.so.md)、[Unity-AssetBundle.md](../assets/Unity-AssetBundle.md)：游戏实际采用的 AssetBundle 流式解密方案（替代了 `libunity.so` 内置的 UnityCN 加密）。
* [libklabniceway.so.md](libklabniceway.so.md)、[libassistant1.so.md](libassistant1.so.md)、[libassistant2.so.md](libassistant2.so.md)、[libjackpot-core.so.md](libjackpot-core.so.md)
  ：游戏原生安全防护体系与完整性校验目标边界（确认 `libunity.so` 不在监控列表内）。
* [APK.md](APK.md)、`com.klab.lapis-1.5.0/data/TargetApk.zip`、`com.klab.lapis-1.5.0/output/Il2CppDumper-v6.7.46/dump.cs`：原生库清单、`UnityPlayer` JNI 调用方，以及
  `BacktraceSelfSSLCertificateHandler` / `UnityEngine_AssetBundleWrap.SetAssetBundleDecryptKey` 托管定义对照。

## 待探究

* [ ] `libunity.so` 内部崩溃信号处理器（若由 `libbacktrace-native.so` 接管前存在默认注册）与 `libbacktrace-native.so` 的协作顺序尚未展开分析。
