// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UnityEngine.UI.UITextLetterSpacing
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.UI
{
    public class UITextLetterSpacing : BaseMeshEffect
    {
        [UnityEngine.SerializeField] private float m_spacing; // 0x20

        // RVA: 0x1EE5C34
        protected UITextLetterSpacing() { }

        // RVA: 0x1EE5C3C / 0x1EE5C44
        public float spacing
        {
            get => m_spacing;
            set => m_spacing = value;
        }

        // RVA: 0x1EE5D18
        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh == null) return;

            List<UIVertex> verts = new List<UIVertex>();
            vh.GetUIVertexStream(verts);
            ModifyVertices(verts);
            vh.Clear();
            vh.AddUIVertexTriangleStream(verts);
        }

        // RVA: 0x1EE5DE8
        public void ModifyVertices(List<UIVertex> verts)
        {
            if (verts == null || verts.Count == 0) return;

            int index = 0;
            for (int i = 0; i + 5 < verts.Count; i += 6)
            {
                float offset = index * m_spacing;
                for (int j = 0; j < 6; j++)
                {
                    UIVertex vertex = verts[i + j];
                    Vector3 position = vertex.position;
                    position.x += offset;
                    vertex.position = position;
                    verts[i + j] = vertex;
                }
                index++;
            }
        }
    }
}
