// =============================================================================
//  Lapis Re:Lights 1.5.0 — SerializablePolymorphicObject / Dictionary
//  来源：Cpp2IL 类型声明 + devx 反编译伪代码
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SerializablePolymorphicObject<PARENT, CHILD1, CHILD2> : ISerializationCallbackReceiver
    where PARENT : class
    where CHILD1 : class, PARENT
    where CHILD2 : class, PARENT
{
    protected PARENT m_Object;
    private CHILD1 m_Child1;
    private CHILD2 m_Child2;

    public PARENT Get()
    {
        return m_Object;
    }

    public void Set(PARENT v)
    {
        m_Object = v;
    }

    public void OnBeforeSerialize()
    {
        m_Child1 = m_Object is CHILD1 ? (CHILD1)m_Object : default(CHILD1);
        m_Child2 = m_Object is CHILD2 ? (CHILD2)m_Object : default(CHILD2);
    }

    public void OnAfterDeserialize()
    {
        if (m_Child1 != null)
        {
            m_Object = m_Child1;
        }
        else if (m_Child2 != null)
        {
            m_Object = m_Child2;
        }
    }
}

[Serializable]
public class SerializablePolymorphicDictionary<KEY, VALUE, CHILD1, CHILD2> : Dictionary<KEY, VALUE>, ISerializationCallbackReceiver
    where VALUE : class
    where CHILD1 : class, VALUE
    where CHILD2 : class, VALUE
{
    private List<KEY> m_Child1Keys = new List<KEY>();
    private List<CHILD1> m_Child1Values = new List<CHILD1>();
    private List<KEY> m_Child2Keys = new List<KEY>();
    private List<CHILD2> m_Child2Values = new List<CHILD2>();

    public void OnBeforeSerialize()
    {
        m_Child1Keys.Clear();
        m_Child1Values.Clear();
        m_Child2Keys.Clear();
        m_Child2Values.Clear();

        foreach (KeyValuePair<KEY, VALUE> pair in this)
        {
            if (pair.Value is CHILD1)
            {
                m_Child1Keys.Add(pair.Key);
                m_Child1Values.Add((CHILD1)pair.Value);
            }
            else if (pair.Value is CHILD2)
            {
                m_Child2Keys.Add(pair.Key);
                m_Child2Values.Add((CHILD2)pair.Value);
            }
        }
    }

    public void OnAfterDeserialize()
    {
        Clear();
        for (int i = 0; i < m_Child1Keys.Count && i < m_Child1Values.Count; i++)
        {
            this[m_Child1Keys[i]] = m_Child1Values[i];
        }
        for (int i = 0; i < m_Child2Keys.Count && i < m_Child2Values.Count; i++)
        {
            this[m_Child2Keys[i]] = m_Child2Values[i];
        }
    }
}
