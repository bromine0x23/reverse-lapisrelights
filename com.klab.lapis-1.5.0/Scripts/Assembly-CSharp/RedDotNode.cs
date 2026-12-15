// =============================================================================
//  Lapis Re:Lights 1.5.0 - Assembly-CSharp.dll
//  RedDotNode
//  来源：dump_model.json + IDA ARM64（33 个 RVA）
// =============================================================================

using System;
using System.Collections.Generic;

public class RedDotNode
{
    private Dictionary<RangeString, RedDotNode> m_Children;     // 0x30
    private Action<RedDotNode> m_ChangeCallback;                // 0x38
    private Action m_ChangeViewStateCallback;                   // 0x40

    public string Name
    {
        // RVA: 0x1B6E3D4
        get;
        // RVA: 0x1B6E3DC
        private set;
    }

    public int Value
    {
        // RVA: 0x1B6E3E4
        get;
        // RVA: 0x1B6E3EC
        private set;
    }

    public RedDotNode Parent
    {
        // RVA: 0x1B6E3F4
        get;
        // RVA: 0x1B6E3FC
        private set;
    }

    public bool IsLock
    {
        // RVA: 0x1B6E404
        get;
        // RVA: 0x1B6E40C
        set;
    }

    public bool IsWaitRefresh
    {
        // RVA: 0x1B6E418
        get;
        // RVA: 0x1B6E420
        set;
    }

    public bool IsViewed
    {
        // RVA: 0x1B6E42C
        get;
        // RVA: 0x1B6E434
        set;
    }

    public bool IsEnable
    {
        // RVA: 0x1B6E440
        get;
        // RVA: 0x1B6E448
        set;
    }

    public Dictionary<RangeString, RedDotNode>.ValueCollection Children
    {
        // RVA: 0x1B6E454
        get { return m_Children?.Values; }
    }

    // RVA: 0x1B6E4AC
    public RedDotNode(string name)
    {
        Name = name;
        Value = 0;
    }

    // RVA: 0x1B6E4DC
    public RedDotNode(string name, RedDotNode parent)
    {
        Name = name;
        Value = 0;
        Parent = parent;
    }

    // RVA: 0x1B6E51C
    public RedDotNode GetOrAddChild(RangeString key)
    {
        return GetChild(key) ?? AddChild(key);
    }

    // RVA: 0x1B6E56C
    private RedDotNode GetChild(RangeString key)
    {
        if (m_Children != null)
        {
            RedDotNode node;
            if (m_Children.TryGetValue(key, out node))
            {
                return node;
            }
        }
        return null;
    }

    // RVA: 0x1B6E5F8
    private RedDotNode AddChild(RangeString key)
    {
        if (m_Children != null && m_Children.ContainsKey(key))
        {
            throw new Exception("Failed to add child node, duplicate addition is not allowed");
        }
        if (m_Children == null)
        {
            m_Children = new Dictionary<RangeString, RedDotNode>();
        }
        RedDotNode node = new RedDotNode(key.ToString(), this);
        m_Children.Add(key, node);
        return node;
    }

    // RVA: 0x1B6E754
    public bool RemoveChild(RangeString key)
    {
        if (m_Children == null || m_Children.Count == 0)
        {
            return false;
        }
        if (GetChild(key) == null)
        {
            return false;
        }
        m_Children.Remove(key);
        ChangeValue();
        return true;
    }

    // RVA: 0x1B6E988
    public void RemoveAllChild()
    {
        if (m_Children != null && m_Children.Count != 0)
        {
            m_Children.Clear();
            ChangeValue();
        }
    }

    // RVA: 0x1B6EA10
    public void AddListener(Action<RedDotNode> callback)
    {
        if (callback != null)
        {
            m_ChangeCallback = (Action<RedDotNode>)Delegate.Combine(m_ChangeCallback, callback);
        }
    }

    // RVA: 0x1B6EA94
    public void RemoveListener(Action<RedDotNode> callback)
    {
        if (callback != null)
        {
            m_ChangeCallback = (Action<RedDotNode>)Delegate.Remove(m_ChangeCallback, callback);
        }
    }

    // RVA: 0x1B6EB18
    public void AddViewListener(Action callback)
    {
        if (callback != null && m_ChangeViewStateCallback == null)
        {
            m_ChangeViewStateCallback = callback;
        }
    }

    // RVA: 0x1B6EB30
    public void RemoveAllListener()
    {
        m_ChangeCallback = null;
        m_ChangeViewStateCallback = null;
    }

    // RVA: 0x1B6EB38
    public void ChangeValue(int newValue)
    {
        InternalChangeValue(newValue);
    }

    // RVA: 0x1B6E818
    public void ChangeValue()
    {
        int total = 0;
        int active = 0;
        if (m_Children != null && m_Children.Count != 0)
        {
            foreach (RedDotNode child in m_Children.Values)
            {
                total += child.Value;
                if (!child.IsLock && !child.IsViewed)
                {
                    active += child.Value;
                }
            }
        }
        if (total > Value && m_ChangeViewStateCallback != null)
        {
            m_ChangeViewStateCallback();
        }
        InternalChangeValue(active);
    }

    // RVA: 0x1B6EB3C
    private void InternalChangeValue(int newValue)
    {
        if (Value == newValue)
        {
            return;
        }
        Value = newValue;
        if (m_ChangeCallback != null)
        {
            m_ChangeCallback(this);
        }
        if (Parent != null && Parent.Name != "Root")
        {
            Parent.ChangeValue();
        }
    }

    // RVA: 0x1B6EBF4
    public void ChangeLockState(bool isLock)
    {
        if (IsLock == isLock)
        {
            return;
        }
        IsLock = isLock;
        if (m_ChangeCallback != null)
        {
            m_ChangeCallback(this);
        }
        if (Parent != null && Parent.Name != "Root")
        {
            Parent.ChangeValue();
        }
    }

    // RVA: 0x1B6ECB8
    public void ChangeRefreshState(bool isWaitRefresh)
    {
        if (IsWaitRefresh == isWaitRefresh)
        {
            return;
        }
        IsWaitRefresh = isWaitRefresh;
        if (m_ChangeCallback != null)
        {
            m_ChangeCallback(this);
        }
    }

    // RVA: 0x1B6ED48
    public void ChangeViewState(bool isViewed)
    {
        if (IsViewed == isViewed)
        {
            return;
        }
        IsViewed = isViewed;
        if (m_ChangeCallback != null)
        {
            m_ChangeCallback(this);
        }
        if (Parent != null && Parent.Name != "Root")
        {
            Parent.ChangeValue();
        }
    }

    // RVA: 0x1B6EE0C
    public void Clear()
    {
        if (m_Children != null)
        {
            m_Children.Clear();
        }
        m_ChangeCallback = null;
        m_ChangeViewStateCallback = null;
    }
}
