# UI 系统

本文基于 `1.5.0` 版本还原的 C# 代码（`Assembly-CSharp.dll`）与反编译 Lua 脚本，整理游戏 UI 系统的渲染底座、层级架构、面板生命周期、事件桥接、屏幕安全区适配、自定义组件，以及通用弹窗、加载遮罩、返回键、红点与本地化机制。

## 概要

| 项 | 实现 |
|----|------|
| 底层框架 | **Unity uGUI** + C# `Oz.Framework.UIModule.UIManager`（Canvas/UICamera/层级容器）+ KLab `Jigbox` 组件库 |
| 业务架构 | **Lua 全驱动 MVC/Panel 体系**：`UIMgr.lua` 管理主页面栈、子面板栈与常驻面板；所有界面继承 `UIPanel` / `UIItemBase` |
| 层级划分 | `UISettings` 配置 5 个业务层（`DEFAULT` / `POPUP` / `OVERLAY` / `LOADING` / `GUIDE`）+ 1 个隐藏卸载层 `""` |
| 资源加载 | 默认异步预载（`PreLoad` + `ResourceMgr.SubmitCache`）与无缝切换（新面板就绪后再销毁旧面板），高频弹窗支持同步加载与 Prefab 缓存 |
| 事件桥接 | `EventListenerMgr` → C# `EventListenerManager` → `UIEventTriggerHelper` + `LuaUIEvent`，`AddClick` 内置点击音效自动挂载 |
| 屏幕适配 | `CanvasScaler` + C# `UIScreenAdapt` + Lua `UIMgr:SetSafeArea`（`Screen.safeArea` 归一化锚点钳制，响应横屏旋转重算） |
| 配套子系统 | 引用计数加载遮罩（`LoadingMgr`）、19 种样式通用弹窗（`DlgCommonEvent`）、分层返回键路由（`BackKeyListener` + `BackKeyMgr`）、路径树红点（`RedDotSystem`）、键值本地化（`LanguageMgr`） |

## 整体架构与层级体系

```mermaid
flowchart TB
    subgraph CS["C# 基础设施层 (Oz.Framework / Jigbox)"]
        UM["UIManager\n(Canvas / CanvasScaler / UICamera / EventSystem)"]
        ELM["EventListenerManager\n(UIEventTriggerHelper + LuaUIEvent)"]
        BKL["BackKeyListener\n(KeyCode.Escape 500ms 防抖 / 原生退出框)"]
        CMP["自定义 uGUI & Jigbox 组件\n(UIScrollView / UILoopScrollView / TextView / AccordionList)"]
    end

    subgraph Lua["Lua UI 管理与业务层"]
        UIM["UIMgr.lua\n(rootPanel + listPanel / listPanelChild / listPanelKeep)"]
        PNL["UIPanel / UIItemBase\n(异步加载 / 嵌套子面板 / 资源自动卸载)"]
        LDG["LoadingMgr.lua\n(Repeat / RepeatPay / Progress / BlackCurtain)"]
        BKM["BackKeyMgr.lua\n(按场景/弹窗栈分层消费返回键)"]
        RD["RedDotSystem\n(路径树汇总红点)"]
        I18N["LanguageMgr.lua\n(luaData/Language 键值查表)"]
    end

    UM -->|"5 层节点 + 旋转/焦点回调"| UIM & LDG
    ELM <-->|"PointerClick 等 EventTrigger"| PNL
    BKL -->|"AndroidBackFunc"| BKM
    BKM --> UIM
    UIM --> PNL
    PNL --> CMP & RD & I18N
```

### Canvas、UICamera 与层级定义

`UIManager.Awake()` 从 `Resources` 加载 `UISettings`（ScriptableObject），构建全局单根 `Canvas`、`CanvasScaler`、`GraphicRaycaster` 与 `EventSystem`：

* **Shader 通道**：强制开启 `AdditionalCanvasShaderChannels.TexCoord1`（供自定义 UI Shader / 特效使用）。
* **UICamera**（`RenderMode.ScreenSpaceCamera` 时创建）：`cullingMask = UI`、`depth = 1000`、`clearFlags = Depth`、`allowHDR = false`、`allowMSAA = false`、`useOcclusionCulling = false`，并挂载 `AudioListener`。
* **层级容器（`m_LayeredNodes`）**：每个层级均为铺满根画布的 `RectTransform`（`anchorMin = (0,0)`、`anchorMax = (1,1)`、`sizeDelta = (0,0)`），在 `UIMgr.lua` 中按用途映射为 5 个业务层与 1 个隐藏暂存层：

| 层级名 | `UIMgr` 引用 | 典型承载内容 |
|--------|--------------|--------------|
| `""`（隐藏） | — | `Start()` 创建并 `SetActive(false)`，`DetachFromLayer` 暂存节点 |
| `DEFAULT` | `UIRootObject` | 主页面（`rootPanel`）、普通叠加子面板、`PreviewActor` |
| `POPUP` | `UIPopupObject` | 飘字提示（`DlgMessage`/`DlgMessage2`）、道具/技能/Buff 悬浮 Tip、跑马灯（`RollingNotice`）、全局拦截（`DlgBlock`）、热更面板（`UIVersionControl`） |
| `OVERLAY` | `UIOverLayObject` | 顶层覆盖装饰/特效层 |
| `LOADING` | `UILoadingObject` | 4 类加载遮罩（`LoadingMgr`）、C# 维护/强更弹窗（`PanelMaintain`）、C# 原生退出框（`PanelQuit`） |
| `GUIDE` | `UIGuideObject` | 新手引导（`DlgGuide`）、通用确认/告警弹窗（`DlgCommonEvent`） |

## 面板管理与生命周期（`UIMgr` & `UIPanel`）

### 三类面板集合与页面导航

| 集合 | 创建入口 | 行为与内存策略 |
|------|----------|----------------|
| **主页面栈**（`rootPanel` + `listPanel`） | `UIMgr.SwitchPanel(cls, param, isRoot, isSync)` | 同一时刻仅活跃一个 `rootPanel`；记录 `{ className, vParam }` 历史栈供 `PopPanel(newParam, count)` 回退；切换时联动 `InfoBGMEventMgr:LoadBank(className)` |
| **子面板栈**（`listPanelChild`） | `UIMgr.AddPanel(panel, param, root, false)` | 叠加在主页面之上的二级界面与弹窗，打开默认播放 `PATH_SFX_UI_DIALOG`，切场景时由 `UIMgr.Clear()` 统一关闭 |
| **常驻面板**（`listPanelKeep`） | `UIMgr.AddPanel(panel, param, root, true)` | 如 `RollingNotice`，标记 `UIPrefabCache.DontDisposeOnUnloadAll = true`，切场景不销毁 |

* **防闪烁延迟切换**：非 `isRootPanel` 的 `SwitchPanel` 将请求暂存到 `listSwitchData`，在下一帧 `UIMgr.Update()` 中执行：先注销旧 `rootPanel` 事件并禁用 `FingerGesturesUtil`，保留旧画面并置 `newPanel.needPrePurge = true`，待新面板异步加载完成进入 `DealWithEnter()` 后再调用 `UIMgr.ClearRoot()` 关闭旧面板（同步加载 `isSyncLoad = true` 时则立即 `PurgeCurPanel()`）。
* **3D 角色预览联动**：`UIMgr.BuildPreviewActor` / `SwitchPreviewActor` 根据 `listPanel` 栈顶页面（`PageRole` / `PageEquip` / `PageEquipAvatar`）动态切换 `PreviewActor` 镜头，离开相关页面时自动清理。

### `UIPanel` 异步加载与生命周期

```mermaid
flowchart LR
    A["Create(uiRoot, vParam)\n显示 Repeat 遮罩"] --> B["PreLoad(vParam)\n(LoadResAsync / LoadAssetsAsync)"]
    B -->|"全部预载完成\n(asyncLoadCount == 0)"| C["StartLoadMain()\n查 listCachedPrefab"]
    C -->|"未缓存且异步"| D["ResourceMgr.SubmitCache\n异步加载 Prefab"]
    C -->|"已缓存 / isSyncLoad / isKeep"| E["OnAsyncPrecacheAllFinish()"]
    D --> E
    E -->|"Instantiate(Active=false)\n递归创建 listChildPanel"| F["所有子面板就绪\nDealWithEnter()"]
    F --> G["SetActive(true) → OnEnter()\n→ OnRegisterEvent()\n→ 隐藏 Repeat & 清理旧面板"]
    G -->|"下一帧"| H["InstructionMgr 引导检查\nUIMgr.OnPanelEnter 关进度条"]
    G -->|"关闭"| I["Close() → Purge()\n递归销毁子面板/解绑事件/卸载资源/移出 SafeArea"]
```

* **资源自动回收**：`UIPanel:Purge()` 统一执行 `OnUnRegisterEvent()`、销毁 `UIRootObject`、释放非公共缓存的 `UIPrefabCache`、调用 `UnloadAllImageSprite(self)` 与 `UnloadAssets()`（取消未完成的异步加载句柄并卸载 `assetsTable`），最后从 `listPanelChild` 和 `safeList` 中摘除自身。
* **列表项基类（`UIItemBase`）**：继承 `UIPanel`，跳过异步 Prefab 加载流程，直接通过预传入的 `ItemPrefabCache` 实例化（`Create`）或接管已有节点（`InitItemByRoot`）。

## 事件桥接、屏幕适配与自定义组件

### C# ↔ Lua UI 事件桥接

* `UIPanel:AddClick(go, callback, sfxPath)` 调用 `EventListenerMgr.AddUIListener` → C# `EventListenerManager.AddUIListener`，通过 `UIEventTriggerHelper.AddMissingTrigger(go, (UIEventID)type)` 按需挂载对应 `EventTrigger` 组件并压入 `LuaUIEvent(luaFunc, luaObject)`。
* **自动音效绑定**：`AddClick` 默认额外挂载一条 `PointerClick` 监听指向 `OnClickSoundEvent`，按 `go:GetInstanceID()` 播放对应音效（默认 `PATH_SFX_UI_CLICK`，传入 `"mute"` 时不播放）。
* **句柄释放**：`RemoveUIListener` 匹配 `LuaFunction` 与 `LuaTable` 后，对函数调用 `DelayDispose()`、对表调用 `Dispose()`，防止回调执行期间句柄提前失效。

### 屏幕适配与安全区（SafeArea）

1. **正交相机等比缩放（`UIScreenAdapt`）**：在 `Start()` 按当前高宽比与基准分辨率 `screenBaseWidth / screenBaseHeight` 比较，窄屏时等比放大 `Camera.orthographicSize`。
2. **方向切换与切后台恢复（`UIManager`）**：`UpdateScreenOrientaion()` 监测 `Screen.orientation` 变化并触发 `screenOrientationAction`；`OnApplicationFocus()` 在切回前台时启动 `SetOrientation()` 协程纠正被系统切回竖屏的异常状态，并回调 `focusChangeAction`（Lua 侧通过 `UIMgr.SetFocusChange` 订阅）。
3. **刘海屏安全区（`UIMgr:SetSafeArea` + `DealWithSafeArea`）**：
   * 读取 `Screen.safeArea` 转为归一化 `anchorMin` / `anchorMax`，横向施加 `×1.1` / `×0.99` 修正，纵向底部钳制 `<= 0.03`（`SafeArea()` 变体采用 `0.06` / `0.01` / `0.945` 钳制）；
   * 注册到 `UIMgr.safeList`，绑定 `UIManager.screenOrientationAction` 在横屏翻转时批量重算所有已注册面板（当栈顶为 `DlgWeb` 时跳过）。

### 常用自定义组件

| 分类 | 组件 / 模块 | 作用 |
|------|-------------|------|
| 虚拟/循环列表 | `UIScrollView` + Lua `UIScrollTool` | 监听 `OnVisibleEntriesChanged` 复用可见 Cell，支持 `ResetScrollView` 保留位置刷新 |
| 轮播/分页/页签 | `UILoopScrollView`、`UIScrollViewPageView`、`UITab` | 横向居中缩放循环滚动、分页吸附、页签切换（`Btn<i>/Btn` 与 `Select` 显隐互斥） |
| 富文本与字体 | `Jigbox.Components.TextView`、`UITypewriter`、`UISpriteFont`、`UITextNonBreakingSpace` | KLab 富文本/注音排版、打字机、图集数字字体、不换行空格处理；内置 `OzST` 与日服 `DFHSGothicStdN-W5` / `DFROMANYUKIBSTDN-W9` |
| 交互与排版 | `UIEmpty4Raycast`、`UIRayIgnore`、`UIDragExchange`、`UIInputDelEmoji`、`Jigbox.AccordionList` / `Balloon` | 零顶点透明点击区、射线穿透、拖拽交换、输入框过滤 Emoji、折叠列表与气泡提示 |
| 渲染与动效 | `UIDepth`、`UIParticleScale`、`UI3DRenderControl`、`UI3DActorRotate`、`UIGradient`、`UINumberFlip` | UI 内嵌特效层级/缩放、3D 模型展示与拖拽旋转、渐变色与数字翻滚 |

## 通用弹窗、加载、返回键、红点与本地化

### 通用弹窗与飘字提示

* **通用弹窗（`DlgCommonEvent`）**：Prefab `UI/Common/DlgCommon/DlgCommon`，同步加载于 `GUIDE` 层，内嵌子面板 `DlgPayLaw`。通过 `DlgCommonEvent.Type` 支持 19 种形态（`Msg(0)`、`Buy(1)`、`Confirm(2)`、`Msg2(3)`、`Del(4)`、`Expla(6)`、`TodayNoMoreTips(7)`、`MsgStory(9)`、`MsgFuncForbid(14)`、`Large(99)`、`DiamondBuyTips(100)` 等）。
* **飘字提示（`DlgMessage` / `DlgMessage2`）**：挂于 `POPUP` 层。`UIMgr.ShowMsg(str, pb)` 自动识别 Protobuf 响应结构：若 `result.code == 1002` 弹出功能禁用框（`ShowFuncForbidDialog`）；否则按 `"<MsgName>_<code>"` 查本地化表（缺省回退 `P_Com_Response_1000`）并替换 `{0}`、`{1}` 参数。
* **悬浮 Tip 与输入锁**：`DlgItemTip`、`SkillTip`、`SkillTips`、`BuffTip` 均采用 `isSyncLoad = true` 挂载于 `POPUP` 层；`UIMgr:ShowBlock()` 通过 `DlgBlock` 屏蔽全屏点击。

### 加载遮罩（`LoadingMgr`）

全部挂载于 `LOADING` 层，提供 4 种类型（`eLoadingType`）：

| 类型 | 实现类 | 机制 |
|------|--------|------|
| `Repeat (0)` / `RepeatPay (3)` | `LoadingRepeat` | 常驻 Prefab + **引用计数（`ReferenceCount`）**：首次 `Show` 实例化，计数归零销毁；`RepeatPay` 为内购独立实例避免被普通请求误关 |
| `Progress (1)` | `LoadingProgress` | 场景/主页面切换进度条，`UIMgr.OnPanelEnter` 确认目标页面就绪后自动隐藏 |
| `BlackCurtain (2)` | `LoadingBlackCurtain` | 全屏黑幕过渡 |

### Android 返回键分层路由（`BackKeyListener` + `BackKeyMgr`）

1. **C# 入口（`BackKeyListener.Update`）**：捕获 `KeyCode.Escape`，内置 `500ms` 连点防抖（`isInShortTime`）：
   * 若已显示退出框则关闭；
   * 若未完成热更，查找 `POPUP` 层 `UIVersionControl` 并代点确认；
   * 热更完成后调用 Lua `AndroidBackFunc`，返回 `false` 时加载 `UIVersionControl/PanelQuit`（应用 `OzST` 字体）挂载到 `LOADING` 层询问是否退出游戏。
2. **Lua 路由（`BackKeyMgr` + `UIMgr`）**：
   * `BackKeyMgr:ProcessScene()` 按当前场景分发：`Battle` 先 `PopChild()` 再交给 `PageFight:OnBackAndroid()`；`Scenario` 依次关闭历史 → 停播视频 → 触发结局退出 → 触发剧情全跳过（`OnClickSkipAll`）；`Call` 先关 `DlgHistory` 再跳过；`Communication` 触发 `UIMgr.ClickDlgExit()`；`AR`/`Login` 委托各自 `OnBackAndroid()`。
   * 通用弹窗栈退栈顺序：`UIMgr.PopSystem()`（`DlgCommonEvent`/`DlgGetAward` 等系统弹窗）→ `UIMgr.PopChild()`（自动跳过 `RollingNotice`/`DlgMessage`/`DlgMessage2`，忽略黑名单 `PageChildGift`/`PreviewActor`，按 `OnBackAndroid` → `OnBack` → `Close` 退栈）→ `UIMgr.PopPanelInner()` → `UIMgr.ClickDlgExit()`。

### 红点系统与本地化

* **路径树红点（`RedDotSystem` + `RedDotNode`）**：以 `"/"` 分隔路径动态构建多叉树（根 `"Root"`），并由 `all_node` 哈希表索引。叶子节点调用 `ChangeValue(delta)` 时，沿 `node_parent` 递归向上调用 `ValueChangeCall()` 汇总所有子节点数值；节点维护 `node_type`（`RED_DOT_TYPE`）与 `node_state`（`NORMAL` / `WATING`），业务侧按模块拆分在 `reddot/systemrdl/`（共 20+ 个子系统 RDL），UI 侧通过 `UIMgr:AddDot` 或 C# `UIRedDot` 呈现。
* **文本本地化（`LanguageMgr`）**：启动时加载 `luaData/Language` 并按 `Key` 建立 `_Locale` 索引表；全局便捷函数 `_()`（`LanguageMgr.Localization(key)`）按 `Key` 返回对应语言文本，未命中时回退输出原 `key`；按数字 ID 查询走 `LanguageMgr.GetText(id)`。

## 引用

* C# UI 框架与组件：
  * [UIManager.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/UIModule/UIManager.cs)、[UISettings.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/UISettings.cs)、[BackKeyListener.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/BackKeyListener.cs)
  * [EventListenerManager.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/EventListenerModule/EventListenerManager.cs)、[LuaUIEvent.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/Oz/Framework/LuaUIEvent.cs)
  * [UIScreenAdapt.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/UIScreenAdapt.cs)、[UILoopScrollView.cs](../../com.klab.lapis-1.5.0/Scripts/Assembly-CSharp/UILoopScrollView.cs)
* Lua UI 框架与子系统：
  * [UIMgr.lua](../../assets/lua/luajit64-decompile/manager/UIMgr.lua)、[UIPanel.lua](../../assets/lua/luajit64-decompile/ui/UIPanel.lua)、[UIItemBase.lua](../../assets/lua/luajit64-decompile/ui/item/UIItemBase.lua)、[UITab.lua](../../assets/lua/luajit64-decompile/ui/item/UITab.lua)、[UIScrollTool.lua](../../assets/lua/luajit64-decompile/ui/UIScrollTool.lua)
  * [LoadingMgr.lua](../../assets/lua/luajit64-decompile/manager/LoadingMgr.lua)、[LoadingRepeat.lua](../../assets/lua/luajit64-decompile/ui/loading/LoadingRepeat.lua)、[DlgCommonEvent.lua](../../assets/lua/luajit64-decompile/ui/dlg/common/DlgCommonEvent.lua)
  * [BackKeyMgr.lua](../../assets/lua/luajit64-decompile/manager/BackKeyMgr.lua)、[EventListenerMgr.lua](../../assets/lua/luajit64-decompile/manager/EventListenerMgr.lua)、[LanguageMgr.lua](../../assets/lua/luajit64-decompile/manager/LanguageMgr.lua)、[UIUtil.lua](../../assets/lua/luajit64-decompile/util/UIUtil.lua)
  * [RedDotSystem.lua](../../assets/lua/luajit64-decompile/reddot/RedDotSystem.lua)、[RedDotNode.lua](../../assets/lua/luajit64-decompile/reddot/RedDotNode.lua)
* 相关文档：
  * [story.md](story.md)、[network.md](network.md)、[Lua.md](../assets/Lua.md)
