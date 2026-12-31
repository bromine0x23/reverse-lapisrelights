# libnative-lib.so

## 概要

| 项     | 值                                                                                                                                                                                                                               |
|--------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 功能   | Backtrace Android SDK 原生面包屑（Breadcrumb）与 C++ 崩溃测试**示例库**（非安全组件，随 `1.3.0` 接入 Backtrace 误打包）                                                                                                          |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                                                                                                                                       |
| 工具链 | `Android clang 9.0.9`（`7019983`，NDK `r21e` / `7075529`，minSdk `21`）；arm64 含 `GCC 4.9.x` CRT，armv7 为 `gold 1.12`（Thumb-2）；静态链入 `libc++_static` + `libc++abi` + `libunwind`                                         |
| 依赖   | `liblog.so`、`libm.so`、`libdl.so`、`libc.so`（arm64 导入 37 个符号，armv7 导入 40 个符号）                                                                                                                                      |
| 使用   | 仅在 `globalgamemanagers` 的 `BuildSettings.preloadedPlugins` 中随 Backtrace 插件一并登记（`["libnative-lib", "libbacktrace-native", "libcrashpad_handler"]`），DEX、IL2CPP 与其他 23 个原生库均无任何符号调用，属于冗余遗留产物 |

## 文件

`1.0.3`–`1.2.0` 不含此库；`1.3.0` 将崩溃上报 SDK 由 SmartBeat 切换至 Backtrace 时新增，`1.3.0`–`1.5.0` 三个版本二进制完全一致。

| 版本    | ABI           | 大小   | SHA-256                                                            |
|---------|---------------|--------|--------------------------------------------------------------------|
| `1.3.0` | `arm64-v8a`   | 223288 | `688E422935FCA90232BBB5DCD05C12988E29196FA8C896805FC33EDE81442EAD` |
| `1.3.0` | `armeabi-v7a` | 120420 | `4E6D0DEFABABED9DA28999E22D9187ADAAF2819BF51D3FA752C6380C668990DD` |
| `1.4.0` | `arm64-v8a`   | 223288 | `688E422935FCA90232BBB5DCD05C12988E29196FA8C896805FC33EDE81442EAD` |
| `1.4.0` | `armeabi-v7a` | 120420 | `4E6D0DEFABABED9DA28999E22D9187ADAAF2819BF51D3FA752C6380C668990DD` |
| `1.5.0` | `arm64-v8a`   | 223288 | `688E422935FCA90232BBB5DCD05C12988E29196FA8C896805FC33EDE81442EAD` |
| `1.5.0` | `armeabi-v7a` | 120420 | `4E6D0DEFABABED9DA28999E22D9187ADAAF2819BF51D3FA752C6380C668990DD` |

除特别注明外，下文地址均为 `1.5.0 arm64-v8a` 的 RVA。

### 文件结构

以 `1.5.0 arm64-v8a`（223288 字节 = `0x36838`，`e_entry = 0x10050`，GNU Build-ID `cce56336adea14b34e57079737fdf509fd75c3ea`）为例：

| 节                    | 虚拟地址  | 文件偏移  | 大小      | 说明                                                                                         |
|-----------------------|-----------|-----------|-----------|----------------------------------------------------------------------------------------------|
| `.dynsym`             | `0x1a40`  | `0x1a40`  | `0x2b38`  | 460 项动态符号（421 导出 + 37 导入 + 2 空/节项）                                             |
| `.plt`                | `0xfb00`  | `0xfb00`  | `0x550`   | 外部导入及内部可抢占符号跳板                                                                 |
| `.text`               | `0x10050` | `0x10050` | `0x1adac` | 业务代码仅占 `0x1008c`–`0x112cc`（约 4.7 KB），其余 >95% 为 `libc++`/`libc++abi`/`libunwind` |
| `.rodata`             | `0x2ae00` | `0x2ae00` | `0x2a91`  | `0x2ae10`–`0x2b17c` 为 Backtrace JNI 签名/枚举/日志明文，其余为 C++ RTTI 与运行库字符串      |
| `.note.android.ident` | `0x32b0c` | `0x32b0c` | `0x98`    | `android_api = 21`，NDK `r21e`（`7075529`）                                                  |
| `.fini_array`         | `0x33c70` | `0x32c70` | `0x10`    | 2 项析构回调（`0x10060`、`0x10050`）；**无 `.init_array` 节**                                |
| `.data.rel.ro`        | `0x33c80` | `0x32c80` | `0x2d48`  | `libc++abi` 异常/Itanium demangler 虚表与只读重定位表                                        |
| `.data`               | `0x37000` | `0x36000` | `0x28`    | 40 字节运行库初始化状态                                                                      |
| `.bss`                | `0x37030` | `0x36028` | `0x520`   | `0x37030`–`0x370cf` 为 19 个 `Backtrace::*` JNI 缓存与 `always_null`                         |

* **`1.5.0 armeabi-v7a` 对照**（120420 字节 = `0x1d664`，`e_entry = 0x0`，Build-ID `d80a470a585b6a3cf6c35e50f9570bb8fb6458a5`）：`.plt` `0x9fa8`（`0x680`）、`.text` `0xa628`（`0xc3f8`，业务代码占
  `0xa66c`–`0xb080`）、`.rodata` `0x18b9c`（`0x278e`）、`.fini_array` `0x1dbe4`（`0x8`，`0xa63c`/`0xa628`，无 `.init_array`）、`.bss` `0x1e010`（`0x269`）。
* **熵值特征**：全文件香农熵 `5.6599`（4 KB 块最高 `6.6395`），无加密段或压缩载荷。

## 导出

`arm64-v8a` 共导出 421 个动态符号（`armeabi-v7a` 434 个已定义动态符号），其中约 380+ 个为未隐藏可见性的 `libc++_static`/`libc++abi`/`libunwind` 运行库符号。业务相关导出函数共 12 个（另含
3 个 `_JNIEnv` 内联可变参包装与 20 个 `.bss` 全局对象）：

| arm64     | armv7    | 符号                                                                       | 签名                                                                                      | 功能                                                                        |
|-----------|----------|----------------------------------------------------------------------------|-------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------|
| `0x1008c` | `0xa66d` | `Backtrace::InitializeNativeBreadcrumbs`                                   | `bool InitializeNativeBreadcrumbs(JNIEnv *, jobject)`                                     | 缓存 `addBreadcrumb`、`HashMap` 与枚举 `jclass`/`jfieldID` 及弱全局引用     |
| `0x104f4` | `0xa9d5` | `Backtrace::StlStringStringMapToJavaHashMap`                               | `jobject StlStringStringMapToJavaHashMap(JNIEnv *, const unordered_map<string,string>&)`  | 将 C++ 字符串映射表转换为 `java.util.HashMap` 全局引用                      |
| `0x107e8` | `0xab5d` | `Backtrace::ConvertToJavaBreadcrumbType`                                   | `jobject ConvertToJavaBreadcrumbType(JNIEnv *, BreadcrumbType)`                           | 将 C++ 枚举值（`0`–`6`）映射为 Java `BacktraceBreadcrumbType` 对象          |
| `0x10914` | `0xac19` | `Backtrace::ConvertToJavaBreadcrumbLevel`                                  | `jobject ConvertToJavaBreadcrumbLevel(JNIEnv *, BreadcrumbLevel)`                         | 将 C++ 枚举值（`0`–`4`）映射为 Java `BacktraceBreadcrumbLevel` 对象         |
| `0x10a08` | `0xacb5` | `Backtrace::AddBreadcrumb`                                                 | `bool AddBreadcrumb(JNIEnv *, const char *, unordered_map<string,string> *, Type, Level)` | 经 JNI 调用 Java 侧 `addBreadcrumb(...)` 上报原生面包屑                     |
| `0x10d3c` | `0xae31` | `Backtrace::Cleanup`                                                       | `void Cleanup(JNIEnv *)`                                                                  | 释放缓存的弱/强全局引用并将 4 个全局引用指针清零                            |
| `0x10e08` | `0xaec9` | `anotherCrash`                                                             | `void anotherCrash()`                                                                     | 故意触发原生崩溃（arm64 `brk #0x1` / armv7 `udf #0xfe`）                    |
| `0x10e0c` | `0xaecb` | `Java_backtraceio_backtraceio_MainActivity_cppCrash`                       | `void cppCrash(JNIEnv *, jobject)`                                                        | 同上，JNI 崩溃测试入口（`brk #0x1` / `udf #0xfe`）                          |
| `0x10e10` | `0xaecd` | `Java_backtraceio_backtraceio_MainActivity_addNativeBreadcrumb`            | `jboolean addNativeBreadcrumb(JNIEnv *, jobject)`                                         | 写入测试面包屑（`"My Native Breadcrumb"`，`{"C++":"true","Java":"false"}`） |
| `0x110b8` | `0xb011` | `Java_backtraceio_backtraceio_MainActivity_addNativeBreadcrumbUserError`   | `jboolean addNativeBreadcrumbUserError(JNIEnv *, jobject)`                                | 写入 `USER`/`ERROR` 级别测试面包屑（空属性表）                              |
| `0x111e4` | `0xb071` | `Java_backtraceio_backtraceio_MainActivity_registerNativeBreadcrumbs`      | `jboolean registerNativeBreadcrumbs(JNIEnv *, jobject, jobject)`                          | 转发调用 `Backtrace::InitializeNativeBreadcrumbs(env, obj)`                 |
| `0x11200` | `0xb07d` | `Java_backtraceio_backtraceio_MainActivity_cleanupNativeBreadcrumbHandler` | `void cleanupNativeBreadcrumbHandler(JNIEnv *, jobject)`                                  | 释放全局引用（arm64 独立内联实现，armv7 尾调用 `Backtrace::Cleanup`）       |

* 另导出 20 个 `.bss` 数据符号（arm64 `0x37030`–`0x370cf` / armv7 `0x1e010`–`0x1e05f`）：19 个 `Backtrace::*` JNI 缓存句柄与 `always_null`（未初始化空指针，源码用于构造空指针解引用崩溃）。

### JNI

本库不导出 `JNI_OnLoad`，仅通过静态命名约定导出 5 个绑定至 Backtrace 示例类 `backtraceio.backtraceio.MainActivity` 的 JNI 方法：

| arm64     | armv7    | 方法                                                       | 说明                                                      |
|-----------|----------|------------------------------------------------------------|-----------------------------------------------------------|
| `0x10e0c` | `0xaecb` | `void cppCrash()`                                          | 执行陷阱指令触发原生崩溃，用于验证 Backtrace 崩溃捕获     |
| `0x10e10` | `0xaecd` | `boolean addNativeBreadcrumb()`                            | 上报 `MANUAL`/`INFO` 面包屑及 `C++=true, Java=false` 属性 |
| `0x110b8` | `0xb011` | `boolean addNativeBreadcrumbUserError()`                   | 上报 `USER`/`ERROR` 面包屑（无附加属性）                  |
| `0x111e4` | `0xb071` | `boolean registerNativeBreadcrumbs(Object breadcrumbsObj)` | 初始化 `Backtrace::*` JNI 方法/字段/类引用缓存            |
| `0x11200` | `0xb07d` | `void cleanupNativeBreadcrumbHandler()`                    | 销毁已缓存的 JNI 弱/强全局引用                            |

## 加固

**无自定义安全加固或反分析机制**（无自解密壳、无 `.kcniceway` 节、无 `.init_array`、无控制流混淆、无字符串加密、无反调试/反注入/完整性校验），仅包含 NDK `r21e` 默认编译缓解：

| 缓解项         | `arm64-v8a`                                                                           | `armeabi-v7a`                     |
|----------------|---------------------------------------------------------------------------------------|-----------------------------------|
| RELRO          | Full RELRO（`PT_GNU_RELRO` + `BIND_NOW` / `DF_1_NOW`）                                | Full RELRO                        |
| NX 栈          | 已启用（`PT_GNU_STACK` 无 `PF_X`）                                                    | 已启用                            |
| Stack Canary   | 已启用（导入 `__stack_chk_fail`）                                                     | 已启用（导入 `__stack_chk_fail`） |
| FORTIFY_SOURCE | 已启用（`__vsnprintf_chk`/`__strlen_chk`/`__memmove_chk`）                            | 未在动态导入表观察到              |
| BTI / PAC      | 未启用                                                                                | 不适用                            |
| 符号裁剪       | 已 strip `.symtab`，但未启用 `-fvisibility=hidden`（`.dynsym` 完整暴露全部 C++ 符号） | 同左                              |

## 功能点

### 安全机制核查结论

对全部 550 个函数（arm64）/ 699 个函数（armv7）、`.rodata` 明文串及全局交叉引用静态核查结果如下：

1. **不含任何安全防护功能**：库内无加密常量（`kuna crypto` 命中数为 0）、无文件/内存/签名/调试器检测、无直接系统调用（`svc`）、无网络通信逻辑。
2. **与游戏安全体系无关**：外壳与看门狗组件（`libklabniceway.so`、`libassistant1.so`、`libassistant2.so`、`libjackpot-core.so`）均未引用或校验 `libnative-lib.so`。
3. **冗余打包成因**：`1.3.0` 接入 Backtrace Unity 插件时，实际使用的原生组件是 `libbacktrace-native.so` 与 `libcrashpad_handler.so`（以及 DEX 内的
   `backtrace.io.backtrace_unity_android_plugin.*` 7 个类）。`libnative-lib.so` 系上游 `backtrace-android` 示例工程的演示模块，其依赖的 `backtraceio.backtraceio.MainActivity`、
   `backtraceio.library.enums.BacktraceBreadcrumbType` 与 `BacktraceBreadcrumbLevel` 均**不存在于本游戏 APK 中**。

### Backtrace 原生面包屑 JNI 桥接

```mermaid
flowchart LR
    Init["registerNativeBreadcrumbs /<br/>InitializeNativeBreadcrumbs"] -->|" 缓存方法/枚举 ID 与全局引用 "| BSS[".bss 19 个 Backtrace::* 句柄"]
    Add["addNativeBreadcrumb* /<br/>AddBreadcrumb"] -->|" 读取缓存 "| BSS
    Add -->|" StlStringStringMapToJavaHashMap<br/>ConvertToJavaBreadcrumbType/Level "| Java["Java: addBreadcrumb(String, Map, Type, Level)"]
    Clean["cleanupNativeBreadcrumbHandler /<br/>Cleanup"] -->|" DeleteWeakGlobalRef / DeleteGlobalRef "| BSS
```

* **`Backtrace::InitializeNativeBreadcrumbs`（`0x1008c`）**：
    * 从传入对象 `a1` 获取
      `addBreadcrumb(Ljava/lang/String;Ljava/util/Map;Lbacktraceio/library/enums/BacktraceBreadcrumbType;Lbacktraceio/library/enums/BacktraceBreadcrumbLevel;)Z` 的 `jmethodID` 并创建
      `NewWeakGlobalRef`（`btBaseWeakGlobalRef`）。
    * 缓存 `java/util/HashMap` 全局引用及其 `<init>()V`、`put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;` 方法 ID。
    * 缓存 `BacktraceBreadcrumbType`（7 个枚举值：`0=MANUAL`、`1=LOG`、`2=NAVIGATION`、`3=HTTP`、`4=SYSTEM`、`5=USER`、`6=CONFIGURATION`）与 `BacktraceBreadcrumbLevel`（5 个枚举值：`0=DEBUG`、
      `1=INFO`、`2=WARNING`、`3=ERROR`、`4=FATAL`）的类全局引用及静态字段 ID。
    * 任何异常通过 `ExceptionCheck` → `ExceptionDescribe` + `ExceptionClear` 捕获并打印 `"Backtrace-Android"` 日志返回 `false`。
* **`Backtrace::AddBreadcrumb`（`0x10a08`）**：校验 `btBaseWeakGlobalRef`、`message`、`JNIEnv` 非空后，将 C++ `unordered_map` 转为 `HashMap`、枚举转为 Java 枚举对象，将弱引用提升为局部引用并调用
  `CallBooleanMethod`。
* **`Backtrace::Cleanup`（`0x10d3c`）**：调用 `DeleteWeakGlobalRef` 释放 `btBaseWeakGlobalRef`，调用 `DeleteGlobalRef` 释放 `mapClassGlobalRef`、`breadcrumbTypeClass`、
  `breadcrumbLevelClass` 并置零。

### 崩溃测试入口与实现缺陷

* **崩溃测试函数**：`anotherCrash`（`0x10e08`）与 `Java_backtraceio_backtraceio_MainActivity_cppCrash`（`0x10e0c`）源码对全局空指针 `always_null` 解引用，被 Clang 9.0.9 编译为单条陷阱指令（arm64
  `brk #0x1` / armv7 `udf #0xfe`）。
* **若被加载调用时的健壮性缺陷**：
    * `AddBreadcrumb` 在 Java `addBreadcrumb` 返回 `false` 时跳过了 `DeleteLocalRef(msg)`、`DeleteLocalRef(btBase)` 与 `DeleteGlobalRef(hashMap)`，造成 JNI 引用泄漏；且成功路径也未释放
      `ConvertToJavaBreadcrumbType`/`Level` 返回的局部引用。
    * `.bss` 中 19 个全局缓存句柄无同步锁保护，并发初始化/清理/写入存在数据竞争。
    * 因本库在游戏运行期**从未被加载**，上述测试入口与缺陷在实际游戏中不构成有效攻击面。

## 引用

经对 `1.5.0` 全量静态检索，**本库在游戏内零引用**：

* **外壳 DEX**（`com.klab.lapis-1.5.0/data/classes.dex`）：无 `native-lib` 引用。
* **脱壳后真实 DEX**（`TargetApk.zip` 内 `classes.dex`、`classes2.dex`）：无 `native-lib` 引用，且不含 `backtraceio.backtraceio.MainActivity` 及 `backtraceio.library.*` 类（仅含
  `backtrace.io.backtrace_unity_android_plugin.*` 7 个类）。
* **托管程序集**（`Il2CppDumper-v6.7.46/dump.cs`）：无 `DllImport("native-lib")` 及任何相关导出符号引用。
* **原生库**（`1.5.0` 其余 23 个 `.so`）：无 `DT_NEEDED` 或字符串引用。
* 相关背景见 [APK.md](APK.md) 与 [libil2cpp.so.md](libil2cpp.so.md)（`1.3.0` 引入 Backtrace 崩溃上报说明）。

## 待探究

* 无（本库业务逻辑已完整反编译并核实为未使用的 Backtrace SDK 示例库）。
