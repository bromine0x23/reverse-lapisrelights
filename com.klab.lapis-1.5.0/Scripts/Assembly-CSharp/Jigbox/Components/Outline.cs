using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class Outline : Shadow
    {
        public enum QualityLevel
        {
            Low = 0,
            Middle = 1,
            High = 2,
            Excellent = 3,
            Custom = 4,
        }

        public static readonly int DrawCountLow;        // 0x0
        public static readonly int DrawCountMiddle;     // 0x4
        public static readonly int DrawCountHigh;       // 0x8
        public static readonly int DrawCountExcellent;  // 0xC
        protected static readonly float DrawStartAngle; // 0x10
        protected static readonly float DotAngle45;     // 0x14
        protected static List<UIVertex> cachedVerticesStream; // 0x18

        [UnityEngine.SerializeField] protected QualityLevel qualityLevel;            // 0x3C
        [UnityEngine.SerializeField] protected int drawCount = DrawCountLow;         // 0x40

        // RVA: 0x1C14F08
        protected virtual void CreateOutlineVertices()
        {
            List<UIVertex> stream = cachedVerticesStream;
            int vertexCount = stream.Count;
            if (drawCount < 1) return;

            float angleStep = (float)System.Math.PI * 2f / drawCount;
            int start = 0;
            for (int i = 0; i < drawCount; i++)
            {
                float angle = angleStep * i + DrawStartAngle;
                var direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle));
                float up = Mathf.Clamp(Vector3.Dot(direction, Vector3.up) / DotAngle45, -1f, 1f);
                float right = Mathf.Clamp(Vector3.Dot(direction, Vector3.right) / DotAngle45, -1f, 1f);
                int end = start + vertexCount;
                ApplyShadowZeroAlloc(stream, effectColor, start, end,
                    right * effectDistance.x, up * effectDistance.y);
                start = end;
            }
        }

        // RVA: 0x1C151A8
        public override void ModifyMesh(VertexHelper vertexHelper)
        {
            if (!IsActive()) return;

            List<UIVertex> stream = cachedVerticesStream;
            vertexHelper.GetUIVertexStream(stream);

            int capacity = (drawCount + 1) * stream.Count;
            if (stream.Capacity < capacity) stream.Capacity = capacity;

            CreateOutlineVertices();
            vertexHelper.Clear();
            vertexHelper.AddUIVertexTriangleStream(stream);
            stream.Clear();
        }

        // RVA: 0x1C15338
        public Outline() { }

        // RVA: 0x1C153B0
        static Outline()
        {
            DrawCountLow = 4;
            DrawCountMiddle = 8;
            DrawCountHigh = 16;
            DrawCountExcellent = 32;
            DrawStartAngle = (float)System.Math.PI / 4f;      // 0x3F490FDB
            DotAngle45 = 0.70710677f;            // 0x3F3504F3
            cachedVerticesStream = new List<UIVertex>();
        }
    }
}
