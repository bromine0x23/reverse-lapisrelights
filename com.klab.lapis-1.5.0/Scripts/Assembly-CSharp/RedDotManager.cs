// =============================================================================
//  Lapis Re:Lights 1.5.0 - Assembly-CSharp.dll
//  RedDotManager
//  来源：dump_model.json + IDA ARM64（16 个 RVA）
// =============================================================================

using System;
using System.Collections.Generic;
using System.Text;

public class RedDotManager
{
    private static RedDotManager m_Instance;                                 // 0x0
    private static Dictionary<string, RedDotNode> m_AllNodes;                // 0x18

    public static RedDotManager Instance
    {
        // RVA: 0x1540208
        get
        {
            if (m_Instance == null)
            {
                m_Instance = new RedDotManager();
            }
            return m_Instance;
        }
    }

    public static RedDotNode Root
    {
        // RVA: 0x15403C0
        get;
        // RVA: 0x1540410
        private set;
    }

    public static char SplitChar;                                             // 0x10

    public static StringBuilder CachedSb
    {
        // RVA: 0x1540464
        get;
        // RVA: 0x15404B4
        private set;
    }

    // RVA: 0x1540284
    public RedDotManager()
    {
        Root = new RedDotNode("Root");
        SplitChar = '/';
        m_AllNodes = new Dictionary<string, RedDotNode>();
        CachedSb = new StringBuilder();
    }

    // RVA: 0x1540508
    public static RedDotNode GetOrAddNode(string path)
    {
        return GetTreeNode(path);
    }

    // RVA: 0x15407FC
    public static RedDotNode AddListener(string path, Action<RedDotNode> callback)
    {
        if (callback == null)
        {
            return null;
        }
        RedDotNode node = GetTreeNode(path);
        node.AddListener(callback);
        return node;
    }

    // RVA: 0x1540844
    public static void RemoveAllListener(string path)
    {
        GetTreeNode(path).RemoveAllListener();
    }

    // RVA: 0x154050C
    private static RedDotNode GetTreeNode(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            throw new Exception("The path is illegal and cannot be empty");
        }
        RedDotNode node = Root;
        RedDotNode existing;
        if (m_AllNodes.TryGetValue(path, out existing))
        {
            return existing;
        }
        int last = path.Length - 1;
        int segmentStart = 0;
        for (int i = 0; i < path.Length; i++)
        {
            if (path[i] == SplitChar)
            {
                if (i == last)
                {
                    throw new Exception("路径不合法，不能以路径分隔符结尾：" + path);
                }
                if (i <= segmentStart)
                {
                    throw new Exception("路径不合法，不能存在连续的路径分隔符或以路径分隔符开头：" + path);
                }
                node = node.GetOrAddChild(new RangeString(path, segmentStart, i - 1));
                segmentStart = i + 1;
            }
        }
        node = node.GetOrAddChild(new RangeString(path, segmentStart, last));
        m_AllNodes.Add(path, node);
        return node;
    }

    // RVA: 0x1540864
    public static void ChangeValue(string path, int newValue)
    {
        RedDotNode node = GetTreeNode(path);
        if (node != null)
        {
            node.ChangeValue(Math.Max(0, newValue));
        }
    }

    // RVA: 0x154090C
    public static void ModifyValue(string path, int modifyValue)
    {
        RedDotNode node = GetTreeNode(path);
        if (node != null)
        {
            node.ChangeValue(Math.Max(0, node.Value + modifyValue));
        }
    }

    // RVA: 0x15409B8
    public static void ChangeNodeLockState(string path, bool isLock)
    {
        RedDotNode node = GetTreeNode(path);
        node.ChangeLockState(isLock);
    }

    // RVA: 0x15409E8
    public static void ChangeNodeViewState(string path, bool isView)
    {
        RedDotNode node = GetTreeNode(path);
        node.ChangeViewState(isView);
    }

    // RVA: 0x1540A18
    public static void RemoveTreeNode(string path)
    {
        if (m_AllNodes.ContainsKey(path))
        {
            RedDotNode node = GetTreeNode(path);
            m_AllNodes.Remove(path);
            RedDotNode parent = node.Parent;
            if (parent != null)
            {
                parent.RemoveChild(new RangeString(node.Name, 0, node.Name.Length - 1));
            }
        }
    }

    // RVA: 0x1540B28
    public static void Clear()
    {
        if (m_Instance == null)
        {
            return;
        }
        foreach (RedDotNode node in m_AllNodes.Values)
        {
            if (node != null)
            {
                node.Clear();
            }
        }
        m_AllNodes.Clear();
        CachedSb.Clear();
        m_Instance = null;
    }
}
