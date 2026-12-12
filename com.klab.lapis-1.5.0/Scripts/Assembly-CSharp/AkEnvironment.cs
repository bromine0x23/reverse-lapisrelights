// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEnvironment（Wwise 环境区域，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：12 个成员 + 两个嵌套比较器。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Wwise/AkEnvironment")]
[RequireComponent(typeof(Collider))]
[ExecuteInEditMode]
public class AkEnvironment : MonoBehaviour
{
    public const int MAX_NB_ENVIRONMENTS = 4;

    public static AkEnvironment_CompareByPriority s_compareByPriority;                     // 0x0
    public static AkEnvironment_CompareBySelectionAlgorithm s_compareBySelectionAlgorithm; // 0x8

    public bool excludeOthers;          // 0x18
    public bool isDefault;              // 0x19
    public AK.Wwise.AuxBus data;        // 0x20
    public Collider Collider { get; private set; }   // 0x28（<Collider>k__BackingField）
    public int priority;                // 0x30
    [HideInInspector][SerializeField] private int auxBusIdInternal;      // 0x34
    [HideInInspector][SerializeField] private byte[] valueGuidInternal;  // 0x38

    // RVA: 0x1FD4CC4
    // get_Collider / set_Collider 由自动属性生成（0x1FD4CC4 / 0x1FD4CCC）。

    // RVA: 0x1FD4CD4
    public void Awake()
    {
        Collider = GetComponent<Collider>();   // 0x1FD4D1C
    }

    // RVA: 0x1FD4D2C
    [Obsolete]
    public int m_auxBusID
    {
        get
        {
            if (data == null)                  // 0x1FD4D30
            {
                return 0;
            }

            return (int)data.Id;               // 0x1FD4D38
        }
    }

    // RVA: 0x1FD4D40
    [Obsolete]
    public byte[] valueGuid
    {
        get
        {
            if (data == null)                  // 0x1FD4D80
            {
                return null;
            }

            WwiseObjectReference reference = data.ObjectReference;   // 0x1FD4D8C
            if (reference)                     // 0x1FD4DC0
            {
                return reference.Guid.ToByteArray();   // 0x1FD4DEC
            }

            return null;
        }
    }

    // RVA: 0x1FD4E04
    [Obsolete]
    public uint GetAuxBusID()
    {
        return data.Id;                        // 0x1FD4E10
    }

    // RVA: 0x1FD4E20
    [Obsolete]
    public Collider GetCollider()
    {
        return Collider;                       // 0x1FD4E24
    }

    // RVA: 0x1FD4E28
    public AkEnvironment()
    {
        data = new AK.Wwise.AuxBus();          // 0x1FD4E78
    }

    // RVA: 0x1FD4E90
    static AkEnvironment()
    {
        s_compareByPriority = new AkEnvironment_CompareByPriority();                      // 0x1FD4EEC
        s_compareBySelectionAlgorithm = new AkEnvironment_CompareBySelectionAlgorithm();   // 0x1FD4F14
    }

    // -------------------------------------------------------------------------
    //  嵌套：按优先级比较
    // -------------------------------------------------------------------------
    public class AkEnvironment_CompareByPriority : IComparer<AkEnvironment>
    {
        // RVA: 0x1FD4F34
        public virtual int Compare(AkEnvironment a, AkEnvironment b)
        {
            int result = a.priority.CompareTo(b.priority);   // 0x1FD4F84（a/b 为空时 NRE）
            if (result == 0)                                 // 0x1FD4F88
            {
                result = a != b ? 1 : 0;                     // 0x1FD4FB8
            }

            return result;
        }

        // RVA: 0x1FD4F24
        public AkEnvironment_CompareByPriority()
        {
        }
    }

    // -------------------------------------------------------------------------
    //  嵌套：选中算法（isDefault / excludeOthers 优先）
    // -------------------------------------------------------------------------
    public class AkEnvironment_CompareBySelectionAlgorithm : AkEnvironment_CompareByPriority
    {
        // RVA: 0x1FD4FD4
        public override int Compare(AkEnvironment a, AkEnvironment b)
        {
            if (a.isDefault)                 // 0x1FD4FE4
            {
                if (b.isDefault)             // 0x1FD4FE8
                {
                    return base.Compare(a, b);   // 0x1FD4FF8
                }

                return 1;                    // 0x1FD5020
            }

            if (b.isDefault)                 // 0x1FD4FFC
            {
                return -1;                   // 0x1FD5000
            }

            if (a.excludeOthers)             // 0x1FD5008
            {
                if (b.excludeOthers)         // 0x1FD500C
                {
                    return base.Compare(a, b);   // 0x1FD4FF4
                }

                return -1;                   // 0x1FD5018
            }

            if (b.excludeOthers)             // 0x1FD501C
            {
                return 1;                    // 0x1FD5020
            }

            return base.Compare(a, b);
        }

        // RVA: 0x1FD4F2C
        public AkEnvironment_CompareBySelectionAlgorithm()
        {
        }
    }
}
