# 分析结论：游戏程序

## APK 包

[APK.md](APK.md)：包结构、清单、外壳/隐藏 DEX、第三方组件、assets、原生库、签名与版本对比。

## 二进制库

关键库（APK 内共 24 个库 × 2 套 ABI，完整清单见 [APK.md](APK.md)）：
```
lib\
  arm64-v8a\               # 用于64位ARM架构
    libil2cpp.so           # 游戏主要代码
    libmain.so             # Unity JNI 引导（libunity.so 装载）
    libtolua.so            # 用于处理 LuaJit 脚本
    libklbsqlite3.so       # 用于处理数据库
    libLapis.so            # AssetBundle 流解密
    libUnityPlugin.so      # IL2CPP 元数据解密插件（game.dat）
    libjackpot-core.so     # 安全校验与反作弊
    libklabniceway.so      # DEX 脱壳、ClassLoader 替换与反调试
    libassistant1.so       # 完整性看门狗
    libassistant2.so       # 完整性看门狗
    libunity.so            # 游戏引擎 Unity 2019.4.26f1c1 运行时
    libAkSoundEngine.so    # 音频引擎 Wwise 2019.2.5 
    lib_burst_generated.so # Unity Burst AOT 原生代码库
    libgrpc_csharp_ext.so  # gRPC C# 原生扩展库
  armeabi-v7a\             # 用于32位ARM架构
```

* [libil2cpp.so](libil2cpp.so.md)
* [libmain.so](libmain.so.md)
* [libtolua.so](libtolua.so.md)
* [libklbsqlite3.so](libklbsqlite3.so.md)
* [libLapis.so](libLapis.so.md)
* [libUnityPlugin.so](libUnityPlugin.so.md)
* [libjackpot-core.so](libjackpot-core.so.md)
* [libklabniceway.so](libklabniceway.so.md)
* [libassistant1.so](libassistant1.so.md)
* [libassistant2.so](libassistant2.so.md)
* [libunity.so](libunity.so.md)
* [libAkSoundEngine.so](libAkSoundEngine.so.md)
* [lib_burst_generated.so](lib_burst_generated.so.md)
* [libgrpc_csharp_ext.so](libgrpc_csharp_ext.so.md)

## 二进制库加密

以下二进制库存在加密，在加载时会自动解密:
- `libtolua.so`
- `libLapis.so`
- `libklabniceway.so`

`libassistant1.so`、`libassistant2.so` 也包含 `.kcniceway` 段，但代码**未加密**，无需自解密，见 [libassistant1.so](libassistant1.so.md)、[libassistant2.so](libassistant2.so.md)。

解密通过 `.init_array` 段的初始化代码进行：
读取 `elf.e_entry` 指向的地址，获取 `address`、`length`、`key` 三个参数。
```
----------------------
|  ...               |
|  0x18 e_entry      |
|  ...               |
|  ...               |
|  address (4B)      | <- e_entry
|  length  (4B)      |
|  key     (4B)      |
|  ...               |
|  ...               |
|  加密段             | <- address
|  ...               |
|  ...               |
----------------------
```

然后对 `address` 开始的 `length` 个字节，每第 `key % 9` 个字节取反（为 0 时全部取反）。

## DEX 加壳
使用了 [guanchao/apk_auto_enforce: jiagu.py] 中的方法隐藏了真实 class.dex。
相关处理使用 [libklabniceway.so](libklabniceway.so.md) 库。
```
----------------------
|  脱壳用 classes.dex |
----------------------
|  加密源 APK         |
----------------------
|  源 APK 大小        |
----------------------
```

解密算法如下，简单来说就是：逆序+取反+异或密钥：
```java
private static final int[] KEY = {0x5e, 0x2f, 0x97, 0xcb, 0x65, 0xb2};

public byte[] decrypt(byte[] cipher) {
  byte[] plain = new byte[cipher.length];
  for (int i = 0; i < plain.length; ++i) {
      int k = KEY[i % 6];
      int b = cipher[length - i - 1];
      plain[i] = (byte) (k ^ ~b);
  }
  return plain;
}
```

游戏运行时 DEX 脱壳结果写入 `TargetApk.zip`

## global-metadata.dat
[global-metadata.dat.md](global-metadata.dat.md)

## Unity 内置启动数据
[Unity-BuiltIn-Data.md](Unity-BuiltIn-Data.md)：`assets/bin/Data/` 的 `boot.config`、`globalgamemanagers`、预加载插件、`RuntimeInitializeOnLoadManager`、`ResourceManager` 与 `level0`–`15` 内置场景分析。

## Java 层自有代码与 C# ↔ Java 桥接
[Java-Bridge.md](Java-Bridge.md)：`TargetApk.zip` 中 `com.klab.jackpot.*`、`com.gbase.gdevice.*`、`com.mason.photo` 等自有 Java 实现，以及 `AndroidJavaClass` / `AndroidJavaProxy` / `UnitySendMessage` 跨层契约。

[guanchao/apk_auto_enforce: jiagu.py]: https://github.com/guanchao/apk_auto_enforce/blob/master/jiagu.py
