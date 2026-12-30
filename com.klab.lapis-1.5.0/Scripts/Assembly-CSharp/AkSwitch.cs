// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSwitch（Wwise Switch 触发器组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

[AddComponentMenu("Wwise/AkSwitch")]
public class AkSwitch : AkDragDropTriggerHandler
{
    public AK.Wwise.Switch data;                   // 0x30
    [SerializeField] private int valueIdInternal;  // 0x38
    [SerializeField] private int groupIdInternal;  // 0x3C
    [SerializeField] private byte[] valueGuidInternal;   // 0x40
    [SerializeField] private byte[] groupGuidInternal;   // 0x48

    // RVA: 0x1CB8280
    protected override AK.Wwise.BaseType WwiseType
    {
        get { return data; }
    }

    // RVA: 0x1CB8288
    public override void HandleEvent(GameObject in_gameObject)
    {
        // useOtherObject 为真且传入了对象时使用参数，否则回退到本组件所在 GameObject。
        if (!useOtherObject || in_gameObject == null)   // 0x1CB82CC / 0x1CB8300
        {
            in_gameObject = gameObject;                 // 0x1CB830C
        }

        data.SetValue(in_gameObject);   // 0x1CB8330
    }

    [Obsolete]
    // RVA: 0x1CB8338
    public int valueID
    {
        get
        {
            if (data == null)   // 0x1CB833C
            {
                return 0;
            }

            return (int)data.Id;   // 0x1CB8344
        }
    }

    [Obsolete]
    // RVA: 0x1CB834C
    public int groupID
    {
        get
        {
            if (data == null)   // 0x1CB8350
            {
                return 0;
            }

            return (int)data.GroupId;   // 0x1CB8358
        }
    }

    [Obsolete]
    // RVA: 0x1CB8360
    public byte[] valueGuid
    {
        get
        {
            if (data == null)   // 0x1CB83A0
            {
                return null;
            }

            return data.ObjectReference.Guid.ToByteArray();   // 0x1CB840C
        }
    }

    [Obsolete]
    // RVA: 0x1CB8424
    public byte[] groupGuid
    {
        get
        {
            if (data == null)   // 0x1CB8464
            {
                return null;
            }

            return data.GroupWwiseObjectReference.Guid.ToByteArray();   // 0x1CB84CC
        }
    }

    // RVA: 0x1CB84E4
    public AkSwitch()
    {
        data = new AK.Wwise.Switch();
    }
}
