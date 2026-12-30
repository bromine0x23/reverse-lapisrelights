// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Parallel.View.Graphic.FullOutline
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Parallel.View.Graphic
{
    public class FullOutline : Shadow
    {
        [UnityEngine.SerializeField] private int drawCost;              // 0x3C
        private List<UIVertex> verts;      // 0x40

        // RVA: 0x19B64DC
        protected FullOutline()
        {
            drawCost = 8;
            verts = new List<UIVertex>();
        }

        // RVA: 0x19B6554
        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh == null) return;

            if (verts == null) verts = new List<UIVertex>();
            verts.Clear();
            vh.GetUIVertexStream(verts);

            int count = verts.Count;
            if (count == 0) return;

            Vector2 distance = effectDistance;
            Color color = effectColor;

            vh.Clear();

            Vector2[] offsets =
            {
                new Vector2(-distance.x, 0f),
                new Vector2(distance.x, 0f),
                new Vector2(0f, -distance.y),
                new Vector2(0f, distance.y),
                new Vector2(-distance.x, -distance.y),
                new Vector2(-distance.x, distance.y),
                new Vector2(distance.x, -distance.y),
                new Vector2(distance.x, distance.y),
            };

            drawCost = offsets.Length;
            foreach (Vector2 offset in offsets)
            {
                List<UIVertex> copy = new List<UIVertex>(count);
                for (int i = 0; i < count; i++)
                {
                    UIVertex vertex = verts[i];
                    Vector3 position = vertex.position;
                    position.x += offset.x;
                    position.y += offset.y;
                    vertex.position = position;
                    vertex.color = color;
                    copy.Add(vertex);
                }
                vh.AddUIVertexTriangleStream(copy);
            }

            vh.AddUIVertexTriangleStream(verts);
        }
    }
}
