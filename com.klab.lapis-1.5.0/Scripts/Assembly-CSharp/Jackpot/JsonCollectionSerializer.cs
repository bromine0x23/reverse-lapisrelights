// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jackpot.JsonCollectionSerializer
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Jackpot
{
    [Serializable]
    public class JsonCollectionSerializer<T>
    {
        [SerializeField] private List<T> target;

        // RVA: 0x221BED0
        public List<T> ToList() => target;

        // RVA: 0x221BED8
        public JsonCollectionSerializer(List<T> target)
        {
            this.target = target;
        }
    }

    [Serializable]
    public class JsonCollectionSerializer<TKey, TValue> : ISerializationCallbackReceiver
    {
        [SerializeField]
        private List<TKey> keys;
        [SerializeField]
        private List<TValue> values;
        private Dictionary<TKey, TValue> target;

        public Dictionary<TKey, TValue> ToDictionary()
        {
            return target;
        }

        public JsonCollectionSerializer(Dictionary<TKey, TValue> target)
        {
            this.target = target;
        }

        public void OnBeforeSerialize()
        {
            keys = new List<TKey>(target.Keys);
            values = new List<TValue>(target.Values);
        }

        public void OnAfterDeserialize()
        {
            int num = Math.Min(keys.Count, values.Count);
            target = new Dictionary<TKey, TValue>(num);
            for (int i = 0; i < num; i++)
            {
                target.Add(keys[i], values[i]);
            }
        }
    }
}
