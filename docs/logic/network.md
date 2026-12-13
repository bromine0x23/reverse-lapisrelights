# 网络协议

本文基于 `1.5.0` 版本还原的 C# 代码（`Assembly-CSharp.dll` / `Oz.GameFramework.Runtime.Download.dll`）与反编译 Lua 脚本，整理游戏客户端的网络通信架构、帧封装、密钥协商、签名校验与可靠性机制。

## 概要

| 项         | 实现                                                                                                                             |
|------------|----------------------------------------------------------------------------------------------------------------------------------|
| 主传输层   | gRPC over HTTP/2（`Grpc.Core` + 原生库 `libgrpc_csharp_ext.so`）；保留旧版原生 TCP `Connector` 与 HTTP/1.1 旁路 `RequestHttpOne` |
| 外层协议   | Protobuf 3 服务 `game.Lapis`（Unary `Call` + 双向流 `BidiCall` + 版本/资源/维护/退款 4 个辅助 RPC）                              |
| 内层帧封装 | `ProtocolFixedHeader`：12 字节大端定长头（`totalLen` + `msgId` + `group`）+ 业务包体                                             |
| 业务序列化 | Protobuf 2（Lua 侧 `protobuf` 库 + `pb/protos/protocol_pb.lua`，共 407 个消息定义：143 个 `P*_Request`、198 个 `P*_Response`）   |
| 传输安全   | 域名连接启用 TLS（`SslCredentials`），纯 IPv4 地址降级明文（`ChannelCredentials.InsecureInstance`）                              |
| 认证与签名 | RSA-1024 OAEP 协商 32 字节会话密钥（二级密钥：`cachedSession` → `gSessionKey`）+ 全请求/响应 HMAC-SHA1 签名                      |
| 包体加密   | `Protocol` 支持 `3DES-ECB-PKCS7`，但生产环境 `GrpcConnector.Connect` 默认关闭（`EncryptType.None`），安全依赖 TLS + HMAC         |
| 防篡改校验 | 登录包携带 `binary_hash`（[libjackpot-core.so](../program/libjackpot-core.so.md)），拉取玩家数据（`P11`）携带随机抽样 `LuaHash`  |
| 时钟同步   | `Clock` 依据 `CommonResponse.ts` 维护单调递增服务器毫秒时间戳                                                                    |

## 整体架构

客户端采用 **C# 传输/签名/分发 + Lua 业务编解码/回调** 的双层架构，主线程每帧在 `NetworkManager.Update()` 中驱动发送队列刷新（`Flush`）、消息分发（`Dispatcher.Dispatch`）与心跳调度（
`ProcessHeartSend`）：

```mermaid
flowchart TB
    subgraph Lua["Lua 业务层 (assets/lua)"]
        Biz["业务逻辑 / PageConnectLogic"]
        NM_Lua["NetManager.lua\n(回调表 TListCallback / 超时重试)"]
        Send["ServerMsgSend.lua\n(分配 groupId 1..65535)"]
        PB["protocol_pb.lua\n(Protobuf 序列化/反序列化)"]
        Gate["GateServer.lua\n(连接/断线重连/错误弹窗)"]
    end

    subgraph CS["C# 网络层 (Oz.Framework.NetworkModule)"]
        NM_CS["NetworkManager\n(useGRPC = true / 心跳 / HTTP 辅助)"]
        Disp["Dispatcher\n(双缓冲线程安全队列 → 主线程派发)"]
        Grpc["GrpcConnector\n(HMAC-SHA1 / 会话密钥 / Unary & BidiCall)"]
        Proto["ProtocolFixedHeader\n(12B 大端帧封装 / 可选 3DES)"]
        Tcp["Connector + Channel\n(旧版 TCP 实现, 默认未启用)"]
    end

    subgraph Transport["底层传输"]
        GCore["Grpc.Core (HTTP/2 + TLS)\nlibgrpc_csharp_ext.so"]
        UWR["UnityWebRequest (HTTP/1.1)\nHttpOne / 维护公告 / 资源下载"]
    end

    Biz --> NM_Lua --> Send --> PB
    Send -->|" ConnectorGate.Send "| Grpc
    Send -.->|" SendUseHttpOne (未调用) "| NM_CS
    NM_CS --> Grpc
    NM_CS -.->|" useGRPC = false "| Tcp
    Grpc <--> Proto
    Grpc -->|" CallAsync / BidiCall / 辅助RPC "| GCore
    Grpc -.->|" RequestHttpOne "| UWR
    Grpc -->|" ParserOutput → PushMsg / PushEvent "| Disp
    Disp -->|" Observer(msgId) "| NM_Lua
    Disp -->|" OnConnect / OnDisconnect / OnServerError "| Gate
```

* **默认传输模式**：`NetworkManager` 构造函数默认设置 `useGRPC = true`，`Awake()` 创建 `GrpcConnector`；若置为 `false`，则退回 `Connector` + `Channel`（原生 `Socket` 异步收发，通过
  `ProtocolFixedHeader` 拆粘包）。
* **辅助网络通道**：资源包下载由 `Oz.GameFramework.Runtime.Download.DownloadExecutor` 基于 `UnityWebRequest` 流式落盘；KLab ID 账号与第三方平台能力使用 `Jackpot.Network`（
  `HTTPService`）。

## 服务端点与辅助 HTTP 接口

配置集中在 `KcAppSetting`（`Kc/Config/KcAppSetting.cs`），支持通过 `PlayerPrefs` 的 `endpoint_host` / `endpoint_port` 覆盖：

| 用途                     | 默认地址 / 构造规则                                             | 传输方式                             | 调用方                                                              |
|--------------------------|-----------------------------------------------------------------|--------------------------------------|---------------------------------------------------------------------|
| 游戏主网关（gRPC）       | `prod-lapis.you-zhe.com/production` 端口 `443`                  | gRPC (TLS)                           | `GrpcConnector`                                                     |
| HTTP/1.1 旁路（HttpOne） | `https://prod-lapis.you-zhe.com/production:443/game.Lapis/Call` | HTTP POST (`application/grpc+proto`) | `GrpcConnector.RequestHttpOne`                                      |
| 维护与强更配置           | `https://prod-lapis.you-zhe.com:443/200metadata.json`           | HTTP GET (JSON)                      | `NetworkManager.GetMaintainMsg`                                     |
| 资源更新根地址           | `https://prod-lapis.you-zhe.com/assets/`                        | HTTP GET                             | `KcAppSetting.UpdateURL`                                            |
| KLab ID 认证             | `https://www.id.klabgames.net`（`client_id=lapis-jp-prod`）     | HTTP / OAuth                         | `Jackpot.Social.KlabId`                                             |
| 旧版服列表 / 公告        | `VersionControl.ServerListURLs` / `AppConst.BootInfoUri`        | HTTP POST/GET                        | `NetworkManager.GetServerList` / `GetServerNotice`（国服/旧版遗留） |

* **`x-service-slug` 提取规则**：`NetworkUtil.GetServiceSlugValue(host)` 取 `ApiEndPoint` 最后一个 `/` 之后的部分（生产环境为 `"production"`），供网关路由。
* **TLS 判定规则**：`GrpcConnector.Connect` 与 `KcAppSetting` 均用正则 `[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}` 检测主机名；匹配纯 IP 时使用明文（
  `ChannelCredentials.InsecureInstance` / `http://`
  ），否则启用 `SslCredentials` / `https://`。

## 外层 gRPC 协议（`game.Lapis`）

### 服务与消息定义

由 `Assembly-CSharp/Game/*.cs` 还原的完整接口定义如下：

```protobuf
syntax = "proto3";
package game;

service Lapis {
  rpc BidiCall       (stream CommonRequest)  returns (stream CommonResponse); // 登录后服务端推送 & 心跳流
  rpc Call           (CommonRequest)         returns (CommonResponse);        // 常规业务请求-响应
  rpc GetAssetUrls   (AssetUrlsRequest)      returns (AssetUrlsResponse);     // 获取资源包 CDN 签名 URL
  rpc GetVerManifest (VerManifestRequest)    returns (VerManifestResponse);   // 获取资源版本清单与 SQLite 密钥
  rpc GetMaintenance (MaintenanceRequest)    returns (MaintenanceResponse);   // 维护 / 停服退款状态查询
  rpc GetRefundUrl   (RefundUrlRequest)      returns (RefundUrlResponse);     // 获取停服退款页面 URL
}

enum StatusCode {
  Ok               = 0;
  Failed           = 1;
  SignatureError   = 2;
  KickOutLoginUser = 3;
  Caution          = 4;
  ClientError      = 5;
}

message CommonRequest {
  bytes  payload          = 1; // ProtocolFixedHeader 打包后的完整帧
  string signature        = 2; // HMAC-SHA1 小写十六进制
  int64  player_id        = 3; // 未登录时为 0
  string platform         = 4; // "a" (Android) / "i" (iOS)
  string id               = 5; // 请求唯一 ID: hexlify(random(8)) + cmdNum
  string lang             = 6; // "CN" / "JP" / "EN" / "TW"
  int64  ts               = 7; // 客户端同步后的服务器毫秒时间戳
  string lua_hash         = 8; // 仅 P11 (GET_PLAYER_MSGID) 填充
  string res_version      = 9; // 资源版本号
  string main_res_version = 10; // 仅 P11 填充（来自 VerManifestResponse.main_res_ver）
}

message CommonResponse {
  bytes      payload   = 1; // ProtocolFixedHeader 帧
  string     signature = 2; // 服务端 HMAC-SHA1 签名
  StatusCode status    = 3; // 外层状态码
  string     res_ver   = 4; // JSON 字符串（含 {"resVersion": "..."}），用于在线热更检测
  int64      ts        = 5; // 服务器毫秒时间戳
}

message VerManifestRequest  { string platform = 1; string lang = 2; }
message VerManifestResponse { string res_ver = 1; string main_res_ver = 2; }

message AssetUrlsRequest  { string platform = 1; string lang = 2; repeated string asset_keys = 3; string res_version = 4; }
message SignedURL         { string pack_hash = 1; string signed_seg = 2; }
message SignedURLPayload  { repeated SignedURL urls = 1; }
message AssetUrlsResponse { StatusCode status = 1; repeated SignedURL urls = 2; string host_name = 3; string res_version = 4; bytes urls_payload = 5; }

message MaintenanceRequest  { int64 player_id = 1; }
message MaintenanceResponse {
  enum ResponseCode { Ok = 0; Maintenance = 1; OnRefund = 2; OnRefundButNone = 3; OverRefund = 4; CommunicateFailed = 5; }
  string body = 1; string refund_url = 2; ResponseCode code = 3;
}
message RefundUrlRequest  { int64 player_id = 1; }
message RefundUrlResponse { string url = 1; }
```

### 请求头（HTTP/2 Metadata / HTTP Header）

常量定义于 `HttpConstant`，Unary 调用与 `BidiCall` 建流携带的元数据如下：

| Header 名          | Unary (`Call` / 辅助 RPC / `HttpOne`) | `BidiCall` 建流 | 值来源                                                                         |
|--------------------|---------------------------------------|-----------------|--------------------------------------------------------------------------------|
| `x-app-version`    | ✓                                    | ✓              | `Application.version`                                                          |
| `x-app-platform`   | ✓                                    | ✓              | Android 为 `"a"`，其余为 `"i"`                                                 |
| `x-service-slug`   | ✓                                    | ✓              | `NetworkUtil.GetServiceSlugValue(host)`（默认 `"production"`）                 |
| `x-player-id`      | ✓                                    | ✓              | Unary 取 `m_playerId != 0 ? m_playerId : cachedPlayerId`；Bidi 取 `m_playerId` |
| `x-app-lang`       | ✓                                    | ✓              | `KcAppSetting.CurrentLang`（`"CN"`/`"JP"`/`"EN"`/`"TW"`）                      |
| `x-app-virtual-ut` | ✓                                    | ✓              | `PlayerPrefs["DebugSysTime"]`（调试虚拟时间，默认 `0`）                        |
| `x-res-version`    | 有值时                                | 有值时          | `GrpcConnector.resVersion`                                                     |
| `x-app-path`       | ✓                                    | —               | 消息名（如 `"P1001_Request"`）或事件名（如 `"OnFetchVersion"`）                |
| `x-app-signature`  | —                                     | ✓              | `HMAC-SHA1(gSessionKey, utf8(version + platform + serviceSlug + playerId))`    |

### gRPC Keepalive 与 HTTP/1.1 旁路

* **ChannelOption**：`GrpcConnector` 固定配置 6 项 HTTP/2 保活参数：`keepalive_time_ms = 5000`、`keepalive_timeout_ms = 5000`、`keepalive_permit_without_calls = 1`、
  `http2.max_pings_without_data = 0`、
  `http2.min_time_between_pings_ms = 10000`、`http2.min_ping_interval_without_data_ms = 5000`。
* **HTTP/1.1 旁路（`RequestHttpOne`）**：通过 `UnityWebRequest` 向 `HttpOneEndPoint` 发送 `POST`，请求体为裸 `CommonRequest.ToByteArray()`（不含 gRPC 5 字节长度前缀），`Content-Type` 设为
  `application/grpc+proto`，响应体直接 `CommonResponse.Parser.ParseFrom`。Lua 侧虽在 `ServerMsgSend:SendUseHttpOne` 做了封装，但 1.5.0 业务脚本未实际调用。

## 内层帧格式（`ProtocolFixedHeader`）

无论底层走 gRPC（`CommonRequest.payload` / `CommonResponse.payload`）还是旧版 TCP `Channel`，业务载荷均采用统一的 12 字节大端定长头封装：

```text
 0                   1                   2                   3
 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1
+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
|                       totalLen (int32 BE)                     |  = 12 + body.Length
+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
|                        msgId (int32 BE)                       |  由 "P<id>_Request" 解析
+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
|                    group / requestId (int32 BE)               |  Lua 侧回环序号 1..65535
+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
|                    body (Protobuf 2, 0..N bytes)              |  EncryptType.DES3 时为密文
+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
```

* **`msgId` 解析**：`ProtocolFixedHeader.Pack` 从消息名首字符后到首个 `_` 间截取整数（如 `"P1001_Request"` → `1001`）。无包体协议（如 `P11_Request`、`P9000_Request`、`P1021_Request`）通过
  `SendByName` 发送，此时
  `body = null`，`totalLen = 12`。
* **`group` 字段语义**：
    * `GrpcConnector.Send` 将 Lua 分配的 `group`（`ServerMsgSend:GenerateGroupId()`，模 `65536` 递增）写入 `+8` 偏移，服务端原样回传，供 `NetManager.TListCallback[group]` 匹配请求回调与超时定时器。
    * 旧版 TCP `Connector` 写入的是连接内单调递增的 `PID++`。
    * **解包差异**：`Parser`（TCP 使用）在 `group == 0` 时跳过解密；`ParserOutput`（gRPC 使用）只要 `Encrypt != EncryptType.None` 即调用 `DecryptBody`。
* **3DES 内容加密**：`Protocol.EncryptBody` / `DecryptBody` 使用 `TripleDES`（`ECB` 模式、`PKCS7` 填充，密钥为 `UTF8(EncryptKey)`）。旧版握手协议 `P0_Response` 可下发 `isEncrypt` 与
  `encryptKey` 开启该层加密；生产环境
  gRPC 流程不走 `P0` 握手，且 `GrpcConnector.Connect` 每次建连均显式调用 `SetEncryptType(0)`。

## 认证、密钥协商与签名机制

### 完整启动与登录时序

```mermaid
sequenceDiagram
    autonumber
    participant C as 客户端 (C# / Lua)
    participant S as 游戏服务端 (game.Lapis)
    participant CDN as CDN
    Note over C, S: 阶段 1：版本检查与资源更新（无会话签名，走独立 RPC）
    C ->> S: GetVerManifest(platform, lang)
    S -->> C: VerManifestResponse(res_ver[含 sqliteKey1..3], main_res_ver)
    opt 需要更新资源且 UseSecrityAsset = true
        C ->> S: GetAssetUrls(asset_keys, res_version)
        S -->> C: AssetUrlsResponse(host_name, SignedURL[])
        C ->> CDN: UnityWebRequest GET 签名资源包
    end

    Note over C, S: 阶段 2：账号初始化 / 引继（仅首次或无 authToken 时）
    C ->> S: Call(P9000_Request) [建连即发, StartUpKey 签名]
    C ->> S: Call(P1000_Request / P1002_Request)<br/>mask = Base64(RSA-OAEP(r1[32]))<br/>[noAuth=true, StartUpKey 签名]
    S -->> C: P1000_Response(authToken, authKey)
    Note over C: cachedSession = r1 XOR Base64Decode(authKey)<br/>持久化至 PlayerPrefs["COMMON_KEY"] & KEY_AUTHORIZE_ID
    Note over C, S: 阶段 3：正式登录与会话密钥派生
    C ->> S: Call(P1001_Request)<br/>authToken, mask = Base64(RSA-OAEP(r2[32])),<br/>binary_hash = AssetStateLog(r2)<br/>[cachedSession 签名]
    S -->> C: P1001_Response(playerId, sessionKey, sysTime)
    Note over C: gSessionKey = r2 XOR Base64Decode(sessionKey) XOR KcAppSetting.SessionKey<br/>SetAsLogin(playerId) → 建立 BidiCall 双向流
    C<< ->> S: BidiCall (Header 携带 x-app-signature = HMAC(gSessionKey, ...))
    Note over C, S: 阶段 4：拉取玩家全量数据与常规业务
    C ->> S: Call(P11_Request)<br/>CommonRequest 附加 lua_hash + main_res_version<br/>[gSessionKey 签名]
    S -->> C: P11_Response(player, roleCards, ...)
```

### 内置密钥与密钥派生

内置常量均位于 `KcAppSetting` 静态构造函数（`1.5.0`）：

| 密钥 / 常量     | 长度     | 值 / 来源                                                                                         | 用途                                                                        |
|-----------------|----------|---------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------|
| `StartUpKey`    | 32 B     | ASCII `"jaP7eO2ZwjkLOJ52ztULZ5G46z3cWZWo"`                                                        | `noAuth` 请求（`P1000`/`P1002`/`P1020`）与心跳 `P9000` 的 HMAC 密钥         |
| `RsaPublicKey`  | 1024 bit | XML 公钥（`Modulus = wGGKQ/Ng...FPJc=`，`Exponent = AQAB`）                                       | `RSA-OAEP`（`rsa.Encrypt(data, fOAEP: true)`）加密 32 字节随机数生成 `mask` |
| `SessionKey`    | 32 B     | `0B F7 C1 ED B9 27 82 E0 74 EF 61 F9 2D 6D 6C E2 6C C8 1A CD 6E AA 0D EA 7B FD 39 30 BD 8C 11 9F` | 参与 `gSessionKey` 最终异或混淆                                             |
| `cachedSession` | 32 B     | `r1 ^ Base64Decode(authKey)`，Base64 存 `PlayerPrefs["COMMON_KEY"]`                               | 跨启动持久化的账号密钥，用于签名 `P1001` 登录请求与验签 `P1001` 响应        |
| `gSessionKey`   | 32 B     | `r2 ^ Base64Decode(sessionKey) ^ KcAppSetting.SessionKey`                                         | 仅存内存，用于登录后所有常规业务请求、响应验签与 `BidiCall` 建流签名        |

`GrpcConnector.SaveSessionKey(resKey, randomBytes, isCached)` 逻辑：

```csharp
byte[] sessionKey = CryptographyUtil.XorBytes(randomBytes, Convert.FromBase64String(resKey));
if (isCached) {
    PlayerPrefs.SetString("COMMON_KEY", Convert.ToBase64String(sessionKey));
    cachedSession = sessionKey;
} else {
    sessionKey = CryptographyUtil.XorBytes(sessionKey, KcAppSetting.SessionKey);
}
gSessionKey = sessionKey;
```

### HMAC-SHA1 签名算法

所有签名均通过 `CryptographyUtil.Hexlify(CryptographyUtil.HmacSha1(data, key))` 生成 40 位小写十六进制字符串：

1. **Unary 请求签名（`CommonRequest.signature`）**：
   $$\text{sig}_{\text{req}} = \text{Hex}(\text{HMAC-SHA1}(K,\; \text{BE32}(\text{msgId}) \parallel \text{rawBody} \parallel \text{BE64}(\text{playerId}) \parallel \text{UTF8}(\text{platform})))$$
    * 注意：`rawBody` 是**未打包、未加密**的原始 Protobuf 字节（无包体时省略该段），而非带 12 字节头的 `payload`。
    * 密钥 $`K`$ 选择优先级（`KcAppSetting.EnableProtocolEncrypt = true`）：
        * `msgId == 9000`（`HEART_MSGID`）→ `StartUpKey`
        * `msgId == 1001`（`LOGIN_MSGID`）→ `cachedSession`
        * `needAuth == false`（如 `P1000`/`P1002`/`P1020`）→ `StartUpKey`（同时将 `msgId` 记入 `noAuthMsg` 集合供响应验签）
        * 其余常规请求 → `gSessionKey`
2. **Unary 响应验签（`CommonResponse.signature`）**：
   $$\text{sig}_{\text{resp}} = \text{Hex}(\text{HMAC-SHA1}(K,\; \text{BE32}(\text{msgId}) \parallel \text{body}))$$
    * 仅当 `EnableProtocolEncrypt == true`、`vaildSign == true` 且 `msgId != 9000` 时校验；`BidiCall` 服务端主动推送帧调用 `ProcessCommonResponse(msg, vaildSign: false)`，跳过验签。
    * 验签失败触发 `Dispatcher.EventType.ServerError`（`ERROR_SIGN`）。
3. **`BidiCall` 建流签名（Metadata `x-app-signature`）**：
   $$\text{sig}_{\text{bidi}} = \text{Hex}(\text{HMAC-SHA1}(\text{gSessionKey},\; \text{UTF8}(\text{version} \parallel \text{platform} \parallel \text{serviceSlug} \parallel \text{playerId})))$$

### 请求 ID 与防篡改字段

* **请求 ID（`CommonRequest.id`）**：`hexlify(RNG(8 bytes)) + (++cmdNum)`。首次发送后按 `msgId` 缓存于 `lastestMsgIdCached[msgId]`；超时重发（`isRetry = true`）时复用上一次的 `id`
  ，配合服务端实现幂等去重。
* **登录设备完整性（`P1001_Request.binary_hash`）**：将登录随机数 `r2` 传入 `OzBillingJackPot.GenerateAssetStateLog(r2)` → `libjackpot-core.so!_KJACore_AssetStateLogGenerateV2`
  ，详见 [libjackpot-core.so.md](../program/libjackpot-core.so.md)。
* **Lua 脚本完整性（`CommonRequest.lua_hash`）**：仅在发送 `P11_Request`（`GET_PLAYER_MSGID = 11`）时由 `SecurityUtil.GetLuaHash(requestId, 1)` 生成：
    1. 从 `LuaResLoader.GetRadLuaHash(3)` 随机抽取 3 个 Lua 资源的 `(key, hashValue)`；
    2. 写入 `SimpleByteArray`：`ver (1B = 0x01)` + `SHA1_HEX_UPPER(requestId + 拼接所有 hashValue)` + `拼接每个 key 的 SHA1_HEX_UPPER 前 8 位`；
    3. 整体做 Base64 编码后填入 `CommonRequest.lua_hash`，同时携带 `CommonRequest.main_res_version = LuaVersion`。

## Lua 业务层与可靠性机制

### 线程模型与消息分发

* **异步收发**：`GrpcConnector.FlushSend()` 与 `StartRecieve()` 均在 `Task.Run` 线程池执行 gRPC 异步调用，解析完 `ProtocolFixedHeader` 后通过 `Dispatcher.PushMsg` / `PushEvent`
  写入加锁缓冲队列。
* **主线程派发**：`NetworkManager.Update()` 每帧调用 `Dispatcher.Dispatch()`，将事件队列与消息队列交换至 `*_post` 列表，在 Unity 主线程顺序派发给 Lua 观察者（
  `NetManager:RegisterEvent()` 注册了 170+ 个
  `msgId → OnRecv*` 处理器）与 C# 观察者（`OnFetchVersion`、`GetAssetUrl`）。
* **业务协议号段**：`protocol_pb.lua` 采用 `P<id>_Request` / `P<id>_Response` 命名，按功能划分区段（部分高频/特殊协议）：

| 号段 / ID        | 功能域                                                 | 典型协议                                                                                                                                  |
|------------------|--------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------|
| `0`–`4`          | 旧版握手/版本/登录/登出/服务端强制指令                 | `P0` 握手、`P3` 登出/顶号推送、`P4` 服务端强退指令推送                                                                                    |
| `9`–`39`         | 玩家基础/全量数据、角色、卡牌、装备、打工、换装        | `P9` 基础信息、`P11` 全量数据（含 `LuaHash`）                                                                                             |
| `40`–`84`        | 关卡、体力、任务、好感度、主题、好友、邮件             | `P83` 新邮件推送                                                                                                                          |
| `90`–`151`       | 抽卡、卡池、商店、运营活动、公告、宝箱                 | `P121` 商店购买、`P140` 跑马灯公告                                                                                                        |
| `160`–`255`      | 公会（Union）、公会战（GvG）、竞技场（PVP）、Boss Raid | `P168` 公会变更/日志推送                                                                                                                  |
| `301`–`340`      | 角色章节、图鉴、问卷、语音下载奖励、删除好友           | `P330` 问卷、`P340` 删好友                                                                                                                |
| `999`–`1028`     | 日服/KLab 认证、账号引继、内购、心跳、资源推送         | `P999` 设备信息、`P1000` 初始化、`P1001` 登录、`P1002` 引继、`P1006` 支付校验、`P1020` 调试登录、`P1021` 登录后心跳、`P1025` 资源变动推送 |
| `1100`–`1104`    | 时空副本、账号注销                                     | `P1104` 注销申请                                                                                                                          |
| `9000` / `10000` | 传输层心跳 / 系统维护协议表                            | `P9000` 连接心跳（无包体、跳过验签）、`P10000` 维护禁用的协议列表                                                                         |

### 心跳、时钟同步、超时重试与错误处理

* **双心跳机制（`NetworkManager.ProcessHeartSend`）**：
    * `P9000_Request`：间隔 `60s`，`NeedLogin = false`（建连成功即由 `GateServer:OnConnect` 立即发送一次，后续每 60s 定时发送，使用 `StartUpKey` 签名且不验签响应）。
    * `P1021_Request`：间隔 `60s`，`NeedLogin = true`（仅在 `m_playerId != 0` 后发送，用于维持登录会话）。
* **服务器时钟同步（`Clock` + `NetData`）**：
    * 每次收到带 `sendTime` 的 Unary `CommonResponse` 时，通过 `Dispatcher.EventType.SetServerTime` 调用 `Clock.SetServerTime(commonRep.ts_, sendTime)`：以
      `delta = ts/1000 - realtimeSinceStartup`
      估算偏移，后续仅当推算值落出 `[sentTime, now]` 区间时才重算（抑制网络抖动），并用 `lowerLimit` 保证对外毫秒时间戳严格单调递增。
    * Lua 侧 `NetData:SetServerTime` 在 `P1001_Response` 等处额外记录业务层服务器时间与时区偏移（`logicZoneOffset`）。
* **超时与重连**：
    * `NetManager` 对每个请求启动 `10s` 实时定时器（`P1006_Request` 支付校验为双倍 `20s`）。
    * 超时触发 `TimerOutDeal`：在 `20s` 窗口内自动以 `isRetry = true`（复用 `requestId`）重发；连续超时 `> 2` 次主动断开连接（`GateServer:DisconnectKC`），达到 `4` 次弹窗提示并重启客户端。
    * `GateServer:OnDisconnect` 收到断线事件后（2 秒防抖），延迟 `3s` 自动调用 `GateServer:Connect()` 重连。
* **外层错误码与维护拦截**：
    * `GrpcConnector.ProcessStatues` 将 `Game.StatusCode` 映射为 `NetworkManager.ERROR_*` 事件（注意：反编译代码将枚举值 `1..5` 误标为 `Grpc.Core.StatusCode` 名称，实际字段类型为
      `Game.StatusCode`）：

| `Game.StatusCode`        | 值        | 映射错误常量         | 客户端行为                                      |
|--------------------------|-----------|----------------------|-------------------------------------------------|
| `Failed` / `ClientError` | `1` / `5` | `ERROR_SERVER_ERROR` | 清除超时定时器，弹窗提示后 `Launcher.Restart()` |
| `SignatureError`         | `2`       | `ERROR_SIGN`         | 同上（客户端本地验签失败亦触发此事件）          |
| `KickOutLoginUser`       | `3`       | `ERROR_KICKOFF`      | 同上（异地登录踢下线）                          |
| `Caution`                | `4`       | `ERROR_CAUTION`      | 弹出警告对话框                                  |

* **资源版本漂移**：若 `AppConst.AssetBundleMode = true` 且 `CommonResponse.res_ver` JSON 中的 `resVersion` 与本地不一致，触发 `ERROR_RES_VER`，非新手/非战斗场景下提示下载更新并重启回标题。
* **维护与强更**：gRPC 异常详情包含 `"503"`（`ERROR_MAINTAIN`）或 `"410"`（`ERROR_FORCE_UPDATE`）时，`NetworkManager.OnServerError` 拉取 `KcAppSetting.MaintainUrl`（`200metadata.json`
  ），按当前语言展示维护公告或跳转应用商店（
  `STORE_URL_A` / `STORE_URL_I`）。

## 引用

* C# 网络与配置：
    * [NetworkManager.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/NetworkManager.cs)、[GrpcConnector.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/GrpcConnector.cs)、[Dispatcher.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/Dispatcher.cs)
    * [Protocol.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/Protocol.cs)、[ProtocolFixedHeader.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/ProtocolFixedHeader.cs)、[Connector.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/Connector.cs)、[Channel.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/Channel.cs)
    * [Clock.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/Clock.cs)、[HttpConstant.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/HttpConstant.cs)、[HeartSendInfo.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/NetworkModule/HeartSendInfo.cs)
    * [Lapis.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Game/Lapis.cs)、[CommonRequest.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Game/CommonRequest.cs)、[CommonResponse.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Game/CommonResponse.cs)、[StatusCode.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Game/StatusCode.cs)
    * [KcAppSetting.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Kc/Config/KcAppSetting.cs)、[CryptographyUtil.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Kc/Utility/CryptographyUtil.cs)、[SecurityUtil.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/Utility/SecurityUtil.cs)、[NetworkUtil.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Utility/NetworkUtil.cs)
    * [StateFetchVersion.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/GameKit/Version/StateFetchVersion.cs)、[StateUpdateResourcesKc.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/GameKit/Version/StateUpdateResourcesKc.cs)、[DownloadExecutor.cs](../../com.klab.lapis-1.5.0/Scripts/Oz.GameFramework.Runtime.Download/DownloadExecutor.cs)
* Lua 网络与协议：
    * [NetManager.lua](../../assets/lua/luajit64-decompile/network/NetManager.lua)、[GateServer.lua](../../assets/lua/luajit64-decompile/network/GateServer.lua)、[ServerMsgSend.lua](../../assets/lua/luajit64-decompile/network/ServerMsgSend.lua)、[ServerMsgRecv.lua](../../assets/lua/luajit64-decompile/network/ServerMsgRecv.lua)、[NetData.lua](../../assets/lua/luajit64-decompile/network/NetData.lua)
    * [PageConnectLogic.lua](../../assets/lua/luajit64-decompile/ui/page/pagelogin/PageConnectLogic.lua)、[protocol_pb.lua](../../assets/lua/luajit64-decompile/pb/protos/protocol_pb.lua)
* 相关文档：
    * [Lua.md](../assets/Lua.md)、[manifest.md](../assets/manifest.md)、[libjackpot-core.so.md](../program/libjackpot-core.so.md)、[APK.md](../program/APK.md)
