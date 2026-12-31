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
            set
            {
                if (m_spacing == value) return;
                m_spacing = value;
                if (graphic != null) graphic.SetVerticesDirty();
            }
        }

        // RVA: 0x1EE5D18
        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive()) return;

            List<UIVertex> verts = new List<UIVertex>();
            vh.GetUIVertexStream(verts);
            ModifyVertices(verts);
            vh.Clear();
            vh.AddUIVertexTriangleStream(verts);
        }

        // RVA: 0x1EE5DE8
        public void ModifyVertices(List<UIVertex> verts)
        {
            if (!IsActive()) return;
            Text text = GetComponent<Text>();
            string content = text.text;
            var lines = text.cachedTextGenerator.lines;
            for (int line = lines.Count - 1; line > 0; --line)
            {
                content = content.Insert(lines[line].startCharIdx, "\n");
                content = content.Remove(lines[line].startCharIdx - 1, 1);
            }
            if (text == null)
            {
                Debug.LogError("UITextLetterSpacing: Missing Text component");
                return;
            }

            float step = m_spacing * text.fontSize / 100f;
            float alignment = 0f;
            switch (text.alignment)
            {
                case TextAnchor.UpperCenter:
                case TextAnchor.MiddleCenter:
                case TextAnchor.LowerCenter:
                    alignment = 0.5f;
                    break;
                case TextAnchor.UpperRight:
                case TextAnchor.MiddleRight:
                case TextAnchor.LowerRight:
                    alignment = 1f;
                    break;
            }
            int index = 0;
            foreach (string line in content.Split('\n'))
            {
                float offset = alignment * (step * (line.Length - 1));
                for (int i = 0; i < line.Length; i++, index++)
                {
                    int start = index * 6;
                    if (start + 5 >= verts.Count) return;
                    Vector3 delta = Vector3.right * (step * i - offset);
                    for (int j = start; j < start + 6; j++)
                    {
                        UIVertex vertex = verts[j];
                        vertex.position += delta;
                        verts[j] = vertex;
                    }
                }
                index++;
            }
        }
    }
}
