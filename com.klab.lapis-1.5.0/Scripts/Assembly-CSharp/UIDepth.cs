// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDepth（UI/渲染排序深度，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class UIDepth : MonoBehaviour
{
    public int order;    // 0x18
    public bool isUI;    // 0x1C

    // RVA: 0x19D0C9C
    private void Start()
    {
        if (isUI)   // 0x19D0CD4
        {
            Canvas canvas = GetComponent<Canvas>();   // 0x19D0CEC
            if (canvas == null)                       // 0x19D0D24
            {
                canvas = gameObject.AddComponent<Canvas>();   // 0x19D0D48
            }

            canvas.overrideSorting = true;   // 0x19D0D60
            canvas.sortingOrder = order;     // 0x19D0D7C
        }
        else
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();   // 0x19D0D90
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].sortingOrder = order;   // 0x19D0DC8
            }
        }
    }

    // RVA: 0x19D0DFC
    public UIDepth()
    {
        order = 1;   // 0x19D0E04
    }
}
