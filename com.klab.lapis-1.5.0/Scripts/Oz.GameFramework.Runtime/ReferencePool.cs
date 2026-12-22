// =============================================================================
//  Lapis Re:Lights 1.5.0 — Oz.GameFramework.Runtime.dll
//  Oz.GameFramework.Runtime.ReferencePool<K, V>
//  来源：Il2CppDumper 元数据 + 共享泛型实例反汇编
//  共享泛型 RVA（<object, object> 实例）：
//    ctor 0x1E425CC / Contains 0x1E42644 / Put 0x1E4266C
//    Get 0x1E4274C / Remove(K) 0x1E42830 / Remove(V) 0x1E428AC / Clear 0x1E42B98
//  IReferenceable<K> 接口槽 0–4：Index、RefCount、IncRef、DecRef、Dispose。
// =============================================================================

using System.Collections.Generic;

namespace Oz.GameFramework.Runtime
{
    /// <summary>键值引用池：按 key 保存单实例。</summary>
    public class ReferencePool<K, V> where V : class, IReferenceable<K>
    {
        private Dictionary<K, V> m_Objects;

        public ReferencePool()
        {
            m_Objects = new Dictionary<K, V>();
        }

        public bool Contains(K key)
        {
            return m_Objects.ContainsKey(key);
        }

        /// <summary>按引用对象的 Index 入池。</summary>
        public void Put(V value)
        {
            if (value == null)
            {
                return;
            }

            m_Objects.Add(value.Index, value);
        }

        public V Get(K key)
        {
            V value;
            if (!m_Objects.TryGetValue(key, out value)) return null;
            value.IncRef();
            return value;
        }

        public bool Remove(K key)
        {
            return m_Objects.TryGetValue(key, out V value) && Remove(value);
        }

        public bool Remove(V value)
        {
            if (value == null || value.RefCount < 1) return false;
            value.DecRef();
            if (value.RefCount != 0) return false;
            value.Dispose();
            m_Objects.Remove(value.Index);
            return true;
        }

        public void Clear()
        {
            foreach (V value in m_Objects.Values) value.Dispose();
            m_Objects.Clear();
        }
    }
}
