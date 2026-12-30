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
    [System.NonSerialized] protected PARENT m_Object;
    [SerializeField] private CHILD1 m_Child1;
    [SerializeField] private CHILD2 m_Child2;

    public PARENT Get()
    {
        return m_Object;
    }

    public void Set(PARENT v)
    {
        m_Object = v;
    }

    // RVA: 0x1E4945C
    public void OnBeforeSerialize()
    {
        if (m_Object is CHILD1 first) m_Child1 = first;
        if (m_Object is CHILD2 second) m_Child2 = second;
    }

    // RVA: 0x1E493AC
    public void OnAfterDeserialize()
    {
        if (m_Child1 != null)
        {
            m_Object = m_Child1;
        }
        if (m_Child2 != null)
        {
            m_Object = m_Child2;
        }
    }
}

[Serializable]
public class SerializablePolymorphicObject<PARENT, CHILD1, CHILD2, CHILD3> : ISerializationCallbackReceiver
    where PARENT : class
    where CHILD1 : class, PARENT
    where CHILD2 : class, PARENT
    where CHILD3 : class, PARENT
{
    [System.NonSerialized] protected PARENT m_Object;
    [SerializeField] private CHILD1 m_Child1;
    [SerializeField] private CHILD2 m_Child2;
    [SerializeField] private CHILD3 m_Child3;

    // RVA: 0x1E495E4
    public PARENT Get() => m_Object;
    // RVA: 0x1E495EC
    public void Set(PARENT v) => m_Object = v;

    // RVA: 0x1E495F4
    public void OnAfterDeserialize()
    {
        if (m_Child1 != null) m_Object = m_Child1;
        if (m_Child2 != null) m_Object = m_Child2;
        if (m_Child3 != null) m_Object = m_Child3;
    }

    // RVA: 0x1E496DC
    public void OnBeforeSerialize()
    {
        if (m_Object is CHILD1 first) m_Child1 = first;
        if (m_Object is CHILD2 second) m_Child2 = second;
        if (m_Object is CHILD3 third) m_Child3 = third;
    }
}

[Serializable]
public class SerializablePolymorphicDictionary<KEY, VALUE, CHILD1, CHILD2> : Dictionary<KEY, VALUE>, ISerializationCallbackReceiver
    where VALUE : class
    where CHILD1 : class, VALUE
    where CHILD2 : class, VALUE
{
    [SerializeField] private List<KEY> m_Child1Keys;
    [SerializeField] private List<CHILD1> m_Child1Values;
    [SerializeField] private List<KEY> m_Child2Keys;
    [SerializeField] private List<CHILD2> m_Child2Values;

    // RVA: 0x1E47280
    public void OnBeforeSerialize()
    {
        m_Child1Keys = new List<KEY>();
        m_Child1Values = new List<CHILD1>();
        m_Child2Keys = new List<KEY>();
        m_Child2Values = new List<CHILD2>();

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

    // RVA: 0x1E4705C
    public void OnAfterDeserialize()
    {
        Clear();
        for (int i = 0; i < m_Child1Keys.Count; i++)
        {
            this[m_Child1Keys[i]] = m_Child1Values[i];
        }
        m_Child1Keys = null;
        m_Child1Values = null;
        for (int i = 0; i < m_Child2Keys.Count; i++)
        {
            this[m_Child2Keys[i]] = m_Child2Values[i];
        }
        m_Child2Keys = null;
        m_Child2Values = null;
    }
}

[Serializable]
public class SerializablePolymorphicDictionary<KEY, VALUE, CHILD1, CHILD2, CHILD3>
    : Dictionary<KEY, VALUE>, ISerializationCallbackReceiver
    where VALUE : class
    where CHILD1 : class, VALUE
    where CHILD2 : class, VALUE
    where CHILD3 : class, VALUE
{
    [SerializeField] private List<KEY> m_Child1Keys;
    [SerializeField] private List<CHILD1> m_Child1Values;
    [SerializeField] private List<KEY> m_Child2Keys;
    [SerializeField] private List<CHILD2> m_Child2Values;
    [SerializeField] private List<KEY> m_Child3Keys;
    [SerializeField] private List<CHILD3> m_Child3Values;

    // RVA: 0x1E47E30
    public void OnAfterDeserialize()
    {
        Clear();
        for (int i = 0; i < m_Child1Keys.Count; i++) this[m_Child1Keys[i]] = m_Child1Values[i];
        m_Child1Keys = null;
        m_Child1Values = null;
        for (int i = 0; i < m_Child2Keys.Count; i++) this[m_Child2Keys[i]] = m_Child2Values[i];
        m_Child2Keys = null;
        m_Child2Values = null;
        for (int i = 0; i < m_Child3Keys.Count; i++) this[m_Child3Keys[i]] = m_Child3Values[i];
        m_Child3Keys = null;
        m_Child3Values = null;
    }

    // RVA: 0x1E48138
    public void OnBeforeSerialize()
    {
        m_Child1Keys = new List<KEY>();
        m_Child1Values = new List<CHILD1>();
        m_Child2Keys = new List<KEY>();
        m_Child2Values = new List<CHILD2>();
        m_Child3Keys = new List<KEY>();
        m_Child3Values = new List<CHILD3>();
        foreach (var pair in this)
        {
            if (pair.Value is CHILD1 first)
            {
                m_Child1Keys.Add(pair.Key);
                m_Child1Values.Add(first);
            }
            else if (pair.Value is CHILD2 second)
            {
                m_Child2Keys.Add(pair.Key);
                m_Child2Values.Add(second);
            }
            else if (pair.Value is CHILD3 third)
            {
                m_Child3Keys.Add(pair.Key);
                m_Child3Values.Add(third);
            }
        }
    }
}
