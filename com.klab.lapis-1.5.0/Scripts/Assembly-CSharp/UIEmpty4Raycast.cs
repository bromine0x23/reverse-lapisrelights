// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIEmpty4Raycast（仅用于接收射线的空 UI 图形，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine.UI;

public class UIEmpty4Raycast : MaskableGraphic
{
    // RVA: 0x1720550
    protected UIEmpty4Raycast()
    {
        useLegacyMeshGeneration = false;
    }

    // RVA: 0x1720578 (Slot: 44)
    protected override void OnPopulateMesh(VertexHelper toFill)
    {
        toFill.Clear();   // 0x1720584
    }
}
