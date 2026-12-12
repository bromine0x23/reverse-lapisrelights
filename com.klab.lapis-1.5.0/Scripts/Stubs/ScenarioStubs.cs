// =============================================================================
//  Lapis Re:Lights 1.5.0 — Stubs
//  Scenario / Dialog / Timeline 依赖的最小桩（引用但尚未完整还原的类型）
//  签名取自 Il2CppDumper 元数据；成员仅覆盖已还原代码实际使用的部分。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using SeanLib.Core.Event;

/// <summary>桩：剧情事件接收者。</summary>
public interface IScenarioEvent
{
    void HandleEvent(object obj);
}

/// <summary>桩：模块管理器接口。</summary>
public interface IModuleManager
{
    T GetModule<T>() where T : Module;
    T InitModule<T>(T managerRef) where T : Module;
}
























