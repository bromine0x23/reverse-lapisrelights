# libklabniceway.so

## 概要

| 项     | 值                                                                                                                      |
|--------|-------------------------------------------------------------------------------------------------------------------------|
| 功能   | DEX 外壳核心库：解包 `classes.dex` 尾部加密载荷（`TargetApk.zip`）、替换 `LoadedApk.mClassLoader`，并执行反调试/反 Frida/反 Root/ELF 校验 |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                              |
| 工具链 | `Obfuscator-LLVM clang 4.0.1` + `GCC 4.9.x 20150123`，NDK `r16b`（`4479499`）；arm64：minSdk `21`（BFD ld），armv7：minSdk `14`（`gold 1.12`，Thumb-2） |
| 依赖   | `liblog.so`、`libc.so`、`libm.so`、`libstdc++.so`、`libdl.so`（仅实际导入 `libc.so` 与 `liblog.so` 的 41 个符号）       |
| 使用   | `org.hackcode.ProxyApplication.<clinit>` 首选加载 `System.loadLibrary("klabniceway")`，随后加载 `assistant1`/`assistant2` |

## 文件

| 版本    | ABI           | 大小   | `e_entry` | `.kcniceway` 区间   | `key`        | `key % 9` | SHA-256                                                            |
|---------|---------------|--------|-----------|---------------------|--------------|-----------|--------------------------------------------------------------------|
| `1.0.3` | `arm64-v8a`   | 156688 | `0x26010` | `0x2b6c` (`0x10030`)| `0x373C36F3` | `7`       | `E5994B8D3176FA821DAB8D4AC53BB366A1A63D7F9A9CB5F3184AF77B4C95EDE8` |
| `1.0.3` | `armeabi-v7a` | 78864  | `0x13010` | `0x4094` (`0x0b1f0`)| `0x4A1A73AC` | `6`       | `70F43C8DE7EE24E2AE3C25DE0D0FF5459A7931F5EB070D171BC7CECCDA47BDDC` |
| `1.0.4` | `arm64-v8a`   | 156688 | `0x26010` | `0x2c40` (`0x108c8`)| `0x0A074C5E` | `7`       | `9BD67EE8616C481CF409FE995532F5BA7959D2672CA2FF43E28B0B7675469767` |
| `1.0.4` | `armeabi-v7a` | 78864  | `0x13010` | `0x4014` (`0x0b2ac`)| `0x0B214B82` | `6`       | `BC09CB2469249DF9A936F45F0B62F48A74615458AFF19E6CDB1C25F340E46B62` |
| `1.1.0` | `arm64-v8a`   | 156688 | `0x26010` | `0x2bfc` (`0x102cc`)| `0x1D96846B` | `4`       | `67D5071C99BBF78EE1F9481C6FBA9A4272AD9B12FCBACC43ED61C3AC43D8E725` |
| `1.1.0` | `armeabi-v7a` | 78864  | `0x13010` | `0x4080` (`0x0b2fc`)| `0x18341DA4` | `2`       | `5B3CD91AA638060AA6121703D33673B873B3B34DF1F48F8992F27A5333285BDC` |
| `1.2.0` | `arm64-v8a`   | 156688 | `0x26010` | `0x2bac` (`0x10bcc`)| `0x4A65FFBE` | `2`       | `80E1DC9A49F59619B995A59B0189DEB1EFF236F8244EAF6BE873A649A2CFC335` |
| `1.2.0` | `armeabi-v7a` | 78864  | `0x13010` | `0x4018` (`0x0b5dc`)| `0x060F1886` | `8`       | `8EF6A31DE1ED1AFBB210AEB4DC3AFC20B38A3DFCA0EA27474E94A95A09BD8754` |
| `1.3.0` | `arm64-v8a`   | 160784 | `0x27010` | `0x2c5c` (`0x10c24`)| `0x3ACF2E93` | `2`       | `76CA05B9F9325D4B8EBA4674F222EECD77DE3C36A626E1EB10EEBA1E8F8EACD9` |
| `1.3.0` | `armeabi-v7a` | 78864  | `0x13010` | `0x4090` (`0x0b228`)| `0x593AF110` | `8`       | `A10F42407DA54913FBC0525E627D38B95F971C6ECEEB065B02EB74159101F2A6` |
| `1.4.0` | `arm64-v8a`   | 156688 | `0x26010` | `0x2ba0` (`0x104d0`)| `0x53BF9141` | `4`       | `E018EDD711DA620BC9C83926A8CBC022E6947B2060B664C2F798DEAACA5DB687` |
| `1.4.0` | `armeabi-v7a` | 78864  | `0x13010` | `0x3fe4` (`0x0b244`)| `0x64F6F488` | `0`       | `AB8245E9D42124333DFFB362BC91BB9EC42208B548E9FF540A3F82E8EB2ADBB0` |
| `1.5.0` | `arm64-v8a`   | 156688 | `0x26010` | `0x2b68` (`0x0ff50`)| `0x28C9D4E5` | `4`       | `B87D933AD365EC78FE7D5D63696122C9E5781E8093C61E70B85FE964BD99A2C6` |
| `1.5.0` | `armeabi-v7a` | 78864  | `0x13010` | `0x4074` (`0x0b7b0`)| `0x69B99EE5` | `2`       | `950544F00D484C32D13F71C7506CC88EF7AE52EC02834B7641F3CD285DE7A923` |

每次打包均重新经 O-LLVM 编译混淆并随机生成加壳 `key`，故 `.text`/`.kcniceway` 尺寸与哈希逐版变化；但业务逻辑、`.rodata` 字符串表（`0xb83` 字节）及 DEX 解密密钥完全不变。除特别注明外，下文地址均为 `1.5.0 arm64-v8a` 的 RVA。

### 文件结构

以 `1.5.0 arm64-v8a`（156688 字节 = `0x263f8`）为例：

| 节            | 虚拟地址  | 文件偏移  | 大小      | 说明                                                               |
|---------------|-----------|-----------|-----------|--------------------------------------------------------------------|
| `.plt`        | `0x1060`  | `0x1060`  | `0x2b0`   | 41 个外部导入函数跳板                                              |
| `.text`       | `0x1310`  | `0x1310`  | `0x1858`  | **明文**：`JNI_OnLoad`/`JNI_OnUnload`、自解密、XOR 解码与行读取辅助 |
| `.kcniceway`  | `0x2b68`  | `0x2b68`  | `0xff50`  | **加密**：DEX 解包、ClassLoader 替换、反调试/反注入与 ELF 校验核心 |
| `.rodata`     | `0x12ab8` | `0x12ab8` | `0xb83`   | 明文与单字节 XOR 编码的字符串、JNI 签名、Root/Magisk/库名表        |
| `.init_array` | `0x24c58` | `0x14c58` | `0x10`    | `R_AARCH64_RELATIVE` 填入 `[0] = 0x134c`（`_INIT_0`，自解密入口）  |
| `.fini_array` | `0x24c68` | `0x14c68` | `0x10`    | `R_AARCH64_RELATIVE` 填入 `[0] = 0x1310`（`__cxa_finalize`）       |
| `.data`       | `0x25000` | `0x15000` | `0x6c`    | `JNINativeMethod[4]`（`0x25008`）、轮询初值 `dword_25068 = 3`      |
| `.bss`        | `0x25070` | `0x1506c` | `0x60`    | 线程同步/命中计数、`ChecksumEntry *[4]`、`JavaVM *`、SDK 版本等    |
| `.shstrtab`   | —         | `0x150d9` | `0x10f37` | 声明长度被加壳器拉长至 `0x26010`，包裹原始节头表（`0x151c0`）与零填充 |
| `.b5a75776d1` | `0x26010` | `0x26010` | `0x3e8`   | 自解密描述符（前 12 字节有效），`e_entry` 指向此处                 |

* **`1.5.0 armeabi-v7a` 对照**（78864 字节 = `0x133f8`）：`.plt` `0x1640`（`0x368`）、`.text` `0x19a8`（`0x26cc`，含静态链入的 `libgcc` 除法/展开辅助函数）、`.kcniceway` `0x4074`（`0xb7b0`）、`.rodata` `0xfc78`（`0xc48`）、`.init_array` `0x11d88`（`0x8`）、`.data`/`.bss` `0x12000`（`0x38`/`0x38`）、`.b5a75776d1` `0x13010`（`0x3e8`）。

### 版本特例

* **`1.3.0 arm64-v8a`（+4096 字节）**：O-LLVM 随机平坦化使 `.kcniceway` 增长至 `0x10c24`，将只读段末尾 `.note.android.ident` 推过 `0x14000` 页边界（`0x14c08..0x14ca0`），导致 `PT_LOAD[1]` 与尾部页对齐描述符顺延 1 页（`e_entry` 由 `0x26010` 变为 `0x27010`），功能无变化。
* **`1.4.0 armeabi-v7a`（`key % 9 == 0`）**：随机生成的 `key = 0x64F6F488` 恰好被 9 整除，触发 `step == 0` 分支，`.kcniceway` 全段字节均被按位取反。

## 导出

`arm64-v8a` 的 `.dynsym` 共 53 项：仅 2 个导出函数、41 个导入函数、7 个链接器边界符号、3 个空/节符号（全部内部辅助函数均已隐藏并 strip）。`armeabi-v7a` 共 104 项：除同组 2 个 JNI 导出外，另导出 50 个静态链入的 `libgcc` 辅助符号（`__aeabi_*`/`_Unwind_*`）。

| arm64    | armv7    | 符号           | 签名                                  | 功能                                                                 |
|----------|----------|----------------|---------------------------------------|----------------------------------------------------------------------|
| `0x1358` | `0x19f1` | `JNI_OnLoad`   | `jint JNI_OnLoad(JavaVM *vm, void *)` | 缓存 `JavaVM *`、注册 4 个 native 方法、读取 `ro.build.version.sdk`，返回 `JNI_VERSION_1_4` |
| `0x17f8` | `0x1d25` | `JNI_OnUnload` | `void JNI_OnUnload(JavaVM *vm, void *)` | 解码 `"org/hackcode/ProxyApplication"` 并调用 `UnregisterNatives`    |

### JNI

`JNI_OnLoad` 向 `org/hackcode/ProxyApplication`（XOR `0x3d`）注册 `.data:0x25008` 处的 4 项 `JNINativeMethod`（其中 `"start"` 复用字符串 `"niceway_start" + 8`）：

| arm64    | Java 声明（还原真实参数语义）                                                                                     | 功能                                                   |
|----------|-------------------------------------------------------------------------------------------------------------------|--------------------------------------------------------|
| `0x4510` | `private native void start(Application app, String libSearchPath, ClassLoader parentLoader, Object loadedApk)`    | 首次启动或版本升级：启动防护、提取解密 DEX 并替换类加载器 |
| `0x4870` | `private native void niceway_start(Application app, String libSearchPath, ClassLoader parentLoader, Object loadedApk)` | `TargetApk.zip` 已就绪：启动防护并直接替换类加载器     |
| `0x4ae4` | `private native String get_target(Application app)`                                                               | 返回 `<dataDir>/app_assets/TargetApk.zip` 绝对路径     |
| `0x4ae8` | `public static native boolean mg_present(int mainPid)`                                                            | 供 `IsolatedService` 跨进程检测 Frida 与 Root/Magisk   |

## 加固

### 自解密壳

`.init_array[0]`（`_INIT_0`，`0x134c`）尾调用 `sub_1ac8("libklabniceway.so")`：由 `sub_1dcc` 解析 `/proc/<pid>/maps` 定位模块基址，按 `e_ident[EI_CLASS]` 读取 `e_entry` 处的 `{offset, length, key}` 描述符，`mprotect` 改写权限为 `RWX` 后对 `.kcniceway` 每 `key % 9` 字节按位取反（`0` 则全取反），完成后恢复 `RX`（失败时以 `JNITag` / `JNI_TAG` 输出 `"mem privilege change failed"` / `"The second mem privilege change failed"`，但不输出成功日志）。

`1.5.0` 静态脱壳结果（仅还原 `.kcniceway` 字节，保留原头）：
* `arm64-v8a`：翻转 `16340 / 65360` 字节，SHA-256 `0537F92D1FA30C01648718381AFF0954C4C9EE438E57F9A53F751726433F2033`
* `armeabi-v7a`：翻转 `23512 / 47024` 字节，SHA-256 `E46541975B03768ED146250ED6D3AD61E2BB2EDC3DA501AE70DCE3DDBDE15A87`

### 结构伪装与代码混淆

* **节表伪装**：`e_entry` 指向尾部非代码节 `.b5a75776d1`；`.shstrtab` 声明大小被放大至 `e_entry`，吞并原始节头表与页对齐零填充区。
* **O-LLVM 平坦化与栈上 XOR 字符串**：几乎所有业务函数均经 `-fla` 平坦化；敏感类名、路径与特征串在 `.rodata` 中按单字节 XOR 存放，调用前拷入栈缓冲并由 `sub_19f0(key, str)`（按 `strlen`）或 `sub_1960(key, buf, len)`（定长无 `\0` 拼接块）原地解码：

| XOR 密钥 | 覆盖内容                                                                                              |
|----------|-------------------------------------------------------------------------------------------------------|
| `0x31`   | DEX 解包与反射用到的 Java 类名、方法名、字段名（`classes.dex`、`DexClassLoader`、`mClassLoader`、`isDebuggerConnected` 等） |
| `0x3c`   | `"/TargetApk.zip"`                                                                                    |
| `0x3d`   | `"org/hackcode/ProxyApplication"`                                                                     |
| `0x58`   | `0x1315a` 紧凑拼接块：`":5D8A"`、`":23946"`、`":69A2"`、`"TracerPid"`、`"frida-agent"`、`"frida.server"`、`"FRIDA_AGENT"` |
| `0x29`   | `/proc/self/task`、`/proc/self/task/%s/status`、`"gum-js-loop"`、`"gmain"`、`/proc/self/fd`、`"linjector"` |
| `0x23`   | `char[14][50]` Root `su` 路径表（`0x13195`）与 `char[4][50]` Magisk 挂载路径表（`0x13451`）           |
| `0x37`   | `char[4][30]` ELF 完整性监控目标表（`0x135c3`）：`libil2cpp.so`、`libc.so`、`libart.so`、`libklbsqlite3.so` |

* **常规 ELF 防护**：Full RELRO（`PT_GNU_RELRO` + `DF_1_NOW`）、NX 栈、栈保护（`__stack_chk_fail`）、已 strip `.symtab`；关键文件读取使用内联 `svc #0` 直接系统调用（`openat`/`lseek`/`read`/`close`）绕过 libc PLT Hook。

### 反调试、反注入与完整性校验

`start` 与 `niceway_start` 入口均首先调用 `sub_bcb4`（`0xbcb4`）：执行 `ptrace(PTRACE_TRACEME, 0, 0, 0)` 抢占调试槽位，调用 `sub_2914()` 建立 ELF 校验基线，随后派生两个常驻轮询线程，并与 Java 层 `IsolatedService` 及 `assistant1`/`assistant2` 共同构成防护网：

```mermaid
flowchart TD
     Entry["start / niceway_start"] --> BCB4["sub_bcb4:<br/>ptrace(PTRACE_TRACEME) + sub_2914()"]
     BCB4 --> T1["线程 1: sub_7b54<br/>渐进退避轮询 (3s → +1s → 上限 100s)"]
     BCB4 --> T2["线程 2: sub_4c78<br/>固定 5s 轮询 (内联线程/fd/Root + sub_11e6c)"]
     T1 -->|"首轮完成: dword_25084++"| Gate["sub_3e6c 门控:<br/>等待 dword_25084 >= 1 且 dword_25088 <= 0"]
     OC["ProxyApplication.onCreate()"] --> T3["Java 轮询线程 (每 10s)<br/>随机反射 checkMg0..29()"]
     T3 -->|"Binder IPC"| ISO["IsolatedService (:isolatedProcess)<br/>checkPresent(mainPid) → mg_present"]
     A12["libassistant1.so / libassistant2.so"] <-->|"10s 轮询可执行段字节和"| Self["监控 libklabniceway.so"]
```

#### 检测项与日志码（`0x01`–`0x10`）

所有带编号检测共用同一处置逻辑（`sub_893c`，在各检测函数内联）：输出 `ERROR("JNI_TAG", "0xNN")` 并令 `dword_25088++`；若 `dword_250b0 < 1`（主进程中恒为 `0`），立即调用 `kill(getpid(), SIGKILL)`。在隔离进程中 `mg_present(mainPid)` 先置 `dword_250b0 = mainPid`（因隔离 UID 无权直接 `kill` 主进程），故不自杀而向主进程返回 `true`，由主进程 `checkMgN()` 调用 `Process.killProcess(myPid())`。

| 日志码 | 函数（arm64 / armv7） | 调度位置             | 检测逻辑与失败分支                                                                 |
|--------|-----------------------|----------------------|------------------------------------------------------------------------------------|
| `0x01` | `sub_7cb0` / `0x7c0c` | **未启用**（无调用方）| 遍历本库 `PF_X` 程序段，扫描 ARM/Thumb 软断点机器码 `01 DE`、`F0 F7 00 A0`、`01 00 9F EF` |
| `0x02` | `sub_8a10` / `0x8590` | `sub_7b54`           | 扫描 `/proc/net/tcp` 监听端口 `:5D8A`/`:23946`（IDA）与 `:69A2`（Frida 27042）     |
| `0x07` | `sub_8a10`            | `sub_7b54`           | `/proc/net/tcp` 打开失败（如 Android 10+ SELinux 拦截）：仅记日志并置 `dword_25080 = 1` 停用后续端口检查 |
| `0x03` | `sub_a024` / `0x96e0` | `sub_7b54`           | 读取 `/proc/<pid>/status`，检测 `TracerPid != 0`（打开失败记 `0x09`，不终止）      |
| `0x04` | `sub_aeb8` / `0xa228` | `sub_7b54`           | 扫描 `/proc/<pid>/maps` 模块名 `"frida-agent"`、`"frida.server"`（打开失败记 `0x10`）|
| `0x05` | `sub_bd54` / `0xac28` | **未启用**（无调用方）| 扫描 `/proc/<pid>/maps` 的 `r?x` 内存区间内容是否含 `"FRIDA_AGENT"`（打开失败记 `0x06`）|
| `0x08` | `sub_9cd4` / `0x947c` | `sub_7b54`           | `AttachCurrentThread` 后调用 `android.os.Debug.isDebuggerConnected()`              |
| `0x0a` | `sub_cdb0` / `0xb860` | `sub_4c78`、`mg_present` | 遍历 `/proc/self/task/<tid>/status`，匹配 Frida 线程名 `"gum-js-loop"`、`"gmain"`  |
| `0x0b` | `sub_e36c` / `0xc66c` | `sub_4c78`、`mg_present` | 遍历 `/proc/self/fd/<fd>` 并 `lstat`/检查路径是否含 `"linjector"`                  |
| `0x0c` | `sub_eec0` / `0xced8` | `sub_4c78`、`mg_present` | 扫描 `/proc/<pid>/mounts` 是否含 4 条 Magisk 路径（`/sbin/.magisk/`、`/sbin/.core/{mirror,img,db-0/magisk.db}`） |
| `0x0d` | `sub_eec0`            | `sub_4c78`、`mg_present` | `access(path, R_OK)` 检测 14 条常见 `su` 路径（`/data/local/su`、`/{sbin,su/bin,system/bin,system/xbin,cache,data,dev}/su` 等） |

#### 4 库 ELF 节完整性校验（`sub_2914` / `sub_11e6c`）

与监控本库的 `libassistant1/2.so` 不同，本库自身在 `.bss:0x25090` 维护 4 个 32 字节 `ChecksumEntry`（`{expected_size, expected_sum, runtime_sum, initialized}`），监控以下 4 个核心库是否被 Inline Hook：
1. `libil2cpp.so`（游戏主逻辑，随 Unity 延迟加载）
2. `libc.so`
3. `libart.so`
4. `libklbsqlite3.so`（主数据 SQLite，按需延迟加载）

校验流程全部通过直接 `svc #0` 系统调用读取文件：
1. **磁盘基线计算（`sub_2914` → `sub_ff08` → `sub_111d0` / 延迟加载补算 `sub_10940`）**：
   * 当 `ro.build.version.sdk <= 28`（Android 9 及以下）且目标库已映射时，打开磁盘上的 `.so` 文件，解析 **ELF 节头表**（`Elf_Ehdr.e_shoff` / `e_shnum`，而非程序头），找出所有带 `SHF_ALLOC | SHF_EXECINSTR`（`0x6`）标志的节，取最大末尾偏移 `expected_size = max(sh_offset + sh_size)`（未找到则以 `CHECKSUM` 标签输出 `"No executable section found. Suspicious"`），从文件偏移 `0` 读取 `expected_size` 字节做无符号逐字节累加存入 `expected_sum`，置 `initialized = 1`。
   * 若目标库尚未加载（如启动初期的 `libil2cpp.so`）或 `SDK >= 29`（Android 10+ 引入 APEX 与只执行内存 XOM），暂置 `initialized = 0`。
2. **内存周期核对（`sub_4c78` 每 5 秒调用 `sub_11e6c` → `sub_11ab8`）**：
   * 扫描 `/proc/self/maps` 中含目标库名且权限为 `r?x` 的映射行：若 `initialized == 0` 先尝试调 `sub_10940` 从磁盘补建基线；随后对内存映射区（`SDK <= 28` 取前 `expected_size` 字节，`SDK >= 29` 取整个 `r?x` 映射段）逐字节累加至 `runtime_sum`。
   * 遍历结束后：若 `initialized == 1 && runtime_sum != 0` 且 `runtime_sum != expected_sum`，直接 `kill(getpid(), SIGKILL)`；若 `initialized == 0 && runtime_sum != 0`（即 `SDK >= 29` 首次观察到该库加载），将首次内存累加值快照为 `expected_sum` 并置 `initialized = 1`（TOFU 动态基线）。

## 功能点

### 壳 APK 的 DEX 布局

基于开源方案 [guanchao/apk_auto_enforce](https://github.com/guanchao/apk_auto_enforce/blob/master/jiagu.py) 定制。壳 APK 的 `classes.dex`（解压后 `3,395,990` 字节，`1.5.0`）采用三段式拼接：

```text
+---------------------------+------------------------------------+-------------------------+
| 壳 DEX (stub.dex)         | 加密载荷 (TargetApk.zip 密文)      | 载荷长度 (Big-Endian)   |
| 21,216 B (org.hackcode.*) | 3,374,770 B                        | 4 B (0x00337EB2)        |
+---------------------------+------------------------------------+-------------------------+
```

加壳后壳 DEX 头部的 `header.file_size` 被改写为整文件大小 `3,395,990`（`checksum` 与 `signature` 同步重算），而 `data_off + data_size` 仍止于 `0x52E0`（21,216），ART 仅解析前 21,216 字节内的壳类定义并忽略尾部附加数据。

### 启动、解包与 Application 切换

```mermaid
sequenceDiagram
    participant ART as Android ActivityThread
    participant Proxy as ProxyApplication (壳 DEX)
    participant Native as libklabniceway.so
    participant Real as com.targetapk.MyApplication

    Proxy->>Native: <clinit>: loadLibrary("klabniceway" / "assistant1" / "assistant2")
    ART->>Proxy: attachBaseContext(base)
    Note over Proxy: isUIProcess() 仅放行主进程；<br/>对比 SharedPreferences("vCode") 与 versionCode
    Proxy->>Native: get_target(this) → "<dataDir>/app_assets/TargetApk.zip"
    alt 首次运行或 versionCode 变更（删除旧包）
        Proxy->>Native: start(this, libSearchPath, parentLoader, loadedApk)
        Native->>Native: sub_bcb4() → sub_2e80(读 classes.dex) → sub_39e4(解密写盘) → sub_3e6c()
    else TargetApk.zip 已存在且版本未变
        Proxy->>Native: niceway_start(this, libSearchPath, parentLoader, loadedApk)
        Native->>Native: sub_bcb4() → sub_3e6c()
    end
    Note over Native: sub_3e6c 等待首轮反调试通过，<br/>新建 DexClassLoader 替换 LoadedApk.mClassLoader
    ART->>Proxy: onCreate()
    Proxy->>ART: 反射清除旧 Application，改写 className = "com.targetapk.MyApplication"，调用 LoadedApk.makeApplication(false, null)
    Proxy->>Real: app.onCreate()
    Proxy->>Proxy: 启动 10s 隔离进程轮询线程 (ProxyApplication$1)
```

### DEX 解密与落盘

1. **提取 `classes.dex`（`sub_2e80`）**：通过 JNI 调 `app.getApplicationInfo().sourceDir` 取得已安装 APK 路径，用 `ZipInputStream` 遍历条目定位 `"classes.dex"`，经 `ByteArrayOutputStream.toByteArray()` 读入内存字节数组。
2. **切片与解密（`sub_39e4` → `sub_2b68`）**：用 `DataInputStream.readInt()` 读取末尾 4 字节大端长度 `size`，截取紧靠末尾之前的 `size` 字节密文（`array[total - size - 4 .. total - 5]`），送入 `sub_2b68` 解密后写出到 `app.getDir("assets", MODE_PRIVATE)` 下的 `TargetApk.zip`：

```c
static const uint8_t KEY[6] = { 0x5E, 0x2F, 0x97, 0xCB, 0x65, 0xB2 };
for (size_t i = 0; i < size; ++i) {
    plain[i] = KEY[i % 6] ^ ~cipher[size - 1 - i];    // 逆序 + 按位取反 + 6 字节循环异或
}
```

`1.5.0` 解密产物与 `com.klab.lapis-1.5.0/data/TargetApk.zip`（SHA-256 `C207D75A9201CBCF88FAEA8E61AB08A9F7E5254B60D7EE4402A412CBB569CA23`）逐字节一致，内含真实游戏的 `classes.dex` / `classes2.dex`（无 `AndroidManifest.xml`）。

### ClassLoader 替换与首检门控

`sub_3e6c`（`0x3e6c`）以 `usleep(100000)`（100 ms）自旋等待线程 1 完成首轮反调试巡检（`dword_25084 >= 1`）：
* 若命中任一调试特征（`dword_25088 > 0`），直接放弃挂载真实 DEX 并返回（进程随后也会被 `SIGKILL` 或在 `onCreate` 因找不到 `com.targetapk.MyApplication` 崩溃）。
* 若 `dword_25088 <= 0`，通过 JNI 构造 `new DexClassLoader(targetZipPath, appAssetsDirPath, libSearchPath, parentLoader)`（其中 `libSearchPath` 由 Java 层拼接 `/data/data/com.klab.lapis/lib`、`nativeLibraryDir` 与 `<sourceDir>!/lib`），再调用 `org.hackcode.ReflectUtils.setFieldObject("android.app.LoadedApk", "mClassLoader", loadedApk, dexClassLoader)` 完成替换。

## 引用

* [ProxyApplication.smali](../../com.klab.lapis-1.5.0/output/apktool/smali/org/hackcode/ProxyApplication.smali)、[ReflectUtils.smali](../../com.klab.lapis-1.5.0/output/apktool/smali/org/hackcode/ReflectUtils.smali)、[IsolatedService.smali](../../com.klab.lapis-1.5.0/output/apktool/smali/org/hackcode/service/IsolatedService.smali)：壳 DEX 引导、反射替换与隔离进程 Magisk 检查。
* [UnpackTargetApk.java](../../toolkit-java/src/main/java/xyz/bromine0x23/lapisrelights/UnpackTargetApk.java)、[LapisLibs.java](../../toolkit-java/src/main/java/xyz/bromine0x23/lapisrelights/support/LapisLibs.java)：项目内离线提取 `TargetApk.zip` 与静态脱除 `.kcniceway` 壳的工具实现。
* [APK.md](APK.md)：APK 整体结构、`ProxyApplication` / `IsolatedService` 清单声明与隐藏归档分析。
* [README.md](README.md)、[libassistant1.so.md](libassistant1.so.md)、[libassistant2.so.md](libassistant2.so.md)：通用自解密壳格式及看门狗三方互查机制。

## 待探究

* [ ] `sub_7cb0`（日志码 `0x01`，ARM/Thumb 软断点扫描，不含 AArch64 `BRK`）与 `sub_bd54`（日志码 `0x05`/`0x06`，`r?x` 映射区 `"FRIDA_AGENT"` 内存特征扫描）在双 ABI 中均已编译进 `.kcniceway` 但无调用点，推测因兼容性（如 Android 10+ XOM）或耗时在源码中被注释停用。
* [ ] `sub_8a10` 在 `fopen("/proc/net/tcp", "r")` 返回 `NULL` 分支误调用了 `close(0)`（关闭标准输入 fd `0`）；全部结论基于静态反编译，未在真机动态观测副作用。
