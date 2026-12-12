// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ObjectTranslator 嵌套类型（DelayGC / CompareObject）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace LuaInterface
{
    public partial class ObjectTranslator
    {
        private class DelayGC
        {
            public int id;       // 0x10
            public Object obj;   // 0x18
            public float time;   // 0x20

            // RVA: 0x1F6E670
            public DelayGC(int id, Object obj, float time)
            {
                this.id = id;
                this.obj = obj;
                this.time = time;
            }
        }

        private class CompareObject : IEqualityComparer<object>
        {
            // RVA: 0x1F6EBDC (Slot: 4)
            public bool Equals(object x, object y)
            {
                return x == y;   // 0x1F6EBE0（引用比较）
            }

            // RVA: 0x1F6EBE8 (Slot: 5)
            public int GetHashCode(object obj)
            {
                return RuntimeHelpers.GetHashCode(obj);   // 0x1F6EBF0
            }

            // RVA: 0x1F6E094
            public CompareObject()
            {
            }
        }
    }
}
