# libassistant2.so

## 概要

| 项     | 值                                                                                                                      |
|--------|-------------------------------------------------------------------------------------------------------------------------|
| 功能   | 完整性看门狗组件（2 号）：10 秒轮询校验 `libklabniceway.so`（内存快照比对）与 `libassistant1.so`（ELF 可执行节磁盘对照） |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                              |
| 工具链 | `Obfuscator-LLVM clang 4.0.1` + `GCC 4.9.x 20150123`，NDK `r16b`（`4479499`）；arm64：minSdk `21`（BFD ld），armv7：minSdk `14`（`gold 1.12`，Thumb-2） |
| 依赖   | `liblog.so`、`libc.so`、`libm.so`、`libstdc++.so`、`libdl.so`（仅实际导入 `libc.so` 与 `liblog.so` 的 25 个符号）       |
| 使用   | `org.hackcode.ProxyApplication.<clinit>` 在加载 `klabniceway`、`assistant1` 之后调用 `System.loadLibrary("assistant2")` |

## 文件

| 版本    | ABI           | 大小  | SHA-256                                                            |
|---------|---------------|-------|--------------------------------------------------------------------|
| `1.0.3` | `arm64-v8a`   | 22360 | `019E962EF467F93172F42936CEC43FE2F1DA96B3E44EF2B0531BF59DE735BE02` |
| `1.0.3` | `armeabi-v7a` | 22040 | `720AA1C2BCED88804D0B1107487DE32908F8DB99810F610A08C173D2AC66BDEE` |
| `1.0.4` | `arm64-v8a`   | 22360 | `04A3388F2A9D859EE82AD0DDE765E5679AE8896DCDF67E9835CA6EA49AA8A5C8` |
| `1.0.4` | `armeabi-v7a` | 22040 | `1377DEC3714B9A3DBB2D2592D9E3DADB158CF96DD9B826F3D052FF1619D31170` |
| `1.1.0` | `arm64-v8a`   | 22360 | `7A9074C261036600644DFF3326FB2ECE3871122587C5474A8B3F99199D00C129` |
| `1.1.0` | `armeabi-v7a` | 22040 | `8001BD1069B3781329D3024A80B87123428ED8C9E1A7D59E94510D9C2E39B415` |
| `1.2.0` | `arm64-v8a`   | 22360 | `9F9730A3A137AB8DCE86B5AABFE743504BAE78B5B75E793F1E0279F78C50A7D3` |
| `1.2.0` | `armeabi-v7a` | 22040 | `610D5D9D48C229F97C3BD7E0F825C097EBE83B8F498197ACC89AF2ED6FD07FF2` |
| `1.3.0` | `arm64-v8a`   | 22360 | `CEBDFEEDC55A48CA0AE7FAD22B14BB107283BB053436D5599F999DE43033AB8C` |
| `1.3.0` | `armeabi-v7a` | 22040 | `0D55A1A399A4F12C3CCA1490256711D581B3CDA9F2B6508FC35B9B308E0A25E8` |
| `1.4.0` | `arm64-v8a`   | 22360 | `0BD592EE005D71CAC1BBDC3551A82C0802D4D0D43A3AF65ED13FC796BF4A18F1` |
| `1.4.0` | `armeabi-v7a` | 22040 | `7F21DD28EF1BF714CC4AFA84F2138BDB1219770AE7C9B740146DD3F14AACA78F` |
| `1.5.0` | `arm64-v8a`   | 22360 | `C381AB90BB42492003184AE9F564C2F688DD06A45D02DAE98A6DBC4F1307D183` |
| `1.5.0` | `armeabi-v7a` | 22040 | `2BC20E4774201249B3ACC68E07D586FBA9F8CA3B1B3793379E0CBBA8E252CD1D` |

每次打包均重新经 O-LLVM 编译混淆，故代码字节与 SHA-256 逐版变化；但文件大小、`.rodata`（arm64 `0x107` 字节 / armv7 `0x10c` 字节）与业务逻辑在全部 7 个版本中完全一致，无版本特例。除特别注明外，下文地址均为 `1.5.0 arm64-v8a` 的 RVA。

### 文件结构

以 `1.5.0 arm64-v8a`（22360 字节 = `0x5758`）为例：

| 节            | 虚拟地址  | 文件偏移  | 大小     | 说明                                                             |
|---------------|-----------|-----------|----------|------------------------------------------------------------------|
| `.plt`        | `0xad0`   | `0xad0`   | `0x1b0`  | 25 个外部导入函数跳板                                            |
| `.text`       | `0xc80`   | `0xc80`   | `0xa34`  | `JNI_OnLoad`/`JNI_OnUnload`、模块定位、初始化及辅助函数          |
| `.kcniceway`  | `0x16b4`  | `0x16b4`  | `0x2364` | **未加密**的看门狗主循环、`/proc/self/maps` 扫描与 ELF 节校验实现 |
| `.rodata`     | `0x3a18`  | `0x3a18`  | `0x107`  | 路径/格式串、日志文本及 XOR `0x42` 编码的 `char[2][30]` 目标库表 |
| `.init_array` | `0x14cf0` | `0x4cf0`  | `0x8`    | `[0] = 0`（无自解密构造器）                                      |
| `.fini_array` | `0x14cf8` | `0x4cf8`  | `0x10`   | `R_AARCH64_RELATIVE` 填入 `[0] = 0xc80`（`__cxa_finalize`）      |
| `.data`       | `0x15000` | `0x5000`  | `0x8`    | `__dso_handle`                                                   |
| `.bss`        | `0x15008` | `0x5008`  | `0x18`   | `ChecksumEntry *[2]`（`0x15008`）、未使用的字长标记 `dat_15018`  |
| `.shstrtab`   | —         | `0x5075`  | `0xe3`   | 标准节名字符串表（未被加壳器拉长）                               |

* **`1.5.0 armeabi-v7a` 对照**（22040 字节 = `0x5618`）：`e_entry = 0x0`，`.plt` `0x11e0`（`0x284`）、`.text` `0x1464`（`0x1c04`，Thumb-2 业务代码 + 静态链入的 ARM `libgcc` 栈展开辅助）、`.kcniceway` `0x3068`（`0x145c`，明文 Thumb-2）、`.rodata` `0x46f0`（`0x10c`）、`.fini_array` `0x5dd8`（`0x8`）、`.init_array` `0x5de0`（`0x4`，空）、`.bss` `0x6004`（`0xc`）。
* **无自解密壳的原因**：与 [libassistant1.so](libassistant1.so.md) 相同，本库保留了 `__attribute__((section(".kcniceway")))` 节名，但未施加按位取反加壳（无尾部描述符节、`.init_array` 为空、`e_entry` 为常规 `0xc80`/`0x0`），从而保证磁盘文件与运行时可执行映射一致，可供 `libassistant1.so` 直接做磁盘-内存字节和对照。

## 导出

`arm64-v8a` 的 `.dynsym` 共 37 项：仅 2 个导出函数、25 个导入函数、7 个链接器边界符号、3 个空/节符号。`armeabi-v7a` 共 82 项：除同组 2 个 JNI 导出外，另导出 42 个静态链入的 `libgcc` 栈展开符号（`__aeabi_unwind_*`/`_Unwind_*`/`__gnu_Unwind_*`）、3 个链接器符号及 34 个导入符号。

| arm64    | armv7    | 符号           | 签名                                  | 功能                                         |
|----------|----------|----------------|---------------------------------------|----------------------------------------------|
| `0xf0c`  | `0x1639` | `JNI_OnLoad`   | `jint JNI_OnLoad(JavaVM *vm, void *)` | 计算监控目标初始基线，派生 10s 看门狗线程，返回 `JNI_VERSION_1_4` |
| `0x10cc` | `0x1729` | `JNI_OnUnload` | `void JNI_OnUnload(JavaVM *vm, void *)` | 空函数，直接返回                             |

### JNI

本库不调用 `RegisterNatives`，亦不导出任何 `Java_*` 方法；`System.loadLibrary("assistant2")` 触发一次 `JNI_OnLoad` 启动后台线程后即不再与 Java 层交互。

## 加固

本库与 `libassistant1.so` 由同一份看门狗模板编译，仅自身模块名、第 2 个监控目标名与字符串 XOR 密钥不同：

* **O-LLVM 控制流平坦化**：`.text` 与 `.kcniceway` 中的业务函数均经 `-fla` 状态机平坦化（随机基本块分派值与 `libassistant1.so` 独立生成）。
* **栈上单字节 XOR 字符串**：`.rodata:0x3ae3` 处的 `char[2][30]` 监控目标表以 `0x42` 异或编码（`libassistant1.so` 为 `0x4D`）。
* **半直接系统调用（`svc #0`）**：打开/关闭 `/proc/self/maps` 与目标 `.so` 使用内联 `svc #0` 调用 `openat`（arm64 `#56` / armv7 `#322`）与 `close`（arm64 `#57` / armv7 `#6`），`read`、`lseek` 仍经 libc PLT 调用。
* **常规 ELF 防护**：Full RELRO（`PT_GNU_RELRO` + `DF_1_NOW`）、NX 栈、栈保护（`__stack_chk_fail`）、已 strip `.symtab`。

## 功能点

### 与 `libassistant1.so` 的差异及加载时序

`ProxyApplication.<clinit>` 依序加载 `klabniceway` → `assistant1` → `assistant2`。与 `libassistant1.so` 相比，本库是三者中**最后加载**的一个，因此在 `JNI_OnLoad` 执行时两个监控目标均已映射进进程地址空间：

| 对比项                   | `libassistant1.so`                             | `libassistant2.so`（本库）                     |
|--------------------------|------------------------------------------------|------------------------------------------------|
| 自身定位模块名           | `"libassistant1.so"`（`0x3adc`）               | `"libassistant2.so"`（`0x3a28`）               |
| 目标表地址与 XOR 密钥    | `.rodata:0x3b97`，XOR `0x4D`                   | `.rodata:0x3ae3`，XOR `0x42`                   |
| 目标 `i = 0`（同为快照） | `libklabniceway.so`（`!$/&!,/#$.(:,4c>"`）     | `libklabniceway.so`（`.+ ).# ,+!'5#;l1-`）     |
| 目标 `i = 1`（互查对象） | `libassistant2.so`（`!$/,>>$>9,#9\x7fc>"`）    | `libassistant1.so`（`.+ #11+16#,6sl1-`）       |
| `i = 1` 基线建立时机     | `JNI_OnLoad` 时目标未加载，延迟至第 1 轮轮询补算 | `JNI_OnLoad` 时 `assistant1` 已加载，同步读取磁盘建好基线 |

### 启动与内部函数映射

`JNI_OnLoad`（`0xf0c`）验证 `(*vm)->GetEnv(vm, &env, JNI_VERSION_1_4) == JNI_OK && env != NULL`（失败返回 `-1`），随后定位自身 ELF 头、调用 `sub_1458()` 建立目标校验基线、调用 `pthread_create(&tid, NULL, sub_16b4, &pid)` 启动 10 秒轮询线程并返回 `0x10004`。

| 节           | arm64    | armv7    | 角色与说明                                                                                  |
|--------------|----------|----------|---------------------------------------------------------------------------------------------|
| `.text`      | `0xcbc`  | `0x14a0` | 读取 `/proc/<pid>/maps` 定位 `"libassistant2.so"` 首段基址（解析自身 `EI_CLASS`）           |
| `.text`      | `0xe80`  | `0x15cd` | 启动例程：armv7 `JNI_OnLoad` 直接调用；arm64 已内联进 `JNI_OnLoad`，`0xe80` 处为未引用副本 |
| `.text`      | `0x10d0` | `0x172b` | 单字节 XOR 解码辅助（armv7 实际调用；arm64 已内联进 `.kcniceway`）                          |
| `.text`      | `0x1160` | `0x178f` | 缓冲区无符号逐字节求和辅助（armv7 实际调用；arm64 已内联进 `.kcniceway`）                   |
| `.text`      | `0x11f4` | `0x17f9` | 基于 `read(fd, &ch, 1)` 的逐字节行读取辅助（armv7 实际调用；arm64 已内联）                  |
| `.text`      | `0x1458` | `0x19ad` | 初始化入口：调 `sub_16cc` 解析两个目标库路径，对 `i = 0, 1` 调用 `sub_2588`                 |
| `.kcniceway` | `0x16b4` | `0x3069` | 看门狗线程入口：`while (1) { sub_3028(); sleep(10); }`                                      |
| `.kcniceway` | `0x16cc` | `0x3079` | 扫描 `/proc/self/maps` 中带 `'x'` 权限的目标行，提取磁盘路径数组 `char *[2]`                |
| `.kcniceway` | `0x1ef4` | `0x33fd` | 延迟磁盘基线补算：当 `i = 1` 在 `JNI_OnLoad` 未建好基线时从磁盘 ELF 补算                    |
| `.kcniceway` | `0x2588` | `0x3845` | 分配 `ChecksumEntry`，在 `path != ""` 且 `i != 0` 时从磁盘 ELF 计算初始基线                 |
| `.kcniceway` | `0x2c18` | `0x3cc1` | 解析单条 `/proc/self/maps` 映射行，按需触发 `sub_1ef4` 并累加 `r?x` 内存区间字节和          |
| `.kcniceway` | `0x3028` | `0x3f65` | 单轮巡检主函数：遍历 `/proc/self/maps` 更新 `runtime_sum`，比对失败则 `SIGKILL` 自杀        |

### 双模式完整性校验算法

`.bss:0x15008`（armv7 `.bss:0x6004`）维护两个 `ChecksumEntry` 指针（结构体定义与三方互查拓扑详见 [libassistant1.so.md](libassistant1.so.md)）：

1. **`i = 0`（`libklabniceway.so`）—— TOFU 内存快照模式**：
   * `sub_2588` 显式判断 `if (path != "" && i != 0)`，对 `i == 0` 跳过磁盘 ELF 读取，仅置 `initialized = 0`（避免 `libklabniceway.so` 自解密后的内存代码与磁盘密文不匹配导致误杀）。
   * 看门狗线程首轮执行 `sub_3028` → `sub_2c18` 时，累加 `/proc/self/maps` 中所有匹配 `"libklabniceway.so"` 且权限为 `r?x` 的映射区间全段字节和至 `runtime_sum`，在首轮末尾快照 `expected_sum = runtime_sum` 并置 `initialized = 1`；此后每 10 秒重新累加比对，不一致即 `kill(getpid(), SIGKILL)`。
2. **`i = 1`（`libassistant1.so`）—— ELF 可执行节磁盘对照模式**：
   * 因 `libassistant1.so` 先于本库加载且磁盘 `.kcniceway` 未加密，`JNI_OnLoad` 阶段 `sub_16cc` 即可从 `/proc/self/maps` 取得其实体路径并由 `sub_2588` 完成基线计算：通过 `svc #0` `openat` 打开磁盘 `.so`，遍历 **ELF 节头表**（`Elf_Ehdr.e_shoff` / `e_shnum`）中所有 `(sh_flags & 0x6) == (SHF_ALLOC | SHF_EXECINSTR)` 的节，取 `expected_size = max(sh_offset + sh_size)`（为 `0` 则打日志 `WARN("CHECKSUM", "No executable section found. Suspicious")`），再从文件偏移 `0` 读取 `expected_size` 字节求和写入 `expected_sum`，置 `initialized = 1`。
   * 此后每 10 秒在 `sub_2c18` 中对 `libassistant1.so` 的 `r?x` 内存映射取前 `min(end - start, expected_size)` 字节求和至 `runtime_sum`，与磁盘基线 `expected_sum` 严格比对，任何针对 `libassistant1.so` 代码段的内存补丁或 Inline Hook 均会在 10 秒内触发 `kill(getpid(), SIGKILL)`。

## 引用

* [ProxyApplication.smali](../../com.klab.lapis-1.5.0/output/apktool/smali/org/hackcode/ProxyApplication.smali)：`<clinit>` 按序加载 `klabniceway`、`assistant1`、`assistant2`。
* [libklabniceway.so.md](libklabniceway.so.md)：DEX 解包核心库及同源的 4 库 ELF 节校验实现。
* [libassistant1.so.md](libassistant1.so.md)：与之配对互查的 1 号看门狗库（含完整三方互查拓扑图与 `ChecksumEntry` 结构定义）。
* [APK.md](APK.md)、[README.md](README.md)：壳 APK 整体结构与 `.kcniceway` 节通用说明。

## 待探究

* [ ] 与 [libassistant1.so](libassistant1.so.md) 同源的三处模板实现瑕疵均原样存在（`openat("/proc/self/maps")` 误用 `fd == 0` 判错且空节分支误调 libc `close`、`pthread_create` 传入 `JNI_OnLoad` 栈局部变量 `&pid`、`.bss:0x15018` 写入 `0x20`/`0x40` 后无读取方），未在真机动态观测异常路径。
* [ ] 当 APK 以未解压方式（`base.apk!/lib/...`）映射 `libassistant1.so` 时，`sub_2588` 与 `sub_1ef4` 的 `openat` 均会失败并自动退化为首轮 TOFU 内存快照模式；未在真机实测验证。
