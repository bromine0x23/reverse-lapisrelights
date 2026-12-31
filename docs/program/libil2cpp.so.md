# libil2cpp.so

## 概要

| 项     | 值                                                                                                                                                                    |
|--------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 功能   | Unity `2019.4.26f1c1` IL2CPP 运行时与全部托管程序集（85 个 Image）的 AOT 编译产物；定制 `MetadataCache` 以动态调用 `libUnityPlugin.so` 解密 `game.dat`（版本 `24`）   |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                                                                            |
| 工具链 | Android NDK `r19`（build `5232133`）、`Android clang 8.0.2`（`5058415`）+ CRT `GCC 4.9.x 20150123`；arm64：minSdk `21`（BFD `ld`），armv7：minSdk `19`（`gold 1.12`） |
| 依赖   | `liblog.so`、`libm.so`、`libdl.so`、`libc.so`（arm64 导入 280 项，armv7 导入 259 项；无 `libunity.so` `DT_NEEDED`）                                                   |
| 使用   | `libunity.so` 在 `UnityMain` 线程中拼出 `<nativeLibraryDir>/libil2cpp.so`，以 `dlopen(..., RTLD_NOW)` 装载并用 `dlsym` 绑定全部 229 个 `il2cpp_*` 导出 API            |

## 文件

| 版本            | ABI           | 大小       | GNU Build ID                               | `.gnu_debuglink`（CRC32）          | SHA-256                                                            |
|-----------------|---------------|------------|--------------------------------------------|------------------------------------|--------------------------------------------------------------------|
| `1.0.3`/`1.0.4` | `arm64-v8a`   | 68,032,864 | `94578139c53ead771b1f61e0ae32edeca779db28` | `libil2cpp.sym.so`（`0x6eaafeec`） | `60B94B1DD6E241B453B8A5D7D984FE95B6C7CA658DAAFAD239C7A6601A27693C` |
| `1.0.3`/`1.0.4` | `armeabi-v7a` | 54,968,268 | `ce7e8a1caa38ef2a256c9c98665aaa5b100212fe` | `libil2cpp.sym.so`（`0x8b73abd2`） | `89749AB01255FEB5635DFB69FF2E9BC89E6FABB0C82854CDB0730576817F21BA` |
| `1.1.0`         | `arm64-v8a`   | 68,090,224 | `f79c40f39ad251015ee8196889d7d8522dbc5dca` | `libil2cpp.sym.so`（`0x30f34399`） | `B76FCA79BC71558670B624481F026040C76DEDC3B8CA05C464B93F684BA2E286` |
| `1.1.0`         | `armeabi-v7a` | 54,972,584 | `29ecf28c61cd7c62557cec78e8e048930ec1d002` | `libil2cpp.sym.so`（`0x4db7837a`） | `A8416F0CFA2F56D710446AB859FE3DF93DADCA35F9E6237D7BFAD64392CA8818` |
| `1.2.0`         | `arm64-v8a`   | 68,164,408 | `cb99de2ac9e558531159e68127f48459c376fd9b` | `libil2cpp.sym.so`（`0x6b5caa9e`） | `88C1E960CCD158CD596D40BB828590BA9D9AB9195B6DB7A8EA27ABC78FB45E7E` |
| `1.2.0`         | `armeabi-v7a` | 54,984,928 | `151a10e0bbc9a964ca7659461711c9b7b294cd79` | `libil2cpp.sym.so`（`0x8852be07`） | `B4927B506350BE85FB06782B448A8D86ABEE56703B27056279A467784D5E5911` |
| `1.3.0`         | `arm64-v8a`   | 68,882,496 | `dae89fa33dfcd3d017afef51c5a9023ba770bc5a` | `libil2cpp.sym.so`（`0x278030ba`） | `3532669FFDAD214FE036543E6C23BCAEA79B37BC5EC56B017F6180B847A852EF` |
| `1.3.0`         | `armeabi-v7a` | 55,555,420 | `20731e24491daea79cd4c8f7a217eb4256dec973` | `libil2cpp.sym.so`（`0xd8542d8a`） | `6C2751E67B42FDD8EB053EDAD65C1FD935E071B60E6751D07B6646A32B7F0ED4` |
| `1.4.0`         | `arm64-v8a`   | 68,915,376 | `86670e85fb84ed01a92854a8371d2a82e226f38e` | `libil2cpp.sym.so`（`0x22ed784b`） | `C586788CAE3D82CFD8EE405DAD921379B0DC9F02B6D2066F04AD5678590871B8` |
| `1.4.0`         | `armeabi-v7a` | 55,563,804 | `5d9d1ff3eccf38dadeeb6a16ea6d50f5e84007af` | `libil2cpp.sym.so`（`0x153135ca`） | `C762E82AAAC41DDD96513896E76F4858F670F4C9863A757890031B1BEA08D7D2` |
| `1.5.0`         | `arm64-v8a`   | 69,005,904 | `b98ea98f7602dce7b5cd98df304ccbb27eff3673` | `libil2cpp.sym.so`（`0xa39129af`） | `65BFAEFD31D580919924CB474EB7AF7AD5CE96BD1D0EEAAB3C2E459B017508D2` |
| `1.5.0`         | `armeabi-v7a` | 55,628,352 | `bda4fa2dab5afb1f18ffa0a42edd5cb9cf0e941e` | `libil2cpp.sym.so`（`0x028f5bc5`） | `30BCC59FCF3B4D7DE92FCAD331819B3C50EB7C690E32A48D8882D4DA20916C2B` |

* **跨版本演进**：
    * `1.0.3` 与 `1.0.4` 双 ABI 文件逐字节相同；全版本均由 macOS 上的 `/Applications/Unity/2019.4.26f1c1/Unity.app/Contents/il2cpp/libil2cpp` 构建。
    * `.rodata` 内嵌的运行库编译时间戳分两批：`1.0.3`–`1.1.0` 为 `Unity IL2CPP (Jul 20 2021 16:34:56)`，`1.2.0`–`1.5.0` 为 `Unity IL2CPP (Jan  7 2022 00:53:26)`。
    * **全版本均已编入 `libUnityPlugin.so` / `game.dat` 分支**（构建机上的 Unity `MetadataCache.cpp` 自 `1.0.3` 起即已修改），但 `1.0.3`–`1.2.0` 打包管线未随包附带 `libUnityPlugin.so`
      与 `game.dat`，运行时自然回退读取明文 `global-metadata.dat`。
    * `1.3.0` 体积跃升约 718 KB（arm64）：除启用 `game.dat` 外，崩溃上报 SDK 由 SmartBeat（移除 `libSmartBeatNdk.so`）切换至 Backtrace + Crashpad（新增托管程序集 `Backtrace.Unity.dll` 共
      121 个类型及 `libbacktrace-native.so`）。

除特别注明外，下文地址均为 `1.5.0 arm64-v8a` 的 RVA。

### 文件结构

以 `1.5.0 arm64-v8a`（69,005,904 字节 = `0x41ceb4c`）为例：

| 节                                                  | 虚拟地址    | 文件偏移    | 大小        | 说明                                                                                  |
|-----------------------------------------------------|-------------|-------------|-------------|---------------------------------------------------------------------------------------|
| `.note.gnu.build-id`                                | `0x1c8`     | `0x1c8`     | `0x24`      | GNU Build ID                                                                          |
| `.dynsym` / `.dynstr`                               | `0x48d8`    | `0x48d8`    | `0x285db`   | 2,482 项动态符号与字符串表                                                            |
| `.rela.dyn`                                         | `0x2e278`   | `0x2e278`   | `0xe4b2c8`  | 624,499 项重定位（约 14.3 MB，填充虚表、元数据引用表与 `.init_array`）                |
| `.rela.plt` / `.plt`                                | `0xe79540`  | `0xe79540`  | `0x5520`    | 外部导入函数重定位与 PLT 跳板                                                         |
| `.text`                                             | `0xe7ea60`  | `0xe7ea60`  | `0x449d20`  | C++ 运行时（`il2cpp::vm/os/gc/icalls`）、zlib/PAL、静态 `libc++`                      |
| `il2cpp`                                            | `0x12c8780` | `0x12c8780` | `0x1c25e4c` | IL2CPP AOT 生成托管代码段（`SHT_PROGBITS`，`SHF_ALLOC \| SHF_EXECINSTR`，约 28.1 MB） |
| `.rodata`                                           | `0x2eee5d0` | `0x2eee5d0` | `0x3ed23d`  | 字符串常量、P/Invoke 模块/符号名、反射与调试表                                        |
| `.eh_frame_hdr` / `.eh_frame` / `.gcc_except_table` | `0x32db810` | `0x32db810` | `0x8b67ec`  | C++ / 托管异常展开表（约 8.7 MB）                                                     |
| `.note.android.ident`                               | `0x3b92000` | `0x3b92000` | `0x98`      | API `21`、NDK `r19`、build `5232133`                                                  |
| `.init_array`                                       | `0x3ba2098` | `0x3b92098` | `0x48`      | 9 项全局构造：前 8 项初始化互斥锁/TLS/搜索后缀，第 9 项（`0xe7f99c`）登记代码注册回调 |
| `.fini_array`                                       | `0x3ba20e0` | `0x3b920e0` | `0x10`      | `[0] = 0xe7fd90`（空 `ret`）、`[1] = 0xe7fd80`（`__cxa_finalize`）                    |
| `.data.rel.ro`                                      | `0x3ba20f0` | `0x3b920f0` | `0x31fc48`  | `g_CodeRegistration`、`g_MetadataRegistration`、方法指针表与虚表                      |
| `.dynamic`                                          | `0x3ec1d38` | `0x3eb1d38` | `0x1e0`     | `SONAME = libil2cpp.so`                                                               |
| `.got` / `.got.plt`                                 | `0x3ec1f18` | `0x3eb1f18` | `0x100618`  | 可写全局偏移表（无 `PT_GNU_RELRO`、无 `BIND_NOW`）                                    |
| `.data`                                             | `0x3fc2530` | `0x3fb2530` | `0x21c3c0`  | 全局可写数据与元数据引用槽位                                                          |
| `.bss`                                              | `0x41de900` | `0x41ce8f0` | `0x2b4560`  | `MetadataCache` 全局句柄、P/Invoke 函数指针缓存、GC 与运行时状态                      |
| `.comment` / `.gnu_debuglink`                       | —           | `0x41ce8f0` | `0x146`     | 编译器标识与外部符号文件名 `libil2cpp.sym.so`（未随包提供）                           |

* **段映射与 `il2cpp` 节命名原因**：仅 2 个 `PT_LOAD`——`PT_LOAD[0]`（`R+X`，`0x0..0x3b92098`）与 `PT_LOAD[1]`（`R+W`，虚拟地址 `0x3ba2098` 对应文件偏移 `0x3b92098`，固定差值 `0x10000`）。
  `il2cpp` 节故意不加前导点 `.`，使其名称满足 C 标识符规则，从而令链接器自动合成节边界符号 `__start_il2cpp` 与 `__stop_il2cpp`，供 IL2CPP 栈回溯与采样器判定 PC 是否落在托管生成代码区间，
  **并非加壳段**。
* **无自解密壳**：`arm64` 的 `e_entry = 0xe7ea60` 为 BFD `ld` 默认回退至 `.text` 首地址的内部静态析构辅助函数（由 `_INIT_0` 注册至 `__cxa_atexit`），`.text` 与 `il2cpp` 全段均为明文机器码。
* **`1.5.0 armeabi-v7a` 对照**（55,628,352 字节 = `0x350cdb5`，`e_flags = 0x05000200` EABI5 硬浮点，A32 + Thumb-2）：由 `gold 1.12`（`.note.gnu.gold-version`）链接，故 `e_entry = 0x0` 且生成了
  `PT_GNU_RELRO`；关键节为 `.plt` `0x4f0824`（`0x3404`）、`.text` `0x4f3c28`（`0x422c38`）、`il2cpp` `0x916860`（`0x2161b84`）、`.ARM.exidx`/`.ARM.extab` `0x2a783e4`（`0x3c511c`）、`.rodata`
  `0x2e3d500`（`0x3a7f20`）、`.fini_array` `0x31e6bc0`（2 项）、`.data.rel.ro` `0x31e6bd0`（`0x198300`）、`.init_array` `0x337eed0`（9 项，第 9 项 `0x4f4e18` 登记 `0x8e0718`）、`.data`
  `0x337f000`（`0x10deb4`）、`.got` `0x348ceb4`（`0x80c38`）、`.bss` `0x350db00`（`0xd0fbc`）。`PT_LOAD[1]` 虚拟地址与文件偏移固定相差 `0x1000`。

## 导出

* `arm64-v8a` 的 `.dynsym` 共 **2,482 项**：**2,201 个已定义导出**（1,557 个函数、631 个数据对象、9 个链接器边界绝对符号、4 个节/无类型边界符号）、280 个外部导入、1 个空符号。
* `armeabi-v7a` 的 `.dynsym` 共 **2,606 项**：**2,346 个已定义导出**（1,708 个函数、632 个数据对象、6 个边界符号）、259 个外部导入、1 个空符号。
* **无 JNI 入口**：不导出 `JNI_OnLoad` 或任何 `Java_*` 符号，Java 层不直接与本库交互。

已定义导出符号分类统计：

| 类别                    | arm64 | armv7 | 说明                                                                                                                                                                                                                                                                                                       |
|-------------------------|-------|-------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `il2cpp_*` 运行时 API   | 229   | 229   | 全部由 `libunity.so` 在启动期通过 `dlsym` 按名绑定                                                                                                                                                                                                                                                         |
| 内部 PAL / COM / 插件桩 | 25    | 25    | `CreateZStream`/`ReadZStream`/`WriteZStream`/`Flush`/`CloseZStream`（zlib 流，5 项）、`UseUnityPalForTimeZoneInformation`/`UnityPal*`（时区 PAL，4 项）、`DllGetActivationFactory`/`DllCanUnloadNow`（COM/WinRT，2 项）、`UnityAdsEngine*`（4–8 字节空桩，14 项），供 `[DllImport("__Internal")]` 直接调用 |
| 代码段与链接器边界      | 13    | 6     | `__start_il2cpp`、`__stop_il2cpp`、`__data_start`、`__bss_start`、`_edata`、`_end` 等                                                                                                                                                                                                                      |
| 静态 C++ / 展开运行库   | 1,934 | 2,086 | 静态链入的 `libc++`/`libc++abi`（`_Z*`、`__cxa_*`、`__dynamic_cast`）及异常展开/软浮点辅助（arm64 含 `__register_frame*`；armv7 另含 `libunwind` `unw_*`、`__aeabi_*`、`__emutls_*` 与 `long double` 数学函数 `*l`）                                                                                       |

关键导出符号双 ABI 对照：

| arm64       | armv7       | 符号                                | 签名                                                                                           | 功能                               |
|-------------|-------------|-------------------------------------|------------------------------------------------------------------------------------------------|------------------------------------|
| `0x103b464` | `0x6bcce8`  | `il2cpp_init`                       | `int il2cpp_init(const char *domain_name)`                                                     | 初始化 IL2CPP 运行时与根域         |
| `0x103b49c` | `0x6bcd14`  | `il2cpp_init_utf16`                 | `int il2cpp_init_utf16(const Il2CppChar *domain_name)`                                         | UTF-16 根域初始化                  |
| `0x103b52c` | `0x6bcda0`  | `il2cpp_shutdown`                   | `void il2cpp_shutdown(void)`                                                                   | 关闭运行时并回收资源               |
| `0x103b534` | `0x6bcda8`  | `il2cpp_set_data_dir`               | `void il2cpp_set_data_dir(const char *data_path)`                                              | 设置 `Data` 目录（含 `Metadata/`） |
| `0x103b570` | `0x6bcde4`  | `il2cpp_resolve_icall`              | `Il2CppMethodPointer il2cpp_resolve_icall(const char *name)`                                   | 解析 Unity 内部调用（icall）       |
| `0x103b5cc` | `0x6bce38`  | `il2cpp_class_from_name`            | `Il2CppClass *il2cpp_class_from_name(const Il2CppImage *, const char *ns, const char *name)`   | 按命名空间与类名查找类型           |
| `0x103b5f4` | `0x6bce60`  | `il2cpp_class_get_method_from_name` | `const MethodInfo *il2cpp_class_get_method_from_name(Il2CppClass *, const char *, int argc)`   | 按方法名与参数个数查找方法         |
| `0x103b694` | `0x6bcf00`  | `il2cpp_stats_dump_to_file`         | `bool il2cpp_stats_dump_to_file(const char *path)`                                             | 导出运行时统计信息                 |
| `0x103bbc0` | `0x6bd494`  | `il2cpp_domain_get`                 | `Il2CppDomain *il2cpp_domain_get(void)`                                                        | 获取当前应用程序域                 |
| `0x103bbcc` | `0x6bd4a0`  | `il2cpp_domain_get_assemblies`      | `const Il2CppAssembly **il2cpp_domain_get_assemblies(const Il2CppDomain *, size_t *size)`      | 枚举已装载程序集                   |
| `0x103bf2c` | `0x6bd7b0`  | `il2cpp_runtime_invoke`             | `Il2CppObject *il2cpp_runtime_invoke(const MethodInfo *, void *, void **, Il2CppException **)` | 反射调用托管方法                   |
| `0x103bf78` | `0x6bd7f8`  | `il2cpp_thread_attach`              | `Il2CppThread *il2cpp_thread_attach(Il2CppDomain *)`                                           | 将原生线程附着至托管运行时         |
| `0x103c174` | `0x6bd9f0`  | `il2cpp_image_get_class`            | `const Il2CppClass *il2cpp_image_get_class(const Il2CppImage *, size_t index)`                 | 按索引遍历 Image 内类型            |
| `0x12c8780` | `0x916860`  | `__start_il2cpp`                    | `extern const uint8_t __start_il2cpp[]`                                                        | `il2cpp` 托管代码段起始地址        |
| `0x2eee5cc` | `0x2a783e4` | `__stop_il2cpp`                     | `extern const uint8_t __stop_il2cpp[]`                                                         | `il2cpp` 托管代码段结束地址        |

## 加固

| 机制               | `arm64-v8a`         | `armeabi-v7a`       | 说明                                                                                            |
|--------------------|---------------------|---------------------|-------------------------------------------------------------------------------------------------|
| 代码加壳 / 自解密  | 无                  | 无                  | `.text`、`il2cpp` 全段明文；无 `.kcniceway` 段，无 O-LLVM 平坦化                                |
| 元数据双层加密     | 有（`1.3.0+` 启用） | 有（`1.3.0+` 启用） | `game.dat` + [libUnityPlugin.so](libUnityPlugin.so.md)：整块 RC4 + 字符串池**按需原地**差分异或 |
| 托管层反作弊       | 有（仅启用反加速）  | 有（仅启用反加速）  | 编入 `ACTk.Runtime.dll`（79 个类型），仅启动 `SpeedHackDetector`                                |
| 内存数值混淆       | 有（局部）          | 有（局部）          | `ObscuredInt`/`ObscuredDouble` 经 `ObscuredUtils` 供两处 Lua 模块使用                           |
| 外部完整性校验     | 有                  | 有                  | `libklabniceway.so` 每 5 秒校验可执行节累加和；`libjackpot-core.so` 计算文件摘要上送            |
| 原生反调试         | 无                  | 无                  | 本库自身无 `ptrace`/`TracerPid`/`frida` 检测，依赖外部壳库                                      |
| NX / Stack Canary  | 有 / 有             | 有 / 有             | `PT_GNU_STACK` 无 `PF_X`；均导入 `__stack_chk_fail`（arm64 另检出 `__FD_SET_chk`）              |
| RELRO / `BIND_NOW` | **无** / 无         | Partial / 无        | arm64 自定义链接脚本未生成 `PT_GNU_RELRO`；双 ABI 均未置 `BIND_NOW`，`.got` 运行期可写          |
| Strip / BTI & PAC  | 已 strip / 无       | 已 strip / —        | 移除 `.symtab`（保留 229 个 `il2cpp_*` 动态符号）；arm64 未启用 `.note.gnu.property`            |

### 元数据双层加密与按需解码特征

* **第一层（启动期整块 RC4）**：`MetadataCache::Initialize` 委托 `libUnityPlugin.so!il2cpp_get_global_metadata`（opcode `107`）读取 `Metadata/game.dat`，使用容器头内明文携带的 4 字节密钥做标准
  RC4 解密，还原出 `global-metadata.dat` 内存镜像（含文件头、全部元数据索引表及**已呈明文**的 C# 字符串字面量池 `stringLiteralData`）。
* **第二层（运行期按需原地差分解码）**：RC4 完成后，标识符字符串池（`header->stringOffset`，`1.5.0` 为 `1,390,296` 字节）**仍保持差分异或密文**。`MetadataCache::Initialize` 仅先解码 85 个
  `Il2CppImage` 与 85 个 `Il2CppAssembly` 的名称字段；其余类名、命名空间、方法名、字段名、属性名、事件名与参数名均在首次通过 `MetadataCache::GetStringFromIndex` 访问时才调用
  `il2cpp_get_string`（opcode `108`）原地覆写为明文（由插件内的 `std::mutex` 与 `std::set<int>` 去重防重入）。
* **防护薄弱点**：
    1. `game.dat` 容器自身以明文存储 4 字节 RC4 密钥，两层算法完全确定且可离线还原（见 [decrypt_global_metadata.py](../../bin/decrypt_global_metadata.py)）。
    2. 运行期内存 dump `s_GlobalMetadata` 时，未访问到的类型/成员名称虽仍处于第二层密文态，但结合偏移 `offset % 255` 或插件去重表 `g_il2cpp_string_index_table` 即可无损恢复。
    3. `dlopen("libUnityPlugin.so")` 未校验插件签名或哈希；且若插件缺失或 `game.dat` 打开失败，会自动清空字符串解码回调并无感回退至明文 `Metadata/global-metadata.dat`。
    4. 完整的 229 个 `il2cpp_*` 导出符号与 arm64 完全可写的 `.got` 大幅降低了运行时 API 定位与 PLT/GOT Hook 的成本。

### 托管层反作弊（ACTk）核查

本库编入了 [Anti-Cheat Toolkit](https://codestage.net/)（`ACTk.Runtime.dll`，79 个类型）。结合 C# 还原代码、反编译 Lua 脚本，以及 APK `assets/bin/Data/` 内全部 16 个场景/资源包（**7,715**
个序列化 `MonoBehaviour`）与热更目录 `assets/asset-latest/AssetBundles` 全部 **5,267 个** AssetBundle（**394,055** 个序列化 `MonoBehaviour`，解析失败 0 个，合计 401,770 个实例）交叉核查结果如下：

| 组件                                                                                                             | 启用状态     | 核查依据与实际行为                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
|------------------------------------------------------------------------------------------------------------------|--------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `SpeedHackDetector`                                                                                              | **已启用**   | `Oz.Framework.Launcher.Start`（`0x13FFDD0` → `MoveNext` `0x1400B0C`，调用点 `0x1400D44`）调用 `StartDetection(OnSpeedHackDetected)`；命中加速时（`0x13FFE6C`）同步加载 `UIVersionControl/PanelWarning`，点击确认按钮触发 `Launcher.Restart`（`0x1400660`）重载 0 号场景                                                                                                                                                                                                                                                                                                                                                                                   |
| `ObscuredTypes` / `ObscuredUtils`                                                                                | **局部使用** | [ObscuredUtils.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Utility/ObscuredUtils.cs)（`0x13E8278`–`0x13E8290`）经 tolua `Oz_Utility_ObscuredUtilsWrap` 暴露给 Lua，仅在两处脚本实际使用：<br/>1. [InfoPlayer.lua](../../assets/lua/luajit64-decompile/info/InfoPlayer.lua)：以 `ObscuredInt` 封装玩家 `gold`、`diamond`、`diamondPay`、`power`；<br/>2. [ModifyValue.lua](../../assets/lua/luajit64-decompile/gamelogic/fight/objectpool/unit.bdl/ModifyValue.lua)：元表 `__newindex`/`__index` 以 `ObscuredDouble` 封装战斗单位属性 `BaseValue`（但计算结果 `self.Value` 仍以明文 Lua `number` 缓存，且未启动 `ObscuredCheatingDetector`） |
| `ObscuredCheatingDetector`、`TimeCheatingDetector`、`WallHackDetector`、`InjectionDetector`、`CodeHashGenerator` | **未启用**   | C# 与 Lua 均无调用点（`InjectionDetector` 在 IL2CPP 平台本身仅打印不支持提示）；APK 内置与热更 AssetBundle 全部 401,770 个序列化 `MonoBehaviour` 中均 **0 处**挂载上述 `CodeStage.AntiCheat.*` 组件                                                                                                                                                                                                                                                                                                                                                                                                                                                       |

### 外部完整性校验边界

* **`libklabniceway.so`（启动基线 + 5 秒周期巡检）**：将 `libil2cpp.so` 列入 4 库可执行节校验表首位。在 `SDK <= 28` 下按 ELF 节头表取 `SHF_ALLOC | SHF_EXECINSTR` 最大末尾偏移（`1.5.0`
  arm64 为 `0x2EEE5CC`、armv7 为 `0x2A783E4`，恰好完整覆盖 ELF 头、`.plt`、`.text` 与 `il2cpp` 节）计算磁盘文件累加和；在 `SDK >= 29` 下对首次观测到的 `r?x` 内存映射建立动态快照基线。后台线程每
  5 秒重算内存 `r?x` 段字节累加和，一旦在 `.text` 或 `il2cpp` 节实施 Inline Hook 导致校验和失配，立即执行 `kill(getpid(), SIGKILL)`
  （详见 [libklabniceway.so.md](libklabniceway.so.md)）。**注意**：`.got`（`0x3EC1F18`）与 `.data`/`.bss` 位于 `PT_LOAD[1]`（`rw-p`），不在可执行段校验范围内。
* **`libjackpot-core.so`（网络请求签名上送）**：`_KJACore_AssetStateLogGenerateV2` 读取磁盘上的 `libjackpot-core.so` 与同目录 `libil2cpp.so` 计算 MD5/SHA-1/SHA-256 摘要并按字节异或，拼入
  APK 签名摘要后经流密码混淆为 Base64 字符串返回给 Lua 层随请求上送服务端，用于检测离线重打包篡改（详见 [libjackpot-core.so.md](libjackpot-core.so.md)）。
* **`libassistant1.so` / `libassistant2.so`**：仅与 `libklabniceway.so` 构成三方互查，**不监控** `libil2cpp.so`。

## 功能点

### `libunity.so` 动态装载与运行时初始化链路

`libunity.so` 不以 `DT_NEEDED` 依赖 `libil2cpp.so`，也不包含完整字面量 `"libil2cpp.so"`，而是在 `UnityMain` 线程初始化函数（arm64 `0x3CA8AC` / armv7 `0x27ECE8`）中传入短名 `"il2cpp"`
动态拼装路径并装载：

```mermaid
sequenceDiagram
    participant Unity as libunity.so (UnityMain)
    participant Linker as Android Dynamic Linker
    participant IL2CPP as libil2cpp.so
    participant Plugin as libUnityPlugin.so
    Unity ->> Unity: sub_3c265c("il2cpp") 拼接 "<nativeLibraryDir>/libil2cpp.so"
    Unity ->> Linker: sub_35a46c → dlopen(path, RTLD_NOW)
    Linker ->> IL2CPP: 执行 .init_array[0..7]（构造全局锁、TLS 键与库后缀表）
    Linker ->> IL2CPP: 执行 .init_array[8] (0xe7f99c)<br/>登记回调 s_Il2CppCodegenRegistration (0x12657b0)
    Linker -->> Unity: 返回句柄 (缓存于 libunity.so .bss:0x1189140)
    Unity ->> IL2CPP: 连续 229 次 dlsym 绑定全部 il2cpp_* 导出至函数指针表
    Unity ->> IL2CPP: il2cpp_set_data_dir("<apk_or_data>/bin/Data")
    Unity ->> IL2CPP: il2cpp_init("IL2CPP Root Domain") → Runtime::Init
    IL2CPP ->> IL2CPP: 触发 s_Il2CppCodegenRegistration → MetadataCache::Register<br/>写入 g_CodeRegistration / g_MetadataRegistration
    IL2CPP ->> Plugin: MetadataCache::Initialize → sub_106e830<br/>dlopen("libUnityPlugin.so", RTLD_LAZY) + dlsym("query_call_back")
    Plugin -->> IL2CPP: query_call_back(107) / query_call_back(108)
    IL2CPP ->> Plugin: sub_106f060("game.dat") → il2cpp_get_global_metadata("<Data>/Metadata/game.dat")
    Plugin -->> IL2CPP: RC4 解密返回 global-metadata.dat 内存缓冲区
    IL2CPP ->> Plugin: 解码 85 个 Image/Assembly 名称；后续运行期经 GetStringFromIndex 按需解码其余标识符
```

* **`libunity.so` 绑定校验**：`LoadIl2Cpp`（arm64 `0x35A46C` / armv7 `0x22FD44`）对全部 229 个 `il2cpp_*` 符号逐一执行 `dlsym`，任一缺失均记录 `"il2cpp: function <name> not found\n"`
  、调用 `dlclose` 并弹出 `"Failed to load Il2CPP."` 终止启动。
* **AOT 注册表锚点（`1.5.0` 双 ABI）**：`.init_array[8]` 将 `s_Il2CppCodegenRegistration` 挂入初始化链表，在 `MetadataCache::Initialize` 之前调用 `il2cpp_codegen_register` →
  `MetadataCache::Register`，写入逆向工具（`Il2CppDumper` / `Cpp2IL`）依赖的三大核心注册结构：

| 结构 / 函数                   | `arm64-v8a` RVA | `armeabi-v7a` RVA | `.bss` 缓存槽位（arm64 / armv7） | 说明                                                         |
|-------------------------------|-----------------|-------------------|----------------------------------|--------------------------------------------------------------|
| `s_Il2CppCodegenRegistration` | `0x12657B0`     | `0x8E0718`        | —                                | 由 `.init_array[8]`（`0xE7F99C` / `0x4F4E18`）注册           |
| `il2cpp_codegen_register`     | `0x10B6948`     | `0x73F708`        | —                                | 转调 `MetadataCache::Register`（`0x106E6E0` / `0x6F2B40`）   |
| `g_CodeRegistration`          | `0x3EBBCC0`     | `0x337BF10`       | `0x41F6470` / `0x35202D4`        | 85 个 `Il2CppCodeGenModule`、泛型方法指针与 P/Invoke 桥表    |
| `g_MetadataRegistration`      | `0x3EBBE98`     | `0x337C000`       | `0x41F6478` / `0x35202D8`        | `Il2CppType` 表、字段偏移表、元数据用法引用表（经 GOT 加载） |
| `s_Il2CppCodeGenOptions`      | `0x32D5864`     | `0x31E26EC`       | `0x41F6480` / `0x35202DC`        | 代码生成选项（如虚方法最大递归深度）                         |

### `MetadataCache` 元数据解密改造

相比官方 Unity `2019.4.26f1c1` 的 `libil2cpp/vm/MetadataCache.cpp` 与 `MetadataLoader.cpp`，本库共植入 3 个全局回调指针及 4 处钩子逻辑（插件内部实现与 `game.dat`
记录格式详见 [libUnityPlugin.so.md](libUnityPlugin.so.md) 与 [global-metadata.dat.md](global-metadata.dat.md)）：

| 内部函数 / 全局槽位                 | `arm64-v8a`               | `armeabi-v7a`             | 职责                                                                             |
|-------------------------------------|---------------------------|---------------------------|----------------------------------------------------------------------------------|
| `InitUnityPlugin`（新增）           | `0x106E830`               | `0x6F2CCC`                | `dlopen("libUnityPlugin.so", RTLD_LAZY)`，取 `query_call_back(0x6B)` 与 `(0x6C)` |
| `MetadataCache::Initialize`         | `0x106E8CC`               | `0x6F2D94`                | 选择 `"game.dat"` 或 `"global-metadata.dat"`，失败自动回退并清空字符串回调       |
| `MetadataLoader::LoadMetadataFile`  | `0x106F060`               | `0x6F36B8`                | 拼接 `"Metadata/<fileName>"`；命中 `"game.dat"` 时转调插件 `107` 回调            |
| `MetadataCache::GetStringFromIndex` | `0x1064364`               | `0x6E7B90`                | 定位 `stringOffset + index`；若 `108` 回调非空则先原地解码该名称再返回指针       |
| `s_QueryCallBack`                   | `0x41F6488`               | `0x35202E0`               | 缓存 `libUnityPlugin.so!query_call_back`                                         |
| `s_Il2CppGetGlobalMetadata`         | `0x41F6490`               | `0x35202E4`               | 缓存 opcode `107`（`0x6B`）回调 `char *(*)(const char *path)`                    |
| `s_Il2CppGetString`                 | `0x41F6498`               | `0x35202E8`               | 缓存 opcode `108`（`0x6C`）回调 `void (*)(char *s, int offset)`                  |
| `s_GlobalMetadata` / `Header`       | `0x41F64A0` / `0x41F64A8` | `0x35202EC` / `0x35202F0` | 解密后的元数据基址与 `Il2CppGlobalMetadataHeader *`                              |

还原后的核心改造代码（双 ABI 逻辑完全一致）：

```cpp
// 1. 插件探测：sub_106e830 (arm64) / sub_6f2ccc (armv7)
static bool InitUnityPlugin() {
    void *h = il2cpp::os::LibraryLoader::LoadDynamicLibrary("libUnityPlugin.so", RTLD_LAZY);
    if (h)
        s_QueryCallBack = (QueryCallBackFn)dlsym(h, "query_call_back");
    if (s_QueryCallBack) {
        s_Il2CppGetGlobalMetadata = (ReadMetaFn)s_QueryCallBack(107); // 0x6B
        s_Il2CppGetString         = (DecStrFn)s_QueryCallBack(108);   // 0x6C
        return s_Il2CppGetString != nullptr && s_Il2CppGetGlobalMetadata != nullptr;
    }
    return false;
}

// 2. 文件加载分流：MetadataLoader::LoadMetadataFile (0x106f060 / 0x6f36b8)
void *MetadataLoader::LoadMetadataFile(const char *fileName) {
    std::string path = utils::PathUtils::Combine(utils::Runtime::GetDataDir(), "Metadata", fileName);
    if (s_Il2CppGetGlobalMetadata && fileName[1] == 'a') { // 'a' 区分 "game.dat" 与 "global-metadata.dat"
        return s_Il2CppGetGlobalMetadata(path.c_str());    // RC4 解密整块元数据
    }
    /* 否则走标准 os::File::Open + MemoryMappedFile::Map 映射明文文件 */
}

// 3. 初始化与失败回退：MetadataCache::Initialize (0x106e8cc / 0x6f2d94)
bool MetadataCache::Initialize() {
    const char *name = InitUnityPlugin() ? "game.dat" : "global-metadata.dat";
    s_GlobalMetadata = MetadataLoader::LoadMetadataFile(name);
    if (!s_GlobalMetadata) {
        s_GlobalMetadata  = MetadataLoader::LoadMetadataFile("global-metadata.dat");
        s_Il2CppGetString = nullptr;                       // 回退明文时关闭字符串按需解码
        if (!s_GlobalMetadata) return false;
    }
    /* ... 构建 Image / Assembly 表（仅在此处内联解码 85 个程序集相关名称）... */
}

// 4. 标识符按需原地解码：MetadataCache::GetStringFromIndex (0x1064364 / 0x6e7b90)
const char *MetadataCache::GetStringFromIndex(StringIndex index) {
    char *s = (char *)s_GlobalMetadata + s_GlobalMetadataHeader->stringOffset + index;
    if (s_Il2CppGetString)
        s_Il2CppGetString(s, index);                       // 首次访问时按 index % 255 链式异或原地还原
    return s;
}
```

* **内联扩散与字面量豁免**：Clang 将 `GetStringFromIndex` 内联到了 `FromTypeDefinition`（`0x106B3BC`）、`GetGenericParameterFromIndex`（`0x106401C`）、`Class::SetupProperties`（
  `0x1065768`）、`Class::SetupMethods`（`0x106638C`）、`Class::SetupEvents`（`0x1066E4C`）及 `Image::AddTypesToNametoClassHashTable`（`0x106BE1C`）中（全库对 `s_Il2CppGetString` 共 15
  处指令引用，全部来自 `GetStringFromIndex` 及其内联点）。而读取 C# 字符串常量的 `GetStringLiteralFromIndex` 未调用 `s_Il2CppGetString`，因 `stringLiteralData` 区在第一层 RC4 后已是明文。
* **各版本元数据规模与 RC4 密钥演进**：

| 版本              | 元数据载体            | 明文大小（B） | Image 数 | 类型数 | 方法数 | 字符串字面量 | 标识符池（B） | `game.dat` RC4 密钥 |
|-------------------|-----------------------|---------------|----------|--------|--------|--------------|---------------|---------------------|
| `1.0.3` / `1.0.4` | `global-metadata.dat` | 11,575,860    | 84       | 10,781 | 84,113 | 19,164       | 1,367,348     | —（未启用加密）     |
| `1.1.0`           | `global-metadata.dat` | 11,578,512    | 84       | 10,783 | 84,128 | 19,169       | 1,367,552     | —（未启用加密）     |
| `1.2.0`           | `global-metadata.dat` | 11,579,292    | 84       | 10,784 | 84,131 | 19,171       | 1,367,656     | —（未启用加密）     |
| `1.3.0`           | `game.dat`            | 11,729,256    | 85       | 10,946 | 85,193 | 19,542       | 1,388,704     | `10 DC CB C7`       |
| `1.4.0`           | `game.dat`            | 11,732,104    | 85       | 10,947 | 85,206 | 19,570       | 1,389,152     | `4E A5 37 A2`       |
| `1.5.0`           | `game.dat`            | 11,748,184    | 85       | 10,967 | 85,337 | 19,592       | 1,390,296     | `7C 42 A8 10`       |

### 托管程序集构成与核心业务安全模块

`1.5.0` 的 `il2cpp` 代码段由 **85 个托管程序集**（10,967 个类型、85,337 个方法、40,014 个字段、13,814 个属性）编译而成：

| 分组                  | 程序集数量 | 代表程序集（类型数）                                                                                                                                                                                                                                                         | 说明                                                                                                         |
|-----------------------|------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------|
| 游戏自研与业务主代码  | 7          | `Assembly-CSharp.dll`（4,151）、`Oz.GameFramework.Runtime.dll`（47）、`Oz.GameFramework.Runtime.Resource.dll`（21）、`Oz.GameFramework.Runtime.Download.dll`（6）、`Assembly-CSharp-firstpass.dll`（6）、`Debugger.dll`（5）、`Oz.GameFramework.Runtime.Coroutines.dll`（2） | 启动框架、资源热更与加密流、SQLite 转加密、ToLua 绑定（`*Wrap`）、Jackpot SDK 托管层与全部 UI/战斗 C# 支撑类 |
| 脚本、网络与序列化    | 6          | `Newtonsoft.Json.dll`（299）、`Grpc.Core.dll`（237）、`Google.Protobuf.dll`（203）、`Grpc.Core.Api.dll`（61）、`ICSharpCode.SharpZipLib.dll`（35）、`CString.dll`（15）                                                                                                      | gRPC + Protobuf 通信、JSON 清单解析、ToLua 字符串库                                                          |
| 演出、渲染与 AR       | 7          | `spine-unity.dll`（218）、`Cinemachine.dll`（189）、`DOTween.dll`（179）、`Unity.TextMeshPro.dll`（173）、`Unity.Timeline.dll`（122）、`Unity.XR.ARSubsystems/ARFoundation/ARCore`（84/65/45）                                                                               | 2D Spine、3D 镜头与演出动画、AR 拍照模式                                                                     |
| 安全、崩溃与平台 SDK  | 7          | `Backtrace.Unity.dll`（121，`1.3.0` 新增）、`ACTk.Runtime.dll`（79）、`Firebase.Platform/App/Messaging`（37/33/17）、`Unity.Notifications.Android.dll`（15）、`NativeGallery.Runtime.dll`（15）                                                                              | 反作弊工具包、崩溃收集、推送通知与相册交互                                                                   |
| Unity 引擎与 .NET BCL | 58         | `mscorlib.dll`（1,561）、`System.Xml.dll`（728）、`System.dll`（645）、`UnityEngine.CoreModule.dll`（635）、`UnityEngine.UI.dll`（196）等                                                                                                                                    | 标准类库与 Unity 模块化引擎绑定                                                                              |

位于本库 `il2cpp` 段内的关键资源加解密与安全逻辑入口（详见各自专题文档与还原源码）：

| 子系统             | 托管类与方法                                                                            | `1.5.0` arm64 RVA                       | 核心职责与关联文档                                                                                                                                                                                            |
|--------------------|-----------------------------------------------------------------------------------------|-----------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 启动与反加速       | `Oz.Framework.Launcher.Awake` / `Start` / `OnSpeedHackDetected`                         | `0x13FF774` / `0x13FFDD0` / `0x13FFE6C` | 挂载全部管理器组件、执行版本热更检查并启动 `SpeedHackDetector`（[Launcher.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Launcher.cs)）                                                  |
| Lua 隐写密钥与验签 | `LuaManager.GetCommonKey`、`LuaResLoader.DecryptLuaFile`、`SecurityUtil.GetLuaHash`     | `0x140157C` / `0x1F83D14` / `0x2EDC3E4` | 从 `icon-show.png` R 通道提取 `"4433227890"`，校验剥离 Lua 资源前 20B SHA-1 与后 32B MD5，经 `GetRadLuaHash(3)` 抽样 3 份脚本哈希生成请求签名（[libtolua.so.md](libtolua.so.md)、[Lua.md](../assets/Lua.md)） |
| MasterData 转加密  | `KlabVfs.Deflate` / `GetSqliteMasterKey` / `GetRawSqliteKey`                            | `0x1330EA8` / `0x1331518` / `0x133162C` | 解开 CDN 外层三路 LCG（`1972, 1354, 800`），以 `PlayerPrefs["SQ"]` + `HMAC-SHA1(path)` 派生设备绑定密钥重加密落盘（[libklbsqlite3.so.md](libklbsqlite3.so.md)、[MasterData.md](../assets/MasterData.md)）     |
| AssetBundle 流解密 | `AssetBundleStream.Read`、`CryptoUtility.Rand`                                          | `0x2E68010` / `0x2E9160C`               | 计算随机读取步长对齐偏移并调用 `_Lapis_Decrypt` 原地异或解密加密包（[libLapis.so.md](libLapis.so.md)、[Unity-AssetBundle.md](../assets/Unity-AssetBundle.md)）                                                |
| 设备环境与资产日志 | `Jackpot.AndroidPlatform.IsRooted` / `SubscribeAssetStateLog` / `GenerateAssetStateLog` | `0x176644C` / `0x17665F8` / `0x17669B0` | P/Invoke 桥接 `libjackpot-core.so` 执行 `su`/`TracerPid` 检测并生成含 `libil2cpp.so` 文件摘要的 V2 资产状态日志（[libjackpot-core.so.md](libjackpot-core.so.md)）                                             |

### 原生互操作边界（P/Invoke）

托管代码中的外部 `[DllImport]` 方法由 IL2CPP 生成包装函数，首次调用时在栈上构造 `PInvokeArguments` 并调用 `il2cpp::vm::PlatformInvoke::Resolve`（arm64 `0x10B6C18`），利用 `_INIT_0`
预置的前后缀组合表（`""`/`"lib"` × `".so"`/`".dll"`/`".dylib"`/`".bundle"`）经 `dlopen` + `dlsym` 按需延迟装载目标库并缓存函数指针（`[DllImport("__Internal")]` 则直接编译为对本库
`.text` 内符号的 `bl` 调用，不经过 `Resolve`）。

扫描 `1.5.0 arm64-v8a` 的 `il2cpp` 段全部 **2,037 处** `PlatformInvoke::Resolve` 调用点，Android 平台实际生效的外部原生模块如下：

| P/Invoke 模块名         | 对应 APK 原生库               | 唯一符号数 | 托管绑定类                                        | 用途与专题文档                                                                                                            |
|-------------------------|-------------------------------|------------|---------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------|
| `AkSoundEngine`         | `libAkSoundEngine.so`         | 1,072      | `AkSoundEnginePINVOKE`                            | Wwise `2019.2.5` 音频引擎接口（[libAkSoundEngine.so.md](libAkSoundEngine.so.md)）                                         |
| `gpg`                   | `libgpg.so`                   | 482        | `GooglePlayGames.Native.Cwrapper.*`               | Google Play Games C++ SDK 成就/存档/登录                                                                                  |
| `tolua`                 | `libtolua.so`                 | 162        | `LuaInterface.LuaDLL`                             | tolua 运行时、定制 LuaJIT 虚拟机与内置 C 扩展库（[libtolua.so.md](libtolua.so.md)）                                       |
| `grpc_csharp_ext`       | `libgrpc_csharp_ext.so`       | 103        | `Grpc.Core.Internal.NativeMethods`                | gRPC 通信底层 C 扩展                                                                                                      |
| `UnityARCore`           | `libUnityARCore.so`           | 71         | `UnityEngine.XR.ARCore.*`                         | ARCore 会话、相机、平面与锚点追踪                                                                                         |
| `FirebaseCppApp-6_16_0` | `libFirebaseCppApp-6_16_0.so` | 36         | `Firebase.AppUtilPINVOKE`                         | Firebase C++ 核心与 FCM 消息桥接                                                                                          |
| `klbsqlite3`            | `libklbsqlite3.so`            | 31         | `KlabVfs`、`Jackpot.Sqlite.SQLite`                | SQLite `3.28.0` 与只读透明解密 `klb_vfs`（含未导出的死声明 `sqlite3_key`，见 [libklbsqlite3.so.md](libklbsqlite3.so.md)） |
| `jackpot-core`          | `libjackpot-core.so`          | 4          | `Jackpot.AndroidPlatform`                         | Root 检测、`TracerPid` 检测与 V1/V2 资产状态日志（[libjackpot-core.so.md](libjackpot-core.so.md)）                        |
| `backtrace-native`      | `libbacktrace-native.so`      | 4          | `Backtrace.Unity.Services.BacktraceNativeService` | `1.3.0` 新增原生崩溃捕获（`Initialize`、`AddAttribute`、`DumpWithoutCrash`、`Disable`）                                   |
| `Lapis`                 | `libLapis.so`                 | 1          | `AssetBundleStream.LapisExtern`                   | `_Lapis_Decrypt`（包装函数 RVA `0x2E6819C`，见 [libLapis.so.md](libLapis.so.md)）                                         |
| `libc` / `libdl.so`     | 系统库                        | 6 / 3      | `System.Net.NetworkInformation.*`、`Grpc.Core.*`  | `getifaddrs`/`readlink`/`snprintf` 与 `dlopen`/`dlsym`/`dlerror`                                                          |

> 其余 41 个符号引用指向 Windows / macOS / iOS / CoreCLR 平台库（`kernel32.dll`、`advapi32.dll`、`iphlpapi.dll`、`dbghelp.dll`、`api-ms-win-core-timezone-l1-1-0.dll`、`CoreFoundation`、
> `CFNetwork`、`libSystem.dylib`、`libcoreclr.so`），属 .NET BCL 与 `Grpc.Core` 跨平台分支在 AOT 编译期保留的不可达死代码。

## 引用

* `com.klab.lapis-1.5.0/data/lib/{arm64-v8a,armeabi-v7a}/libunity.so`：`UnityMain` 初始化函数（arm64 `0x3CA8AC` / armv7 `0x27ECE8`）与 `LoadIl2Cpp`（arm64 `0x35A46C` / armv7 `0x22FD44`
  ）负责 `dlopen` 装载本库并绑定 229 个 `il2cpp_*` 导出；上层引导见 [libmain.so.md](libmain.so.md)。
* [libUnityPlugin.so.md](libUnityPlugin.so.md)、[global-metadata.dat.md](global-metadata.dat.md)、[decrypt_global_metadata.py](../../bin/decrypt_global_metadata.py)、[DecryptGlobalMetadata.java](../../toolkit-java/src/main/java/xyz/bromine0x23/lapisrelights/DecryptGlobalMetadata.java)：
  `Metadata/game.dat` 容器结构、opcode `107`/`108` 插件实现与离线两步解密工具。
* [libklabniceway.so.md](libklabniceway.so.md)、[libjackpot-core.so.md](libjackpot-core.so.md)：针对本库可执行节的内存周期校验和监控，以及 V2 资产状态日志对本库磁盘文件的摘要上送。
* [libtolua.so.md](libtolua.so.md)、[libklbsqlite3.so.md](libklbsqlite3.so.md)、[libLapis.so.md](libLapis.so.md)、[libAkSoundEngine.so.md](libAkSoundEngine.so.md)：由本库经
  `PlatformInvoke::Resolve` 按需加载的核心原生扩展库。
* [Launcher.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Launcher.cs)、[ObscuredUtils.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Utility/ObscuredUtils.cs)、[LuaManager.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/LuaModule/LuaManager.cs)、[SecurityUtil.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Utility/SecurityUtil.cs)、[KlabVfs.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/KlabVfs.cs)、[AssetBundleStream.cs](../../com.klab.lapis-1.5.0/Scripts/Oz.GameFramework.Runtime.Resource/AssetBundleStream.cs)、[CryptoUtility.cs](../../com.klab.lapis-1.5.0/Scripts/Oz.GameFramework.Runtime/CryptoUtility.cs)
  ：由本库 `il2cpp` 段反编译还原的核心托管类源码。
* [InfoPlayer.lua](../../assets/lua/luajit64-decompile/info/InfoPlayer.lua)、[ModifyValue.lua](../../assets/lua/luajit64-decompile/gamelogic/fight/objectpool/unit.bdl/ModifyValue.lua)
  ：Lua 层实际调用 `ObscuredUtils` 的两处业务脚本。

## 待探究

* [ ] 服务端如何验证 [libjackpot-core.so](libjackpot-core.so.md) 上送的 `libil2cpp.so` 文件摘要及 `SecurityUtil.GetRadLuaHash(3)` 请求签名（游戏已停运，仅能确认客户端生成逻辑）。
