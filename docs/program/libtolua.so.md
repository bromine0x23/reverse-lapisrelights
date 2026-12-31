# libtolua.so

## 概要

| 项     | 值                                                                                                                                                                                                           |
|--------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 功能   | `tolua_runtime 1.0.8.584`（`tolua.version = "1.0.7"`）+ 定制版 OpenResty `luajit2`（基线提交 `0fe9339b`，私有字节码格式、XOR 流加解密、源码解析门控）+ 内置 C 扩展库；加载时自解密 `.luaniceway`             |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                                                                                                                   |
| 工具链 | arm64：`Android clang 5.0.300080` + CRT `GCC 4.9.x 20150123`（NDK `r16b`，BFD `ld`）；armv7：`GCC 4.9 20140827` + CRT `GCC 4.8`（`gold 1.11`，Thumb-2 + A32）；VM 汇编由 `DynASM 1.4.0` 生成；无 O-LLVM 混淆 |
| 依赖   | `libc.so`、`libm.so`、`libstdc++.so`、`libdl.so`（arm64 导入 162 项，armv7 导入 160 项）                                                                                                                     |
| 使用   | 托管侧 `LuaInterface.LuaDLL`（`version = "1.0.7.386"`）以 `[DllImport("tolua")]` 绑定全部 C API，在 `LuaManager.Awake()` 创建 `LuaState` 时经 IL2CPP P/Invoke 首次按需加载                                   |

## 文件

| 版本            | ABI           | 大小   | SHA-256                                                            |
|-----------------|---------------|--------|--------------------------------------------------------------------|
| `1.0.3`–`1.5.0` | `arm64-v8a`   | 742416 | `782C99B9103C002D78898EEE9FACA0029E2C4AE76AC63AF604B85972A9C6835A` |
| `1.0.3`–`1.5.0` | `armeabi-v7a` | 525328 | `C762AEDA5C9190DE0707F49DC7DCB107DB9EE928C5A1E1908EBC65F52FC024FA` |

`1.0.3`–`1.5.0` 全 7 个版本、双 ABI 逐字节一致，未随游戏版本重编译。除特别注明外，下文地址均为 `arm64-v8a` 的 RVA。

### 文件结构

以 `arm64-v8a`（742416 字节 = `0xb5410`，GNU Build ID `b03cdceaadf32b313b20d65942bcff3b55a91508`）为例：

| 节                   | 虚拟地址  | 文件偏移  | 大小      | 说明                                                                            |
|----------------------|-----------|-----------|-----------|---------------------------------------------------------------------------------|
| `.note.gnu.build-id` | `0x1c8`   | `0x1c8`   | `0x24`    | GNU Build ID                                                                    |
| `.hash`              | `0x1f0`   | `0x1f0`   | `0x10e4`  | SysV 符号哈希表                                                                 |
| `.dynsym`            | `0x12d8`  | `0x12d8`  | `0x3450`  | 558 项动态符号                                                                  |
| `.dynstr`            | `0x4728`  | `0x4728`  | `0x1b65`  | 动态字符串表                                                                    |
| `.rela.dyn`          | `0x6750`  | `0x6750`  | `0x65b8`  | 数据重定位；填写 `.init_array[0]` 与 `.fini_array[0]`                           |
| `.rela.plt`          | `0xcd08`  | `0xcd08`  | `0x21a8`  | PLT 函数重定位                                                                  |
| `.plt`               | `0xeeb0`  | `0xeeb0`  | `0x1690`  | 导入与全局符号跳板（库内调 `kcgetLibAddr`/`kcDecodeFunc` 等亦经 PLT）           |
| `.text`              | `0x10540` | `0x10540` | `0x7ecc8` | **明文**：自解密桩、tolua 主体、LuaJIT VM/编译器/标准库、内置扩展库             |
| `.luaniceway`        | `0x8f208` | `0x8f208` | `0x28bc`  | **加密**：tolua 索引/初始化子集、`lj_load.c` 读写与解析门控辅助函数             |
| `.rodata`            | `0x91ad0` | `0x91ad0` | `0x7718`  | 字符串、常量、`lj_bc_mode`（`0x95010`）、内嵌库定义表（`lj_lib_init_*`）        |
| `.eh_frame_hdr`      | `0x991e8` | `0x991e8` | `0x10b4`  | 异常帧二分索引                                                                  |
| `.eh_frame`          | `0x9a2a0` | `0x9a2a0` | `0x4e50`  | 异常展开帧                                                                      |
| `.init_array`        | `0xafcf0` | `0x9fcf0` | `0x10`    | 文件中为 `0`，由 `R_AARCH64_ABS64` 填入 `[0] = 0x107b8`（`init_func`）          |
| `.fini_array`        | `0xafd00` | `0x9fd00` | `0x10`    | `R_AARCH64_RELATIVE` 填入 `[0] = 0x105e0`（`__cxa_finalize` 桩）                |
| `.data.rel.ro`       | `0xafd10` | `0x9fd10` | `0x2540`  | `luaL_openlibs` 库表、`lj_lib_cf_*` 函数表、tolua 注册表                        |
| `.dynamic`           | `0xb2250` | `0xa2250` | `0x200`   | `SONAME = libtolua.so`，`FLAGS_1 = DF_1_NOW`                                    |
| `.got`               | `0xb2450` | `0xa2450` | `0xba8`   | 全局偏移表                                                                      |
| `.data`              | `0xb3000` | `0xa3000` | `0xa38`   | `toluaflags`（`0xb3008`）等                                                     |
| `.bss`               | `0xb3a40` | `0xa3a38` | `0x1248`  | tolua tag 地址（`0xb3a58`）、`string.dump` 累计偏移 `g_dump_off`（`0xb4a28`）等 |
| `.comment`           | —         | `0xa3a38` | `0x71`    | 编译器与 `DynASM 1.4.0` 版本标识                                                |
| `.shstrtab`          | —         | `0xa3aa9` | `0x11567` | 真实节名止于 `0xa3b86`；声明长度被加壳器拉长至 `0xb5010`                        |
| `.4b27a707e3`        | `0xb5010` | `0xb5010` | `0x3e8`   | 自解密描述符（前 12 字节有效，其余为 `0`），`e_entry` 指向此处                  |

```text
文件偏移:  0x00000          0x9fcf0..0xa3a38  0xa3b88..0xa41c8  0xa41c8..0xb5010     0xb5010..0xb53f8  0xb53f8..0xb5410
          +----------------+-----------------+-----------------+--------------------+-----------------+----------------+
          | ELF头/代码/只读 | RW数据段镜像     | 原始节头表(SHT)  | 全零填充 (~69 KB)  | .4b27a707e3     | 24B 尾部附加字 |
          +----------------+-----------------+-----------------+--------------------+-----------------+----------------+
PT_LOAD0: |<============================= R+X (vaddr 0x0..0xb53f8) =============================>|
PT_LOAD1:                  |<== R+W (vaddr 0xafcf0..0xb4c88) =>|
```

* **段映射关系**：`PT_LOAD[0]` 以 `R+X` 覆盖 `0x0..0xb53f8`，故 `.4b27a707e3` 虽无 `SHF_EXECINSTR` 标志，运行时仍随代码段直接映射；`PT_LOAD[1]` 将 `0xafcf0` 起的数据区映射为 `R+W`（
  `PT_GNU_RELRO` 在重定位后将 `0xafcf0..0xb3000` 收紧为只读）。文件末尾 `0xb53f8..0xb5410` 另有 24 字节加壳器附加数据（3 组 `uint64(4)`，双 ABI 相同，不参与映射）。
* **`armeabi-v7a` 对照**（525328 字节 = `0x80410`）：含 `.interp`（`"/system/bin/linker"`）与 `.note.gnu.gold-version`（`"gold 1.11"`），`DT_FLAGS = DF_SYMBOLIC | DF_BIND_NOW`；关键节布局为
  `.plt` `0x8b90`（`0x6e0`）、`.text` `0x9270`（`0x69474`）、`.luaniceway` `0x726e8`（`0x1ef8`）、`.rodata` `0x75708`（`0x6248`，`lj_bc_mode` 位于 `0x7951c`）、`.init_array` `0x7d6c8`（
  `[0] = 0x9301`）、`.data` `0x7e000`（`0x618`，`toluaflags` 位于 `0x7e008`）、`.bss` `0x7e618`（`0xf78`，`g_dump_off` 位于 `0x7f58c`）、同名描述符节 `.4b27a707e3` `0x80010`（`0x3e8`）。

## 导出

* `arm64-v8a` 的 `.dynsym` 共 **558 项**：385 个已定义函数（`.text` 370、`.luaniceway` 15）、1 个已定义数据对象（`toluaflags`）、162 个外部导入（161 个函数 + 1 个数据对象）、7 个链接器边界绝对符号、2
  个节符号、1 个索引 `0` 空符号。
* `armeabi-v7a` 共 **679 项**：514 个已定义函数（`.text` 499，较 arm64 多出的符号为静态链入的 `libgcc` 软浮点/整除/展开例程 `__aeabi_*`、`_Unwind_*`；`.luaniceway` 15）、1 个数据对象（
  `toluaflags`）、160 个外部导入、3 个边界绝对符号、1 个空符号。

与自解密、脚本加载及定制扩展直接相关的核心导出符号：

| arm64     | armv7     | 符号                | 签名                                                                                  | 功能                                                                  |
|-----------|-----------|---------------------|---------------------------------------------------------------------------------------|-----------------------------------------------------------------------|
| `0x107b8` | `0x9301`  | `init_func`         | `void init_func(void)`                                                                | `.init_array[0]`：尾调用 `kcDecodeFunc("libtolua.so")`                |
| `0x106f8` | `0x9435`  | `kcDecodeFunc`      | `void kcDecodeFunc(const char *libName)`                                              | 按 `e_entry` 描述符原地解密 `.luaniceway`                             |
| `0x1061c` | `0x9395`  | `kcgetLibAddr`      | `uintptr_t kcgetLibAddr(const char *libName)`                                         | 扫描 `/proc/<pid>/maps` 获取模块基址                                  |
| `0x11060` | `0x9af5`  | `tolua_loadbuffer`  | `int tolua_loadbuffer(lua_State *, const char *, int, const char *)`                  | 托管 `LuaDLL.luaL_loadbuffer` 入口，转调 `luaL_loadbuffer`            |
| `0x494b4` | `0x33590` | `luaL_loadbuffer`   | `int luaL_loadbuffer(lua_State *, const char *, size_t, const char *)`                | `mode = NULL` 转调 `luaL_loadbufferx`（**解密路径**）                 |
| `0x49488` | `0x3355c` | `luaL_loadbufferx`  | `int luaL_loadbufferx(lua_State *, const char *, size_t, const char *, const char *)` | 以解密 reader（`0x917d0` / `0x742a4`）调用 `lua_loadx`                |
| `0x494e8` | `0x335e0` | `luaL_loadstring`   | `int luaL_loadstring(lua_State *, const char *)`                                      | 转调 `luaL_loadstringx`（**明文源码路径**）                           |
| `0x494bc` | `0x335ac` | `luaL_loadstringx`  | `int luaL_loadstringx(lua_State *, const char *, size_t, const char *, const char *)` | 以明文 reader（`0x917b0` / `0x74288`）调 `lua_loadx_forstr`           |
| `0x91a08` | `0x744b8` | `lua_loadx_forstr`  | `int lua_loadx_forstr(lua_State *, lua_Reader, void *, const char *, const char *)`   | 位于 `.luaniceway`：置源码解析放行位后调 `cpparser`                   |
| `0x12df8` | `0xad69`  | `tolua_openlibs`    | `void tolua_openlibs(lua_State *)`                                                    | 打开标准库并注册 tolua 注册表槽位、`int64`/`uint64`、`Mathf`、`tolua` |
| `0x12d9c` | `0xad29`  | `tolua_openlualibs` | `int tolua_openlualibs(lua_State *)`                                                  | 保护调用注册 Unity 值类型与 `Update` 回调辅助                         |
| `0x3fc40` | `0x2abac` | `lua_setexdata`     | `void lua_setexdata(lua_State *L, void *exdata)`                                      | OpenResty 扩展：写 `L->exdata`（arm64 `L+0x60` / armv7 `L+0x34`）     |
| `0x3fc48` | `0x2abb4` | `lua_getexdata`     | `void *lua_getexdata(lua_State *L)`                                                   | OpenResty 扩展：读 `L->exdata`                                        |
| `0x30a18` | `0x1e164` | `lj_str_indep_hash` | `uint32_t lj_str_indep_hash(const GCstr *str)`                                        | 计算 `GCstr` 的确定性 lookup3 哈希                                    |

按 `arm64-v8a` 已定义函数前缀统计（共 385 个）：

| 分组        | 数量 | 内容                                                                                                               |
|-------------|------|--------------------------------------------------------------------------------------------------------------------|
| `tolua_*`   | 101  | tolua# 运行时（类/模块/引用表/值类型拆装箱/生命周期回调等）                                                        |
| `lua_*`     | 90   | Lua 5.1 / LuaJIT C API（含新增 `lua_loadx_forstr`、`lua_getexdata`、`lua_setexdata`）                              |
| `luaL_*`    | 45   | 辅助库 API（含新增 `luaL_loadstringx`）                                                                            |
| `luaopen_*` | 18   | 10 个内置标准库 + 8 个第三方 C 扩展库入口                                                                          |
| `luaJIT_*`  | 5    | `luaJIT_setmode`、`luaJIT_profile_{start,stop,dumpstack}`、`luaJIT_version_2_1_0_beta3`                            |
| 其它        | 126  | LuaSocket / MIME / cjson / LPeg 内部导出函数、`recff_thread_exdata`、`lj_str_indep_hash`、壳函数 `init_func`/`kc*` |

静态编译进本库的第三方 C 扩展：

| 入口符号                                    | 组件与版本                        | 托管侧注册方式（`LuaManager.OpenLibs`）               |
|---------------------------------------------|-----------------------------------|-------------------------------------------------------|
| `luaopen_pb`                                | `lua-protobuf`（protoc-gen-lua）  | `luaState.OpenLibs(LuaDLL.luaopen_pb)`                |
| `luaopen_struct`                            | `lua-struct`                      | `luaState.OpenLibs(LuaDLL.luaopen_struct)`            |
| `luaopen_lpeg`                              | LPeg `0.10`                       | `luaState.OpenLibs(LuaDLL.luaopen_lpeg)`              |
| `luaopen_cjson` / `luaopen_cjson_safe`      | Lua CJSON `2.1.0`                 | 打开后写入 `_LOADED["cjson"]` / `["cjson.safe"]`      |
| `luaopen_socket_core` / `luaopen_mime_core` | LuaSocket `3.0-rc1`、MIME `1.0.3` | 注册至 `package.preload["socket.core" / "mime.core"]` |

## 加固

### 自解密壳

与 [libLapis.so](libLapis.so.md)、[libklabniceway.so](libklabniceway.so.md) 共用同一套 `e_entry` 描述符自解密方案（见 [README.md](README.md)）：

| ABI           | `e_entry` | 加密段        | `offset`  | `length` | `key`        | `key % 9` | 取反字节数    | 静态脱壳后 SHA-256（保留原头）                                     |
|---------------|-----------|---------------|-----------|----------|--------------|-----------|---------------|--------------------------------------------------------------------|
| `arm64-v8a`   | `0xb5010` | `.luaniceway` | `0x8f208` | `0x28bc` | `0x1FBADBE6` | `0`       | 10428 / 10428 | `EAEFD3D384CF3AD8BB3FAEA79CA467821F131BC053BBEBA96BF289C9060A1785` |
| `armeabi-v7a` | `0x80010` | `.luaniceway` | `0x726e8` | `0x1ef8` | `0x49175688` | `3`       | 2643 / 7928   | `441EEEEC7A7C65C914F44A9EA5A9904D33CA31B12523076BE087CC3BCB690EFE` |

```c
void init_func(void) {
    kcDecodeFunc("libtolua.so");
}

void kcDecodeFunc(const char *libName) {
    uintptr_t base = kcgetLibAddr(libName);           // 首条匹配 /proc/<pid>/maps 的起始地址
    uint32_t *desc = (uint32_t *)(base + *(uint32_t *)(base + 0x18)); // 直接按 32 位读 e_entry 低字
    uint8_t  *addr = (uint8_t *)(base + desc[0]);
    uint32_t  len  = desc[1], step = desc[2] % 9;
    uintptr_t page = (uintptr_t)addr & ~0xFFFUL;
    size_t    size = (((len & 0xFFF) ? 0x2000 : 0x1000) + len) & ~0xFFFUL;

    mprotect((void *)page, size, PROT_READ | PROT_WRITE | PROT_EXEC);
    for (uint32_t i = 0; i < len; ++i) {
        if (step == 0 || i % step == 0) addr[i] = ~addr[i];
    }
    mprotect((void *)page, size, PROT_READ | PROT_EXEC);
}
```

* 与 `libLapis.so` 的 C++ O-LLVM 壳不同，本库的壳以纯 C 编译、**未套用 O-LLVM 平坦化**，也未链接 `liblog.so` 输出日志；库内对 `kcDecodeFunc` / `kcgetLibAddr` 的调用经由 `.plt` 跳板（arm64
  `0x102b0` / `0x10260`）转发。

### 受保护的 `.luaniceway` 段

游戏并未迁移整份目标文件，而是将 `tolua.c` 的元方法/初始化子集与 `lj_load.c` 的核心静态加载辅助函数按符号归入 `.luaniceway`（约 50 个函数；`armeabi-v7a` 下前部 `tolua.c` 函数为
Thumb-2，`0x74288` 起 `lj_load.c` 函数切换为 A32）：

| arm64 范围          | armv7 范围          | 内容                                                                                                                                                                                                                                                                                                       |
|---------------------|---------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `0x8f208`–`0x90278` | `0x726e8`–`0x73b14` | tolua 表/对象索引、`class_index_event`/`newindex`、错误格式化等 14 个静态函数                                                                                                                                                                                                                              |
| `0x90278`–`0x90ea0` | `0x73b14`–`0x741f0` | 14 个 `tolua_open*` / `tolua_setluabaseridx` 导出函数 + 3 个内部元方法/traceback 实现（arm64 `0x9030c` / `0x9045c` / `0x9076c`）                                                                                                                                                                           |
| `0x90ea0`–`0x91ac4` | `0x741f0`–`0x74570` | 值类型注册闭包（`0x90ea0`）、`Mathf` 辅助，以及 `lj_load.c` 的 5 个加载核心函数：`reader_string`（`0x917b0` / `0x74288`）、**`decrypt_reader`**（`0x917d0` / `0x742a4`）、**`cpparser`**（`0x91860` / `0x74338`）、`reader_file`（`0x9194c` / `0x74418`）、**`lua_loadx_forstr`**（`0x91a08` / `0x744b8`） |

其设计意图是将“内存缓冲区 XOR 解密”与“禁止 `lua_loadx` 解析明文源码”两处关键逻辑同时藏入加密段，静态分析未脱壳镜像时只能看到明文 `.text` 中的外层包装 `luaL_loadbufferx`。

### 结构伪装与常规防护

* **节表伪装**：`e_entry` 指向尾部非代码节 `.4b27a707e3`；`.shstrtab` 声明大小被放大至 `e_entry`，吞并原始节头表与页对齐零填充区。
* **常规 ELF 防护**：Full RELRO（`PT_GNU_RELRO` + `DF_1_NOW`，armv7 另带 `DF_SYMBOLIC | DF_BIND_NOW`）、NX 栈、栈保护（`__stack_chk_fail`）、已 strip `.symtab`、无 `RPATH`/`RUNPATH`。
* **外部监控边界**：本库**不在** [libklabniceway.so](libklabniceway.so.md) 的 4 库可执行节校验和列表（`libil2cpp.so`、`libc.so`、`libart.so`、`libklbsqlite3.so`）内，亦不受
  `libassistant1/2.so` 监控。

## 功能点

### 脚本资源封装、校验与加载链路

游戏将“外层签名校验 + 请求防篡改抽样”放在托管层 [LuaResLoader](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/LuaResLoader.cs)（`libil2cpp.so` `0x1F83C70`–`0x1F84A50`
），而将“字节码流解密 + 私有格式解析”下沉到原生层 `libtolua.so`，保证明文字节码不会出现在托管堆 `byte[]` 中：

```mermaid
flowchart TD
    A["LuaManager.StartMain → GetCommonKey()<br/>加载 StreamingAssets/icon-show.png (600×600)<br/>Unity 底行优先每 36000 像素取 R 通道拼成 LuaDesKey = '4433227890'"] --> D
    B["ToLua.Loader / LuaState.DoFile<br/>调用 LuaResLoader.ReadFile(fileName)"] --> C["ReadResourceFile (0x1F841FC)<br/>按 IntPtr.Size 选择 LuaJIT64/ 或 LuaJIT32/ 加载 TextAsset.bytes"]
    C --> D["LuaResLoader.DecryptLuaFile (0x1F83D14)<br/>校验前 20B SHA1 与后 32B MD5 签名，剥离头尾返回密文主体"]
    D --> E["登记 luaHashTable['LuaJIT64/' + path] = SHA1Hex(密文主体)<br/>供 SecurityUtil.GetLuaHash → GetRadLuaHash(3) 生成通信签名"]
    D --> F["LuaDLL.luaL_loadbuffer → libtolua.so!tolua_loadbuffer<br/>→ luaL_loadbufferx → lua_loadx(..., decrypt_reader, ...)"]
    F --> G["decrypt_reader (0x917d0) 原地异或解密<br/>→ cpparser (0x91860) → lj_bcread (0x4859c) 解析 'PO\\x82' 字节码"]
```

AssetBundle 中每份 Lua 资源（`assets/products/resources/luajit64/` 与 `luajit32/`）采用三段式封装，由 `LuaResLoader.DecryptLuaFile`（`libil2cpp.so` RVA `0x1F83D14`）校验并拆包：

```text
+---------------------------+----------------------------------------+-----------------------------------------------+
| sha1Header (20 B)         | encryptedBody (N - 52 B)               | md5Footer (32 B ASCII)                        |
| SHA1(encryptedBody)       | 经 0xABCDEF 密钥流异或的 'PO\x82' 字节码 | UpperHex(MD5(UTF8(DecodeUTF8(sha1Header)      |
|                           |                                        |              + "4433227890")))                |
+---------------------------+----------------------------------------+-----------------------------------------------+
```

* **32 字节尾部 MD5 的精确生成算法**：将前 20 字节原始二进制 `sha1Header` 直接送入 `Encoding.UTF8.GetString(sha1Header)`（非法 UTF-8 序列按 Unity 2019.4 / .NET Framework 4.x
  `UTF8Encoding` 规则替换为 `U+FFFD`），拼接 `icon-show.png` 隐写提取的 10 位十进制密钥 `"4433227890"` 后，调用 `CryptographyUtil.GetMd5(..., 0)` 计算 UTF-8 字节的大写十六进制 MD5（已对
  `assets/lua/luajit64/` 全部 **1,104** 份脚本逐一核验，100% 吻合）。

### 字节码流解密与源码解析门控

#### 内存解密读取器（`decrypt_reader`）

`luaL_loadbufferx`（arm64 `0x49488` / armv7 `0x3355c`）将输入缓冲区包装为 `{ptr, size}` 传给 `.luaniceway` 内的 `decrypt_reader`（arm64 `0x917d0` / armv7 `0x742a4`）：

```c
typedef struct { const char *str; size_t size; } StringReaderCtx;

static const char *decrypt_reader(lua_State *L, void *ud, size_t *size) {
    StringReaderCtx *ctx = (StringReaderCtx *)ud;
    if (ctx->size == 0) return NULL;
    uint8_t *p = (uint8_t *)ctx->str;
    for (size_t i = 0; i < ctx->size; ++i) {
        p[i] ^= (uint8_t)(0xABCDEF >> ((i % 0x607) % 5)); // 原地异或解密
    }
    *size = ctx->size;
    ctx->size = 0;
    return ctx->str;
}
```

* **密钥流结构**：`0xABCDEF >> k`（`k = 0..4`）依次产生 5 个字节 `{0xEF, 0x77, 0xBB, 0xDD, 0xEE}`；外层先对素数 `0x607`（`1543`）取模再对 `5` 取模，使该 5 字节序列每 `1543` 字节发生一次截断重置（
  `1543 % 5 = 3`），总周期为 `1543 × 5 = 7715` 字节。
* **原地修改**：`decrypt_reader` 强行写入 `const char *` 指向的调用方缓冲区，同一缓冲区不可重复传入 `luaL_loadbufferx`。

#### 加密路径与明文路径分离（`lua_loadx` vs `lua_loadx_forstr`）

本库将 C API 与 Lua 基础库加载入口拆分为两条互不干扰的通道，并在 `LexState` 末尾追加了一个源码解析门控标志 `allow_parse`（arm64 `ls+0xb0`、armv7 `ls+0x70`）：

```c
// .luaniceway: cpparser (arm64 0x91860 / armv7 0x74338)
static TValue *cpparser(lua_State *L, lua_CFunction dummy, void *ud) {
    LexState *ls = (LexState *)ud;
    int bcread = lj_lex_setup(L, ls);                 // 首字节 0x1b 则走二进制字节码
    if (ls->mode && !strchr(ls->mode, bcread ? 'b' : 't')) {
        /* 抛出 LJ_ERR_XMODE ("attempt to load chunk with wrong mode") */
    }
    GCproto *pt;
    if (bcread) {
        pt = lj_bcread(ls);                           // 字节码路径：不检查 allow_parse
    } else {
        if (!ls->allow_parse) return NULL;            // 源码门控：为 0 时直接静默返回，不压栈闭包
        pt = lj_parse(ls);
    }
    /* 创建 GCfuncL 闭包并压入 L->top++ */
    return NULL;
}
```

| 通道     | C / Lua 入口                                                        | Reader                               | 底层加载函数       | `allow_parse`            | 用途与行为                                                    |
|----------|---------------------------------------------------------------------|--------------------------------------|--------------------|--------------------------|---------------------------------------------------------------|
| **解密** | `tolua_loadbuffer`、`luaL_loadbuffer(x)`、Lua `load`                | `decrypt_reader`（`0x917d0`）        | `lua_loadx`        | **未初始化**（设计为 0） | 加载加密字节码资源；若传入明文源码会被异或破坏                |
| **文件** | `luaL_loadfile(x)`、原生 `loadfile`/`dofile`（已被 ToLua 覆写停用） | `reader_file`（`0x9194c`）           | `lua_loadx`        | **未初始化**（设计为 0） | 残缺实现（见下），实际运行不经过此路径                        |
| **明文** | `luaL_loadstring(x)`、`LuaDLL.luaL_dostring`、Lua `loadstring`      | `reader_string`（`0x917b0`，无解密） | `lua_loadx_forstr` | 显式置 `1`               | 编译明文源码，供 `SqlLiteTransfer.lua` 动态求值数据库表字面量 |

* **保留明文 `loadstring` 的业务原因**：游戏脚本 `util/SqlLiteTransfer.lua` 在反序列化 MasterData 表字段时执行 `loadstring("return" .. v)()`，另有 `cjson/util.lua` 调用 `loadstring`
  ；若不拆分明文通道，异或解密器会破坏运行时拼接的 Lua 表达式。
* **两处实现缺陷**：
    1. **栈变量漏初始化**：`lua_loadx_forstr`（arm64 `0x91a08` / armv7 `0x744b8`）显式写入 `ls.allow_parse = 1`（`[sp, #0xd8] = 1` / `[sp, #0x70] = 1`），但明文 `.text` 中的 `lua_loadx`
       （arm64 `0x49200` / armv7 `0x332cc`）及 `lj_lex_setup` 均**忘记将 `ls.allow_parse` 置 `0`**，导致非字节码输入经 `lua_loadx` 进入 `cpparser` 时读取栈上残留值（因 `decrypt_reader`
       已先将明文异或成乱码，即便偶发进入 `lj_parse` 也会报语法错误）。
    2. **`reader_file` 密钥流残缺且每块重置**：`luaL_loadfilex` 使用的 `reader_file`（arm64 `0x9194c` / armv7 `0x74418`）每次 `fread` 1024 字节后均从 `i = 0` 按
       `buf[i] ^= (uint8_t)(0xABCDEF >> (i % 5))` 解密——既缺少 `% 0x607` 相移项，又未跨 1024 字节块累积偏移。运行时 `ToLua` 已将 `package.loaders[2]`、`dofile`、`loadfile` 全部替换为托管
       `ReadFile` + `luaL_loadbuffer`，故该缺陷不会被触发。
    3. **托管 `DoString` 误走解密通道**：`LuaState.DoString` 与 `LuaStatePtr.LuaDoString` 调用的是 `LuaDLL.luaL_loadbuffer`（解密路径），传入明文源码会被异或损坏；仅
       `LuaDLL.luaL_dostring` 调用 `luaL_loadstring` 走明文路径（生产流程不使用 `DoString`，仅调试代码 `OpenZbsDebugger` 留有调用）。

### `string.dump` 的加密输出

`lua_dump`（arm64 `0x49520` / armv7 `0x3361c`）保持标准实现（由调用方传入 `lua_Writer`），但标准库 `string.dump`（arm64 `0x818b0` / armv7 `0x677d4`）将默认 `writer_buf` 替换为加密
writer（arm64 `0x813c0` / armv7 `0x672ec`）：

```c
static size_t g_dump_off;                             // .bss: arm64 0xb4a28 / armv7 0x7f58c

static int encrypt_writer(lua_State *L, const void *p, size_t sz, SBuf *sb) {
    uint8_t *q = (uint8_t *)p;
    for (size_t j = 0; j < sz; ++j) {
        q[j] ^= (uint8_t)(0xABCDEF >> (((g_dump_off + j) % 0x607) % 5));
    }
    g_dump_off += sz;
    lj_buf_putmem(sb, p, (MSize)sz);
    return 0;
}
```

* **单次可逆但无复位点**：`g_dump_off` 使单次 `string.dump` 内多次 `writer` 调用的密钥流下标连续，首次输出可由 Lua `load(s)` 或 `luaL_loadbuffer` 直接解密加载；但 `string.dump`
  入口与全库其余位置均未将 `g_dump_off` 清零，第二次调用会从上次末尾偏移续接而导致密钥流错位（游戏业务脚本未调用 `string.dump`）。

### 私有 LuaJIT 字节码格式

相比官方 LuaJIT 2.1.0-beta3，字节码写出器（`bcwrite_pt` / `bcwrite_proto`）与读取器（`lj_bcread` / `bcread_proto`）共有 **3 处结构性修改**（参见 [Lua.md](../assets/Lua.md)）：

#### 1. 文件头魔数、版本号与双 ABI `FR2` 约束

```text
上游 dump 头:  1B  4C('L')  4A('J')  02    flagsU  [namelenU nameB*]
本库 dump 头:  1B  50('P')  4F('O')  82    flagsU  [namelenU nameB*]
```

* 版本号 `0x82 = 0x80 | 2`（遵循上游 `lj_bcdump.h` 对私有字节码格式使用 `>= 0x80` 的约定）。
* `flags` 位定义不变（`0x01` BE、`0x02` strip、`0x04` FFI、`0x08` FR2 双槽帧），但按 ABI 严格绑定：
    * **`arm64-v8a`（`LJ_FR2 = 1`）**：`bcwrite_pt`（`0x49030`）固定置 `0x08`；`lj_bcread`（`0x4859c`）校验 `(flags & ~0xf) == 0 && (flags & 0x08) != 0`，仅接受 `luajit64/` 脚本。
    * **`armeabi-v7a`（`LJ_FR2 = 0`）**：`bcwrite_pt`（`0x33110`）不置 `0x08`；`lj_bcread`（`0x3267c`）校验 `(flags & ~0x7) == 0`（`0x08` 位必须为 `0`），仅接受 `luajit32/` 脚本。

#### 2. Prototype 体中 `uvdata` 与 `bcins` 顺序对调

`bcwrite_proto`（arm64 `0x48994` / armv7 `0x329fc`）与 `bcread_proto`（arm64 `0x47f4c` / armv7 `0x31fcc`）均将 upvalue 描述符数组移至字节码指令数组之前：

```text
上游 pdata:  phead  bcinsW*   uvdataH*  kgc*  knum*  [debugB*]
本库 pdata:  phead  uvdataH*  bcinsW*   kgc*  knum*  [debugB*]
                    └─── 顺序对调 ───┘
```

#### 3. 字节码指令（Opcode）编号重排

将单目拷贝/运算组 `MOV`、`NOT`、`UNM`、`LEN`（共 4 条）整体前移至比较指令 `ISGT`（`3`）之后、`ISEQV`（`8`）之前，总指令数仍为 97 条，其余指令相对顺序不变：

| 新编号    | 指令                                 | 上游编号  | 说明                                            |
|-----------|--------------------------------------|-----------|-------------------------------------------------|
| `0`–`3`   | `ISLT`、`ISGE`、`ISLE`、`ISGT`       | `0`–`3`   | 不变                                            |
| `4`–`7`   | **`MOV`、`NOT`、`UNM`、`LEN`**       | `16`–`19` | **前移 12 位**                                  |
| `8`–`19`  | `ISEQV`..`ISNEP`、`ISTC`..`ISF`      | `4`–`15`  | 顺延 +4                                         |
| `20`–`96` | `ISTYPE`、`ISNUM`、`ADDVN`..`FUNCCW` | `20`–`96` | 不变（含 `FORL`/`LOOP` 运行时补丁偏移同步适配） |

双 ABI `.rodata` 中的 97 项 `uint16_t lj_bc_mode`（arm64 `0x95010` / armv7 `0x7951c`）按上述顺序重算后与上游逐字节一致。

### 模块与运行时初始化层次

1. **`luaL_openlibs`（arm64 `0x8b920` / armv7 `0x70070`）**：打开 `base`（同时预注册 `package.preload["thread.exdata"]`）、`package`、`table`（同时预注册
   `table.new/clear/clone/isarray/nkeys/isempty`）、`io`、`os`、`string`、`math`、`debug`、`bit`、`jit`（含 `jit.prngstate`），并将 `ffi` 放入 `package.preload`。
2. **`tolua_openlibs`（arm64 `0x12df8` / armv7 `0xad69`）**：调用 `luaL_openlibs` 后，初始化 registry `1..64` 固定槽位（`tolua_setluabaseridx`：缓存主线程、`_G`、`require`、
   `package.preload`[25]、`package.loaded`[26]、弱值表[4]等）、注册自定义 `traceback`（`0x9076c`）、`int64`/`uint64` userdata、类元表保护 `__index`/`__newindex`（registry[21] → `0x9030c`/
   `0x9045c`）、全局 `Mathf` 与 `tolua` 表（`gettag`/`settag`/`version = "1.0.7"`）。
3. **`tolua_openlualibs`（arm64 `0x12d9c` / armv7 `0xad29`）**：在 `DoFile("tolua.lua")` 定义完 Lua 层值类型表后，以 `lua_pcall` 执行 `0x90ea0`，缓存 `GetLuaValueType` 至 registry[6]
   ，并注册 `Vector3`、`Vector2`、`Vector4`、`Color`、`Quaternion`、`LayerMask` 的原生 `New`/`Get` 槽位及 `Update`/`LateUpdate`/`FixedUpdate` 分发器。
4. **`LuaManager.OpenLibs`（托管层）**：按需打开 `pb`、`struct`、`lpeg`、`socket.core`、`mime.core`、`cjson`、`cjson.safe`。

## 上游对比

### 基线识别：OpenResty `luajit2`（提交 `0fe9339b`）

对照上游 [`openresty/luajit2`](https://github.com/openresty/luajit2) 的提交历史与二进制反编译结果，可将本库的 LuaJIT 内核基线精确锁定至 `v2.1-agentzh` 分支 **2019-08-01
的源码树提交 [`0fe9339bd731`](https://github.com/openresty/luajit2/tree/0fe9339bd731d6d824edd90fb5c7550ae594f436)**（与同日仅修改测试脚本的分支 `HEAD` `d60ad85e8e77` 源码一致，位于标签
`v2.1-20190626` 与 `v2.1-20190912` 之间）：

| 组件               | 上游来源                                                             | 精确锁定依据                                                                                                                                                                                                                                                                                                                                                                |
|--------------------|----------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `tolua.c` + 扩展库 | `tolua_runtime 1.0.8.584`                                            | `tolua.version = "1.0.7"`、扩展库版本串及全部 `tolua_*` 函数体一致（仅部分函数移入 `.luaniceway`）                                                                                                                                                                                                                                                                          |
| LuaJIT 内核        | `openresty/luajit2` @ `0fe9339bd731`（`2019-08-01`，`v2.1-agentzh`） | 下界：`os.date`（`0x855ec`）含 `tzset()`（`5c4d6a99`），`asm_href`（`0x686c0`）仅将 `tisnum` 分配外提至循环前（`0fe9339b`）；上界：`lj_tab_newkey`（`0x31c04`）仍保留 `a89b37a5` 全类型重链补丁（在下一源码提交 `6d9c340c` 即被回滚），`asm_href` 未外提其余寄存器（`< d0cda5cc`），`lua_getinfo`（`0x35484`）与 `bcwrite_proto`（`0x48994`）亦早于 `0cd643d7` / `20ac817a` |

以 `openresty/luajit2` 提交 `0fe9339b` 为基准对双 ABI `.rodata` 核心常量表做逐字节核验：

| `.rodata` 表        | arm64     | armv7     | 大小     | 与 `0fe9339b` 比对结果                                            |
|---------------------|-----------|-----------|----------|-------------------------------------------------------------------|
| `lj_bc_mode`        | `0x95010` | `0x7951c` | `194 B`  | 仅将 `MOV`/`NOT`/`UNM`/`LEN` 前移至 `4..7` 后 **100% 逐字节一致** |
| `lj_ir_mode`        | `0x95ec0` | `0x79ac4` | `101 B`  | **零差异**（未增删或重排任何 JIT IR 指令）                        |
| `lj_err_allmsg`     | `0x94038` | `0x78570` | `3750 B` | **零差异**（全部 138 条错误消息原样保留）                         |
| `jit_param_default` | `0x98ca0` | `0x7b75c` | `60 B`   | **零差异**（继承 OpenResty 调优默认值，见下）                     |

以下差异全部来自 **OpenResty `0fe9339b` 上游基线**（非本项目定制，业务 C# 与 Lua 脚本均未调用这些扩展 API）：

* **`table` 扩展（`luaopen_table` `0x83908`）**：在 `table.new`（FF `0x63`）与 `table.clear`（FF `0x64`）之外，向 `package.preload` 追加 4 个模块：
    * `table.clone`（`617f1183`，FF `0x5e`，`0x83090` → `lj_tab_dup` `0x310d4`）：按原表容量新建并浅拷贝数组与哈希槽。
    * `table.isarray`（`5e4cf2be`，FF `0x5f`，`0x83044` → `0x323dc`）：判定表是否仅含整数数组键。
    * `table.nkeys`（`0e646b54`，FF `0x60`，`0x82ff8` → `0x32448`）：统计数组部与哈希部的非 `nil` 键总数。
    * `table.isempty`（`b655c39a`，FF `0x61`，`0x82fac` → `0x324b8`）：判定数组部与哈希部是否均为空。
* **`thread.exdata` 扩展（`c844a613` / `5c78ddfd`）**：在 `lua_State` 末尾追加 `void *exdata`（arm64 `L+0x60` / armv7 `L+0x34`），导出 `lua_setexdata` / `lua_getexdata` 与 JIT 录制器
  `recff_thread_exdata`（上游声明漏写 `LJ_INTERNAL` 故默认全局导出），并在 `luaopen_base` 中预注册 `package.preload["thread.exdata"]`（FF `38`，arm64 `0x7fe78`，读写当前协程的 `exdata`
  ，无参时返回 `cdata<void *>`）。
* **`jit.prngstate`（`8b510167` / `cf42ccb8` / `a949c21a`）**：在 `lib_jit.c`（`.rodata` `0x98cff` / `0x7b7bb`）新增读写 `J->prngstate` 的 API。
* **`lj_str_indep_hash`（`2d339277`）**：在 `lj_str.c` / `lj_str.h` 新增未加 `LJ_INTERNAL` 隐藏修饰的 `MSize lj_str_indep_hash(GCstr *str)`（arm64 `0x30a18` / armv7 `0x1e164`），供
  `ffi.abi` 与 `lj_cparse.c` 计算独立于 x64 随机化种子的确定性 lookup3 哈希（`0x306c0`；该补丁后在 `v2.1-20201001` 的 `07e8c40c` 被 OpenResty 回滚）。
* **编译器上限与 JIT 默认参数调优**：`LJ_MAX_UPVAL` 由 `60` 提升至 `120`（`b6f2c457`，`uv_new` `0x42410` 传入上限 `0x78`）；`jit_param_default` 采用 OpenResty 激进参数（`99304a93` /
  `1f3fe162`：`maxtrace=8000`、`maxrecord=16000`、`minstitch=3`、`maxmcode=40960`）；`jit.util.funcbc` 支持第 3 参数返回源码行号（`608553a7`）。此外，游戏资源包中的 `jit/bc.lua` 已同步为含
  `9f6ec7f4`（导出 `KGC`/`KN` 常量表）的 OpenResty 版本，但 `jit/vmdef.lua` 仍遗留了 `tolua` 仓库自带的原版静态 `bcnames`/`ffnames`（未用定制版 `buildvm -m vmdef` 重新生成）。

### 游戏专有定制汇总

剔除 OpenResty 基线后，游戏针对本项目的实际源码改动全部收敛在以下 9 处：

| 上游文件与函数                                                | 上游行为                                       | 本库改动                                                                                             |
|---------------------------------------------------------------|------------------------------------------------|------------------------------------------------------------------------------------------------------|
| `lj_bc.h: BCDEF`                                              | `ISEQV..ISF` 在 `MOV..LEN` 前                  | `MOV`/`NOT`/`UNM`/`LEN` 前移至编号 `4..7`                                                            |
| `lj_bcdump.h` / `lj_bcwrite.c` / `lj_bcread.c`                | 头 `ESC 'L' 'J' 2`；先写 `bcins` 后写 `uvdata` | 头改为 `ESC 'P' 'O' 0x82`；`bcwrite_proto` 与 `bcread_proto` 对调为先 `uvdata` 后 `bcins`            |
| `lj_lex.h: struct LexState`                                   | 末尾字段为 `endmark`                           | 追加 `int allow_parse`（arm64 `+0xb0` / armv7 `+0x70`）                                              |
| `lj_load.c: cpparser`                                         | `bcread ? lj_bcread : lj_parse`                | 编入 `.luaniceway`；源码分支增加 `if (!ls->allow_parse) return NULL;` 门控                           |
| `lj_load.c: lua_loadx`                                        | 初始化 `LexState` 并调 `cpparser`              | 未清零 `ls.allow_parse`（漏初始化）；另在 `.luaniceway` 复制 `lua_loadx_forstr` 置 `allow_parse = 1` |
| `lj_load.c: luaL_loadbufferx`                                 | 使用 `reader_string`                           | 改用 `.luaniceway` 中的原地异或解密器 `decrypt_reader`                                               |
| `lj_load.c: reader_file`                                      | `fread` 直接返回                               | 编入 `.luaniceway` 并追加 `0xABCDEF >> (i % 5)` 异或（无 `% 0x607` 且每 1024B 重置）                 |
| `lj_load.c: luaL_loadstring` + `lib_base.c: lj_cf_loadstring` | 复用 `luaL_loadbuffer` / `lj_cf_load`          | 新增 `luaL_loadstringx` 并独立 `lj_cf_loadstring`，走明文 `reader_string` + `lua_loadx_forstr`       |
| `lib_string.c: string_dump`                                   | 使用 `writer_buf`                              | 改用 `encrypt_writer`（全局累计偏移 `g_dump_off` 未复位）                                            |

### 关键函数双 ABI 地址对照

| arm64     | armv7     | 符号 / 内部函数     | 上游对应位置                                                      |
|-----------|-----------|---------------------|-------------------------------------------------------------------|
| `0x49200` | `0x332cc` | `lua_loadx`         | `lj_load.c: lua_loadx`                                            |
| `0x91a08` | `0x744b8` | `lua_loadx_forstr`  | 新增（`.luaniceway` 内 `lua_loadx` 放行源码副本）                 |
| `0x492bc` | `0x33398` | `luaL_loadfilex`    | `lj_load.c: luaL_loadfilex`                                       |
| `0x49488` | `0x3355c` | `luaL_loadbufferx`  | `lj_load.c: luaL_loadbufferx`（改绑 `decrypt_reader`）            |
| `0x494bc` | `0x335ac` | `luaL_loadstringx`  | 新增（绑明文 `reader_string` + `lua_loadx_forstr`）               |
| `0x49520` | `0x3361c` | `lua_dump`          | `lj_load.c: lua_dump`                                             |
| `0x917b0` | `0x74288` | `reader_string`     | `lj_load.c: reader_string`（`.luaniceway`，明文）                 |
| `0x917d0` | `0x742a4` | `decrypt_reader`    | 新增（`.luaniceway`，内存整块 XOR 解密）                          |
| `0x91860` | `0x74338` | `cpparser`          | `lj_load.c: cpparser`（`.luaniceway`，含源码门控）                |
| `0x9194c` | `0x74418` | `reader_file`       | `lj_load.c: reader_file`（`.luaniceway`，残缺解密）               |
| `0x403e8` | `0x2b280` | `lj_lex_setup`      | `lj_lex.c: lj_lex_setup`                                          |
| `0x4859c` | `0x3267c` | `lj_bcread`         | `lj_bcread.c: lj_bcread`（校验 `'P','O',0x82` 与 FR2）            |
| `0x47f4c` | `0x31fcc` | `bcread_proto`      | `lj_bcread.c: bcread_proto`（先读 `uvdata` 后读 `bcins`）         |
| `0x49030` | `0x33110` | `bcwrite_pt`        | `lj_bcwrite.c: bcwrite_pt`（写出 `'P','O',0x82` 头）              |
| `0x48994` | `0x329fc` | `bcwrite_proto`     | `lj_bcwrite.c: bcwrite_proto`（先写 `uvdata` 后写 `bcins`）       |
| `0x8035c` | `0x66088` | `lj_cf_load`        | `lib_base.c: lj_cf_load`（字符串分支走 `luaL_loadbufferx`）       |
| `0x8022c` | `0x65f70` | `lj_cf_loadstring`  | `lib_base.c: lj_cf_loadstring`（字符串分支走 `luaL_loadstringx`） |
| `0x818b0` | `0x677d4` | `lj_cf_string_dump` | `lib_string.c: lj_cf_string_dump`（改绑 `encrypt_writer`）        |
| `0x813c0` | `0x672ec` | `encrypt_writer`    | 新增（`string.dump` 连续偏移 XOR 写出）                           |
| `0x808ac` | `0x66564` | `luaopen_base`      | `lib_base.c: luaopen_base`                                        |
| `0x83908` | `0x693d0` | `luaopen_table`     | `lib_table.c: luaopen_table`                                      |

## 引用

* [LuaDLL.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/LuaInterface/LuaDLL.cs)、[LuaState.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/LuaInterface/LuaState.cs)、[LuaStatePtr.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/LuaInterface/LuaStatePtr.cs)、[ToLua.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/LuaInterface/ToLua.cs)、[LuaUnityLibs.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/LuaInterface/LuaUnityLibs.cs)：
  `[DllImport("tolua")]` P/Invoke 声明、`LuaState` 初始化、`ToLua.Loader`/`DoFile`/`LoadFile` 对 `tolua_loadbuffer` 的接管。
* [LuaManager.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/LuaModule/LuaManager.cs)、[SecurityUtil.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Utility/SecurityUtil.cs)、[CryptographyUtil.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Kc/Utility/CryptographyUtil.cs)：
  `icon-show.png` 隐写密钥提取（`LuaDesKey`）、内置 C 扩展库打开及 `GetRadLuaHash(3)` 请求校验签名。
* [LuaResLoader.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/LuaResLoader.cs)（RVA `0x1F83C70`–`0x1F84A50`）：Lua 资源加载、20B SHA-1 + 32B MD5 头尾校验拆包与 `luaHashTable`
  登记。
* [DecryptLua.java](../../toolkit-java/src/main/java/xyz/bromine0x23/lapisrelights/DecryptLua.java)、[LapisLibs.java](../../toolkit-java/src/main/java/xyz/bromine0x23/lapisrelights/support/LapisLibs.java)、[prototype.cpp](../../luajit-decompiler-v2-lapis-relight/bytecode/prototype.cpp)
  ：项目内离线剥离解密 Lua 字节码、静态脱除 `.luaniceway` 壳与适配私有字节码反编译的工具实现。
* [topameng/tolua_runtime](https://github.com/topameng/tolua_runtime)（`1.0.8.584`）、[openresty/luajit2 @
  `0fe9339b`](https://github.com/openresty/luajit2/tree/0fe9339bd731d6d824edd90fb5c7550ae594f436)：本库 `tolua.c` / C 扩展库与 LuaJIT 内核的上游源码基线。
* [Lua.md](../assets/Lua.md)：Lua 脚本资源目录、封装结构与字节码指令/布局变更说明。
* [README.md](README.md)、[libLapis.so.md](libLapis.so.md)、[libklabniceway.so.md](libklabniceway.so.md)：同源 `e_entry` 描述符自解密壳对比。

## 待探究

* [ ] 已对照 `tolua_runtime 1.0.8.584` 与 `openresty/luajit2`（`0fe9339b`）核实导出接口、4 张核心 `.rodata` 表、字节码读写器、词法/加载路径与扩展库，尚未对 DynASM 生成的 VM
  汇编指令序列做逐字节重编译比对。
