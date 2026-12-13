using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class RoundOutline : Outline
    {
        // RVA: 0x1C1B1DC
        protected override void CreateOutlineVertices()
        {
            List<UIVertex> stream = cachedVerticesStream;
            int vertexCount = stream.Count;
            if (drawCount < 1) return;

            float angleStep = (float)System.Math.PI * 2f / drawCount;
            int start = 0;
            for (int i = 0; i < drawCount; i++)
            {
                float angle = angleStep * i;
                var color = effectColor;
                float x = effectDistance.x * Mathf.Cos(angle);
                float y = effectDistance.y * Mathf.Sin(angle);
                int end = start + vertexCount;
                ApplyShadowZeroAlloc(stream, color, start, end, x, y);
                start = end;
            }
        }

        // RVA: 0x1C1B374
        public RoundOutline() { }
    }
}
