using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class GradationVerticesInfo
    {
        public float VertexUnitRangeMinX; // 0x10
        public float VertexUnitRangeMaxX; // 0x14
        public float VertexUnitRangeMinY; // 0x18
        public float VertexUnitRangeMaxY; // 0x1C
        public float VertexUVRangeMinX;   // 0x20
        public float VertexUVRangeMaxX;   // 0x24
        public float VertexUVRangeMinY;   // 0x28
        public float VertexUVRangeMaxY;   // 0x2C
        public float PolySizeX;           // 0x30
        public float PolySizeY;           // 0x34
        public Vector2[] position;        // 0x38
        public Vector2[] uv;              // 0x40

        // RVA: 0x1E1AFDC
        public void Clear()
        {
            VertexUnitRangeMinX = 0f;
            VertexUnitRangeMaxX = 0f;
            VertexUnitRangeMinY = 0f;
            VertexUnitRangeMaxY = 0f;
            VertexUVRangeMinX = 0f;
            VertexUVRangeMaxX = 0f;
            VertexUVRangeMinY = 0f;
            VertexUVRangeMaxY = 0f;
            PolySizeX = 0f;
            PolySizeY = 0f;
        }

        // RVA: 0x1E1AFF0
        public void CalculateInfo(List<UIVertex> vertexUnit)
        {
            if (vertexUnit == null || vertexUnit.Count == 0) return;

            VertexUnitRangeMinX = float.MaxValue;
            VertexUnitRangeMaxX = float.MinValue;
            VertexUnitRangeMinY = float.MaxValue;
            VertexUnitRangeMaxY = float.MinValue;
            VertexUVRangeMinX = float.MaxValue;
            VertexUVRangeMaxX = float.MinValue;
            VertexUVRangeMinY = float.MaxValue;
            VertexUVRangeMaxY = float.MinValue;

            foreach (var vertex in vertexUnit)
            {
                VertexUnitRangeMinX = Mathf.Min(VertexUnitRangeMinX, vertex.position.x);
                VertexUnitRangeMaxX = Mathf.Max(VertexUnitRangeMaxX, vertex.position.x);
                VertexUnitRangeMinY = Mathf.Min(VertexUnitRangeMinY, vertex.position.y);
                VertexUnitRangeMaxY = Mathf.Max(VertexUnitRangeMaxY, vertex.position.y);
                VertexUVRangeMinX = Mathf.Min(VertexUVRangeMinX, vertex.uv0.x);
                VertexUVRangeMaxX = Mathf.Max(VertexUVRangeMaxX, vertex.uv0.x);
                VertexUVRangeMinY = Mathf.Min(VertexUVRangeMinY, vertex.uv0.y);
                VertexUVRangeMaxY = Mathf.Max(VertexUVRangeMaxY, vertex.uv0.y);
            }

            if (position == null) position = new Vector2[4];
            if (uv == null) uv = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                int index = i == 3 ? 4 : i;
                if (index >= vertexUnit.Count) break;
                position[i] = vertexUnit[index].position;
                uv[i] = vertexUnit[index].uv0;
            }

            PolySizeX = VertexUnitRangeMaxX - VertexUnitRangeMinX;
            PolySizeY = VertexUnitRangeMaxY - VertexUnitRangeMinY;
        }

        // RVA: 0x1E1B530
        public GradationVerticesInfo()
        {
            position = new Vector2[4];
            uv = new Vector2[4];
        }
    }

    public class GradationQuadData
    {
        public float MinX;              // 0x10
        public float MaxX;              // 0x14
        public float MinY;              // 0x18
        public float MaxY;              // 0x1C
        public Vector2 LeftTopUV;       // 0x20
        public Vector2 RightTopUV;      // 0x28
        public Vector2 LeftBottomUV;    // 0x30
        public Vector2 RightBottomUV;   // 0x38
        public float CalculateUV;       // 0x40
        public float Percentage;        // 0x44
        public float BeforeCalculateUV; // 0x48
        public float BeforePercentage;  // 0x4C

        // RVA: 0x1E1B6D8
        public GradationQuadData() { }
    }
}
