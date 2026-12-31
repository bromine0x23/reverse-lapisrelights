# libUnityPlugin.so

## 概要

| 项     | 值                                                                                                 |
|--------|----------------------------------------------------------------------------------------------------|
| 功能   | IL2CPP 元数据解密插件：启动时解密 `game.dat`，首次访问时原地解码标识符；另含本作未启用的 Mono 接口 |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                         |
| 工具链 | NDK `r16b`、Android clang `5.0.300080`、API 21；静态链接 libc++ / libc++abi                        |
| 依赖   | `libc.so`、`libdl.so`；`DT_NEEDED` 另列 `liblog.so`、`libandroid.so`，未见来自后两者的符号引用     |
| 使用   | `libil2cpp.so` 动态装载，通过 `query_call_back` 获取回调 `107`、`108`                              |

## 文件

| 版本            | ABI           | 大小（字节） | SHA-256                                                            |
|-----------------|---------------|-------------:|--------------------------------------------------------------------|
| `1.3.0`–`1.5.0` | `arm64-v8a`   |    2,923,304 | `11B56970F3F157F244088C76AE37124EEA9CA918B28A9B63555FFC9FF1383205` |
| `1.3.0`–`1.5.0` | `armeabi-v7a` |    1,908,576 | `718314951AA1E758A89826939C67B5AEE3591CE1D8C94E58982EBE54D069316C` |

`1.0.3`–`1.2.0` 未包含该库。`1.3.0`–`1.5.0` 同一 ABI 的库逐版本相同，`get_version()` 返回 `1.0.1`。

### 文件结构

以 `1.5.0`、`arm64-v8a` 为例。除另有标注外，下文地址均为该样本的 ELF 虚拟地址。

| 节            | 地址      | 大小      | 说明                                                                  |
|---------------|-----------|-----------|-----------------------------------------------------------------------|
| `.text`       | `0xedb0`  | `0x32bbc` | 插件代码及静态链接的运行库                                            |
| `.rodata`     | `0x41970` | `0x2b11`  | CRC-32 表、RC4 初始置换表、版本串                                     |
| `.init_array` | `0x5c340` | `0x10`    | 首项指向 `_GLOBAL__sub_I_UnityPlugin.cpp`（`0xedbc`），初始化全局状态 |
| `.data`       | `0x5e000` | `0xc0`    | Mono 配置标志 `g_flag`                                                |
| `.bss`        | `0x5e0c0` | `0x970`   | 互斥量、去重表和 Mono 操作码映射表                                    |

`e_entry` 指向 `__on_dlclose`（`0xedb0`），负责调用 `__cxa_finalize`。该函数与上述初始化函数均为局部符号。
DWARF 记录的编译目录为 `E:\UPS\msvc`，源文件包括 `..\src\UnityPlugin\UnityPlugin.cpp`、
`..\src\3rd\crc\crc32.cpp` 和 `..\src\3rd\xxtea\xxtea.c`。

## 导出

下表列出插件及其工具代码的 17 个函数，省略 C++ 运行库符号。地址按 ARM64 / ARMv7 排列，后者保留 Thumb 标志位。
`query_call_back`、`get_version`、`xxtea_encrypt` 和 `xxtea_decrypt` 使用未修饰名称，其余列出 C++ 解修饰后的名称。签名为逆向还原。

| 地址                 | 符号                         | 签名                                                                                                | 功能               |
|----------------------|------------------------------|-----------------------------------------------------------------------------------------------------|--------------------|
| `0x102b0` / `0xc63d` | `query_call_back`            | `void *query_call_back(int op)`                                                                     | 按操作码返回回调   |
| `0x102f4` / `0xc671` | `get_version`                | `const char *get_version()`                                                                         | 返回插件版本串     |
| `0xf694` / `0xbaf1`  | `il2cpp_get_global_metadata` | `char *il2cpp_get_global_metadata(const char *path)`                                                | 读取并解密元数据   |
| `0xf9e4` / `0xbe95`  | `il2cpp_get_string`          | `void il2cpp_get_string(char *s, int index)`                                                        | 原地解码标识符     |
| `0xffc4` / `0xc2b1`  | `mono_get_assembly_csharp`   | `void mono_get_assembly_csharp(char **buf, int *len, const char *arg, CallBackFuncInfo *table)`     | 提取程序集载荷     |
| `0xfda8` / `0xc139`  | `init_callback_func_info`    | `bool init_callback_func_info(char **blob, int size, CallBackFuncInfo *table)`                      | 注册 Mono 回调     |
| `0xfb98` / `0xbfcd`  | `mono_get_method`            | `void mono_get_method(char *s, int len)`                                                            | 解码方法名         |
| `0xfd48` / `0xc0f9`  | `mono_get_string_heap`       | `void mono_get_string_heap(char *s, int len)`                                                       | 还原字符串堆条目   |
| `0xfd90` / `0xc125`  | `mono_get_opcode`            | `int mono_get_opcode(int op)`                                                                       | 映射操作码         |
| `0xfb88` / `0xbfbd`  | `mono_metadata_encrypt`      | `uint32_t mono_metadata_encrypt()`                                                                  | 返回元数据加密标志 |
| `0xf4d0` / `0xb9c5`  | `read_file_size`             | `bool read_file_size(const char *path, uint32_t &size)`                                             | 取文件大小         |
| `0xf548` / `0xba09`  | `read_file_to_buffer`        | `bool read_file_to_buffer(const char *path, uint8_t *buf, uint32_t size)`                           | 读入文件           |
| `0xf624` / `0xba9d`  | `get_game_data_from_mem`     | `bool get_game_data_from_mem(uint8_t *buf, int len, uint32_t magic, uint8_t **out, uint32_t &size)` | 按标记查找记录     |
| `0xee80` / `0xb4e5`  | `crc32`                      | `uint32_t crc32(uint8_t *data, size_t len)`                                                         | 计算 CRC-32        |
| `0xeec0` / `0xb521`  | `crc32_ex`                   | `uint32_t crc32_ex(uint8_t *data, size_t len, uint32_t crc)`                                        | 续算 CRC-32        |
| `0xeefc` / `0xb555`  | `xxtea_encrypt`              | `void *xxtea_encrypt(const void *data, size_t len, const char key[16], size_t *outLen)`             | XXTEA 加密         |
| `0xf1d8` / `0xb779`  | `xxtea_decrypt`              | `char *xxtea_decrypt(const void *data, size_t len, const char key[16], size_t *outLen)`             | XXTEA 解密         |

## 加固

无。库自身保留 `.symtab` 和 DWARF 调试信息。

## 功能点

### `query_call_back`：回调分派

以下地址默认指 `1.5.0`、`arm64-v8a` 的 ELF 虚拟地址。图中地址属于 `libil2cpp.so`。

```text
MetadataCache::Initialize (0x106e8cc)
  ├─ InitUnityPlugin (0x106e830)
  │    └─ dlopen("libUnityPlugin.so") → dlsym("query_call_back") → 查询 107、108
  └─ MetadataLoader::LoadMetadataFile (0x106f060)
       ├─ Metadata/game.dat → 107 → 内存中的元数据镜像
       └─ 插件不可用或加载失败 → 尝试 Metadata/global-metadata.dat

MetadataCache::GetStringFromIndex (0x1064364)
  └─ 若已设置 108 → 解码指定名称 → 返回原地址
```

文件选择和失败回退由 `libil2cpp.so` 负责。加载失败后重试明文文件时，它会清空字符串回调。
`1.0.3`–`1.2.0` 的运行时已有插件分支，但包内没有该库和 `game.dat`，使用明文元数据。
本作未见通过 `DT_NEEDED`、JNI 或托管 `DllImport` 引用该插件。

`query_call_back(int op)` 返回函数指针；未列出的操作码返回 `NULL`。

| 操作码         | 返回的函数                   | 用途                               |
|----------------|------------------------------|------------------------------------|
| `107` / `0x6B` | `il2cpp_get_global_metadata` | 读取文件，返回新分配的元数据缓冲区 |
| `108` / `0x6C` | `il2cpp_get_string`          | 按池内偏移去重，原地还原一个标识符 |
| `100` / `0x64` | `mono_get_assembly_csharp`   | Mono 后端入口，本作未启用          |

### `il2cpp_get_global_metadata`：读取 `game.dat`（107）

`char *il2cpp_get_global_metadata(const char *path)` 接收完整路径。APK 内文件为
`assets/bin/Data/Managed/Metadata/game.dat`。

容器由连续的小端记录组成。每条记录的前两个 `uint32_t` 分别是 `magic` 和载荷字节数 `size`，
随后 8 字节在查找时跳过。载荷从记录头 `+0x10` 开始，下一条记录紧接在载荷之后。

| 记录头偏移 | `magic`      | 载荷偏移 |            `size` | `1.3.0`–`1.5.0` 样本内容       |
|------------|--------------|----------|------------------:|--------------------------------|
| `0x00`     | `0x4C27FF5D` | `0x10`   |                16 | 首记录，回调不使用其载荷       |
| `0x20`     | `0x567FE814` | `0x30`   |                 4 | RC4 密钥，各版本不同           |
| `0x34`     | `0xBCFAF088` | `0x44`   | 文件大小 − `0x44` | 元数据密文，恰好延伸至文件末尾 |

上述偏移是样本值。插件读入整个文件后，分别从头按 `magic` 查找密文和密钥，长度均取各自的 `size`。
文件读取失败、记录缺失、长度为零或分配失败时返回 `NULL`。成功时执行标准 RC4（KSA + PRGA），
释放文件缓冲区并返回解密结果。回调本身不校验结果的 `0xFAB11BAF` 魔数。

`107` 调用 `read_file_to_buffer`，文件大小查询和记录查找则在函数内完成。
RC4 实现来自 `encryptlib.h`，内联于两个后端入口；ARM64 的 S 盒初值表（`00`–`FF`）位于 `0x41d70`。
此时元数据表和 C# 字符串字面量已可读，但类型名、方法名等仍需解码。

### `il2cpp_get_string`：按需解码标识符（108）

`void il2cpp_get_string(char *s, int index)` 的两个参数指向同一条名称：
`index` 是相对 `string` 池起点的**字节偏移**，`s = metadata + stringOffset + index`。
它不处理 `stringLiteralData` 中的 C# 字符串字面量。

```cpp
// 等价伪代码；锁覆盖查重、登记和写回全过程。
void il2cpp_get_string(char *s, int index) {
    std::lock_guard<std::mutex> lock(g_metadata_string_mutex);
    if (!g_il2cpp_string_index_table.insert(index).second)
        return;

    uint8_t key = index % 255;
    do {
        key ^= static_cast<uint8_t>(*s);
        *s++ = static_cast<char>(key);
    } while (key != 0);
}
```

首字节与 `index % 255` 异或，后续字节与**前一个明文字节**异或。只有解出的 `NUL` 才结束当前条目。
原地写回会覆盖密文，因此再次访问相同偏移时必须跳过解码。

### 离线核对

[离线脚本](../../bin/decrypt_global_metadata.py) 在 RC4 后读取元数据头的 `stringOffset`（`+0x18`）
和 `stringCount`（`+0x1C`，单位为字节），从池首顺序解码到池尾。每遇到明文 `NUL`，
以下一字节的池内偏移重新计算初值。详见 [global-metadata.dat](global-metadata.dat.md)。

三个样本的 RC4 输出均以 `AF 1B B1 FA 18 00 00 00` 开头（元数据版本 `24`），首条名称均为 `mscorlib`。

| 游戏版本 | RC4 输出（字节） | `stringOffset` | `stringCount` | 解出的 `NUL` 数 |
|----------|-----------------:|---------------:|--------------:|----------------:|
| `1.3.0`  |       11,729,256 |      `0xAE3CC` |     1,388,704 |          78,692 |
| `1.4.0`  |       11,732,104 |      `0xAE668` |     1,389,152 |          78,714 |
| `1.5.0`  |       11,748,184 |      `0xAEA44` |     1,390,296 |          78,775 |

末列统计顺序解码的条目数，包含空串。`1.5.0` 中有 186 条含可打印 ASCII 范围以外的字节，
不能把总数直接当作可读名称数或运行时回调次数。

**双 ABI 一致性核对**：逐函数比对 `arm64-v8a` 与 `armeabi-v7a` 全部 13 个插件/工具函数的记录魔数
（`0x567FE814`/`0xBCFAF088`、`0x3AB7E657`/`0x7EC17A83`、`0x738E1C4A`/`0xDFDA8E83`）与 PLT/符号调用序列，
确认双 ABI 解密逻辑完全等价；ARMv7 仅在 `il2cpp_get_global_metadata` 与 `mono_get_assembly_csharp` 的
RC4 KSA 模运算处多出 `__aeabi_uidivmod@plt` 调用，其余差异均为常规 ABI 映射
（`_Znam`/`_Znaj`、`memset`/`__aeabi_memclr*`、`memcpy`/`__aeabi_memcpy`）。

### Mono 后端（本作未启用）

以下为静态分析结果。`mono_get_assembly_csharp` 先调用 `init_callback_func_info` 注册回调，
成功后才提取程序集载荷。第三个参数仅检查非空。两步沿用上文的记录格式。

#### 回调注册

`init_callback_func_info` 取记录 `0x738E1C4A` 的载荷首字节写入 `g_flag`，再遍历调用方提供的
`CallBackFuncInfo` 数组。每项起始处为 32 位 `type`，后接按指针宽度对齐的函数指针槽地址 `ppfn`。
插件写入 `*ppfn`，遇到 `type == 0` 结束并返回成功。

| ABI           | `ppfn` 偏移 | 每项步长 | 读指针 / 移至下一项的指令地址 |
|---------------|------------:|---------:|-------------------------------|
| `arm64-v8a`   |     `+0x08` |   `0x10` | `0xfe78` / `0xfe7c`           |
| `armeabi-v7a` |     `+0x04` |   `0x08` | `0xc1c4` / `0xc1c6`           |

下表的 `type` 是数组项编号，不能直接传给 `query_call_back`。对应标志位未置位时写入 `NULL`。

| `type`         | `g_flag` 掩码 | 回调                    | 行为                                                            |
|----------------|---------------|-------------------------|-----------------------------------------------------------------|
| `0x65`         | `0x04`        | `mono_get_method`       | 以 `len % 255` 开始链式异或，处理固定 `len` 字节，按地址去重    |
| `0x66`         | `0x08`        | `mono_get_string_heap`  | 首字节非零时将其清零，再从 `i = 1` 起依次执行 `s[i] ^= s[i-1]`  |
| `0x67`         | `0x02`        | `mono_get_opcode`       | 注册时从 `0xDFDA8E83` 复制映射表；仅 `0`–`9` 查表，其余原样返回 |
| `0x68`         | `0x10`        | `mono_metadata_encrypt` | 返回 `(g_flag >> 4) & 1`                                        |
| `0x69`、`0x6A` | —             | `NULL`                  | 不提供回调                                                      |

#### 程序集载荷

`0x3AB7E657` 记录的**载荷本身**是输入数据，记录头的 `size` 是输出长度。`0x7EC17A83` 决定如何返回：

| 密钥记录       | `mono_get_assembly_csharp` 的处理                                  |
|----------------|--------------------------------------------------------------------|
| 存在且非空     | 分配新缓冲区，RC4 解密后更新 `*buf` 和 `*len`                      |
| 未找到         | 直接将 `*buf` 指向原记录载荷，更新 `*len`（`0x100b4` → `0x10274`） |
| 存在但长度为零 | 直接返回，不更新输出（`0x100c0`）                                  |

### 其他工具函数

以下工具未见用于本作元数据解密：

* `crc32` / `crc32_ex`：表驱动的反射式 CRC-32，查找表位于 `0x41970`，后者支持续算。
* `xxtea_*`：`delta = 0x9E3779B9`，轮数为 `6 + 52/n`，`n` 为 32 位字数。
  16 字节密钥在首个 `NUL` 后补零；加密前在末字存入明文长度，解密时检查 `4n − 7 ≤ len ≤ 4n − 4`。

### 全局状态（ARM64）

| 地址      | 符号                          | 类型与用途                             |
|-----------|-------------------------------|----------------------------------------|
| `0x5e0e8` | `g_metadata_string_mutex`     | `std::mutex`，保护 IL2CPP 名称解码     |
| `0x5e228` | `g_il2cpp_string_index_table` | `std::set<int>`，已处理的池内偏移      |
| `0x5e008` | `g_flag`                      | 32 位 Mono 标志，初值 `0xFFFFFFFF`     |
| `0x5e110` | `g_opcode`                    | `uint8_t[256]`，Mono 操作码映射表      |
| `0x5e0c0` | `g_method_mutex`              | `std::mutex`，保护 Mono 方法名解码     |
| `0x5e210` | `g_method_table`              | `std::set<void *>`，已处理的方法名地址 |

## 引用

* [libil2cpp.so](libil2cpp.so.md)：`InitUnityPlugin` 动态装载插件，`MetadataLoader` 和 `MetadataCache` 分别调用 `107` 和 `108`。
* [global-metadata.dat](global-metadata.dat.md)：`1.3.0` 起，插件读取 `assets/bin/Data/Managed/Metadata/game.dat` 还原元数据。

## 待探究

* [ ] 确认 SDK 厂商及产品名称。现有编译路径（`E:\UPS\msvc`）和版本串（`1.0.1`）在公开资料中未检索到确切归属。
* [ ] 验证 Mono 分支输出是否为 PE 程序集。本作的 `game.dat` 不含 `0x3AB7E657` 记录。
