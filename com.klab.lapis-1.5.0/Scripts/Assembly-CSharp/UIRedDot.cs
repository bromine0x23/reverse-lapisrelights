// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIRedDot
//  红点 UI 节点：监听路径对应 RedDotNode 并根据状态显示/隐藏 Dot 子对象。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using UnityEngine;

public class UIRedDot : MonoBehaviour
{
    private RedDotNode m_Node;
    private GameObject m_DotObj;
    public string m_BranchPath;
    public bool IsEnable;
    [UnityEngine.SerializeField] private int m_Value;
    [UnityEngine.SerializeField] private bool m_Lock;

    // RVA: 0x17356D8
    private void Awake()
    {
        IsEnable = true;
        Transform transform = FindChildByName(this.transform, "Dot");
        if (transform != null)
        {
            m_DotObj = transform.gameObject;
        }
    }

    // RVA: 0x17358B8
    private void Start()
    {
        CreateRedDotNode();
    }

    // RVA: 0x1735790
    private static Transform FindChildByName(Transform parent, string targetName)
    {
        Transform transform = parent.Find(targetName);
        if (transform != null)
        {
            return transform;
        }
        for (int i = 0; i < parent.childCount; i++)
        {
            transform = FindChildByName(parent.GetChild(i), targetName);
            if (transform != null)
            {
                return transform;
            }
        }
        return transform;
    }

    // RVA: 0x17358BC
    private void CreateRedDotNode()
    {
        if (string.IsNullOrEmpty(m_BranchPath))
        {
            return;
        }
        m_Node = RedDotManager.AddListener(m_BranchPath, ChangeCallback);
        if (m_Node != null)
        {
            ChangeCallback(m_Node);
        }
    }

    // RVA: 0x173597C
    private void ChangeCallback(RedDotNode node)
    {
        if (node == null)
        {
            return;
        }
        if (m_DotObj != null)
        {
            if (!IsEnable || node.IsLock || node.IsWaitRefresh || node.IsViewed)
            {
                if (m_DotObj.activeSelf)
                {
                    m_DotObj.SetActive(false);
                }
            }
            else
            {
                bool active = node.Value > 0;
                if (m_DotObj.activeSelf != active)
                {
                    m_DotObj.SetActive(active);
                }
            }
            m_Value = node.Value;
            m_Lock = node.IsLock;
        }
    }

    // RVA: 0x1735A98
    public void InitNode(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return;
        }
        m_BranchPath = path;
        CreateRedDotNode();
    }

    // RVA: 0x1735ADC
    public void SetDotEnable(bool active)
    {
        IsEnable = active;
        if (m_Node != null)
        {
            ChangeCallback(m_Node);
        }
    }

    // RVA: 0x1735AF8
    public UIRedDot()
    {
    }
}
