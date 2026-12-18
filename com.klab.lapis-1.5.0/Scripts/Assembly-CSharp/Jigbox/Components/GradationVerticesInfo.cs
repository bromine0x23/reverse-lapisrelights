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
            VertexUnitRangeMinX = VertexUnitRangeMinY = float.MaxValue;
            VertexUnitRangeMaxX = VertexUnitRangeMaxY = float.MinValue;
            VertexUVRangeMinX = VertexUVRangeMinY = float.MaxValue;
            VertexUVRangeMaxX = VertexUVRangeMaxY = float.MinValue;
            PolySizeX = 0f;
            PolySizeY = 0f;
        }

        // RVA: 0x1E1AFF0
        public void CalculateInfo(List<UIVertex> vertexUnit)
        {
            foreach (var vertex in vertexUnit)
            {
                if (VertexUnitRangeMinX > vertex.position.x) VertexUnitRangeMinX = vertex.position.x;
                if (VertexUnitRangeMaxX < vertex.position.x) VertexUnitRangeMaxX = vertex.position.x;
                if (VertexUnitRangeMinY > vertex.position.y) VertexUnitRangeMinY = vertex.position.y;
                if (VertexUnitRangeMaxY < vertex.position.y) VertexUnitRangeMaxY = vertex.position.y;
                if (VertexUVRangeMinX > vertex.uv0.x) VertexUVRangeMinX = vertex.uv0.x;
                if (VertexUVRangeMaxX < vertex.uv0.x) VertexUVRangeMaxX = vertex.uv0.x;
                if (VertexUVRangeMinY > vertex.uv0.y) VertexUVRangeMinY = vertex.uv0.y;
                if (VertexUVRangeMaxY < vertex.uv0.y) VertexUVRangeMaxY = vertex.uv0.y;
            }

            position[0] = vertexUnit[0].position;
            position[1] = vertexUnit[1].position;
            position[2] = vertexUnit[2].position;
            position[3] = vertexUnit[4].position;
            uv[0] = vertexUnit[0].uv0;
            uv[1] = vertexUnit[1].uv0;
            uv[2] = vertexUnit[2].uv0;
            uv[3] = vertexUnit[4].uv0;

            PolySizeX = VertexUnitRangeMaxX - VertexUnitRangeMinX;
            PolySizeY = VertexUnitRangeMinY - VertexUnitRangeMaxY;
        }

        // RVA: 0x1E1B530
        public GradationVerticesInfo()
        {
            VertexUnitRangeMinX = VertexUnitRangeMinY = float.MaxValue;
            VertexUnitRangeMaxX = VertexUnitRangeMaxY = float.MinValue;
            VertexUVRangeMinX = VertexUVRangeMinY = float.MaxValue;
            VertexUVRangeMaxX = VertexUVRangeMaxY = float.MinValue;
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
