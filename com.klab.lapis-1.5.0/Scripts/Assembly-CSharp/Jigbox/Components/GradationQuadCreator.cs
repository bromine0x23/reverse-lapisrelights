using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public abstract class GradationQuadCreator
    {
        private GradationEffectDirection direction; // 0x10
        protected GradationQuadData cachedQuadData; // 0x18
        protected List<UIVertex> cachedQuads;       // 0x20

        // RVA: 0x1E1B634 / 0x1E1B63C
        public GradationEffectDirection Direction
        {
            get => direction;
            set => direction = value;
        }

        // RVA: 0x1E1B644
        protected GradationQuadCreator()
        {
            cachedQuadData = new GradationQuadData();
            cachedQuads = new List<UIVertex>(6);
        }

        public abstract List<UIVertex> CreateTopQuad(GradationVerticesInfo info, float point);
        public abstract List<UIVertex> CreateMarginQuad(GradationVerticesInfo info, float point, float beforePoint);
        public abstract List<UIVertex> CreateBottomQuad(GradationVerticesInfo info, float point);
        protected abstract List<UIVertex> InternalCreateQuad(float minX, float maxX, float minY, float maxY,
            Vector2 leftTopUV, Vector2 rightTopUV, Vector2 leftBottomUV, Vector2 rightBottomUV);
    }

    public class GradationUGUIQuadCreator : GradationQuadCreator
    {
        // RVA: 0x1E1C940
        // [推断] UGUI 四边形区域按方向与顶点范围切分
        public override List<UIVertex> CreateTopQuad(GradationVerticesInfo info, float point)
        {
            float min = Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down
                ? info.VertexUnitRangeMinX : info.VertexUnitRangeMinY;
            float max = Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down
                ? info.VertexUnitRangeMaxX : info.VertexUnitRangeMaxY;

            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
                return InternalCreateQuad(min, max, point, info.VertexUnitRangeMaxY,
                    info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
            return InternalCreateQuad(point, info.VertexUnitRangeMaxX, min, max,
                info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
        }

        // RVA: 0x1E1CBF4
        // [推断] 边距四边形按前后两个采样点切分
        public override List<UIVertex> CreateMarginQuad(GradationVerticesInfo info, float point, float beforePoint)
        {
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
                return InternalCreateQuad(info.VertexUnitRangeMinX, info.VertexUnitRangeMaxX,
                    beforePoint, point, info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
            return InternalCreateQuad(beforePoint, point, info.VertexUnitRangeMinY, info.VertexUnitRangeMaxY,
                info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
        }

        // RVA: 0x1E1CEFC
        // [推断] 底部四边形按方向与顶点范围切分
        public override List<UIVertex> CreateBottomQuad(GradationVerticesInfo info, float point)
        {
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
                return InternalCreateQuad(info.VertexUnitRangeMinX, info.VertexUnitRangeMaxX,
                    info.VertexUnitRangeMinY, point, info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
            return InternalCreateQuad(info.VertexUnitRangeMinX, point,
                info.VertexUnitRangeMinY, info.VertexUnitRangeMaxY,
                info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
        }

        // RVA: 0x1E1D1A8
        protected override List<UIVertex> InternalCreateQuad(float minX, float maxX, float minY, float maxY,
            Vector2 leftTopUV, Vector2 rightTopUV, Vector2 leftBottomUV, Vector2 rightBottomUV)
        {
            cachedQuads.Clear();

            UIVertex vertex = default;
            vertex.color = Color.white;

            vertex.position = new Vector3(minX, minY);
            vertex.uv0 = leftBottomUV;
            cachedQuads.Add(vertex);

            vertex.position = new Vector3(minX, maxY);
            vertex.uv0 = leftTopUV;
            cachedQuads.Add(vertex);

            vertex.position = new Vector3(maxX, maxY);
            vertex.uv0 = rightTopUV;
            cachedQuads.Add(vertex);

            vertex.position = new Vector3(maxX, minY);
            vertex.uv0 = rightBottomUV;
            cachedQuads.Add(vertex);

            return cachedQuads;
        }

        // RVA: 0x1E1A0B0
        public GradationUGUIQuadCreator() { }
    }

    public class GradationTextViewQuadCreator : GradationQuadCreator
    {
        // RVA: 0x1E1B6E0
        // [推断] TextView 四边形切分复用 UGUI 逻辑
        public override List<UIVertex> CreateTopQuad(GradationVerticesInfo info, float point)
        {
            float min = Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down
                ? info.VertexUnitRangeMinX : info.VertexUnitRangeMinY;
            float max = Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down
                ? info.VertexUnitRangeMaxX : info.VertexUnitRangeMaxY;

            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
                return InternalCreateQuad(min, max, point, info.VertexUnitRangeMaxY,
                    info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
            return InternalCreateQuad(point, info.VertexUnitRangeMaxX, min, max,
                info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
        }

        // RVA: 0x1E1BAF4
        public override List<UIVertex> CreateMarginQuad(GradationVerticesInfo info, float point, float beforePoint)
        {
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
                return InternalCreateQuad(info.VertexUnitRangeMinX, info.VertexUnitRangeMaxX,
                    beforePoint, point, info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
            return InternalCreateQuad(beforePoint, point, info.VertexUnitRangeMinY, info.VertexUnitRangeMaxY,
                info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
        }

        // RVA: 0x1E1C054
        public override List<UIVertex> CreateBottomQuad(GradationVerticesInfo info, float point)
        {
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
                return InternalCreateQuad(info.VertexUnitRangeMinX, info.VertexUnitRangeMaxX,
                    info.VertexUnitRangeMinY, point, info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
            return InternalCreateQuad(info.VertexUnitRangeMinX, point,
                info.VertexUnitRangeMinY, info.VertexUnitRangeMaxY,
                info.uv[0], info.uv[1], info.uv[2], info.uv[3]);
        }

        // RVA: 0x1E1C468
        protected override List<UIVertex> InternalCreateQuad(float minX, float maxX, float minY, float maxY,
            Vector2 leftTopUV, Vector2 rightTopUV, Vector2 leftBottomUV, Vector2 rightBottomUV)
        {
            cachedQuads.Clear();

            UIVertex vertex = default;
            vertex.color = Color.white;

            vertex.position = new Vector3(minX, minY);
            vertex.uv0 = leftBottomUV;
            cachedQuads.Add(vertex);

            vertex.position = new Vector3(minX, maxY);
            vertex.uv0 = leftTopUV;
            cachedQuads.Add(vertex);

            vertex.position = new Vector3(maxX, maxY);
            vertex.uv0 = rightTopUV;
            cachedQuads.Add(vertex);

            vertex.position = new Vector3(maxX, minY);
            vertex.uv0 = rightBottomUV;
            cachedQuads.Add(vertex);

            return cachedQuads;
        }

        // RVA: 0x1E1A0AC
        public GradationTextViewQuadCreator() { }
    }
}
