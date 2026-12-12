// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIRayIgnore（忽略 UI 射线检测的透明图形，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class UIRayIgnore : MonoBehaviour, ICanvasRaycastFilter
{
    // RVA: 0x17350A4 (Slot: 4)
    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        return false;   // 0x17350A4
    }

    // RVA: 0x17350AC
    public UIRayIgnore()
    {
    }
}
