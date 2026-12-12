// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.BaseType（Wwise 对象包装基类）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [FormerlySerializedAs] 未还原；序列化字段完整保留。
// =============================================================================

using System;
using UnityEngine;

namespace AK.Wwise
{
    [Serializable]
    public abstract class BaseType
    {
        [HideInInspector][SerializeField] private int idInternal;            // 0x10
        [HideInInspector][SerializeField] private byte[] valueGuidInternal;  // 0x18

        public abstract WwiseObjectReference ObjectReference { get; set; }
        public abstract WwiseObjectType WwiseObjectType { get; }

        // RVA: 0x1629A9C
        public virtual string Name
        {
            get
            {
                if (IsValid())                                  // 0x1629ADC
                {
                    return ObjectReference.DisplayName;         // 0x1629B08
                }

                return string.Empty;                            // 0x1629B20
            }
        }

        // RVA: 0x1629B30
        public uint Id
        {
            get
            {
                if (IsValid())                                  // 0x1629B48
                {
                    return ObjectReference.Id;                  // 0x1629B64
                }

                return 0;                                       // 0x1629B6C
            }
        }

        // RVA: 0x1629B80
        public static uint InvalidId
        {
            get { return 0; }
        }

        // RVA: 0x162994C
        public virtual bool IsValid()
        {
            return ObjectReference != null;                     // 0x16299CC
        }

        // RVA: 0x1629B88
        public bool Validate()
        {
            if (IsValid())                                      // 0x1629BCC
            {
                return true;
            }

            Debug.LogWarning(
                "Wwise ID has not been resolved. Consider picking a new "   // 0x1629C18
                + GetType().Name + ".");                            // 0x1629C4C

            return false;                                       // 0x1629C50
        }

        // RVA: 0x1629C64（空方法）
        protected void Verify(AKRESULT result)
        {
        }

        // RVA: 0x1629C68
        public override string ToString()
        {
            if (IsValid())                                      // 0x1629CA8
            {
                return ObjectReference.ObjectName;              // 0x1629CC4
            }

            return "Empty" + GetType().Name;                    // 0x1629D10
        }

        // RVA: 0x1629D18
        [Obsolete]
        public int ID
        {
            get { return (int)Id; }
        }

        // RVA: 0x1629D1C
        [Obsolete]
        public byte[] valueGuid
        {
            get
            {
                WwiseObjectReference reference = ObjectReference;   // 0x1629D68
                if (reference)                                      // 0x1629D9C
                {
                    return reference.Guid.ToByteArray();            // 0x1629DC4
                }

                return null;
            }
        }

        // RVA: 0x16293CC
        protected BaseType()
        {
        }
    }
}
