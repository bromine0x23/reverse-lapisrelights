# libmain.so

## 概要

| 项     | 值                                                                                                                                                  |
|--------|-----------------------------------------------------------------------------------------------------------------------------------------------------|
| 功能   | Unity `2019.4.26f1c1` 官方 JNI 引导库：注册 `NativeLoader.load/unload`，二段式 `dlopen` 装载/卸载 `libunity.so` 并转发其 `JNI_OnLoad`/`JNI_OnUnload`；armv7 另承担 NEON 前置检测并向 `libunity.so` 导出 ARM EHABI 异常展开实现 |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                                                          |
| 工具链 | Android NDK `r19`（build `5232133`）、`Android clang 8.0.2`（`5058415`）；arm64：minSdk `21`（BFD `ld`），armv7：minSdk `19`（`gold 1.12`，Thumb-2，静态链入 NDK `cpufeatures` 与 `libunwind_llvm`） |
| 依赖   | `liblog.so`、`libm.so`、`libdl.so`、`libc.so`（仅实际导入 `libc.so` 与 `libdl.so`：arm64 共 11 项，armv7 共 30 项）                                 |
| 使用   | 真实 DEX 中 `com.unity3d.player.UnityPlayer` 在 UI 主线程构造时调用 `System.loadLibrary("main")` 与 `NativeLoader.load(nativeLibraryDir)`，`destroy()` 时调用 `NativeLoader.unload()` |

## 文件

| 版本            | ABI           | 大小  | GNU Build ID                               | `.gnu_debuglink`（CRC32）        | SHA-256                                                            |
|-----------------|---------------|-------|--------------------------------------------|----------------------------------|--------------------------------------------------------------------|
| `1.0.3`–`1.5.0` | `arm64-v8a`   | 6424  | `d87c755be392b4336c07721cc135e739a408c70f` | `libmain.dbg.so`（`0x89831ca0`） | `331D1126B707B6B264203027080FD273AB1C14E5B6BEA0C853107167437E80D0` |
| `1.0.3`–`1.5.0` | `armeabi-v7a` | 18468 | `57add88bc8a4078827dd6858f227be1430b0f2da` | `libmain.dbg.so`（`0x0f691a4f`） | `85D57FB290302DAD2F77D8650D77BCD56AEB0EFC919038720378D85BB8033F4B` |

`1.0.3`–`1.5.0` 全 7 个版本、双 ABI 逐字节一致，为 Unity 引擎随安装包产出的未修改预编译库（`.note.unity` 标识为 `2019.4.26f1c1_d102cc46c633`）。除特别注明外，下文地址均为 `arm64-v8a` 的 RVA。

### 文件结构

以 `arm64-v8a`（6424 字节 = `0x1918`）为例：

| 节                    | 虚拟地址  | 文件偏移 | 大小    | 说明                                                                   |
|-----------------------|-----------|----------|---------|------------------------------------------------------------------------|
| `.note.gnu.build-id`  | `0x200`   | `0x200`  | `0x24`  | GNU Build ID                                                           |
| `.dynsym` / `.dynstr` | `0x2d0`   | `0x2d0`  | `0x2ef` | 22 项动态符号与字符串表                                                |
| `.rela.dyn`           | `0x630`   | `0x630`  | `0xd8`  | 9 项 `R_AARCH64_RELATIVE`：填写 `.fini_array`、`__dso_handle` 与 `JNINativeMethod[2]` |
| `.rela.plt` / `.plt`  | `0x708`   | `0x708`  | `0x1d8` | 11 个外部导入函数重定位与跳板                                          |
| `.text`               | `0x8e0`   | `0x8e0`  | `0x324` | CRT 析构桩（`0x8e0`–`0x918`）、`JNI_OnLoad`、`load`、`unload`          |
| `.rodata`             | `0xc04`   | `0xc04`  | `0xbd`  | 类名、方法名/JNI 签名、`"libunity.so"`、格式化串与错误文案             |
| `.eh_frame_hdr` / `.eh_frame` | `0xcc4` | `0xcc4` | `0x9c` | 覆盖 `JNI_OnLoad`、`load`、`unload` 3 个函数的异常帧                   |
| `.note.android.ident` | `0xd60`   | `0xd60`  | `0x98`  | API `21`、NDK `r19`、build `5232133`                                   |
| `.fini_array`         | `0x10e10` | `0xe10`  | `0x10`  | `[0] = 0x8f0`（空 `ret`）、`[1] = 0x8e0`（`__cxa_finalize(&__dso_handle)`） |
| `.dynamic`            | `0x10e20` | `0xe20`  | `0x1c0` | `SONAME = libmain.so`                                                  |
| `.got` / `.got.plt`   | `0x10fe0` | `0xfe0`  | `0x78`  | 全局偏移表                                                             |
| `.data`               | `0x11058` | `0x1058` | `0x38`  | `__dso_handle`（`0x11058`）+ `g_native_methods[2]`（`0x11060`）        |
| `.bss`                | `0x11090` | `0x1090` | `0x8`   | `g_unity_lib_handle`（`0x11090`）                                      |
| `.comment`            | —         | `0x1090` | `0x107` | `Android (5058415 based on r339409) clang version 8.0.2`               |
| `.note.unity`         | —         | `0x1197` | `0x3c`  | owner `"Unity Technologies"`，版本 `"2019.4.26f1c1_d102cc46c633"`      |
| `.gnu_debuglink`      | —         | `0x11d3` | `0x14`  | `"libmain.dbg.so"`（未随包提供）                                       |

* **无构造期代码**：本库**没有 `.init_array`**；`arm64` 的 `e_entry = 0x8e0` 为 BFD `ld` 默认回退至 `.text` 首地址的 `__cxa_finalize` 析构桩（`armv7` 由 `gold 1.12` 链接，`e_entry = 0x0`），加载时仅由 ART 调用 `JNI_OnLoad`。
* **`armeabi-v7a` 对照**（18468 字节 = `0x4824`，`e_flags = 0x05000200` EABI5 硬浮点，ARMv7 Thumb-2）：
  * `.plt` `0xe7c`（`0x224`）；`.text` `0x10a0`（`0x2308`）：其中 `0x10a0`–`0x12f0` 为与 arm64 同源的 CRT 桩及 3 个主逻辑函数，`0x1300`–`0x1db8` 为 NDK `cpufeatures`（`cpu_features_init` `0x1300`、`android_getCpuFeatures` `0x1bcc`），`0x1dbc`–`0x33a8` 为静态链入的 `libunwind_llvm`。
  * `.ARM.exidx` / `.ARM.extab` `0x33a8`（`0x324`）；`.rodata` `0x36d0`（`0x668`）；`.fini_array` `0x4e98`（`0x8`：`[0] = 0x10b4` 空函数、`[1] = 0x10a0` `__cxa_finalize`）；`.data.rel.ro` `0x4ea0`（`0x68`，`cpufeatures` `/proc/cpuinfo` 字段表与 `libunwind` 虚表）；`.data` `0x5000`（`0x20`：`__dso_handle`、`g_native_methods[2]` `0x5004`、`unw_local_addr_space` `0x501c`）；`.bss` `0x50f0`（`0x25`，见「全局状态」）。

## 导出

* `arm64-v8a` 的 `.dynsym` 共 22 项：仅 **1 个导出函数** `JNI_OnLoad`、4 个链接器边界绝对符号（`__bss_start__`、`__bss_end__`、`_bss_end__`、`__end__`）、11 个外部导入函数、5 个局部节符号、1 个空符号。
* `armeabi-v7a` 的 `.dynsym` 共 65 项：**34 个导出符号**（`JNI_OnLoad` + 3 个边界符号 `_edata`/`__bss_start`/`_end` + `libunwind_llvm` 的 29 个展开函数与 1 个全局对象 `unw_local_addr_space`）、30 个外部导入（28 个函数 + `__stack_chk_guard`/`__sF` 2 个对象）、1 个空符号。

### JNI 与动态注册方法

| arm64   | armv7    | 方法 / 符号                                          | 注册方式          | 功能                                                            |
|---------|----------|------------------------------------------------------|-------------------|-----------------------------------------------------------------|
| `0x91c` | `0x10e5` | `jint JNI_OnLoad(JavaVM *vm, void *reserved)`        | `.dynsym` 导出    | 向 `com/unity3d/player/NativeLoader` 注册下述 2 个静态方法      |
| `0x9ac` | `0x1145` | `static native boolean load(String nativeLibraryDir)`| `RegisterNatives` | （armv7 先检 NEON）`dlopen` 装载 `libunity.so` 并调其 `JNI_OnLoad` |
| `0xb7c` | `0x12a1` | `static native boolean unload()`                     | `RegisterNatives` | 调 `libunity.so!JNI_OnUnload` 后执行 `dlclose`                  |

`g_native_methods`（`JNINativeMethod[2]`）位于 `.data`（arm64 `0x11060` / armv7 `0x5004`；其中 arm64 的方法名 `"load"` 指针 `0xcbc` 由 BFD `ld` 尾部合并复用 `"JNI_OnUnload" + 8`）：

```c
static const JNINativeMethod g_native_methods[2] = {
    { "load",   "(Ljava/lang/String;)Z", (void *)load   },
    { "unload", "()Z",                   (void *)unload },
};
```

### `armeabi-v7a` 向 `libunity.so` 提供的异常展开导出

32 位 Android 系统库（`libc.so` / `libdl.so`）不导出 ARM EHABI C++ 异常展开接口。交叉核对 `armeabi-v7a/libunity.so` 的动态依赖与未定义符号表确认：其 `DT_NEEDED[0]` 为 `"libmain.so"`，且含有 **10 个未版本化的未定义展开导入**（`__aeabi_unwind_cpp_pr0`、`__aeabi_unwind_cpp_pr1`、`_Unwind_RaiseException`、`_Unwind_Resume`、`_Unwind_DeleteException`、`_Unwind_GetLanguageSpecificData`、`_Unwind_GetRegionStart`、`_Unwind_VRS_Get`、`_Unwind_VRS_Set`、`__gnu_unwind_frame`）。在 `NativeLoader.load` 执行 `dlopen(".../libunity.so")` 时，动态链接器将这些符号全部解析至 `libmain.so` 静态链入并导出的 `libunwind_llvm`（`0x1dbd`–`0x27fc`）。`arm64-v8a/libunity.so` 无此类未定义展开导入，但维持了相同的 `DT_NEEDED[0] = "libmain.so"` 构建配置。

## 加固

* **自身防护**：无任何 KLab 加壳、自解密段、字符串加密、控制流混淆或反调试逻辑；仅启用 Android NDK 默认编译防护——Partial RELRO（含 `PT_GNU_RELRO`，未置 `BIND_NOW`）、NX 栈、栈保护（`load` 与 `cpufeatures` 使用 `__stack_chk_fail`）、已 strip `.symtab`、无 `RPATH`/`RUNPATH`、无 AArch64 BTI/PAC。
* **外部监控边界**：不在 [libklabniceway.so](libklabniceway.so.md) 的 4 库校验和列表与 `libassistant1/2.so` 的监控目标内。

## 功能点

### 设计目的与端到端引导时序

`libunity.so`（`armeabi-v7a`）按强制 NEON 指令集编译；若 Java 直接 `System.loadLibrary("unity")`，在不支持 NEON 的早期 ARMv7 设备上会在链接加载阶段直接触发 `SIGILL` 崩溃，无法在 Java 层拦截弹窗。Unity 因此拆出不依赖 NEON 指令的极简引导库 `libmain.so`，在 `dlopen` 引擎主体前完成硬件特性检查与路径回退：

```mermaid
sequenceDiagram
    participant Act as JackpotActivity / UnityPlayerActivity
    participant UP as com.unity3d.player.UnityPlayer
    participant Main as libmain.so (NativeLoader)
    participant Unity as libunity.so

    Act->>UP: onCreate() → new UnityPlayer(context) [UI 主线程]
    UP->>Main: System.loadLibrary("main") → JNI_OnLoad(vm)
    Main->>UP: RegisterNatives(NativeLoader: load, unload) → 返回 0x10006
    UP->>Main: NativeLoader.load(applicationInfo.nativeLibraryDir)
    opt armeabi-v7a
        Main->>Main: android_getCpuFeatures() 检查 ANDROID_CPU_ARM_FEATURE_NEON (bit 2)
        Note over Main,UP: 若无 NEON 直接返回 false → UnityPlayer 弹窗<br/>"Your hardware does not support this application."
    end
    Main->>Unity: dlopen("<nativeLibraryDir>/libunity.so", RTLD_LAZY)<br/>失败则回退 dlopen("libunity.so", RTLD_LAZY)
    Note over Main,Unity: 链接器按 libunity.so 的 DT_NEEDED[0] = libmain.so<br/>在 armv7 下绑定 10 个 _Unwind_* / __aeabi_unwind_* 符号
    Main->>Unity: dlsym("JNI_OnLoad") → JNI_OnLoad(vm, NULL)
    Unity-->>Main: 返回 0x10006 (<= JNI_VERSION_1_6)
    Main-->>UP: 缓存 g_unity_lib_handle，返回 true → 置 q.a = true
    Note over UP,Unity: 引擎运行期（后续装载 libil2cpp.so → libUnityPlugin.so）
    Act->>UP: onDestroy() → destroy() → unloadNative() [q.c() == true]
    UP->>Main: NativeLoader.unload()
    Main->>Unity: dlsym("JNI_OnUnload") → JNI_OnUnload(vm, NULL) → dlclose(handle)
    Main-->>UP: 返回 true → 置 q.a = false
```

### `JNI_OnLoad`

```c
// arm64 0x91c / armv7 0x10e5
jint JNI_OnLoad(JavaVM *vm, void *reserved) {
    JNIEnv *env = NULL;
    (*vm)->AttachCurrentThread(vm, &env, NULL);          // JavaVM vtable #4 (+0x20 / +0x10)，未检查返回值
    jclass cls = (*env)->FindClass(env, "com/unity3d/player/NativeLoader");
    if ((*env)->RegisterNatives(env, cls, g_native_methods, 2) < 0) {
        (*env)->FatalError(env, "com/unity3d/player/NativeLoader");
        return -1;
    }
    return JNI_VERSION_1_6;                              // 0x00010006
}
```

### `NativeLoader.load`

```c
// arm64 0x9ac / armv7 0x1145
jboolean load(JNIEnv *env, jclass clazz, jstring jpath) {
#ifdef __arm__
    if (!(android_getCpuFeatures() & ANDROID_CPU_ARM_FEATURE_NEON)) // bit 2 (0x4)
        return JNI_FALSE;
#endif
    size_t len = (size_t)(*env)->GetStringUTFLength(env, jpath) + 1;
    char *dir = (char *)malloc(len);
    const char *utf = (*env)->GetStringUTFChars(env, jpath, NULL);
    memcpy(dir, utf, len);
    (*env)->ReleaseStringUTFChars(env, jpath, utf);

    if (g_unity_lib_handle == NULL) {
        JavaVM *vm = NULL;
        if ((*env)->GetJavaVM(env, &vm) < 0) {
            (*env)->FatalError(env, "Unable to retrieve Java VM");
        } else {
            char path[2048];
            snprintf(path, sizeof(path) - 1, "%s/%s", dir, "libunity.so"); // size 传 0x7ff
            void *h = dlopen(path, RTLD_LAZY);                             // mode = 1
            if (h == NULL)
                h = dlopen("libunity.so", RTLD_LAZY);                      // 回退至链接器默认命名空间路径

            if (h == NULL) {
                char msg[1024];
                snprintf(msg, sizeof(msg), "Unable to load library: %s [%s]", path, dlerror());
                (*env)->FatalError(env, msg);
            } else {
                jint (*onLoad)(JavaVM *, void *) = dlsym(h, "JNI_OnLoad");
                if (onLoad == NULL || onLoad(vm, NULL) <= JNI_VERSION_1_6) { // 编译为 < 0x10007
                    g_unity_lib_handle = h;
                } else {
                    (*env)->FatalError(env, "Unsupported VM version");
                }
            }
        }
    }
    free(dir);
    return g_unity_lib_handle != NULL;
}
```

* **NEON 检测（仅 `armeabi-v7a`）**：`android_getCpuFeatures()`（`0x1bcc`）经 `pthread_once` 执行 `cpu_features_init`（`0x1300`），依次尝试 `dlsym(libc, "getauxval")(AT_HWCAP)`、读取 `/proc/self/auxv` 或解析 `/proc/cpuinfo` 的 `Features` 字段检测 `neon`；ARMv8-A 标准强制具备 ASIMD，故 `arm64-v8a` 无此分支。
* **常数 `0x10007` 的成因**：源码条件为有符号 `jint` 比较 `onLoad(vm, NULL) > JNI_VERSION_1_6`（`0x10006`），Clang 将有符号 `> 0x10006` 规范化折叠为 `>= 0x10007`（失败分支 `b.lt` 跳过 `FatalError`）。注意若 `libunity.so!JNI_OnLoad` 返回负数（如 `JNI_ERR = -1`），有符号比较 `< 0x10007` 同样成立而不会在此处触发 `FatalError`；实测 `libunity.so!JNI_OnLoad`（arm64 `0x3e06a4` / armv7 `0x28ed51`）返回 `0x10006`。

### `NativeLoader.unload`

```c
// arm64 0xb7c / armv7 0x12a1
jboolean unload(JNIEnv *env, jclass clazz) {
    void *h = g_unity_lib_handle;
    if (h != NULL) {
        g_unity_lib_handle = NULL;
        JavaVM *vm = NULL;
        if ((*env)->GetJavaVM(env, &vm) < 0) {
            (*env)->FatalError(env, "Unable to retrieve Java VM");
        } else {
            void (*onUnload)(JavaVM *, void *) = dlsym(h, "JNI_OnUnload");
            if (onUnload != NULL)
                onUnload(vm, NULL);                      // libunity.so: arm64 0x3e0880 / armv7 0x28ee7d
            dlclose(h);
        }
    }
    return JNI_TRUE;
}
```

### Java 侧调用封装与全局状态

真实 DEX（`TargetApk.zip!classes.dex`）中，仅 `com.unity3d.player.UnityPlayer` 引用 `NativeLoader`，分别由视图构造器与 `destroy()` 在 UI 主线程串行调用，并通过 `com.unity3d.player.q` 的静态布尔字段 `q.a` 记录装载状态：

```java
// com.unity3d.player.UnityPlayer
private static String loadNative(ApplicationInfo ai) {
    String unusedPath = ai.nativeLibraryDir + "/libmain.so"; // 传入 logLoadLibMainError 首参，但方法体内未读取
    try {
        System.loadLibrary("main");
    } catch (UnsatisfiedLinkError | SecurityException e) {
        return logLoadLibMainError(unusedPath, e.toString()); // "Failed to load 'libmain.so'\n\n" + e
    }
    if (NativeLoader.load(ai.nativeLibraryDir)) {
        q.a();                                               // q.a = true
        return "";
    }
    g.Log(6, "NativeLoader.load failure, Unity libraries were not loaded.");
    return "NativeLoader.load failure, Unity libraries were not loaded.";
}

private static void unloadNative() {
    if (!q.c()) return;                                      // q.a == false 时短路
    if (!NativeLoader.unload())
        throw new UnsatisfiedLinkError("Unable to unload libraries from libmain.so");
    q.b();                                                   // q.a = false
}
```

`.bss` 全局状态布局：

| 地址（arm64 / armv7） | 大小        | 归属模块         | 说明                                                        |
|-----------------------|-------------|------------------|-------------------------------------------------------------|
| `0x11090` / `0x50f0`  | `8B` / `4B` | `NativeLoader`   | `g_unity_lib_handle`：`libunity.so` 的 `dlopen` 句柄        |
| — / `0x50f4`..`0x5113`| — / `32B`   | `cpufeatures`    | `g_once`、`g_inited`、`g_cpuFeatures`（`8B`）、`g_cpuCount`、`g_cpuFamily`、`g_cpuIdArm` |
| — / `0x5114`          | — / `1B`    | `libunwind_llvm` | `LocalAddressSpace::sThisAddressSpace`（由 `.data:0x501c` `unw_local_addr_space` 指向） |

## 引用

* `com.klab.lapis-1.5.0/data/TargetApk.zip`（`classes.dex`）：`com.unity3d.player.NativeLoader`、`com.unity3d.player.UnityPlayer`（`<init>`、`loadNative`、`logLoadLibMainError`、`destroy`、`unloadNative`）、`com.unity3d.player.q` 及游戏入口 `com.klab.jackpot.JackpotActivity`（继承 `UnityPlayerActivity`）。
* `com.klab.lapis-1.5.0/data/lib/{arm64-v8a,armeabi-v7a}/libunity.so`：`DT_NEEDED[0] = "libmain.so"`、armv7 的 10 个未定义异常展开导入，以及由本库动态查找调用的 `JNI_OnLoad` / `JNI_OnUnload`。
* [libil2cpp.so.md](libil2cpp.so.md)、[libUnityPlugin.so.md](libUnityPlugin.so.md)：`libunity.so` 初始化后进一步装载的 IL2CPP 运行时与元数据解密插件。
* [APK.md](APK.md)、[libklabniceway.so.md](libklabniceway.so.md)、[README.md](README.md)：壳层 DEX 解包替换 `ClassLoader` 流程与 APK 原生库清单。
