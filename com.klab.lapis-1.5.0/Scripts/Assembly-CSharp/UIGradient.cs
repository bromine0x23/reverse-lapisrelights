// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIGradient
//  来源：dump_model.json + IDA ARM64（0x1720AC0）
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIGradient : UIBehaviour, IMeshModifier
{
    public Gradient Gradient;   // 0x18

    // RVA: 0x1720ABC
    public void ModifyMesh(Mesh mesh)
    {
    }

    // RVA: 0x1720AC0
    public void ModifyMesh(VertexHelper verts)
    {
        if (!isActiveAndEnabled) return;
        if (verts == null) return;

        UIVertex vertex = default(UIVertex);
        int count = verts.currentVertCount;

        float min = float.MaxValue;
        float max = float.MinValue;

        for (int i = 0; i < count; i++)
        {
            verts.PopulateUIVertex(ref vertex, i);
            min = Mathf.Min(min, vertex.position.x);
            max = Mathf.Max(max, vertex.position.x);
        }

        float range = max - min;
        for (int i = 0; i < count; i++)
        {
            verts.PopulateUIVertex(ref vertex, i);
            vertex.color = Gradient.Evaluate((vertex.position.x - min) / range);
            verts.SetUIVertex(vertex, i);
        }
    }

    // RVA: 0x1720C38
    public UIGradient() : base() { }
}
