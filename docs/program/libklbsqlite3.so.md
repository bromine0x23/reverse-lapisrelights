# libklbsqlite3.so

## 概要

| 项     | 值                                                                                                                      |
|--------|-------------------------------------------------------------------------------------------------------------------------|
| 功能   | 官方 SQLite **3.28.0**，附加自定义只读解密 VFS `klb_vfs`：按虚拟文件名前缀携带的三路 LCG 密钥透明解密本地 MasterData     |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                              |
| 工具链 | `GCC: (GNU) 4.9.x 20150123 (prerelease)`；arm64 为 BFD `ld`，armv7 为 `gold 1.11`（`ARMv5TE` A32 指令）；未混淆、未加壳 |
| 依赖   | `libc.so`、`libdl.so`（arm64 导入 62 项，armv7 导入 68 项）                                                             |
| 使用   | 托管侧经 IL2CPP P/Invoke（模块 `"klbsqlite3"`）按需加载：`KlabVfs.klbvfs_register()` 注册 VFS，`Jackpot.Sqlite.SQLite` 调用标准 API |

## 文件

| 版本            | ABI           | 大小   | SHA-256                                                            |
|-----------------|---------------|--------|--------------------------------------------------------------------|
| `1.0.3`–`1.5.0` | `arm64-v8a`   | 686704 | `02BEE791B1170379295572BB8790F4FA1D61255CF4D7C4A25AD158AB1FD1D78F` |
| `1.0.3`–`1.5.0` | `armeabi-v7a` | 682432 | `80F6885AA0600FCEF0F26702402FAD2027BA751E1C8BEC89D2FE9E54DFD0A7AE` |

`1.0.3`–`1.5.0` 全 7 个版本、双 ABI 逐字节一致，未随游戏版本重编译。除特别注明外，下文地址均为 `arm64-v8a` 的 RVA。

### 文件结构

以 `arm64-v8a`（686704 字节 = `0xa7a70`）为例：

| 节             | 虚拟地址  | 文件偏移  | 大小      | 说明                                                               |
|----------------|-----------|-----------|-----------|--------------------------------------------------------------------|
| `.plt`         | `0xc710`  | `0xc710`  | `0x400`   | 62 个外部导入函数跳板                                              |
| `.text`        | `0xcb10`  | `0xcb10`  | `0x89230` | SQLite 3.28.0 主体与 `klb_vfs` 实现（`0x10a38`–`0x110ec`）         |
| `.rodata`      | `0x95d40` | `0x95d40` | `0xbf24`  | `"klb_vfs"`（`0x95d40`）、版本号、source id、编译选项、SQL 关键字  |
| `.init_array`  | `0xb28f8` | `0xa28f8` | `0x8`     | `[0] = 0`（无构造期初始化函数）                                    |
| `.fini_array`  | `0xb2900` | `0xa2900` | `0x10`    | `[0] = 0x109fc`（`__cxa_finalize(&__dso_handle)`），`[1] = 0`      |
| `.data.rel.ro` | `0xb2910` | `0xa2910` | `0x22d8`  | 自定义 `sqlite3_io_methods`（`0xb2910`）、编译选项指针表（`0xb3120`） |
| `.data`        | `0xb5000` | `0xa5000` | `0x2408`  | `g_klb_vfs`（`0xb5008`）、4 个内置 `unix` VFS 结构（`0xb6d38` 起） |
| `.bss`         | `0xb7410` | `0xa7408` | `0x6b0`   | `g_orig_szOsFile`（`0xb7410`）及 SQLite 全局运行时状态             |

* **`e_entry` 差异成因**：`arm64-v8a` 的 `e_entry = 0xcb10`（`.text` 首地址），系 GNU BFD `ld` 默认链接脚本 `ENTRY(_start)` 在 `-shared` 且未定义 `_start` 时的回退值；该地址实为 FTS3 `integrity-check` 的内部静态校验和函数（`cksum = cksum * 9 + byte`，仅由 `0x8e450` 调用），并非入口或加壳描述符。`armeabi-v7a` 由 `gold 1.11` 链接，`e_entry = 0x0`。
* **`armeabi-v7a` 对照**（682432 字节 = `0xa69c0`）：含 `.interp`（`"/system/bin/linker"`），双 ABI 均未设置 `DT_SONAME`，但 armv7 的 `.gnu.version_d` 基版本项保留了构建输出路径 `"/out/libklbsqlite3.so"`；关键节布局为 `.plt` `0x7a48`（`0x338`）、`.text` `0x7d80`（`0x8fea8`，`klb_vfs` 位于 `0xbe34`–`0xc3c4`）、`.rodata` `0x97c28`（`0xb920`）、`.data.rel.ro.local` `0xa4b20`（`0xeb8`，首部为 `sqlite3_io_methods`，`0xa5018` 为编译选项表）、`.fini_array` `0xa59d8`（`[0] = 0xbdf8`）、`.init_array` `0xa5dac`（`[0] = 0`）、`.data` `0xa6000`（`0x140c`，`g_klb_vfs` 位于 `0xa6004`）、`.bss` `0xa7410`（`0x3c8`，`g_orig_szOsFile` 位于 `0xa7410`）。

## 导出

`arm64-v8a` 的 `.dynsym` 共 342 项：270 个已定义符号（265 个函数 + 5 个数据对象）、62 个外部导入、7 个链接器边界符号、3 个空/节符号。`armeabi-v7a` 共 469 项：397 个已定义符号（393 个函数 + 4 个数据对象）、68 个外部导入、3 个边界符号、1 个空符号。

双 ABI 导出的业务符号完全一致：1 个自定义函数 `klbvfs_register` + 官方 SQLite 3.28.0 的 **254 个 `sqlite3_*` 符号**（250 个 API 函数与 4 个全局变量 `sqlite3_version`、`sqlite3_temp_directory`、`sqlite3_data_directory`、`sqlite3_fts3_may_be_corrupt`）。下表仅列出与定制逻辑直接相关的符号：

| arm64     | armv7     | 符号                        | 签名                                                               | 功能                                                     |
|-----------|-----------|-----------------------------|--------------------------------------------------------------------|----------------------------------------------------------|
| `0x110ac` | `0xc37c`  | `klbvfs_register`           | `int klbvfs_register(void)`                                        | 绑定当前默认 VFS 并以非默认方式注册 `"klb_vfs"`          |
| `0x97000` | `0xa353c` | `sqlite3_version`           | `const char sqlite3_version[7]`                                    | `"3.28.0"`                                               |
| `0x15320` | `0x1091c` | `sqlite3_libversion_number` | `int sqlite3_libversion_number(void)`                              | 返回 `3028000`（`KlabVfs` 声明了 P/Invoke 但未调用）     |
| `0x16964` | `0x11c08` | `sqlite3_sourceid`          | `const char *sqlite3_sourceid(void)`                               | 官方 3.28.0 amalgamation 的 source id                    |
| `0x15914` | `0x10db0` | `sqlite3_compileoption_get` | `const char *sqlite3_compileoption_get(int n)`                     | 返回 `0..9` 共 10 项编译选项字符串                       |
| `0x92e94` | `0x93d7c` | `sqlite3_open_v2`           | `int sqlite3_open_v2(const char *, sqlite3 **, int, const char *)` | 打开连接；`zVfs` 传 `"klb_vfs"` 启用流式解密             |
| `0x2a5d8` | `0x25600` | `sqlite3_vfs_find`          | `sqlite3_vfs *sqlite3_vfs_find(const char *)`                      | 按名查找 VFS（传 `NULL` 取当前默认 VFS）                 |
| `0x2a690` | `0x256b0` | `sqlite3_vfs_register`      | `int sqlite3_vfs_register(sqlite3_vfs *, int makeDflt)`            | 注册 VFS                                                 |
| `0x2a718` | `0x25734` | `sqlite3_os_init`           | `int sqlite3_os_init(void)`                                        | 仅注册 4 个官方 `unix` VFS 变体，**不注册** `klb_vfs`    |

* 其余已定义符号均为编译器运行时辅助函数：arm64 为 `sqlite3one`（`0x96ffc`）及 14 个 `libgcc` 四倍精度软浮点函数（`__*tf*`）；armv7 为 142 个 `libgcc` 软浮点、64 位整除与异常展开函数（`__aeabi_*`、`_Unwind_*`）。
* 托管侧 `Jackpot.Sqlite.SQLite` 声明了 `[DllImport("klbsqlite3")] sqlite3_key`，但本库**未编译 SEE/SQLCipher、未导出 `sqlite3_key`**；`SQLiteDB.Key()` 在全工程中无调用方，属通用封装层遗留死代码。

## 加固

* **自身防护**：无加壳、无 `.init_array` 自解密、无字符串加密或控制流混淆；保留 `.comment` 编译器标识，仅启用常规 ELF 防护——Full RELRO（`PT_GNU_RELRO` + `DF_1_NOW`，armv7 另带 `DF_SYMBOLIC | DF_BIND_NOW`）、NX 栈、已 strip `.symtab`、无 `RPATH`/`RUNPATH`、无栈保护导入（`__stack_chk_fail`）与 AArch64 BTI/PAC。
* **外部完整性监控**：本库位于 [libklabniceway.so](libklabniceway.so.md) 的 4 库 ELF 可执行节校验列表（`libil2cpp.so`、`libc.so`、`libart.so`、`libklbsqlite3.so`）内。按需加载映射后，看门狗线程每 5 秒对可执行映射区间做逐字节累加核对，直接对 `klbRead` 或 `sqlite3_*` 实施内存 Inline Hook 会触发 `kill(getpid(), SIGKILL)`。

## 功能点

### 与官方 SQLite 3.28.0 的关系

* **版本基线**：`sqlite3_version = "3.28.0"`，`sqlite3_sourceid` 返回 `"2019-04-16 19:49:53 884b4b7e502b4e991677b53971277adfaf0a04a284f8e483e2553d0f83156b50"`，与官方 3.28.0 amalgamation 完全一致。
* **编译选项**（双 ABI 相同，共 10 项）：`COMPILER=gcc-4.9.x 20150123 (prerelease)`、`ENABLE_COLUMN_METADATA`、`ENABLE_FTS3`、`ENABLE_FTS3_PARENTHESIS`、`ENABLE_FTS4`、`ENABLE_MEMORY_MANAGEMENT`、`ENABLE_RTREE`、`HAVE_ISNAN`、`TEMP_STORE=2`、`THREADSAFE=2`（未启用 FTS5、JSON1、ICU、SQLCipher）。
* **零侵入扩展**：`sqlite3_os_init` 仅注册官方 `unix`（默认）、`unix-excl`、`unix-dotfile`、`unix-none` 四个 VFS，未改动 SQLite 内核源码；全部定制代码均收敛在独立的 `klb_vfs` 包装层（arm64 `0x10a38`–`0x110ec`，armv7 `0xbe34`–`0xc3c4`）。

### 自定义 VFS：`klb_vfs`

#### 注册与结构布局

`klbvfs_register`（arm64 `0x110ac` / armv7 `0xc37c`）在首次打开加密数据库前由 `SqlLiteSupport.OpenDB` 调用一次，取当前默认 VFS（`unix`）存入 **`g_klb_vfs.pAppData`**，在其 `sqlite3_file` 尾部追加解密状态区，并以非默认方式尾调用 `sqlite3_vfs_register`（返回 `int`，与托管侧声明一致）：

```c
static int g_orig_szOsFile;                     // .bss: arm64 0xb7410 / armv7 0xa7410

int klbvfs_register(void) {
    sqlite3_vfs *def   = sqlite3_vfs_find(NULL);
    g_orig_szOsFile    = def->szOsFile;
    g_klb_vfs.pAppData = def;
    g_klb_vfs.szOsFile = g_orig_szOsFile + sizeof(KlbFileExt); // arm64 +0x18 / armv7 +0x10
    return sqlite3_vfs_register(&g_klb_vfs, /*makeDflt=*/0);
}
```

每个打开文件的 `sqlite3_file` 实例在底层 `unixFile`（`g_orig_szOsFile` 字节）末尾追加 `KlbFileExt`：

```text
+0x00                  +g_orig_szOsFile (指针按 8B/4B 对齐)
+----------------------+-------------------------------+------+------+------+
| 底层 unixFile        | sqlite3_io_methods *orig_meth |  k1  |  k2  |  k3  |
| pMethods -> klb_io   | (+0x00, 8B / 4B)              | uint32 × 3 (12B)   |
+----------------------+-------------------------------+------+------+------+
                                                       ^ arm64:+0x08..+0x14 (+4B对齐填充 = 0x18)
                                                       ^ armv7:+0x04..+0x10 (= 0x10)
```

`g_klb_vfs`（arm64 `.data:0xb5008` / armv7 `.data:0xa6004`，`iVersion = 2`，`mxPathname = 1024`，`zName = "klb_vfs"`）：

| VFS 方法              | arm64     | armv7    | 行为                                                                 |
|-----------------------|-----------|----------|----------------------------------------------------------------------|
| `xOpen`               | `0x10ecc` | `0xc19c` | 解析 `<k1>.<k2>.<k3> ` 前缀，以真实路径调底层 `xOpen` 并挂载 `klb_io` |
| `xDelete`             | `0x10ce0` | `0xc078` | **未剥离前缀**，直接转发 `orig->xDelete(orig, zName, syncDir)`       |
| `xAccess`             | `0x10df8` | `0xc0f0` | `strchr(zName, ' ')` 剥离前缀后转发 `orig->xAccess`                  |
| `xFullPathname`       | `0x10e4c` | `0xc138` | 保留 `<k1>.<k2>.<k3> ` 前缀拷贝至 `zOut`，仅对空格后路径调 `orig->xFullPathname` |
| `xDlOpen`–`xCurrentTimeInt64` | `0x10cfc`–`0x10ddc` | `0xc084`–`0xc0e4` | 共 9 项（步长 `0x1c` / `0xc`）：取 `orig = pVfs->pAppData` 原样转发 |

`g_klb_io_methods`（arm64 `.data.rel.ro:0xb2910` / armv7 `.data.rel.ro.local:0xa4b20`，`iVersion = 3`）：

| IO 方法     | arm64     | armv7    | IO 方法                  | arm64     | armv7    |
|-------------|-----------|----------|--------------------------|-----------|----------|
| `xClose`    | `0x10a7c` | `0xbe9c` | `xFileControl`           | `0x10b9c` | `0xbf7c` |
| **`xRead`** | **`0x10fb4`** | **`0xc29c`** | `xSectorSize`        | `0x10bc0` | `0xbf98` |
| `xWrite`    | `0x10aa0` | `0xbeb8` | `xDeviceCharacteristics` | `0x10be4` | `0xbfb4` |
| `xTruncate` | `0x10ac4` | `0xbed4` | `xShmMap`                | `0x10c08` | `0xbfd0` |
| `xSync`     | `0x10ae8` | `0xbef0` | `xShmLock`               | `0x10c2c` | `0xbfec` |
| `xFileSize` | `0x10b0c` | `0xbf0c` | `xShmBarrier`            | `0x10c50` | `0xc008` |
| `xLock`     | `0x10b30` | `0xbf28` | `xShmUnmap`              | `0x10c74` | `0xc024` |
| `xUnlock`   | `0x10b54` | `0xbf44` | `xFetch`                 | `0x10c98` | `0xc040` |
| `xCheckReservedLock` | `0x10b78` | `0xbf60` | `xUnfetch`       | `0x10cbc` | `0xc05c` |

除 `xRead` 外，其余 17 个 IO 方法（步长 `0x24` / `0x1c`）均直接读取 `*(sqlite3_io_methods **)((char *)pFile + g_orig_szOsFile)` 转发对应槽位。

#### 虚拟文件名协议与路径转发

传给 `sqlite3_open_v2` 的文件名须满足如下格式（前缀仅存在于 SQLite 内部，磁盘文件仍为原始路径）：

```text
<k1>.<k2>.<k3> <real_path>
└─────┬──────┘ └────┬────┘
  3 个十进制 uint32   真实文件路径（紧跟首个空格后）
```

`xFullPathname`、`xAccess` 与 `xOpen` 协同维护该前缀在 SQLite 生命周期内的传递：

```c
// 1. xFullPathname (arm64 0x10e4c / armv7 0xc138)：保留前缀，规范化后半段路径
int klbFullPathname(sqlite3_vfs *pVfs, const char *zName, int nOut, char *zOut) {
    const char *sp = strchr(zName, ' ');
    if (!sp) return SQLITE_ERROR;                     // 1
    size_t prefixLen = (size_t)(sp - zName) + 1;      // 含空格
    memcpy(zOut, zName, prefixLen);                   // 未校验 prefixLen <= nOut
    sqlite3_vfs *orig = (sqlite3_vfs *)pVfs->pAppData;
    return orig->xFullPathname(orig, sp + 1, nOut - (int)prefixLen, zOut + prefixLen);
}

// 2. xAccess (arm64 0x10df8 / armv7 0xc0f0)：剥离前缀后检查主库或 -journal/-wal 是否存在
int klbAccess(sqlite3_vfs *pVfs, const char *zName, int flags, int *pResOut) {
    const char *sp = strchr(zName, ' ');
    if (!sp) return SQLITE_ERROR;
    sqlite3_vfs *orig = (sqlite3_vfs *)pVfs->pAppData;
    return orig->xAccess(orig, sp + 1, flags, pResOut);
}

// 3. xOpen (arm64 0x10ecc / armv7 0xc19c)：逐字节解析十进制 k1.k2.k3
int klbOpen(sqlite3_vfs *pVfs, const char *zName, sqlite3_file *pFile, int flags, int *pOutFlags) {
    uint32_t k[3] = {0, 0, 0};
    int dot = 0;
    const uint8_t *p = (const uint8_t *)zName;
    for (;; ++p) {
        uint8_t c = *p;
        if (c == '.') {
            if (++dot > 2) return SQLITE_ERROR;
        } else if ((uint8_t)(c - '0') <= 9) {
            k[dot] = k[dot] * 10 + (c - '0');
        } else {
            break;
        }
    }
    if (*p != ' ' || dot != 2) return SQLITE_ERROR;

    sqlite3_vfs *orig = (sqlite3_vfs *)pVfs->pAppData;
    int rc = orig->xOpen(orig, (const char *)(p + 1), pFile, flags, pOutFlags);

    KlbFileExt *ext = (KlbFileExt *)((char *)pFile + g_orig_szOsFile);
    memset(ext, 0, sizeof(*ext));
    ext->orig_meth = pFile->pMethods;
    ext->k1 = k[0]; ext->k2 = k[1]; ext->k3 = k[2];
    pFile->pMethods = &g_klb_io_methods;
    return rc;
}
```

* **派生路径保持**：SQLite 打开数据库时先调 `xFullPathname` 得到规范化全名，随后直接在其尾部拼接 `-journal`、`-wal`、`-shm`；因 `klbFullPathname` 将 `<k1>.<k2>.<k3> ` 保留在 `zOut` 头部，后续针对日志文件的 `xAccess` / `xOpen` 均自然带有同一前缀。
* **边界缺陷**：
  1. `klbOpen` 未对 `zName == NULL`（SQLite 创建匿名临时文件时的约定入参）判空，且在 `orig->xOpen` 失败（`orig` 将 `pFile->pMethods` 置 `NULL`）时仍无条件把 `pFile->pMethods` 覆写为 `&g_klb_io_methods`，导致外层 `sqlite3OsClose` 清理失败句柄时解引用 `ext->orig_meth`（`NULL`）崩溃。
  2. `xDelete` 未剥离密钥前缀，若触发回滚日志删除，底层 `unlink` 会因路径含前缀而失败（`ENOENT`）。

#### 随机偏移读取解密（`xRead`）

`klbRead`（arm64 `0x10fb4` / armv7 `0xc29c`）在底层 `xRead` 返回 `SQLITE_OK`（`0`）后，用快速幂倍增函数 `lcg_advance`（arm64 `0x10a38` / armv7 `0xbe34`）以 $O(\log \text{iOfst})$ 步将三路 LCG（乘数 $A = \text{0x343FD} = 214013$，增量 $C = \text{0x269EC3} = 2531011$，模 $2^{32}$）定位至字节偏移 `iOfst`，再逐字节取最高字节异或：

```c
#define LCG_A 0x000343FDu
#define LCG_C 0x00269EC3u

static uint32_t lcg_advance(uint32_t k, int64_t n) {
    uint32_t a = LCG_A, c = LCG_C, acc_a = 1, acc_c = 0;
    while (n > 0) {
        if (n & 1) {
            acc_c += acc_a * c;
            acc_a *= a;
        }
        c += a * c;
        a *= a;
        n >>= 1;
    }
    return acc_a * k + acc_c;
}

int klbRead(sqlite3_file *pFile, void *zBuf, int iAmt, sqlite3_int64 iOfst) {
    KlbFileExt *ext = (KlbFileExt *)((char *)pFile + g_orig_szOsFile);
    int rc = ext->orig_meth->xRead(pFile, zBuf, iAmt, iOfst);
    if (rc == SQLITE_OK) {
        uint32_t s1 = lcg_advance(ext->k1, iOfst);
        uint32_t s2 = lcg_advance(ext->k2, iOfst);
        uint32_t s3 = lcg_advance(ext->k3, iOfst);
        uint8_t *buf = (uint8_t *)zBuf;
        for (int i = 0; i < iAmt; ++i) {
            buf[i] ^= (uint8_t)(((s1 ^ s2) >> 24) ^ (s3 >> 24));
            s1 = s1 * LCG_A + LCG_C;
            s2 = s2 * LCG_A + LCG_C;
            s3 = s3 * LCG_A + LCG_C;
        }
    }
    return rc;
}
```

* **分块无关性**：每字节密钥流仅取决于全局文件偏移 `iOfst + i`，支持 SQLite 按任意页大小与随机页序读取（同时也禁止使用 `xFetch` mmap 零拷贝——底层 `unix` VFS 默认未启用 mmap 或由 `xRead` 兜底；若启用 mmap 直接映射密文页则不会经过 `klbRead`）。
* **短读与只读约束**：
  * 若文件末尾不足一整页，底层 `unixRead` 零填充尾部并返回非零的 `SQLITE_IOERR_SHORT_READ`（`522`），`klbRead` 因 `rc != 0` 会跳过异或；成型的 SQLite 库文件大小恒为页大小整数倍，不受影响。
  * `xWrite` 仅透传而不加密。尽管托管侧 `SqlLiteSupport.OpenDB` 传入 `flags = 6`（`SQLITE_OPEN_READWRITE | SQLITE_OPEN_CREATE`），但核对全部 C# 调用点与 132 个 Lua 数据表模块（`SqlLiteTransfer.GenSql`）后确认：运行时仅对 `MASTERDATA` 与 `MASTERDATA_LANG` 执行 `SELECT` 查询，`SQLiteDB.Execute` 无调用方，不存在任何经 `klb_vfs` 写入的路径。

### MasterData 双层加密与密钥流转

CDN 原始数据库与本地落盘数据库均使用同一三路 LCG 流密码（见 [MasterData.md](../assets/MasterData.md)），在资源更新落盘时由托管层 `KlabVfs.Deflate`（`libil2cpp.so` RVA `0x1330EA8`）完成“解外层 + 加内层”的单趟流式转加密：

```mermaid
flowchart TD
    A["StateFetchVersion.OnFetchVersionResponse<br/>解析 VerManifestResponse.ResVer (JSON)<br/>KcAppSetting.SqliteKey1..3 = 100, 150, 200"] --> C
    B["CDN 下载加密库 + manifest.xml<br/>MasterDataInfo.KeyList = 2000, 1500, 1000"] --> C["KlabVfs.Deflate(tmpFile, KeyList, savedKey)<br/>外层 LCG(1972, 1354, 800) 解密<br/>内层 LCG(rawKey[0..2]) 重加密"]
    D["设备主密钥 GetSqliteMasterKey()<br/>32B CSPRNG Base64 存于 PlayerPrefs['SQ']"] --> E["GetRawSqliteKey(tmpFile, masterKey)<br/>HMAC-SHA1(key=masterKey, data=UTF8(tmpFile))<br/>前 12B 按大端拆为 uint32 rawKey[0..2]"]
    E --> C
    C -->|"落盘替换"| F["持久化目录<br/>MasterData/master_data.db<br/>{Lang}/master_data_lang.db"]
    C -->|"格式化 'k1.k2.k3' 写入 PlayerPrefs"| G["'SQL-CLIENT-KEY'<br/>'SQL-CLIENT-LANG-KEY'"]
    F & G --> H["SqliteUtil.LoadSqlite()<br/>虚拟路径 = '{k1}.{k2}.{k3} {realPath}'<br/>SqlLiteSupport.OpenDB(..., vfs='klb_vfs')"]
    H --> I["libklbsqlite3.so!klb_vfs<br/>klbOpen 提取密钥 → klbRead 按页偏移透明解密"]
```

* **外层密钥（CDN 传输态）**：`KeyList[i] ^ KcAppSetting.SqliteKey(i+1) = (2000^100, 1500^150, 1000^200) = (1972, 1354, 800)`，其中 `SqliteKey1..3` 由启动阶段 `VersionManifestKc` JSON 动态下发而非硬编码。
* **内层密钥（设备绑定态）**：
  * `GetSqliteMasterKey`（RVA `0x1331518`）：若 `PlayerPrefs` 无 `"SQ"`，调 `CryptoUtility.RandomBytes(0x20)` 生成 32 字节随机数并经 Base64 存入 `PlayerPrefs["SQ"]`。
  * `GetRawSqliteKey`（RVA `0x133162C`）：计算 `HMAC-SHA1(masterKey, Encoding.UTF8.GetBytes(tmpFile))`（注意输入为设备上的完整持久化路径字符串），取前 12 字节按大端拼成 3 个 `uint32`，并在转加密完成后以 `"{0}.{1}.{2}"` 存入 `PlayerPrefs`（`libil2cpp.so` `0x1331248`–`0x133135C`）。因此单凭导出的本地 `.db` 文件无法直接解密，需同时取得设备 `PlayerPrefs`（`"SQL-CLIENT-KEY"` / `"SQL-CLIENT-LANG-KEY"`，或 `"SQ"` + 完整安装路径）。

可直接复用的离线加解密片段（支持任意起始偏移）：

```python
LCG_A, LCG_C, MASK = 0x343FD, 0x269EC3, 0xFFFFFFFF

def lcg_advance(k: int, n: int) -> int:
    a, c, acc_a, acc_c = LCG_A, LCG_C, 1, 0
    while n > 0:
        if n & 1:
            acc_c = (acc_c + acc_a * c) & MASK
            acc_a = (acc_a * a) & MASK
        c = (c + a * c) & MASK
        a = (a * a) & MASK
        n >>= 1
    return (acc_a * k + acc_c) & MASK

def klb_crypt(buf: bytes, k1: int, k2: int, k3: int, offset: int = 0) -> bytes:
    k1, k2, k3 = lcg_advance(k1, offset), lcg_advance(k2, offset), lcg_advance(k3, offset)
    out = bytearray(buf)
    for i in range(len(out)):
        out[i] ^= ((k1 ^ k2 ^ k3) >> 24) & 0xFF
        k1 = (k1 * LCG_A + LCG_C) & MASK
        k2 = (k2 * LCG_A + LCG_C) & MASK
        k3 = (k3 * LCG_A + LCG_C) & MASK
    return bytes(out)
```

## 引用

* [KlabVfs.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/KlabVfs.cs)、[LCGStream.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/LCGStream.cs)：`klbvfs_register` P/Invoke 声明、双层 `LCGStream` 转加密、`PlayerPrefs["SQ"]` 主密钥生成与 `HMAC-SHA1` 派生（注：还原稿 `KlabVfs.cs` 第 53 行将写入 `PlayerPrefs` 的数组误写为 `keyDataList`，以 `libil2cpp.so` `0x1331248` 实测的 `rawKey` 为准）。
* [SqlLiteSupport.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/SqlLiteSupport.cs)、[SqliteUtil.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Utility/SqliteUtil.cs)：按 `KcAppSetting.EnableSqlLiteEncrypt` 注册 `klb_vfs`，以 `string.Format("{1} {0}", realPath, GetSqlClientKey(isLang))` 构造虚拟文件名并执行只读查询。
* [SQLite.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/Sqlite/SQLite.cs)、[SQLiteDB.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Jackpot/Sqlite/SQLiteDB.cs)：`[DllImport("klbsqlite3")]` 标准 API 绑定及未使用的 `sqlite3_key` 桩声明。
* [KcAppSetting.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Kc/Config/KcAppSetting.cs)、[StateFetchVersion.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/GameKit/Version/StateFetchVersion.cs)、[StateUpdateResources.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/GameKit/Version/StateUpdateResources.cs)：`SqliteKey1..3` 下发赋值、下载完成后触发 `KlabVfs.Deflate` 与 `GetSqlClientKey` 读取。
* [libklabniceway.so.md](libklabniceway.so.md)：针对 `libklbsqlite3.so` 可执行节的内存周期完整性校验。
* [MasterData.md](../assets/MasterData.md)、[Database.md](../data/Database.md)：MasterData 资源来源、离线解密与表结构清单。
