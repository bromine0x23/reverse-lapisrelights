// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkDragDropTriggerHandler（可拖拽 Wwise 触发器基类，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  说明：仅转发 AkTriggerHandler 的 Awake/Start/OnDestroy，并新增抽象 WwiseType。
// =============================================================================

using System;
using UnityEngine;

[ExecuteInEditMode]
public abstract class AkDragDropTriggerHandler : AkTriggerHandler
{
    protected abstract AK.Wwise.BaseType WwiseType { get; }

    // RVA: 0x1FD2A50
    protected override void Awake()
    {
        base.Awake();
    }

    // RVA: 0x1FD2A58
    protected override void Start()
    {
        base.Start();
    }

    // RVA: 0x1FD2A60
    protected override void OnDestroy()
    {
        base.OnDestroy();
    }

    // RVA: 0x1FD2A68
    protected AkDragDropTriggerHandler()
    {
    }
}
