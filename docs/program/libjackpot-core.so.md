# libjackpot-core.so

## 概要

| 项     | 值                                                                                                                      |
|--------|-------------------------------------------------------------------------------------------------------------------------|
| 功能   | KLab Jackpot SDK 原生安全组件：提供 Root（`su`）检测、调试器（`TracerPid`）检测，以及生成登录完整性校验串（资产状态日志） |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                              |
| 工具链 | NDK `r13`（`Android clang 3.8.256229` + `GCC 4.9.x 20150123`），静态链接 `stlport_static`（STLport + GAbi++）；arm64：BFD `ld`，armv7：`gold 1.11`（Thumb-2） |
| 依赖   | `libandroid.so`、`libstdc++.so`、`libm.so`、`libc.so`、`libdl.so`（仅实际导入 `libc.so` 与 `libdl.so` 符号）            |
| 使用   | Java `JackpotActivityCallback.<clinit>` 调 `System.loadLibrary("jackpot-core")`；托管层 `Jackpot.AndroidPlatform` 经 P/Invoke 调用 |

## 文件

| 版本            | ABI           | 大小   | SHA-256                                                            |
|-----------------|---------------|--------|--------------------------------------------------------------------|
| `1.0.3`–`1.5.0` | `arm64-v8a`   | 501880 | `8217D75C6B2F87CC4906EA3DC52E4DDE8204D2C2312BE2D7038FE270F4832915` |
| `1.0.3`–`1.5.0` | `armeabi-v7a` | 300752 | `7126A55D67B2814A72C60CDAAB510072052F1A1CA5B683EB1A0071D4C294E19A` |

`1.0.3`–`1.5.0` 全版本、双 ABI 逐字节一致，未随游戏版本重编译。除特别注明外，下文地址均为 `1.5.0 arm64-v8a` 的 ELF 虚拟地址。

### 文件结构

以 `1.5.0 arm64-v8a`（501,880 字节 = `0x7a878`，Build ID `76169bcbe3f1dfdea5e130e6044bee90f5a068a0`）为例：

| 节                 | 虚拟地址  | 文件偏移  | 大小      | 说明                                                            |
|--------------------|-----------|-----------|-----------|-----------------------------------------------------------------|
| `.dynsym`          | `0x1940`  | `0x1940`  | `0x5ad8`  | 969 项动态符号（102 项导入，余下多为静态链入的 STLport/GAbi++） |
| `.plt`             | `0x16d10` | `0x16d10` | `0x650`   | 外部导入函数跳板                                                |
| `.text`            | `0x17360` | `0x17360` | `0x46310` | 业务与哈希代码（`0x17360`–`0x22e60`）+ 静态 STLport/GAbi++/libgcc |
| `.rodata`          | `0x5d670` | `0x5d670` | `0x4328`  | 哈希常量与测试向量、Base64 表、RTTI 名称与 C++ locale 数据      |
| `.eh_frame_hdr`    | `0x61998` | `0x61998` | `0x2714`  | 异常帧索引（后接 `.eh_frame` `0xb2f0`、`.gcc_except_table` `0x67c4`） |
| `.init_array`      | `0x864f0` | `0x764f0` | `0x20`    | 3 个构造器：GAbi++ TLS（`0x173a8`）、`ios_base::Init`（`0x1742c`）、locale 锁（`0x17468`） |
| `.fini_array`      | `0x86510` | `0x76510` | `0x10`    | `__cxa_finalize` 桩（`0x1739c`）                                |
| `.data.rel.ro`     | `0x86520` | `0x76520` | `0x3240`  | 摘要包装类与 STLport iostream/locale 虚表及 `type_info`         |
| `.data`            | `0x8a000` | `0x7a000` | `0x130`   | `__dso_handle` 与运行库静态数据                                 |
| `.bss`             | `0x8a130` | `0x7a130` | `0xd78`   | `JavaVM *`（`0x8a130`）、混淆状态字（`0x8a138`–`0x8a14b`）与运行库全局区 |

* **体积构成**：自有业务与密码学代码仅约 48 KB（arm64 `0x17360`–`0x22e60`），因以 `APP_STL := stlport_static` 静态链入完整 C++ `iostream`/`locale` 与 GAbi++ 异常运行时，并未使用版本脚本隐藏符号，致使文件体积扩大至 ~500 KB 且 `.dynsym` 暴露逾 800 个 `_ZNSt*`/`__cxa_*` 符号。
* **`armeabi-v7a` 对照**（300,752 字节 = `0x496d0`，Build ID `e3613445f332d4318e4728b8a66dee162c251ed2`）：`e_entry = 0x0`，含 `gold` 生成的 `.interp`；`.plt` `0xf6fc`（`0x4f4`）、`.text` `0xfbf0`（`0x2a9b8`，业务代码 `0xfbf0`–`0x14c00` 为 Thumb-2）、`.rodata` `0x432f0`（`0x3d60`，`0x43ca8` 之后亦集中存放本库的 XOR 编码常量串）、`.init_array` `0x49b5c`（`0xfc01`、`0xfc71`、`0xfca1`）、`.bss` `0x4a098`（`0x64c`）。

## 导出

除静态链入的 STLport、GAbi++ 与 `libgcc` 符号外，业务导出共 6 个（armv7 地址保留 Thumb 最低位标志）：

| arm64     | armv7     | 符号                                                              | 签名                                                                         | 功能                                                   |
|-----------|-----------|-------------------------------------------------------------------|------------------------------------------------------------------------------|--------------------------------------------------------|
| `0x17fdc` | `0x1048b` | `Java_com_klab_jackpot_JackpotActivityCallback_isSuBinaryPresent` | `jboolean isSuBinaryPresent(JNIEnv *env, jclass clazz)`                      | 4 字节尾调用 `0x179a8` / `0xff71`，检测常见 Root 文件  |
| `0x17fe0` | `0x10491` | `JNI_OnLoad`                                                      | `jint JNI_OnLoad(JavaVM *vm, void *reserved)`                                | 缓存 `JavaVM *`、初始化随机校验状态，返回 `JNI_VERSION_1_6` |
| `0x22160` | `0x145b5` | `_KJACore_AssetStateLogAvailable`                                 | `bool _KJACore_AssetStateLogAvailable(void)`                                 | 4 字节尾调用 `0x179a8` / `0xff71`，**实际为 Root 检测** |
| `0x22164` | `0x145b9` | `_KJACore_AssetStateLogSubscribe`                                 | `void _KJACore_AssetStateLogSubscribe(bool *out, bool *err)`                 | 4 字节尾调用 `0x17714` / `0xfe09`，**实际为调试器检测** |
| `0x22168` | `0x145bd` | `_KJACore_AssetStateLogGenerate`                                  | `void _KJACore_AssetStateLogGenerate(char *buf, int bufsize, const char *seed)` | 生成 V1 资产状态日志（面向 Mono 构建，本作未调用）     |
| `0x22364` | `0x14629` | `_KJACore_AssetStateLogGenerateV2`                                | `void _KJACore_AssetStateLogGenerateV2(char *buf, int bufsize, const char *seed)` | 生成 V2 资产状态日志（登录协议 `P1001_Request` 实际使用） |

### JNI

`JNI_OnLoad` 不调用 `RegisterNatives`，Java `native` 方法按标准 JNI 符号名绑定：

| arm64     | armv7     | 方法                                           | 说明                                                             |
|-----------|-----------|------------------------------------------------|------------------------------------------------------------------|
| `0x17fdc` | `0x1048b` | `private static native boolean isSuBinaryPresent()` | 声明于 `com.klab.jackpot.JackpotActivityCallback`，检测 13 处 `su`/Root 管理应用路径 |

此外，原生代码在生成资产状态日志时经 `(*vm)->AttachCurrentThread`（`0x174f0` / `0xfd15`）取得 `JNIEnv *`，反向反射调用 `com.klab.jackpot.SignGenerator` 与 `com.klab.jackpot.AssetsDigestGenerator`。

## 加固

本库无自解密壳、无 `.kcniceway` 段，亦未使用 O-LLVM 控制流混淆（`e_entry = 0x17360` 直接指向 `.text` 首字节，`.init_array` 仅为 C++ 运行库构造器），自身抗分析手段以轻量级数据混淆为主：

* **敏感字符串单字节 XOR 与用后擦除**：路径、类名、JNI 签名及回退占位串在 arm64 中多以栈上立即数拼装、在 armv7 中自 `.rodata` 拷入栈缓冲，调用 `sub_17580(key, str)`（armv7 `0xfd5f`）原地异或解码（以密文字节等于 `key` 作为 `\0` 终止），函数返回前均以 `memset` 清零栈与堆缓冲：

  | XOR 密钥 | 解码明文                                                                                             |
  |----------|------------------------------------------------------------------------------------------------------|
  | `0x63`   | `"http://bit.ly/1C5G30u"`、9 条 Root 目录、`"Superuser"`、`"SuperSU"`、`"/su"`、`"/system/app/"`、`".apk"` |
  | `0x35`   | `"/proc/%d/status"`、`"TracerPid"`                                                                   |
  | `0x5b`   | `"com/klab/jackpot/SignGenerator"`、`"com/klab/jackpot/AssetsDigestGenerator"` 及 `open`/`available`/`get`/`close` 方法名与签名 |
  | `0x2f`   | `"asmcsharpdlldigestwasnotavailable"`、`"signaturedigestwasnotavailable"`                            |
  | `0x42`   | `"bin/Data/Managed/Assembly-CSharp.dll"`、`"/proc/self/maps"`、`"libil2cpp.so"`                      |

* **随机状态字异或掩码**：以 `srand48(time(NULL))` 生成两个不相等的随机整数并分别以 `0x26`、`0x4d` 异或存入 `.bss`，同时将常数 `0` 以 `0x72` 异或存放（见下文），防范直接清零 `.bss` 标志位或将异或辅助函数 `sub_175b8` 补丁为固定返回值。
* **导出符号伪装**：将 Root 检测与调试器检测分别命名为 `_KJACore_AssetStateLogAvailable` 与 `_KJACore_AssetStateLogSubscribe`，与日志生成接口混编。
* **常规 ELF 防护**：Full RELRO（`PT_GNU_RELRO` + `BIND_NOW`/`DF_1_NOW`，armv7 另带 `DF_SYMBOLIC`）、NX 栈、栈保护（`__stack_chk_fail`）、已 strip `.symtab`；因在启动期早于 Unity 加载或按需访问，不在 `libklabniceway.so` 的 4 库 ELF 校验名单内。

## 功能点

### 加载与初始化

```c
// arm64: 0x17fe0 -> 0x17fc4 | armv7: 0x10491 -> 0x1047d
jint JNI_OnLoad(JavaVM *vm, void *reserved) {
    g_jvm = vm;                                     // .bss: 0x8a130 (armv7: 0x4a098)
    if (!g_canary_inited) {                         // .bss: 0x8a138 (armv7: 0x4a0a0)
        srand48(time(NULL));
        int v1 = lrand48() % 900 + 100;             // [100, 999]
        int v2;
        do {
            v2 = lrand48() % 900 + 100;             // [100, 999] 且 v1 != v2
        } while (v1 == v2);
        g_token_a  = xor_u32(0x26, v1);             // 0x8a13c: 0x26 ^ v1
        g_token_b0 = xor_u32(0x26, v2);             // 0x8a140: 0x26 ^ v2（后续未再读取）
        g_token_b  = xor_u32(0x4d, xor_u32(0x26, g_token_b0)); // 0x8a144: 0x4d ^ v2
        g_zero_enc = xor_u32(0x72, 0);              // 0x8a148: 0x72
        g_canary_inited = 1;
    }
    return JNI_VERSION_1_6;                         // 0x10006
}
```

### Root 检测（`0x179a8` / `0xff71`）

`Java_com_klab_jackpot_JackpotActivityCallback_isSuBinaryPresent` 与 `_KJACore_AssetStateLogAvailable` 均直接尾调用本函数。栈上构造 `char paths[10][22]`（`0xdc` 字节，XOR `0x63`）全部解码后，**跳过下标 `0`**（该槽位存放参考短链 `"http://bit.ly/1C5G30u"`），仅对下标 `1..9` 拼接 `"/su"`，再组合 `"/system/app/"` 下的 4 个管理应用路径，逐一调用 `stat(path, &st) == 0`（`0x1755c` / `0xfd49`），任一存在即返回 `1`：

| 类别                   | 检测目标路径                                                                                                   |
|------------------------|----------------------------------------------------------------------------------------------------------------|
| `paths[1..9]` + `"/su"`（9 项） | `/data/local/su`、`/data/local/bin/su`、`/data/local/xbin/su`、`/sbin/su`、`/system/bin/su`、`/system/sd/xbin/su`、`/system/xbin/su`、`/system/bin/failsafe/su`、`/vendor/bin/su` |
| 管理应用 APK（4 项）   | `/system/app/Superuser.apk`、`/system/app/Superuser/Superuser.apk`、`/system/app/SuperSU.apk`、`/system/app/SuperSU/SuperSU.apk` |

* **Java 层触发链路**：主 Activity `FirebaseMessagingActivity` 继承 `JackpotActivity`，其默认回调列表包含 `JackpotActivityCallback`。每次 `onResume()` 时若 `ApplicationInfo.FLAG_DEBUGGABLE` 未置位（正式包恒执行），即调用 `finishIfInappropriateEnvironmentSuspected()`：依次检查 `Debug.isDebuggerConnected()`、`Build.PRODUCT` 是否为 `"google_sdk"`/`"sdk"`，以及 `isSuBinaryPresent()`；任一命中则暂停 `UnityPlayer`、将 Activity 视图替换为全黑 `FrameLayout`、弹出 `R.string.bootup_stopped` 提示 10 秒，并通过 `Handler.postDelayed` 在 10 秒后调用 `Activity.finish()` 退出。
* **托管层状态**：`Jackpot.AndroidPlatform.IsRooted()` 封装了 `_KJACore_AssetStateLogAvailable` 并经 `Jackpot_PlatformWrap.IsRooted` 导出到 tolua，但全量 C# 与 Lua 业务逻辑中均未调用该托管接口。

### 调试器检测（`0x17714` / `0xfe09`）

`_KJACore_AssetStateLogSubscribe(bool *traced, bool *err)` 尾调用本函数：

```c
void check_debugger(bool *traced, bool *err) {
    // 正常初始化后 (0x4d ^ g_token_b) == v2 != v1 == (0x26 ^ g_token_a)；
    // 若 xor_u32 被 Hook 为固定返回值，或两状态槽被覆写为同一值，直接判定被调试
    if (xor_u32(0x4d, g_token_b) == xor_u32(0x26, g_token_a)) {
        *traced = true;
        *err = false;
        return;
    }

    char path[1024];
    sprintf(path, "/proc/%d/status", getpid());     // 格式串 XOR 0x35
    FILE *fp = fopen(path, "r");
    memset(path, 0, sizeof(path));
    *traced = false;
    if (!fp) {
        *err = true;
        return;
    }

    *err = false;
    char line[1024];
    while (fgets(line, sizeof(line), fp)) {
        if (strncmp(line, "TracerPid", 9) == 0) {   // 特征串 XOR 0x35
            if (atoi(line + 10) != (int)xor_u32(0x72, g_zero_enc)) { // != 0
                *traced = true;
                *err = false;
            }
            break;
        }
    }
    fclose(fp);
}
```

托管侧 `AndroidPlatform.SubscribeAssetStateLog()` 在 `!err` 时返回 `traced`，供 `AndroidPlatform.IsDebuggerAttached()` 及 `Jackpot_PlatformWrap.SubscribeAssetStateLog` 调用；但 `1.5.0` 的 C# 与 Lua 代码均无实际调用方（进程级 `TracerPid` 轮询实际由外壳 `libklabniceway.so` 承担）。

### 资产状态日志（AssetStateLog）

#### 登录校验调用链

Lua 登录请求 `NetManager:StartLogin`（构造 `P1001_Request`）生成 32 字节随机数 `randomKey`：一路经内置 1024 位 RSA 公钥（OAEP）加密为 `mask` 字段，另一路生成 `binary_hash` 字段一并上送服务端：

```mermaid
flowchart TD
    L["Lua: NetManager:StartLogin<br/>randomKey = CryptographyUtil.RandomBytes(32)"] -->|"GetMakData(randomKey)"| M["P1001_Request.mask<br/>Base64(RSA-OAEP(randomKey))"]
    L -->|"OzBillingJackPot.GenerateAssetStateLog(randomKey)"| W["OzBillingJackPotWrap (0x207D1F0)<br/>→ OzBillingJackPot.GenerateAssetStateLog (0x13EBCB0)"]
    W -->|"seed = Convert.ToBase64String(randomKey) (44 chars)"| P["Jackpot.Platform.GenerateAssetStateLog (0x1E9EE7C)<br/>→ AndroidPlatform.GenerateAssetStateLog (0x17669B0)"]
    P -->|"P/Invoke &quot;jackpot-core&quot; (0x1764B7C)<br/>StringBuilder(1024)"| N["libjackpot-core.so!_KJACore_AssetStateLogGenerateV2<br/>(0x22364 → 0x1e68c)"]
    N --> H["P1001_Request.binary_hash"]
```

服务端用 RSA 私钥解出 `randomKey` 后转回同一 44 字符 Base64 `seed`，即可复现流密码还原明文摘要串。

#### V1 与 V2 对比

| 维度              | V1 `_KJACore_AssetStateLogGenerate`                      | V2 `_KJACore_AssetStateLogGenerateV2`                   |
|-------------------|----------------------------------------------------------|---------------------------------------------------------|
| 入口与核心实现    | `0x22168` → `0x1d840`（armv7：`0x145bd` → `0x12d6d`）    | `0x22364` → `0x1e68c`（armv7：`0x14629` → `0x13011`）   |
| APK 签名证书摘要  | JNI 调 `SignGenerator.get(alg)`                          | 同左                                                    |
| 代码完整性摘要    | JNI 调 `AssetsDigestGenerator` 读 `assets/bin/Data/Managed/Assembly-CSharp.dll` | 原生 `fopen` 读本库与同目录 `libil2cpp.so`，两摘要逐字节异或 |
| 摘要算法选择      | `((int)(uint8_t)seed[1..2] - '0') % 3`（负余数归入 `2`） | `(uint8_t)seed[1] % 3` 与 `(uint8_t)seed[2] % 3`        |
| 密文混淆算法      | 明文与 `seed` 按字节循环异或                             | 以 `seed[0..3]` 为种子的 64 位 `xorshift128` 流密码     |
| `1.5.0` 引用状态  | 未引用（IL2CPP 构建无 `Assembly-CSharp.dll`）            | 登录协议 `P1001_Request.binary_hash` 实际调用           |

#### 摘要来源与 `1.5.0` 基准值

1. **JNI 摘要桥**：
   * `SignGenerator`（`0x1b840` / `0x12039`）：由 `PackageManager.getPackageInfo`（API ≥ 28 用 `GET_SIGNING_CERTIFICATES` 取 `signingCertificateHistory[0]`，否则用 `GET_SIGNATURES` 取 `signatures[0]`）解析 X.509 证书 DER 编码，经 Java `MessageDigest` 计算摘要并格式化为定长小写十六进制串；失败返回空串，原生层替换为 `"signaturedigestwasnotavailable"`。
   * `AssetsDigestGenerator`（`0x1bd94` / `0x122a9`，仅 V1）：经 `AssetManager.open("bin/Data/Managed/Assembly-CSharp.dll")` 流式计算摘要；失败时原生层替换为 `"asmcsharpdlldigestwasnotavailable"`。
2. **原生双库异或摘要（V2）**：
   * `sub_1d16c`（armv7 `0x12695`）调用 `dladdr` 取自身 `dli_fname`；若非 `'/'` 开头的绝对路径，则遍历 `/proc/self/maps` 以 `strcasecmp(basename(map_path), basename(dli_fname))` 匹配出本库完整磁盘路径，再截取父目录拼接 `"/libil2cpp.so"`。APK 中 `lib/*.so` 均以 Deflate 压缩存储，安装时由系统解压至 `<nativeLibraryDir>/`，故原生 `fopen(..., "rb")` 可直接读取磁盘文件。
   * 使用内置算法分别计算两文件的原始二进制摘要（16 / 20 / 32 字节），逐字节异或后由 `sub_1d54c`（armv7 `0x12b71`，STLport `ostringstream` `hex` + `setw(2)` + `setfill('0')`）转为小写十六进制串；任一文件打开失败时回退为 `"asmcsharpdlldigestwasnotavailable"`。

算法索引 `0` / `1` / `2` 分别对应 **MD5** / **SHA-1** / **SHA-256**。`1.5.0` 官方包对应的各明文摘要值如下：

| 来源                        | `alg = 0`（MD5）                   | `alg = 1`（SHA-1）                         | `alg = 2`（SHA-256）                                               |
|-----------------------------|------------------------------------|--------------------------------------------|--------------------------------------------------------------------|
| APK 签名证书（DER 887 B）   | `685176acc28559b64544dc9450813643` | `23534c83e649fa32f59397b5a1bd168b0d1c4000` | `71bcf4fe8d2349f28aea9e204c72b1ecc1dd95a479b1ca7d0a5325236111bcaf` |
| `arm64-v8a` 本库 ⊕ `libil2cpp` | `47b58ce78f26511868973a2e84f25075` | `20c9a26e247a88ef411c02ea3ee0ae0d7079f68e` | `e7a879a15afa075dd022217a8b99e2a457ca447f2c25087c3fa1a7ebf5f621c7` |
| `armeabi-v7a` 本库 ⊕ `libil2cpp` | `a728f2804af9548d35a4a1bc6a1590bd` | `d7b8829738ac5f4060844866a5a5d8f73a36d012` | `419a60c2a889cc379be9c6099ad09b4e55c46675ab8427669282a50ee2058db1` |

#### 明文拼接与流密码算法

V1 与 V2 的两个槽位算法固定由 `seed[1]`（槽位 1）和 `seed[2]`（槽位 2）决定，`seed[0]` 的最低位决定签名摘要与代码摘要放入哪个槽位（V1 先减 `'0'`，`0x30` 为偶数故奇偶性与 `seed[0] & 1` 等价）：

```c
// V2 完整等价还原（双 ABI 输出逐字节一致）
int alg1 = (uint8_t)seed[1] % 3;                    // 槽位 1 算法：0=MD5, 1=SHA-1, 2=SHA-256
int alg2 = (uint8_t)seed[2] % 3;                    // 槽位 2 算法
std::string slot1, slot2;
if (seed[0] & 1) {
    slot1 = sign_digest_or_fallback(alg1);          // 失败 -> "signaturedigestwasnotavailable"
    slot2 = native_xor_digest_or_fallback(alg2);    // 失败 -> "asmcsharpdlldigestwasnotavailable"
} else {
    slot1 = native_xor_digest_or_fallback(alg1);
    slot2 = sign_digest_or_fallback(alg2);
}
std::string plain = slot1 + "-" + slot2;

// 64 位扩展版 Marsaglia xorshift128（预热 10 轮后逐字节取最低 8 位异或）
uint32_t s32 = (uint32_t)(uint8_t)seed[0]
             | ((uint32_t)(uint8_t)seed[1] << 8)
             | ((uint32_t)(uint8_t)seed[2] << 16)
             | ((uint32_t)(uint8_t)seed[3] << 24);
uint64_t x = s32 ^ 0x12D8AF36ULL;
uint64_t y = 0x202C9EA2ULL;
uint64_t z = 0x139DA385ULL;
uint64_t w = 0x2BD57287ULL;

auto next_u64 = [&]() -> uint64_t {
    uint64_t t = x ^ (x << 11);
    x = y; y = z; z = w;
    return w = (w ^ (w >> 19)) ^ (t ^ (t >> 8));
};
for (int i = 0; i < 10; ++i) next_u64();            // arm64 将前几轮预热展开并常量折叠为 0x2BD577FD、0x100459D572C 等

std::vector<uint8_t> cipher(plain.size());
for (size_t i = 0; i < plain.size(); ++i) {
    cipher[i] = (uint8_t)plain[i] ^ (uint8_t)next_u64();
}
std::string out = base64_encode(cipher);            // 标准字母表，'=' 填充
```

* **边界瑕疵**：
  1. V1/V2 分别直接读取 `seed[0..2]` / `seed[0..3]` 而未检查 `strlen(seed)`（登录流程固定传入 44 字节 Base64 串，不会越界）。
  2. 外层导出包装检查条件为 `if (bufsize < (int)out.size()) { buf[0] = '\0'; return; }`，随后调用 `strcpy(buf, out.c_str())`——当 `bufsize == out.size()` 时末尾 `\0` 会越界多写 1 字节；托管侧固定传入 `StringBuilder(1024)`（最长输出仅 172 字节），实际不会触发。

### 内置密码学与未引用代码

| 算法    | arm64（Init / Update / Final / Transform）          | armv7（Init / Update / Final / Transform）          | 备注                              |
|---------|-----------------------------------------------------|-----------------------------------------------------|-----------------------------------|
| MD5     | `0x19080` / `0x190bc` / `0x19548` / `0x180a8`       | `0x10be1` / `0x10c0d` / `0x10d09` / `0x10505`       | 输出 16 字节                      |
| SHA-1   | `0x21cec` / `0x21d50` / `0x21e68` / `0x216ec`       | `0x143a1` / `0x143e1` / `0x14453` / `0x141a1`       | 输出 20 字节                      |
| SHA-256 | `0x22618` / `0x22884` / `0x229f0` / `0x22650`       | `0x146f5` / `0x148e1` / `0x1497f` / `0x14735`       | H0/K 表：`0x5dcd0` / `0x442c8`    |
| SHA-384 | `0x20d64` / `0x20dc0` / `0x20dcc` / `0x206f0`       | `0x13d85` / `0x13b35` / `0x13dd1` / `0x135ed`       | H0 表：`0x5db90` / `0x44288`，未调用 |
| SHA-512 | `0x20698` / `0x20abc` / `0x20bf8` / `0x206f0`       | `0x135a9` / `0x13b35` / `0x13cc7` / `0x135ed`       | H0/K 表：`0x5d8d0` / `0x43fc8`，未调用 |
| Base64  | 内联于 `0x1d840`、`0x1e68c`                         | `0x11ed1`                                           | 字母表：`0x5d750` / `0x43d40`     |

库内另编译有一组未导出的 C++ 多态摘要自检包装类及工厂函数 `sub_22560(type)`（armv7 `0x14695`，`type = 0..4` 分别构造带 `"The quick brown fox jumps over the lazy dog"` 标准测试向量的 MD5 / SHA-1 / SHA-256 / SHA-384 / SHA-512 实例），无任何内外调用点，这解释了为何 V2 仅使用前三种摘要却仍链入了完整的 SHA-384/SHA-512 实现与测试向量。

## 引用

* [APK.md](APK.md)：主 Activity `FirebaseMessagingActivity` → `JackpotActivity` → `JackpotActivityCallback` 生命周期分发、`TargetApk.zip` 中 `com.klab.jackpot.*` 类清单及 APK 签名证书信息。
* [AndroidPlatform.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/AndroidPlatform.cs)、[Platform.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/Platform.cs)：托管侧 `_KJACore_AssetStateLog*` P/Invoke 封装（`libil2cpp.so` 中实际解析模块名为 `"jackpot-core"`，RVA `0x1764974`–`0x1764B7C`）。
* [CryptographyUtil.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Kc/Utility/CryptographyUtil.cs)：生成 32 字节随机数、`GetMakData`（RSA-1024 OAEP）及 `GetBase64String`（由 `OzBillingJackPot.GenerateAssetStateLog` RVA `0x13EBCB0` 调用以生成 44 字符 `seed`）。
* [NetManager.lua](../../assets/lua/luajit64-decompile/network/NetManager.lua)、[protocol_pb.lua](../../assets/lua/luajit64-decompile/pb/protos/protocol_pb.lua)：登录协议 `P1001_Request` 同时填充 `mask` 与 `binary_hash`（第 7497–7500 行）。
* [libil2cpp.so.md](libil2cpp.so.md)、[libklabniceway.so.md](libklabniceway.so.md)：IL2CPP 托管代码镜像（V2 摘要参与方）与外壳层独立的 Root/调试器巡检机制。

## 待探究

* [ ] 服务端对 `P1001_Request.binary_hash` 的校验策略（如摘要不匹配或解出 `"signaturedigestwasnotavailable"` / `"asmcsharpdlldigestwasnotavailable"` 回退串时是直接拒绝登录还是仅记录风控标记）因游戏已停运无法验证。
* [ ] 若将原生库改为 `extractNativeLibs="false"` 未解压直映模式，`/proc/self/maps` 中的路径将形如 `.../base.apk!/lib/...`，V2 原生 `fopen` 打开失败后会退化为固定占位串 `"asmcsharpdlldigestwasnotavailable"`；官方包因 `lib/*.so` 采用 Deflate 压缩，安装时均会落盘解压。
* [ ] 库内多处代码（`0x174d8` 读取 `JavaVM *`、`0x17530` `DetachCurrentThread`、`0x175c0` 字符串复制、`0x22560` 五种哈希自检工厂，以及 `.bss:0x8a140` 写入后从不读取的中间混淆字）在双 ABI 中均无调用方，推测为 Jackpot 原生库通用源码模板及单元测试残留。
