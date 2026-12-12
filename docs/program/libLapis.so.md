# libLapis.so

## 概要

| 项     | 值                                                                                                                      |
|--------|-------------------------------------------------------------------------------------------------------------------------|
| 功能   | 向托管层提供 AssetBundle 流式异或解密函数 `_Lapis_Decrypt`，加载时由 `.init_array` 自解密 `.kclapisniceway` 段          |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                              |
| 工具链 | `Obfuscator-LLVM clang 4.0.1` + `GCC 4.9.x 20150123`，NDK `r16b`（`4479499`）；arm64：minSdk `21`（BFD ld），armv7：minSdk `14`（`gold 1.12`） |
| 依赖   | `liblog.so`、`libstdc++.so`、`libc.so`、`libm.so`、`libdl.so`（仅实际导入 `libc.so` 与 `liblog.so` 符号）               |
| 使用   | `AssetBundleLoader` 打开加密包时创建 `AssetBundleStream`，由 `Read` 经 IL2CPP P/Invoke（模块 `"Lapis"`）按需加载并调用  |

## 文件

| 版本            | ABI           | 大小  | SHA-256                                                            |
|-----------------|---------------|-------|--------------------------------------------------------------------|
| `1.0.3`–`1.5.0` | `arm64-v8a`   | 78840 | `FB9C7257823844335DF0A338BEDE68A596628B0D5AC3ECC47717E8045E162393` |
| `1.0.3`–`1.5.0` | `armeabi-v7a` | 25592 | `11687F555EF3FA6247AB3E2EBEBDDB438B338E9DD59F6AE9DD6F5BA03B6CC7CD` |

`1.0.3`–`1.5.0` 全版本、双 ABI 逐字节一致，未随游戏版本重编译。除特别注明外，下文地址均为 `arm64-v8a` 的 RVA。

### 文件结构

以 `arm64-v8a`（78840 字节 = `0x133f8`）为例：

| 节                | 虚拟地址  | 文件偏移  | 大小      | 说明                                                       |
|-------------------|-----------|-----------|-----------|------------------------------------------------------------|
| `.rela.dyn`       | `0x730`   | `0x730`   | `0x30`    | 2 项重定位：填入 `.init_array[0]` 与 `.fini_array[0]`      |
| `.plt`            | `0x8d0`   | `0x8d0`   | `0x110`   | 15 项跳板（13 个外部导入 + `kcDecodeFunc`/`kcgetLibAddr`） |
| `.text`           | `0x9e0`   | `0x9e0`   | `0x7f0`   | 明文：收尾桩、`init_func`、`my_init`、`kcDecodeFunc`、`kcgetLibAddr` |
| `.kclapisniceway` | `0x11d0`  | `0x11d0`  | `0x120`   | **加密**：`_Lapis_Decrypt` 函数体                          |
| `.rodata`         | `0x12f0`  | `0x12f0`  | `0x9b`    | 日志标签/文案、`"libLapis.so"`、`"/proc/%d/maps"`          |
| `.init_array`     | `0x11d38` | `0x1d38`  | `0x10`    | 文件中为 `0`，由 `R_AARCH64_ABS64` 填入 `[0] = 0xa1c`      |
| `.fini_array`     | `0x11d48` | `0x1d48`  | `0x10`    | `R_AARCH64_RELATIVE` 填入 `[0] = 0x9e0`（`__cxa_finalize`）|
| `.shstrtab`       | —         | `0x2075`  | `0x10f9b` | 真实节名止于 `0x2158`，声明长度被放大至 `0x13010`          |
| `.8259b86f1d`     | `0x13010` | `0x13010` | `0x3e8`   | 自解密描述符（前 12 字节有效，其余为 `0`），`e_entry` 指向此处 |

```text
文件偏移:  0x0000          0x1d38..0x2008   0x2158..0x2758   0x2758..0x13010      0x13010..0x133f8
          +---------------+----------------+----------------+--------------------+----------------+
          | ELF头/代码/只读 | RW数据段镜像    | 原始节头表(SHT) | 全零填充 (~67 KB)   | .8259b86f1d    |
          +---------------+----------------+----------------+--------------------+----------------+
PT_LOAD0: |<============================= R+X (vaddr 0x0..0x133f8) =============================>|
PT_LOAD1:                 |<== R+W (vaddr 0x11d38..0x12008) =>|
```

* **体积膨胀原因**：原始 ELF 至节头表末尾仅 `0x2758`（约 10 KB）。加壳器为确保追加的描述符虚拟地址不与 `PT_LOAD[1]`（`0x11d38..0x12008`）冲突，在文件尾部补零对齐至 `0x13010` 后写入 `.8259b86f1d`，并将 `PT_LOAD[0]` 的 `p_filesz`/`p_memsz` 直接拉长至整个文件（`0x133f8`）。
* **`armeabi-v7a` 对照**（25592 字节 = `0x63f8`，全部为 A32 指令）：`.plt` `0x1140`（`0x224`）、`.text` `0x1364`（`0x1e0c`，其中 `0x1b7c..0x3170` 为静态链接的 `libgcc` 整数除法与异常展开例程）、`.kclapisniceway` `0x3170`（`0x124`）、`.rodata` `0x3408`（`0xb7`）、`.init_array` `0x4dfc`（`0x8`，`R_ARM_ABS32` 填入 `0x13a0`）、`.8259b86f1d` `0x6010`（`0x3e8`，`e_entry = 0x6010`）。

## 导出

`arm64-v8a` 的 `.dynsym` 共 28 项：5 个已定义函数、13 个外部导入函数、7 个链接器边界符号（`_edata`/`__bss_start`/`_end` 等）、3 个空/节符号。`armeabi-v7a` 共 77 项：除同组 5 个函数外，还导出了 50 个静态链入的 `libgcc` 辅助函数（`__aeabi_uidiv`、`_Unwind_*`、`__gnu_Unwind_*`）。

| arm64    | armv7    | 符号                  | 签名                                                                               | 功能                                           |
|----------|----------|-----------------------|------------------------------------------------------------------------------------|------------------------------------------------|
| `0x11d0` | `0x3170` | `_Lapis_Decrypt`      | `extern "C" void _Lapis_Decrypt(uint8_t *array, int key, int start, int size, int startIdx)` | AssetBundle 流解密；位于 `.kclapisniceway`     |
| `0xa1c`  | `0x13a0` | `_Z9init_funcv`       | `void init_func(void)`                                                             | `.init_array[0]`：输出日志后尾调用 `kcDecodeFunc` |
| `0xa4c`  | `0x13dc` | `_Z7my_initv`         | `void my_init(void)`                                                               | 空函数（单条 `ret` / `bx lr`）                 |
| `0xa50`  | `0x13e0` | `_Z12kcDecodeFuncPKc` | `void kcDecodeFunc(const char *libName)`                                           | 按 `e_entry` 描述符原地解密 `.kclapisniceway`  |
| `0x1010` | `0x19c0` | `_Z12kcgetLibAddrPKc` | `unsigned long kcgetLibAddr(const char *libName)`                                  | 解析 `/proc/<pid>/maps` 获取模块加载基址       |

* 源码以 C++ 编译，仅 `_Lapis_Decrypt` 声明为 `extern "C"` 供 P/Invoke 按名查找；其余 4 个壳函数因未加 `static` 且未启用 `-fvisibility=hidden` 而以 C++ 修饰名默认导出，库内调用经 `.plt` 转发（arm64：`0x970`/`0x990`；armv7：`0x1178`/`0x119c`）。
* 扫描 APK 内全部 24 个原生库与 DEX/IL2CPP 元数据后确认：没有任何外部模块导入或动态查找 `_Z12kc*`、`_Z9init_funcv`、`_Z7my_initv`（[libtolua.so](libtolua.so.md) 内置了独立的 C 符号版 `kcDecodeFunc`/`kcgetLibAddr`）。

## 加固

### 自解密壳

与 [libtolua.so](libtolua.so.md)、[libklabniceway.so](libklabniceway.so.md) 共用同一套加壳方案（段名 `.kclapisniceway` + 10 位十六进制随机节名 `.8259b86f1d`）：

| ABI           | `e_entry` | 加密段            | `offset` | `length` | `key`        | `key % 9` | 取反字节数 | 脱壳后 SHA-256（保留原头）                                         |
|---------------|-----------|-------------------|----------|----------|--------------|-----------|------------|--------------------------------------------------------------------|
| `arm64-v8a`   | `0x13010` | `.kclapisniceway` | `0x11d0` | `0x120`  | `0x3F23138C` | `2`       | 144 / 288  | `0BC0A9697C8BE955BD7892B90279E8DBAAAE9385422CF3FD6D5DA28D823B685F` |
| `armeabi-v7a` | `0x6010`  | `.kclapisniceway` | `0x3170` | `0x124`  | `0x73ECB360` | `5`       | 59 / 292   | `780E42EE68DB65BDF9EB1E043E215AF2A42BFC5FBD1D9E0685783312A67B3F2C` |

双 ABI 由同一份壳源码编译，运行时通过 `e_ident[EI_CLASS]`（`base + 4`）区分 32/64 位 ELF 头：

```c
__attribute__((constructor)) void init_func(void) {
    __android_log_print(ANDROID_LOG_ERROR, "JNI_TAG", "init func lapis ab");
    kcDecodeFunc("libLapis.so");
}

void kcDecodeFunc(const char *libName) {
    uintptr_t base = kcgetLibAddr(libName);           // 匹配 /proc/<pid>/maps 首行起始地址
    uint8_t ei_class = *(uint8_t *)(base + 4);        // 1 = ELFCLASS32, 2 = ELFCLASS64
    uintptr_t entry_off;
    if (ei_class == 1)      entry_off = *(uint32_t *)(base + 0x18);
    else if (ei_class == 2) entry_off = *(uint64_t *)(base + 0x18);
    else {
        __android_log_print(ANDROID_LOG_ERROR, "JNI_TAG", "error abi");
        return;
    }

    uint32_t *desc = (uint32_t *)(base + entry_off);  // { offset, length, key }
    uint8_t  *addr = (uint8_t *)(base + desc[0]);
    uint32_t  len  = desc[1], step = desc[2] % 9;
    uintptr_t page = (uintptr_t)addr & ~0xFFFUL;
    size_t    mlen = (len + ((len & 0xFFF) ? 0x2000 : 0x1000)) & ~0xFFFUL;

    int ok = 1;
    if (mprotect((void *)page, mlen, PROT_READ | PROT_WRITE | PROT_EXEC) != 0) {
        __android_log_print(ANDROID_LOG_ERROR, "JNI_PROGRESS", "mem privilege change failed");
        __android_log_print(ANDROID_LOG_INFO,  "JNITag",       "mem privilege change failed");
        ok = 0;                                       // 未提前返回，失败时继续写内存会触发 SIGSEGV
    }
    for (uint32_t i = 0; i < len; ++i) {
        if (step == 0 || i % step == 0) addr[i] = ~addr[i];
    }
    if (mprotect((void *)page, mlen, PROT_READ | PROT_EXEC) != 0) {
        __android_log_print(ANDROID_LOG_ERROR, "JNI_PROGRESS", "mem privilege change failed");
        __android_log_print(ANDROID_LOG_INFO,  "JNI_TAG",      "The second mem privilege change failed");
        ok = 0;
    }
    if (ok) {
        __android_log_print(ANDROID_LOG_INFO,  "JNI_TAG",      "Decrypt success");
    } else {
        __android_log_print(ANDROID_LOG_ERROR, "JNI_PROGRESS", "Decrypt fail");
        __android_log_print(ANDROID_LOG_INFO,  "JNI_TAG",      "Decrypt fail");
    }
}
```

### 结构伪装与代码混淆

* **入口劫持与节表伪装**：`e_entry` 指向非代码节 `.8259b86f1d`，静态反汇编器会误将其当作入口函数；`.shstrtab` 的 `sh_size` 被拉长到 `e_entry` 处，将原始节头表与填充区包裹进字符串表范围。
* **O-LLVM 控制流平坦化**：仅启用 `-fla`（分发器 `switch` 状态机），作用于含多基本块的 `kcDecodeFunc`、`kcgetLibAddr` 与 `_Lapis_Decrypt`；单基本块的 `init_func`、`my_init` 保持线性。未启用虚假控制流（`-bcf`）、指令替换（`-sub`）或字符串加密（所有 `.rodata` 字符串均为明文；arm64 中 `"The second mem privilege change failed" + 0xB` 复用后缀 `"mem privilege change failed"` 系 BFD `ld` 对 `SHF_MERGE | SHF_STRINGS` 节的常规尾部合并，armv7 `gold` 构建中两条字符串独立存放）。
* **常规 ELF 防护**：Full RELRO（`PT_GNU_RELRO` + `DF_1_NOW`，armv7 另带 `DF_BIND_NOW`）、NX 栈、栈保护（`kcgetLibAddr` 使用 `__stack_chk_fail`）、已 strip `.symtab`、无 `RPATH`/`RUNPATH`。因按需延迟加载，本库不在 `libklabniceway.so` / `libassistant1/2.so` 的内存校验和看门狗监控列表内。

## 功能点

### 调用链路

```mermaid
flowchart LR
    A["AssetBundleLoader.LoadAssetBundleInternal<br/>(encKey != 0)"] --> B["new AssetBundleStream(path, Open, encKey)"]
    B --> C["AssetBundle.LoadFromStream(stream)"]
    C --> D["AssetBundleStream.Read(array, offset, count)"]
    D --> E["IL2CPP P/Invoke 包装<br/>(libil2cpp.so @ 0x2E6819C)"]
    E --> F["libLapis.so!_Lapis_Decrypt"]
```

### `_Lapis_Decrypt`：AssetBundle 流解密

托管侧声明（`Oz.GameFramework.Runtime.Resource.AssetBundleStream`）：

```csharp
public class LapisExtern {
    // RVA: 0x2E6819C（1.5.0 arm64）
    [DllImport("Lapis")]
    public static extern void _Lapis_Decrypt(byte[] array, int key, int start, int size, int startIdx);
}
```

原生实现（`arm64` `0x11d0` / `armv7` `0x3170` 去平坦化还原，双 ABI 逻辑逐位等价）：

```c
void _Lapis_Decrypt(uint8_t *array, int key, int start, int size, int startIdx) {
    int step   = abs(key % 10) + 1;                   // 步长：1..10（取 key 个位）
    int modulo = abs((key / 10) % 10) + 1;            // 移位模数：1..10（取 key 十位）
    for (int i = start, c = startIdx; i < size; ++c, i += step) {
        int x = c * 1103515245 + 12345;               // 32 位有符号溢出
        uint32_t r = (uint32_t)(x / 65536) % 32768U;  // x < 0 时等价于 ((x + 0xFFFF) >> 16) & 0x7FFF
        uint32_t k = r % (uint32_t)modulo;            // 0..9
        array[i] ^= (uint8_t)(key >> k);
    }
}
```

* **参数语义**：`size` 是缓冲区**结束下标上限**（循环条件 `i < size`），而非待处理字节数；仅距文件起点为 `step` 整数倍的字节会被异或。
* **常数 `77880` 的成因**：源码直接套用了 ISO C 标准 `rand()` 示例 `(unsigned)((c * 1103515245 + 12345) / 65536) % 32768`，但将种子状态定义为有符号 `int`——C 有符号除法向零截断，编译器将其编译为 `x < 0 ? (x + 65535) >> 16 : x >> 16`。`arm64` 将 `12345 + 65535` 常量折叠为 `77880`（`0x13038`），`armv7` 则生成 `add r0, r0, r2, lsr #16`（`r2 = x >> 31`）。同一有符号 LCG 亦出现在托管方法 `CryptoUtility.Rand(int idx)`（`libil2cpp.so` RVA `0x2E9160C`）。
* 与 [Unity-AssetBundle.md](../assets/Unity-AssetBundle.md) 中的整包解密函数 `assetBundleDecrypt`（对应 `start = 0, size = length, startIdx = 0`）完全一致。

### 分块读取对齐

`AssetBundleStream.Read(byte[] array, int offset, int count)`（`libil2cpp.so` RVA `0x2E68010`）：

```csharp
public override int Read(byte[] array, int offset, int count) {
    int step = Math.Abs(m_Key % 10) + 1;
    long pos = Position;
    int start = (pos % step != 0) ? (int)(step - (pos % step)) : 0;
    int read = base.Read(array, offset, count);
    int startIdx = (int)(pos / step) + (pos % step != 0 ? 1 : 0); // ceil(pos / step)
    LapisExtern._Lapis_Decrypt(array, m_Key, start, array.Length, startIdx);
    return read;
}
```

```text
文件全局字节:  0     step    2*step   3*step   4*step
               |      |       |        |        |
块序号 c:      0      1       2        3        4
                      |<--- pos (Read 起点)
                      |-----|-----------|
                      0   start      start+step   (array 内偏移)
                          (c = startIdx = 3)
```

* **随机读取不变性**：`start` 为当前文件指针 `pos` 到下一个 `step` 对齐点的距离，`startIdx = ceil(pos / step)` 为该对齐点对应的全局步长块序号，使任意偏移的分块 `Read` 与整包一次性解密结果一致。
* **边界假设**：实现未在 `read <= 0` 时短路，且固定传入 `offset` 无关的 `start` 与 `size = array.Length`。若调用方传入 `offset != 0` 或 `read < array.Length`，缓冲区首尾非本次读取区间也会被原地异或；实际运行依赖 Unity `AssetBundle.LoadFromStream` 始终以 `offset = 0` 读取并仅消费前 `read` 字节。

### P/Invoke 按需加载

`libil2cpp.so` 中的 P/Invoke 包装函数（`0x2E6819C`）在首次执行时构造 `PInvokeArguments`（模块名 `"Lapis"`、符号名 `"_Lapis_Decrypt"`），交由 `il2cpp::vm::PlatformInvoke::Resolve`（`0x10B6C18`）执行 `dlopen("libLapis.so")` + `dlsym("_Lapis_Decrypt")` 并将函数指针缓存于 `.bss:0x41F3FE0`，随后传入托管 `byte[]` 首元素地址（`array + 0x20`）。因此包内无任何 ELF 以 `DT_NEEDED` 依赖 `libLapis.so`，Java 层也无 `System.loadLibrary("Lapis")` 调用。

## 引用

* [AssetBundleStream.cs](../../com.klab.lapis-1.5.0/Scripts/Oz.GameFramework.Runtime.Resource/AssetBundleStream.cs)：`[DllImport("Lapis")]` 声明与 `Read` 分块对齐实现。
* [AssetBundleLoader.cs](../../com.klab.lapis-1.5.0/Scripts/Oz.GameFramework.Runtime.Resource/AssetBundleLoader.cs)、[AssetBundleRef.cs](../../com.klab.lapis-1.5.0/Scripts/Oz.GameFramework.Runtime.Resource/AssetBundleRef.cs)：按清单 `encKey != 0` 选择 `AssetBundleStream` + `AssetBundle.LoadFromStream` 并在卸载时释放流。
* [CryptoUtility.cs](../../com.klab.lapis-1.5.0/Scripts/Oz.GameFramework.Runtime/CryptoUtility.cs)：`CryptoUtility.Rand`（RVA `0x2E9160C`）复用了同一有符号 LCG 公式。
* [LapisLibs.java](../../toolkit-java/src/main/java/xyz/bromine0x23/lapisrelights/support/LapisLibs.java)：项目内用于静态脱除 `e_entry` 描述符壳的辅助工具。
* [Unity-AssetBundle.md](../assets/Unity-AssetBundle.md)：AssetBundle 资源路径、清单密钥与离线整包解密算法。
* [README.md](README.md)、[libtolua.so.md](libtolua.so.md)、[libklabniceway.so.md](libklabniceway.so.md)：同源二进制库自解密壳对比。

## 待探究

* [ ] `_Z7my_initv` 在双 ABI 中均为空函数（`ret` / `bx lr`）且无内外引用，推测为加壳模板源码遗留的占位函数。
