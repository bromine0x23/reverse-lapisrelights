# AGENTS.md - assets

## 项目结构

```
assets/
  bin/                                # 辅助脚本
  asset-202210111325-2-9d49b56a1f/    # 符合最终版本 202210111325-2-9d49b56a1f 资源清单的资源集合
  asset-latest/                       # 所有资源（包含在最终版本资源清单中被移除的）的集合
  lua/                                # 从 AssetBundles 资源中提取的 Lua 脚本资源
    luajit64/                         # 游戏资源中的原始 Lua 资源
    luajit64-decrypted/               # 经过解密的 Lua 字节码
    luajit64-decompile/               # 使用（经过修改的） luajit-decompiler-v2 反编译的 Lua 脚本
  manifest/                           # 各版本原始游戏资源清单
  MasterData/                         # 游戏数据库工作区
  SoundBanks/                         # 声音资源
```
