# libassistant1.so

## 概要

| 项     | 值                                                                                                                      |
|--------|-------------------------------------------------------------------------------------------------------------------------|
| 功能   | 完整性看门狗组件（1 号）：10 秒轮询校验 `libklabniceway.so`（内存快照比对）与 `libassistant2.so`（ELF 可执行节磁盘对照） |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                              |
| 工具链 | `Obfuscator-LLVM clang 4.0.1` + `GCC 4.9.x 20150123`，NDK `r16b`（`4479499`）；arm64：minSdk `21`（BFD ld），armv7：minSdk `14`（`gold 1.12`，Thumb-2） |
| 依赖   | `liblog.so`、`libc.so`、`libm.so`、`libstdc++.so`、`libdl.so`（仅实际导入 `libc.so` 与 `liblog.so` 的 25 个符号）       |
| 使用   | `org.hackcode.ProxyApplication.<clinit>` 在加载 `klabniceway` 之后调用 `System.loadLibrary("assistant1")`               |

## 文件

| 版本    | ABI           | 大小  | SHA-256                                                            |
|---------|---------------|-------|--------------------------------------------------------------------|
| `1.0.3` | `arm64-v8a`   | 22360 | `C0E2CC134787E8CB6955A33EAFBC6746BD3C2555C7360973926D23ECAF02331D` |
| `1.0.3` | `armeabi-v7a` | 22040 | `037D07D8FA58C82350375DFEB3965DD1E5AB39F9723AE839D03877A638B0FF93` |
| `1.0.4` | `arm64-v8a`   | 22360 | `2545D99BAFB87BA1B2BECFED19D4B0439A91B8FB73EEE457A51B08CEA065BAA5` |
| `1.0.4` | `armeabi-v7a` | 22040 | `3F78C01EF88DA21EAED5FA5ED01F517F55E322F0FBBC58398451E502E83C48EF` |
| `1.1.0` | `arm64-v8a`   | 22360 | `5D38A661B9BB7E52AFF80FB251D163ADDC6EB4AA8CAABA4A9FCCDD48B8664544` |
| `1.1.0` | `armeabi-v7a` | 22040 | `381EFD4943342B8794A71DBBFD4F363F37C1E902F12F0002500F0A5BFA7EBAED` |
| `1.2.0` | `arm64-v8a`   | 22360 | `4EB83BE269DFDB853F43111CDAF3BA38DE9F732877C01F9A8AE8ADC5AB4CEAAF` |
| `1.2.0` | `armeabi-v7a` | 22040 | `27F6222D10F2F5546A454A4E31D182AAC4C024AD10F1775E1DC1766CE3F1CA74` |
| `1.3.0` | `arm64-v8a`   | 22360 | `6D4FEADE70A0CDB4A01BFB0F50CDBF44B74F28E463202D3E4CAF469FE027D991` |
| `1.3.0` | `armeabi-v7a` | 22040 | `031B561479EE39FCD838133B345EF57872D341B42EB5D8AE0491E45C003A5438` |
| `1.4.0` | `arm64-v8a`   | 22360 | `0DC40698DDC9BD6C7F2BC47FDB89330AF36793AB02997A95D4A6EAAD95320D44` |
| `1.4.0` | `armeabi-v7a` | 22040 | `4D5A9BABC6644A0592E581479C4EC2E37BFDD99548D0D7D91CDDDC98D38F6B0F` |
| `1.5.0` | `arm64-v8a`   | 22360 | `8D6E800EFA2DAC402CD4BAC4E1CF9AC3F08AF7862B08FC0B3000B9FD9C66596E` |
| `1.5.0` | `armeabi-v7a` | 22040 | `8361C84F313E58075EB770913846C7AE6EF3EE6F474EA53AF77EDB3450C8E987` |

每次打包均重新经 O-LLVM 编译混淆，故代码字节与 SHA-256 逐版变化；但文件大小、`.rodata`（arm64 `0x107` 字节 / armv7 `0x10c` 字节）与业务逻辑在全部 7 个版本中完全一致，无版本特例。除特别注明外，下文地址均为 `1.5.0 arm64-v8a` 的 RVA。

### 文件结构

以 `1.5.0 arm64-v8a`（22360 字节 = `0x5758`）为例：

| 节            | 虚拟地址  | 文件偏移  | 大小     | 说明                                                             |
|---------------|-----------|-----------|----------|------------------------------------------------------------------|
| `.plt`        | `0xad0`   | `0xad0`   | `0x1b0`  | 25 个外部导入函数跳板                                            |
| `.text`       | `0xc80`   | `0xc80`   | `0xa40`  | `JNI_OnLoad`/`JNI_OnUnload`、模块定位、初始化及辅助函数          |
| `.kcniceway`  | `0x16c0`  | `0x16c0`  | `0x240c` | **未加密**的看门狗主循环、`/proc/self/maps` 扫描与 ELF 节校验实现 |
| `.rodata`     | `0x3acc`  | `0x3acc`  | `0x107`  | 路径/格式串、日志文本及 XOR `0x4D` 编码的 `char[2][30]` 目标库表 |
| `.init_array` | `0x14cf0` | `0x4cf0`  | `0x8`    | `[0] = 0`（无自解密构造器）                                      |
| `.fini_array` | `0x14cf8` | `0x4cf8`  | `0x10`   | `R_AARCH64_RELATIVE` 填入 `[0] = 0xc80`（`__cxa_finalize`）      |
| `.data`       | `0x15000` | `0x5000`  | `0x8`    | `__dso_handle`                                                   |
| `.bss`        | `0x15008` | `0x5008`  | `0x18`   | `ChecksumEntry *[2]`（`0x15008`）、未使用的字长标记 `dat_15018`  |
| `.shstrtab`   | —         | `0x5075`  | `0xe3`   | 标准节名字符串表（未被加壳器拉长）                               |

* **`1.5.0 armeabi-v7a` 对照**（22040 字节 = `0x5618`）：`e_entry = 0x0`，`.plt` `0x11e0`（`0x284`）、`.text` `0x1464`（`0x1c20`，Thumb-2 业务代码 + 静态链入的 ARM `libgcc` 栈展开辅助）、`.kcniceway` `0x3084`（`0x13f0`，明文 Thumb-2）、`.rodata` `0x46a0`（`0x10c`）、`.fini_array` `0x5dd8`（`0x8`）、`.init_array` `0x5de0`（`0x4`，空）、`.bss` `0x6004`（`0xc`）。
* **无自解密壳的原因**：源码复用了壳工程的 `__attribute__((section(".kcniceway")))` 节标注，但打包时未对该库执行加壳后处理（无尾部 `.<10hex>` 描述符节、`e_entry` 为常规 `0xc80`/`0x0`、`.init_array` 为空）。这使得本库与 `libassistant2.so` 的磁盘字节与内存映射完全一致，`libassistant2.so` 可直接读取本库磁盘 ELF 校验内存代码段。

## 导出

`arm64-v8a` 的 `.dynsym` 共 37 项：仅 2 个导出函数、25 个导入函数、7 个链接器边界符号、3 个空/节符号。`armeabi-v7a` 共 82 项：除同组 2 个 JNI 导出外，另导出 42 个静态链入的 `libgcc` 栈展开符号（`__aeabi_unwind_*`/`_Unwind_*`/`__gnu_Unwind_*`）、3 个链接器符号及 34 个导入符号。

| arm64    | armv7    | 符号           | 签名                                  | 功能                                         |
|----------|----------|----------------|---------------------------------------|----------------------------------------------|
| `0xf0c`  | `0x1639` | `JNI_OnLoad`   | `jint JNI_OnLoad(JavaVM *vm, void *)` | 初始化监控目标基线，派生 10s 看门狗线程，返回 `JNI_VERSION_1_4` |
| `0x10c0` | `0x173d` | `JNI_OnUnload` | `void JNI_OnUnload(JavaVM *vm, void *)` | 空函数，直接返回                             |

### JNI

本库不调用 `RegisterNatives`，亦不导出任何 `Java_*` 方法；`System.loadLibrary("assistant1")` 触发一次 `JNI_OnLoad` 启动后台线程后即脱离 Java 层。

## 加固

本库自身作为外壳的辅助看门狗组件，不带自解密壳，仅采用编译期混淆与系统调用硬化：

* **O-LLVM 控制流平坦化**：除极短入口跳板外，`.text` 与 `.kcniceway` 中的业务函数均经 `-fla` 状态机平坦化。
* **栈上单字节 XOR 字符串**：`.rodata:0x3b97` 处的 `char[2][30]` 监控目标表以 `0x4D` 异或编码，每次扫描前拷入栈缓冲原地异或还原。
* **半直接系统调用（`svc #0`）**：打开/关闭 `/proc/self/maps` 与目标 `.so` 使用内联 `svc #0` 调用 `openat`（arm64 `#56` / armv7 `#322`）与 `close`（arm64 `#57` / armv7 `#6`），但后续 `read`、`lseek` 仍经 libc PLT 调用。
* **常规 ELF 防护**：Full RELRO（`PT_GNU_RELRO` + `DF_1_NOW`）、NX 栈、栈保护（`__stack_chk_fail`）、已 strip `.symtab`。

## 功能点

### 三方互查拓扑与加载时序

`ProxyApplication.<clinit>` 按固定顺序依次加载 `klabniceway` → `assistant1` → `assistant2`，三者形成互锁的完整性监控网：

```mermaid
flowchart LR
    CL["ProxyApplication.&lt;clinit&gt;"] -->|"1. loadLibrary"| KN["libklabniceway.so<br/>(.init_array 自解密 .kcniceway)"]
    CL -->|"2. loadLibrary"| A1["libassistant1.so<br/>(明文 .kcniceway)"]
    CL -->|"3. loadLibrary"| A2["libassistant2.so<br/>(明文 .kcniceway)"]

    A1 -->|"i=0: 10s TOFU 内存快照"| KN
    A2 -->|"i=0: 10s TOFU 内存快照"| KN
    A1 <-->|"i=1: 10s ELF 可执行节磁盘对照"| A2
    KN -->|"5s ELF 节校验 / SDK≥29 TOFU"| Core["libil2cpp.so / libc.so /<br/>libart.so / libklbsqlite3.so"]
```

`.rodata:0x3b97` 中的监控目标表（`char[2][30]`，XOR `0x4D`）：

| 下标 `i` | 目标库              | `.rodata` 编码串         | 校验模式与触发时序                                                         |
|----------|---------------------|--------------------------|----------------------------------------------------------------------------|
| `0`      | `libklabniceway.so` | `!$/&!,/#$.(:,4c>"`      | **TOFU 内存快照**：跳过磁盘读取，首轮轮询快照 `r?x` 映射字节和，后续每 10s 比对 |
| `1`      | `libassistant2.so`  | `!$/,>>$>9,#9\x7fc>"`    | **磁盘 ELF 对照**：`JNI_OnLoad` 时 `assistant2` 尚未加载，首轮轮询延迟从磁盘建基线并即刻核对 |

### 启动与内部函数映射

`JNI_OnLoad`（`0xf0c`）验证 `(*vm)->GetEnv(vm, &env, JNI_VERSION_1_4) == JNI_OK && env != NULL`（否则返回 `-1`），依次执行模块定位、初始基线构建并调用 `pthread_create(&tid, NULL, sub_16c0, &pid)` 启动常驻看门狗线程，最后返回 `0x10004`。

| 节           | arm64    | armv7    | 角色与说明                                                                                  |
|--------------|----------|----------|---------------------------------------------------------------------------------------------|
| `.text`      | `0xcbc`  | `0x14a0` | 读取 `/proc/<pid>/maps` 定位 `"libassistant1.so"` 首段基址（解析自身 `EI_CLASS`）           |
| `.text`      | `0xe80`  | `0x15cd` | 启动例程：armv7 `JNI_OnLoad` 直接调用；arm64 已内联进 `JNI_OnLoad`，`0xe80` 处为未引用副本 |
| `.text`      | `0x10c4` | `0x173f` | 单字节 XOR 解码辅助（armv7 实际调用；arm64 已内联进 `.kcniceway`）                          |
| `.text`      | `0x1154` | `0x17a3` | 缓冲区无符号逐字节求和辅助（armv7 实际调用；arm64 已内联进 `.kcniceway`）                   |
| `.text`      | `0x11f8` | `0x180d` | 基于 `read(fd, &ch, 1)` 的逐字节行读取辅助（armv7 实际调用；arm64 已内联）                  |
| `.text`      | `0x145c` | `0x19c9` | 初始化入口：调 `sub_16d8` 解析两个目标库路径，对 `i = 0, 1` 调用 `sub_25e0`                 |
| `.kcniceway` | `0x16c0` | `0x3085` | 看门狗线程入口：`while (1) { sub_30b8(); sleep(10); }`                                      |
| `.kcniceway` | `0x16d8` | `0x3095` | 扫描 `/proc/self/maps` 中带 `'x'` 权限的目标行，提取磁盘路径数组 `char *[2]`                |
| `.kcniceway` | `0x1f70` | `0x3455` | 延迟磁盘基线补算：解析目标磁盘 ELF 可执行节，填充已有 `ChecksumEntry`                       |
| `.kcniceway` | `0x25e0` | `0x3861` | 分配 `ChecksumEntry`，在 `path != ""` 且 `i != 0` 时从磁盘 ELF 计算初始基线                 |
| `.kcniceway` | `0x2c8c` | `0x3cfd` | 解析单条 `/proc/self/maps` 映射行，按需触发 `sub_1f70` 并累加 `r?x` 内存区间字节和          |
| `.kcniceway` | `0x30b8` | `0x3f81` | 单轮巡检主函数：遍历 `/proc/self/maps` 更新 `runtime_sum`，比对失败则 `SIGKILL` 自杀        |

### 双模式完整性校验算法

`.bss:0x15008`（armv7 `.bss:0x6004`）保存 `ChecksumEntry *table[2]`，每个条目由 `malloc` 分配（LP64 为 `0x20` 字节，ILP32 为 `0x10` 字节）：

```c
struct ChecksumEntry {
    size_t  expected_size; // arm64 +0x00, armv7 +0x00: 磁盘可执行节最大末尾偏移
    size_t  expected_sum;  // arm64 +0x08, armv7 +0x04: 基线字节累加和
    size_t  runtime_sum;   // arm64 +0x10, armv7 +0x08: 当轮内存 r?x 映射字节累加和
    uint8_t initialized;   // arm64 +0x18, armv7 +0x0c: 基线是否已就绪 (0 / 1)
};
```

由于 `libklabniceway.so`（`i == 0`）在自身 `.init_array` 中已原地解密 `.kcniceway`，其内存指令与磁盘 APK 内的密文 `.so` 天然不同，校验逻辑按目标下标 `i` 分流为两种模式：

1. **磁盘基线构建（`sub_25e0` / 延迟补算 `sub_1f70`）**：
   * 若 `i == 0`（`libklabniceway.so`）或目标尚未映射（`JNI_OnLoad` 时的 `libassistant2.so`，`path == ""`），仅将条目清零并置 `initialized = 0`。
   * 若 `i > 0` 且路径非空，通过 `svc #0` `openat(AT_FDCWD, path, O_CLOEXEC)` 打开磁盘 `.so`，读取 `Elf_Ehdr` 并跳转至 `e_shoff` 遍历全部 `e_shnum` 个 **ELF 节头（`Elf_Shdr`）**，筛选同时具备 `SHF_ALLOC | SHF_EXECINSTR`（`(sh_flags & 0x6) == 0x6`）的节，求最大文件末尾偏移：
     `expected_size = max(sh_offset + sh_size)`。
   * 若 `expected_size == 0`，输出 `WARN("CHECKSUM", "No executable section found. Suspicious")` 并放弃初始化；否则 `lseek(fd, 0, SEEK_SET)` 从文件头偏移 `0` 连续读取 `expected_size` 字节（覆盖 ELF 头、只读符号表直至最后一个可执行节末尾），无符号逐字节求和存入 `expected_sum`，置 `initialized = 1`。
2. **每 10 秒内存巡检（`sub_30b8` → `sub_2c8c`）**：
   * 先将 `table[0..1]->runtime_sum` 清零，经 `svc #0` 打开 `/proc/self/maps`（若 `fd == 0` 输出 `WARN("error", "Error opening /proc/self/maps. That's usually a bad sign.")`），逐行解码目标库名并以 `strstr` 匹配。
   * 命中目标行后，`sub_2c8c` 用 `sscanf(line, "%lx-%lx %s %s %s %s %s", &start, &end, perms, ..., path)` 解析映射区间：
     * 若 `!entry->initialized && i > 0`（如首轮巡检时 `libassistant2.so` 已完成加载），立即调用 `sub_1f70(path, entry)` 从磁盘补建基线。
     * 仅当权限满足 `perms[0] == 'r' && perms[2] == 'x'`（`r?x`）时参与累加：`i <= 0` 累加整个映射段 `end - start` 字节；`i > 0` 累加 `min(end - start, entry->expected_size)` 字节至 `entry->runtime_sum`。
   * `/proc/self/maps` 遍历完毕后逐项判定：

```c
for (int i = 0; i < 2; ++i) {
    ChecksumEntry *e = table[i];
    if (e->initialized) {
        if (e->runtime_sum != 0 && e->runtime_sum != e->expected_sum) {
            kill(getpid(), SIGKILL); // 代码段被 Inline Hook / 内存补丁篡改
        }
    } else if (e->runtime_sum != 0) {
        // i == 0 (libklabniceway.so) 首轮快照，或磁盘 openat 失败（如未解压 APK 路径）时的 TOFU 兜底
        e->expected_sum = e->runtime_sum;
        e->initialized = 1;
    }
}
```

## 引用

* [ProxyApplication.smali](../../com.klab.lapis-1.5.0/output/apktool/smali/org/hackcode/ProxyApplication.smali)：`<clinit>` 按序加载 `klabniceway`、`assistant1`、`assistant2`。
* [libklabniceway.so.md](libklabniceway.so.md)：DEX 解包核心库及同源的 4 库 ELF 节校验实现。
* [libassistant2.so.md](libassistant2.so.md)：与之配对互查的 2 号看门狗库。
* [APK.md](APK.md)、[README.md](README.md)：壳 APK 整体结构与 `.kcniceway` 节通用说明。

## 待探究

* [ ] 静态反编译发现多处源码级实现瑕疵，未在真机动态验证边界表现：
  1. `sub_16d8` 与 `sub_30b8` 调用 `svc #0` `openat("/proc/self/maps")` 后均以 `fd == 0`（而非 `fd < 0`）判断失败，系将 `fopen(...) == NULL` 改写为系统调用时遗留；且 `expected_size == 0` 错误分支误调了 libc `close(fd)` 而非 `svc #0`。
  2. `JNI_OnLoad` 将栈局部变量 `&pid` 作为线程参数传给 `pthread_create` 后立即返回（因 `sub_16c0` 未使用参数而未触发悬垂指针解引用）；`sub_cbc` 解析 `EI_CLASS` 写入的 `.bss:0x15018`（`0x20`/`0x40`）在全库中无任何读取点，系从 `libklabniceway.so` 自解密模板裁剪残留。
* [ ] 当系统以 `extractNativeLibs="false"` 直接从 `base.apk!/lib/...` 映射 `.so` 时，`openat` 打开含 `!/` 的虚拟路径将返回负值，`i = 1` 会自动退化为首轮 TOFU 内存快照模式；未在各 Android 版本真机实测验证。
