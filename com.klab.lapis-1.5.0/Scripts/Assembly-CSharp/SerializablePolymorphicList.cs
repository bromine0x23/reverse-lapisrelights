// =============================================================================
//  Lapis Re:Lights 1.5.0 — SerializablePolymorphicList<PARENT, CHILD1, CHILD2>
//  来源：Cpp2IL/类型声明 + devx 反编译伪代码（构造/OnAfterDeserialize）
//  说明：以 List<PARENT> 为主存储，序列化时按子类型拆分。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SerializablePolymorphicList<PARENT, CHILD1, CHILD2> : ISerializationCallbackReceiver
    where PARENT : class
    where CHILD1 : class, PARENT
    where CHILD2 : class, PARENT
{
    [System.NonSerialized] private List<PARENT> m_List;
    [SerializeField]
    private List<CHILD1> m_ListChild1;
    [SerializeField]
    private List<CHILD2> m_ListChild2;

    public int Count
    {
        get { return m_List.Count; }
    }

    public PARENT this[int index]
    {
        get { return m_List[index]; }
        set { m_List[index] = value; }
    }

    public SerializablePolymorphicList()
    {
        m_List = new List<PARENT>();
    }

    public void Add(PARENT item)
    {
        m_List.Add(item);
    }

    public void AddRange(IEnumerable<PARENT> items)
    {
        m_List.AddRange(items);
    }

    public void Clear()
    {
        m_List.Clear();
    }

    // RVA: 0x1E48C08
    public bool Remove(PARENT item)
    {
        return m_List.Remove(item);
    }

    // RVA: 0x1E488C8
    public void OnBeforeSerialize()
    {
        m_ListChild1 = new List<CHILD1>();
        m_ListChild2 = new List<CHILD2>();

        for (int i = 0; i < m_List.Count; i++)
        {
            PARENT item = m_List[i];
            if (item is CHILD1)
            {
                m_ListChild1.Add((CHILD1)item);
            }
            else if (item is CHILD2)
            {
                m_ListChild2.Add((CHILD2)item);
            }
        }
    }

    // RVA: 0x1E487F8
    public void OnAfterDeserialize()
    {
        m_List.Clear();
        m_List.AddRange(m_ListChild1.ToArray());
        m_List.AddRange(m_ListChild2.ToArray());
        m_ListChild1 = null;
        m_ListChild2 = null;
    }

}

[Serializable]
public class SerializablePolymorphicList<PARENT, CHILD1, CHILD2, CHILD3> : ISerializationCallbackReceiver
    where PARENT : class
    where CHILD1 : class, PARENT
    where CHILD2 : class, PARENT
    where CHILD3 : class, PARENT
{
    [System.NonSerialized] private List<PARENT> m_List = new List<PARENT>();
    [SerializeField] private List<CHILD1> m_ListChild1;
    [SerializeField] private List<CHILD2> m_ListChild2;
    [SerializeField] private List<CHILD3> m_ListChild3;

    // RVA: 0x1E48CD0
    public void OnAfterDeserialize()
    {
        m_List.Clear();
        m_List.AddRange(m_ListChild1.ToArray());
        m_List.AddRange(m_ListChild2.ToArray());
        m_List.AddRange(m_ListChild3.ToArray());
        m_ListChild1 = null;
        m_ListChild2 = null;
        m_ListChild3 = null;
    }

    // RVA: 0x1E48DE4
    public void OnBeforeSerialize()
    {
        m_ListChild1 = new List<CHILD1>();
        m_ListChild2 = new List<CHILD2>();
        m_ListChild3 = new List<CHILD3>();
        for (int i = 0; i < m_List.Count; i++)
        {
            if (m_List[i] is CHILD1 first) m_ListChild1.Add(first);
            else if (m_List[i] is CHILD2 second) m_ListChild2.Add(second);
            else if (m_List[i] is CHILD3 third) m_ListChild3.Add(third);
        }
    }

    // RVA: 0x1E4920C
    public void Add(PARENT item) => m_List.Add(item);
    // RVA: 0x1E49234
    public void AddRange(IEnumerable<PARENT> collection) => m_List.AddRange(collection);
    // RVA: 0x1E4925C
    public bool Remove(PARENT item) => m_List.Remove(item);
    // RVA: 0x1E49284
    public void Clear() => m_List.Clear();
    // RVA: 0x1E492AC
    public int Count => m_List.Count;
    // RVA: 0x1E492D4 / 0x1E492FC
    public PARENT this[int index] { get => m_List[index]; set => m_List[index] = value; }
}
