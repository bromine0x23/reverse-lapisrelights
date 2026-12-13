# libgrpc_csharp_ext.so

## 概要

| 项     | 值                                                                                                                               |
|--------|----------------------------------------------------------------------------------------------------------------------------------|
| 功能   | 官方 gRPC C# 原生扩展库（gRPC Core **8.0.0** `"ganges"` / `Grpc.Core` `2.24.0-dev` Unity 发行版），提供 HTTP/2 与 BoringSSL TLS 传输 |
| ABI    | `arm64-v8a`、`armeabi-v7a`                                                                                                       |
| 工具链 | Android NDK `r17b`（`4828580`），`clang 6.0.2`（`LLVM 6.0.2svn`）+ `GCC 4.9.x` 运行时；arm64 为 BFD `ld`，armv7 为 `gold 1.12`；未 strip（含完整 DWARF） |
| 依赖   | `libdl.so`、`libm.so`、`libandroid.so`、`liblog.so`、`libc.so`（arm64 导入 145 项，armv7 导入 157 项）                           |
| 使用   | 托管侧由 `Grpc.Core.Internal.NativeMethods` 经 IL2CPP P/Invoke（模块 `"grpc_csharp_ext"`）按需加载，支撑 `GrpcConnector` 主网关通信 |

## 文件

| 版本            | ABI           | 大小     | SHA-256                                                            |
|-----------------|---------------|----------|--------------------------------------------------------------------|
| `1.0.3`–`1.5.0` | `arm64-v8a`   | 23694960 | `5549A38AEA6B03CE3A4EB0DECBB85C8EB695B108FB0CEE96C579C0D1457E462D` |
| `1.0.3`–`1.5.0` | `armeabi-v7a` | 21967400 | `03D77F2632E3EABAB365E3F03B570E9C796F9DECEBC15BF5BC5A9E60FA337238` |

`1.0.3`–`1.5.0` 全 7 个版本、双 ABI 逐字节一致，未随游戏版本重编译。除特别注明外，下文地址均为 `arm64-v8a` 的 RVA。

### 文件结构

以 `arm64-v8a`（23,694,960 字节 = `0x1698fa0`）为例：

| 节                     | 虚拟地址   | 文件偏移   | 大小       | 说明                                                                         |
|------------------------|------------|------------|------------|------------------------------------------------------------------------------|
| `.note.gnu.build-id`   | `0x200`    | `0x200`    | `0x24`     | GNU Build-ID：`b60abb2ee85dcc205aca1d9e0abfd22bd48ddd6c`                     |
| `.plt`                 | `0x73720`  | `0x73720`  | `0x5bf0`   | 外部导入与内部 PLT 跳板                                                      |
| `.text`                | `0x79340`  | `0x79340`  | `0x1c3b30` | `grpc_csharp_ext`、gRPC Core、BoringSSL、zlib、upb、静态 `libc++` 代码（1.76 MiB） |
| `.rodata`              | `0x23ce70` | `0x23ce70` | `0x49960`  | 版本串（`"8.0.0"`、`"ganges"`）、源码路径断言串、BoringSSL/TLS 常量（294 KiB） |
| `.note.android.ident`  | `0x2e61e4` | `0x2e61e4` | `0x98`     | Android API `21`、NDK `r17b`（build `4828580`）                              |
| `.init_array`          | `0x2f6b00` | `0x2e6b00` | `0xf0`     | 30 个 C++ 全局构造项（`_GLOBAL__sub_I_executor.cc` 等 gRPC Core 静态初始化） |
| `.fini_array`          | `0x2f6bf0` | `0x2e6bf0` | `0x10`     | 2 项（`__on_dlclose` 析构回调与零终止项）                                    |
| `.data.rel.ro`         | `0x2f6c00` | `0x2e6c00` | `0x15718`  | 只读重定位数据与虚表                                                         |
| `.data`                | `0x310000` | `0x300000` | `0x1690`   | 全局状态变量（日志回调、SSL 根证书回调等）                                   |
| `.bss`                 | `0x3116c0` | `0x301690` | `0x4da0`   | 运行时未初始化状态（`log_func` 位于 `0x3116d0` 等）                          |
| `.debug_*`（10 节）    | `0x0`      | `0x3017be` | `0x12ab859` | 未剥离的完整 DWARF 调试信息（19.57 MiB，占全文件 **82.6%**）                 |
| `.symtab` / `.strtab`  | `0x0`      | `0x15ad018`| `0xeb389`  | 完整符号表与字符串表（941 KiB，占全文件 **4.0%**）                           |

* **体积异常原因**：实际可加载段（`0x0`–`0x301690`）仅 **3.00 MiB**；官方 gRPC Unity 实验包（`2.24.0-dev`）构建脚本未执行 `strip`，导致 `.debug_*` 与 `.symtab`/`.strtab` 合计占 `arm64-v8a` 体积的 **86.7%**、`armeabi-v7a` 体积的 **90.8%**。
* **`e_entry` 差异**：`arm64-v8a` 的 `e_entry = 0x79340`（`.text` 首地址，实为 `__on_dlclose` → `__cxa_finalize(&__dso_handle)`），系 GNU BFD `ld` 在 `-shared` 且未定义 `_start` 时的默认回退；`armeabi-v7a` 由 `gold 1.12` 链接，`e_entry = 0x0`。
* **`armeabi-v7a` 对照**（21,967,400 字节 = `0x14f2ee8`）：Android API `19`、NDK `r17b`（`4828580`）、GNU Build-ID `29fc51c2f21af0305fa8418570a2945c8bba1caf`，`DT_SONAME = libgrpc_csharp_ext.so`；关键节布局为 `.text` `0x57e40`（`0x116bca`，Thumb-2 指令）、`.rodata` `0x199750`（`0x443f1`）、`.fini_array` `0x1df9a0`（`0x8`）、`.data.rel.ro` `0x1df9b0`（`0xbf2c`）、`.init_array` `0x1eb8dc`（`0x78`，30 项）、`.data` `0x1ee000`（`0xc4c`）、`.bss` `0x1eec80`（`0x28f8`）；`.debug_*`（11 节）+ `.symtab`/`.strtab` 合计占 19.02 MiB。

## 导出

`arm64-v8a` 的 `.dynsym` 共 3,179 项（3,032 个导出符号 + 145 个外部导入 + 2 个空/本地项）；`armeabi-v7a` 共 3,374 项（3,217 个导出符号 + 157 个外部导入）。因未加隐藏符号脚本，除 C# 扩展 API 外，静态链接的 gRPC Core（`grpc_*` / `gpr_*` / C++ 符号，约 2,347+ 项）、`zlib`（48 项）及部分 `libc++` 符号均暴露在 `.dynsym` 中。本库**不包含**任何 JNI 导出（无 `JNI_OnLoad` 与 `Java_*`）。

面向托管侧的 C# 扩展导出在双 ABI 上完全一致，共 **106 项**（`grpcsharp_*` 100 项 + `gprsharp_*` 6 项），其中 **103 项**被 `Grpc.Core.Internal.NativeMethods.DllImportsFromSharedLib` 以 `[DllImport("grpc_csharp_ext")]` 绑定；其余 3 项为 `grpc_csharp_ext.c` 内部辅助函数（`grpcsharp_metadata_array_destroy_metadata_including_entries`、`grpcsharp_metadata_array_destroy_metadata_only`、`grpcsharp_metadata_array_move`）。按功能分组代表符号如下（armv7 奇数地址为 Thumb-2 入口位）：

| arm64     | armv7     | 符号                                       | 签名                                                                                           | 功能                                               |
|-----------|-----------|--------------------------------------------|------------------------------------------------------------------------------------------------|----------------------------------------------------|
| `0x7a0dc` | `0x5864f` | `grpcsharp_init`                           | `void grpcsharp_init(void)`                                                                    | 尾调用 `grpc_init()` 初始化 gRPC Core              |
| `0x7a0e0` | `0x58653` | `grpcsharp_shutdown`                       | `void grpcsharp_shutdown(void)`                                                                | 尾调用 `grpc_shutdown()` 释放 gRPC Core            |
| `0x7b644` | `0x595a9` | `grpcsharp_version_string`                 | `const char *grpcsharp_version_string(void)`                                                   | 尾调用 `grpc_version_string()`，返回 `"8.0.0"`     |
| `0x7b658` | `0x595b5` | `grpcsharp_sizeof_grpc_event`              | `int grpcsharp_sizeof_grpc_event(void)`                                                        | 返回 `sizeof(grpc_event)`（arm64 `0x10`）          |
| `0x7b04c` | `0x59179` | `grpcsharp_native_callback_dispatcher_init`| `void grpcsharp_native_callback_dispatcher_init(grpcsharp_native_callback_dispatcher_func)`    | 注册托管侧统一原生回调分发函数指针                 |
| `0x7b08c` | `0x591b5` | `grpcsharp_override_default_ssl_roots`     | `void grpcsharp_override_default_ssl_roots(const char *pem_root_certs)`                        | 覆盖默认根证书 PEM 并注册 `override_ssl_roots_handler` |
| `0x7b3d0` | `0x5940d` | `grpcsharp_redirect_log`                   | `void grpcsharp_redirect_log(grpcsharp_log_func func)`                                         | 将 `gpr_log` 重定向至托管侧日志回调                |
| `0x7b0fc` | `0x591fd` | `grpcsharp_ssl_credentials_create`         | `grpc_channel_credentials *grpcsharp_ssl_credentials_create(const char *, const char *, const char *, void *)` | 创建 TLS 信道凭据（支持自定义根证书/客户端证书/校验回调） |
| `0x7b1e0` | `0x592c5` | `grpcsharp_secure_channel_create`          | `grpc_channel *grpcsharp_secure_channel_create(grpc_channel_credentials *, const char *, const grpc_channel_args *)` | 创建加密（TLS）gRPC 信道                           |
| `0x7a174` | `0x5871d` | `grpcsharp_insecure_channel_create`        | `grpc_channel *grpcsharp_insecure_channel_create(const char *, const grpc_channel_args *)`     | 创建明文 gRPC 信道                                 |
| `0x7a180` | `0x58729` | `grpcsharp_channel_create_call`            | `grpc_call *grpcsharp_channel_create_call(...)`                                                | 在信道上创建 RPC 调用对象                          |
| `0x7a4fc` | `0x589e5` | `grpcsharp_call_start_unary`               | `grpc_call_error grpcsharp_call_start_unary(...)`                                              | 启动 Unary RPC 批操作                              |
| `0x7a9d4` | `0x58d25` | `grpcsharp_call_start_duplex_streaming`    | `grpc_call_error grpcsharp_call_start_duplex_streaming(...)`                                   | 启动双向流 RPC（`game.Lapis/BidiCall`）            |
| `0x7a0e4` | `0x58657` | `grpcsharp_completion_queue_create_async`  | `grpc_completion_queue *grpcsharp_completion_queue_create_async(void)`                         | 创建异步完成队列（CQ）                             |
| `0x7a0ec` | `0x5865d` | `grpcsharp_completion_queue_create_sync`   | `grpc_completion_queue *grpcsharp_completion_queue_create_sync(void)`                          | 创建同步完成队列（`pluck` 模式）                   |
| `0x7a0fc` | `0x5866d` | `grpcsharp_completion_queue_next`          | `grpc_event grpcsharp_completion_queue_next(grpc_completion_queue *)`                          | 轮询完成队列事件                                   |
| `0x7a4c8` | `0x58991` | `gprsharp_now`                             | `gpr_timespec gprsharp_now(gpr_clock_type)`                                                    | 获取 gRPC 单调/实时时钟                            |
| `0x7a4f4` | `0x589dd` | `gprsharp_free`                            | `void gprsharp_free(void *ptr)`                                                                | 释放原生堆内存                                     |

完整 106 项 C# 扩展导出分布：初始化与版本/诊断（7）、完成队列（6）、信道与参数（10）、调用与流批操作（18）、批上下文与服务端请求上下文（18）、元数据数组（9）、Slice Buffer（6）、认证上下文与凭据（12）、服务端（10）、测试桩（4：`grpcsharp_test_*`）、`gprsharp_*` 时间/内存辅助（6）。

## 加固

无。

* **自身防护**：无加壳、无 `.init_array` 自解密、无字符串加密或控制流混淆，且未 strip（保留完整 `.symtab` 与全部 DWARF `.debug_*` 调试节）；仅具常规 NDK ELF 编译防护——Full RELRO（`PT_GNU_RELRO` + `DF_1_NOW`，armv7 另带 `DF_BIND_NOW`）、NX 栈、Stack Protector（导入 `__stack_chk_fail`）、无 `RPATH`/`RUNPATH`、未启用 AArch64 BTI/PAC。
* **外部监控**：本库**不在** [libklabniceway.so](libklabniceway.so.md) 的 4 库内存完整性校验名单（`libil2cpp.so`、`libc.so`、`libart.so`、`libklbsqlite3.so`）内。

## 功能点

### 与官方 gRPC / `Grpc.Core` 的关系

* **版本基线**：
  * 原生层：`grpc_version_string()`（`0x9f7b8`）返回 `"8.0.0"`，`grpc_g_stands_for()`（`0x9f7c4`）返回 `"ganges"`，`zlibVersion()`（`0x20ebd4`）返回 `"1.2.11"`。
  * 托管层：`Grpc.Core.dll` / `Grpc.Core.Api.dll` 程序集版本为 `2.0.0.0`，`global-metadata.dat` 中的 `User-Agent` 版本串为 **`2.24.0-dev`**（`grpc-csharp/2.24.0-dev`），对应官方 `packages.grpc.io` 分发的 `grpc_unity_package.2.24.0-dev` 实验包。
* **构建环境与静态组件**：DWARF 编译单元路径统一位于官方 Docker CI 目录 `/var/local/git/grpc`（构建目录 `/var/local/git/grpc/cmake/build`），全部源码归属如下，**无任何 KLab 或游戏侧定制代码**：

| 源码目录 | DWARF 编译单元数 | 说明 |
|----------|------------------|------|
| `src/csharp/ext/` | 1 | `grpc_csharp_ext.c`（C# P/Invoke 桥接层） |
| `src/core/` | 261 | gRPC Core 8.0.0（HTTP/2 帧协议、Channel/Subchannel、负载均衡、Completion Queue） |
| `third_party/boringssl/` | 215 | BoringSSL（TLS 1.2/1.3、X.509 校验、AES/ChaCha20-Poly1305/ECDSA/RSA） |
| `third_party/zlib/` | 8 | zlib `1.2.11`（HTTP/2 gRPC gzip/deflate 消息压缩） |
| `third_party/upb/` | 4 | upb（轻量级 Protobuf 运行时，供 gRPC 内部使用） |
| NDK `r17b` 运行时 | — | 静态链接 `libc++` / `libc++abi` 与 `libgcc`（`gcc-4.9`） |

* **DNS 解析器**：`c-ares` 未编译启用（`GRPC_ARES=0`）；`grpc_resolver_dns_ares_init`（`0x120df0`）与 `grpc_resolver_dns_ares_shutdown`（`0x120df4`）均为 4 字节空函数（`ret`），运行时仅注册基于 POSIX `getaddrinfo` 的原生解析器 `grpc_resolver_dns_native_init`（`0x120df8`）。

### C# 回调桥接与日志重定向

`src/csharp/ext/grpc_csharp_ext.c` 在原生层维护两个全局函数指针，用于将原生事件安全回传至 IL2CPP 托管层（配合 `[MonoPInvokeCallback]`）：

* **统一回调分发**：`grpcsharp_native_callback_dispatcher_init`（`0x7b04c`）保存托管侧分发器至 `native_callback_dispatcher`（传 `NULL` 则 `gpr_log` + `abort()`），供插件凭据与自定义 TLS 证书校验（`grpcsharp_verify_peer_handler`）回呼托管代码。
* **日志重定向**：`grpcsharp_redirect_log`（`0x7b3d0`）将托管回调存入 `log_func`（`.bss:0x3116d0`）并调用 `gpr_set_log_function(grpcsharp_log_handler)`；`grpcsharp_log_handler`（`0x7b41c`）取当前线程 ID（`gpr_thd_currentid()`）与日志级别串后转发至托管日志器。

### TLS 默认根证书覆盖

Android 平台原生层不直接读取系统 Java KeyStore，因此 `Grpc.Core` 启动时通过 `DefaultSslRootsOverride.Override` 从托管资源 `assets/bin/Data/Managed/Resources/Grpc.Core.dll-resources.dat`（292,024 字节，内含 `Grpc.Core.roots.pem`，共 **140 张** Mozilla 根 CA 证书）读出 PEM 文本并调用 `grpcsharp_override_default_ssl_roots`（`0x7b08c`）：

```c
void grpcsharp_override_default_ssl_roots(char *pem_root_certs) {
    default_pem_root_certs = gpr_strdup(pem_root_certs);
    grpc_set_ssl_roots_override_callback(override_ssl_roots_handler);
}

int override_ssl_roots_handler(char **pem_root_certs) {
    if (default_pem_root_certs) {
        *pem_root_certs = gpr_strdup(default_pem_root_certs);
        return 0; // GRPC_SSL_ROOTS_OVERRIDE_OK
    }
    *pem_root_certs = NULL;
    return 1;     // GRPC_SSL_ROOTS_OVERRIDE_FAIL
}
```

游戏侧 `GrpcConnector.Connect` 使用无参 `new SslCredentials()`（不额外传入客户端证书、自签 CA 或 `VerifyPeerCallback`），即完全依赖上述 140 张内置 Mozilla 根证书进行常规服务端证书链校验，**未实施证书锁定（Certificate Pinning）**；且当目标主机为纯 IPv4 地址（匹配 `[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}`）时自动降级为 `ChannelCredentials.InsecureInstance`（明文 `grpcsharp_insecure_channel_create`）。

### 游戏侧信道配置

`GrpcConnector` 创建 `Channel` 时固定传入 6 项 HTTP/2 Keepalive `ChannelOption`（经 `grpcsharp_channel_args_set_integer` 注入底层）：

| 选项 | 值 | 说明 |
|------|----|------|
| `grpc.keepalive_time_ms` | `5000` | 空闲 5 秒发送 HTTP/2 PING |
| `grpc.keepalive_timeout_ms` | `5000` | PING 响应超时 5 秒 |
| `grpc.keepalive_permit_without_calls` | `1` | 无活跃 RPC 时允许保活 PING |
| `grpc.http2.max_pings_without_data` | `0` | 不限制无数据帧时的 PING 次数 |
| `grpc.http2.min_time_between_pings_ms` | `10000` | 两次 PING 最小间隔 10 秒 |
| `grpc.http2.min_ping_interval_without_data_ms` | `5000` | 无数据时最小 PING 间隔 5 秒 |

## 引用

* [libil2cpp.so.md](libil2cpp.so.md)：`Grpc.Core.Internal.NativeMethods.DllImportsFromSharedLib` 对本库 103 个符号的 P/Invoke 绑定（`PlatformInvoke::Resolve`）。
* [network.md](../logic/network.md)：游戏 `game.Lapis` gRPC 服务（Unary `Call` + 双向流 `BidiCall` + 4 个辅助 RPC）、帧协议与签名机制。
* [APK.md](APK.md)：APK 内原生库清单与 `assets/bin/Data/Managed/Resources/Grpc.Core.dll-resources.dat` 资源记录。
* [GrpcConnector.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/GrpcConnector.cs)：游戏侧信道初始化、Keepalive 参数、TLS/明文分支与 RPC 调用实现。

## 待探究

* [ ] 无明确未决项（本库为未修改的官方 `grpc_unity_package.2.24.0-dev` 原生扩展，上层业务协议详见 [network.md](../logic/network.md)）。
