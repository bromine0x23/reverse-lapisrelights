// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkState（Wwise State 触发器组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

[AddComponentMenu("Wwise/AkState")]
public class AkState : AkDragDropTriggerHandler
{
    public AK.Wwise.State data;                    // 0x30
    [SerializeField] private int valueIdInternal;  // 0x38
    [SerializeField] private int groupIdInternal;  // 0x3C
    [SerializeField] private byte[] valueGuidInternal;   // 0x40
    [SerializeField] private byte[] groupGuidInternal;   // 0x48

    // RVA: 0x1CB5ED8
    protected override AK.Wwise.BaseType WwiseType
    {
        get { return data; }
    }

    // RVA: 0x1CB5EE0
    public override void HandleEvent(GameObject in_gameObject)
    {
        data.SetValue();   // 0x1CB5EEC
    }

    [Obsolete]
    // RVA: 0x1CB5EFC
    public int valueID
    {
        get
        {
            if (data == null)   // 0x1CB5F00
            {
                return 0;
            }

            return (int)data.Id;   // 0x1CB5F08
        }
    }

    [Obsolete]
    // RVA: 0x1CB5F10
    public int groupID
    {
        get
        {
            if (data == null)   // 0x1CB5F14
            {
                return 0;
            }

            return (int)data.GroupId;   // 0x1CB5F1C
        }
    }

    [Obsolete]
    // RVA: 0x1CB5F24
    public byte[] valueGuid
    {
        get
        {
            if (data == null)   // 0x1CB5F64
            {
                return null;
            }

            return data.ObjectReference.Guid.ToByteArray();   // 0x1CB5FD0
        }
    }

    [Obsolete]
    // RVA: 0x1CB5FE8
    public byte[] groupGuid
    {
        get
        {
            if (data == null)   // 0x1CB6028
            {
                return null;
            }

            return data.GroupWwiseObjectReference.Guid.ToByteArray();   // 0x1CB6090
        }
    }

    // RVA: 0x1CB60A8
    public AkState()
    {
        data = new AK.Wwise.State();
    }
}
