// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SerializableDictionary<K, V>（全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so（按泛型实例逐指令核对）
//  已还原：OnAfterDeserialize(0x1E4621C 等)、OnBeforeSerialize(0x1E462E8 等)、
//          ctor（空，仅调用 Dictionary<K,V> 构造）。
//  说明：keys/values 的实际字段偏移为 0x50/0x58（Dictionary 基类占 0x10–0x48）。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SerializableDictionary<K, V> : Dictionary<K, V>, ISerializationCallbackReceiver
{
    [SerializeField] private K[] keys;      // 0x50
    [SerializeField] private V[] values;    // 0x58

    // RVA: 0x1E4621C（<int,FaceState> 等实例）
    public void OnAfterDeserialize()
    {
        Clear();                            // 0x1E46244

        if (keys == null)                   // 0x1E4624C
        {
            keys = null;                    // 0x1E462C8
            values = null;
            return;
        }

        for (int i = 0; i < keys.Length; i++)   // 0x1E46254–0x1E462B8
        {
            Add(keys[i], values[i]);        // 0x1E462AC
        }

        keys = null;                        // 0x1E462C8（stp xzr, xzr）
        values = null;
    }

    // RVA: 0x1E462E8（<int,FaceState> 等实例）
    public void OnBeforeSerialize()
    {
        keys = new K[Count];                // 0x1E46350–0x1E4637C
        values = new V[Count];              // 0x1E46398–0x1E463C4

        int index = 0;                      // w21
        foreach (KeyValuePair<K, V> pair in this)   // 0x1E463E0–0x1E4645C
        {
            keys[index] = pair.Key;         // 0x1E46420
            values[index] = pair.Value;     // 0x1E46444
            index++;
        }
    }
}
