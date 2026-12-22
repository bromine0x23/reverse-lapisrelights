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
public class SerializablePolymorphicList<PARENT, CHILD1, CHILD2> : ISerializationCallbackReceiver, IEnumerable<PARENT>
    where PARENT : class
    where CHILD1 : class, PARENT
    where CHILD2 : class, PARENT
{
    [SerializeField]
    private List<PARENT> m_List;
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
        m_ListChild1 = new List<CHILD1>();
        m_ListChild2 = new List<CHILD2>();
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

    public bool Contains(PARENT item)
    {
        return m_List.Contains(item);
    }

    public int IndexOf(PARENT item)
    {
        return m_List.IndexOf(item);
    }

    public void Remove(PARENT item)
    {
        m_List.Remove(item);
    }

    public void RemoveAt(int index)
    {
        m_List.RemoveAt(index);
    }

    public void OnBeforeSerialize()
    {
        m_ListChild1.Clear();
        m_ListChild2.Clear();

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

    public void OnAfterDeserialize()
    {
        m_List.Clear();
        for (int i = 0; i < m_ListChild1.Count; i++)
        {
            m_List.Add(m_ListChild1[i]);
        }
        for (int i = 0; i < m_ListChild2.Count; i++)
        {
            m_List.Add(m_ListChild2[i]);
        }
    }

    public IEnumerator<PARENT> GetEnumerator()
    {
        return m_List.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return m_List.GetEnumerator();
    }
}
