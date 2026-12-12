// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.BaseGroupType（Wwise 组类型基类）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

namespace AK.Wwise
{
    [Serializable]
    public abstract class BaseGroupType : BaseType
    {
        [SerializeField] private int groupIdInternal;        // 0x20
        [SerializeField] private byte[] groupGuidInternal;   // 0x28

        // RVA: 0x1629734
        public WwiseObjectReference GroupWwiseObjectReference
        {
            get
            {
                WwiseGroupValueObjectReference reference =
                    ObjectReference as WwiseGroupValueObjectReference;   // 0x1629770

                // 汇编以 UnityEngine.Object.op_Implicit 判空（0x16297E0）。
                if (reference)
                {
                    return reference.GroupObjectReference;   // 0x1629800（虚表 slot 6）
                }

                return null;
            }
        }

        public abstract WwiseObjectType WwiseObjectGroupType { get; }

        // RVA: 0x1629818
        public uint GroupId
        {
            get
            {
                WwiseObjectReference group = GroupWwiseObjectReference;
                return group ? group.Id : 0;   // 0x1629898（读取 +0x20）
            }
        }

        // RVA: 0x16298B4
        public override bool IsValid()
        {
            return base.IsValid() && GroupWwiseObjectReference != null;   // 0x1629938
        }

        [Obsolete]
        // RVA: 0x16299D0
        public int groupID
        {
            get { return (int)GroupId; }
        }

        [Obsolete]
        // RVA: 0x16299D4
        public byte[] groupGuid
        {
            get
            {
                // 汇编调用 ObjectReference（slot 4）而非 GroupWwiseObjectReference，
                // 即返回“值引用”的 GUID；按反汇编如实还原。
                WwiseObjectReference reference = ObjectReference;   // 0x1629A18
                return reference ? reference.Guid.ToByteArray() : null;
            }
        }

        // RVA: 0x1629A94
        protected BaseGroupType()
        {
        }
    }
}
