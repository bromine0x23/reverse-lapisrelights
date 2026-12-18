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
        public override List<UIVertex> CreateTopQuad(GradationVerticesInfo info, float point)
        {
            var q = cachedQuadData;
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
            {
                q.MinX = info.VertexUnitRangeMinX;
                q.MaxX = info.VertexUnitRangeMaxX;
                q.MinY = point;
                q.MaxY = info.VertexUnitRangeMaxY;
                q.CalculateUV = info.VertexUVRangeMaxY - (info.VertexUVRangeMaxY - info.VertexUVRangeMinY) *
                    ((point - info.VertexUnitRangeMaxY) / info.PolySizeY);
                q.LeftTopUV = new Vector2(info.VertexUVRangeMinX, info.VertexUVRangeMaxY);
                q.RightTopUV = new Vector2(info.VertexUVRangeMaxX, info.VertexUVRangeMaxY);
                q.LeftBottomUV = new Vector2(info.VertexUVRangeMinX, q.CalculateUV);
                q.RightBottomUV = new Vector2(info.VertexUVRangeMaxX, q.CalculateUV);
            }
            if (Direction == GradationEffectDirection.Left || Direction == GradationEffectDirection.Right)
            {
                q.MinX = info.VertexUnitRangeMinX;
                q.MaxX = point;
                q.MinY = info.VertexUnitRangeMinY;
                q.MaxY = info.VertexUnitRangeMaxY;
                q.CalculateUV = info.VertexUVRangeMinX - (info.VertexUVRangeMinX - info.VertexUVRangeMaxX) *
                    ((point - info.VertexUnitRangeMinX) / info.PolySizeX);
                q.LeftTopUV = new Vector2(info.VertexUVRangeMinX, info.VertexUVRangeMaxY);
                q.RightTopUV = new Vector2(q.CalculateUV, info.VertexUVRangeMaxY);
                q.LeftBottomUV = new Vector2(info.VertexUVRangeMinX, info.VertexUVRangeMinY);
                q.RightBottomUV = new Vector2(q.CalculateUV, info.VertexUVRangeMinY);
            }
            return InternalCreateQuad(q.MinX, q.MaxX, q.MinY, q.MaxY,
                q.LeftTopUV, q.RightTopUV, q.LeftBottomUV, q.RightBottomUV);
        }

        // RVA: 0x1E1CBF4
        public override List<UIVertex> CreateMarginQuad(GradationVerticesInfo info, float point, float beforePoint)
        {
            var q = cachedQuadData;
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
            {
                q.MinX = info.VertexUnitRangeMinX;
                q.MaxX = info.VertexUnitRangeMaxX;
                q.MinY = point;
                q.MaxY = beforePoint;
                q.CalculateUV = info.VertexUVRangeMaxY - (info.VertexUVRangeMaxY - info.VertexUVRangeMinY) *
                    ((point - info.VertexUnitRangeMaxY) / info.PolySizeY);
                q.BeforeCalculateUV = info.VertexUVRangeMaxY - (info.VertexUVRangeMaxY - info.VertexUVRangeMinY) *
                    ((beforePoint - info.VertexUnitRangeMaxY) / info.PolySizeY);
                q.LeftTopUV = new Vector2(info.VertexUVRangeMinX, q.BeforeCalculateUV);
                q.RightTopUV = new Vector2(info.VertexUVRangeMaxX, q.BeforeCalculateUV);
                q.LeftBottomUV = new Vector2(info.VertexUVRangeMinX, q.CalculateUV);
                q.RightBottomUV = new Vector2(info.VertexUVRangeMaxX, q.CalculateUV);
            }
            if (Direction == GradationEffectDirection.Left || Direction == GradationEffectDirection.Right)
            {
                q.MinX = beforePoint;
                q.MaxX = point;
                q.MinY = info.VertexUnitRangeMinY;
                q.MaxY = info.VertexUnitRangeMaxY;
                q.CalculateUV = info.VertexUVRangeMinX - (info.VertexUVRangeMinX - info.VertexUVRangeMaxX) *
                    ((point - info.VertexUnitRangeMinX) / info.PolySizeX);
                q.BeforeCalculateUV = info.VertexUVRangeMinX - (info.VertexUVRangeMinX - info.VertexUVRangeMaxX) *
                    ((beforePoint - info.VertexUnitRangeMinX) / info.PolySizeX);
                q.LeftTopUV = new Vector2(q.BeforeCalculateUV, info.VertexUVRangeMaxY);
                q.RightTopUV = new Vector2(q.CalculateUV, info.VertexUVRangeMaxY);
                q.LeftBottomUV = new Vector2(q.BeforeCalculateUV, info.VertexUVRangeMinY);
                q.RightBottomUV = new Vector2(q.CalculateUV, info.VertexUVRangeMinY);
            }
            return InternalCreateQuad(q.MinX, q.MaxX, q.MinY, q.MaxY,
                q.LeftTopUV, q.RightTopUV, q.LeftBottomUV, q.RightBottomUV);
        }

        // RVA: 0x1E1CEFC
        public override List<UIVertex> CreateBottomQuad(GradationVerticesInfo info, float point)
        {
            var q = cachedQuadData;
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
            {
                q.MinX = info.VertexUnitRangeMinX;
                q.MaxX = info.VertexUnitRangeMaxX;
                q.MinY = info.VertexUnitRangeMinY;
                q.MaxY = point;
                q.CalculateUV = info.VertexUVRangeMaxY - (info.VertexUVRangeMaxY - info.VertexUVRangeMinY) *
                    ((point - info.VertexUnitRangeMaxY) / info.PolySizeY);
                q.LeftTopUV = new Vector2(info.VertexUVRangeMinX, q.CalculateUV);
                q.RightTopUV = new Vector2(info.VertexUVRangeMaxX, q.CalculateUV);
                q.LeftBottomUV = new Vector2(info.VertexUVRangeMinX, info.VertexUVRangeMinY);
                q.RightBottomUV = new Vector2(info.VertexUVRangeMaxX, info.VertexUVRangeMinY);
            }
            if (Direction == GradationEffectDirection.Left || Direction == GradationEffectDirection.Right)
            {
                q.MinX = point;
                q.MaxX = info.VertexUnitRangeMaxX;
                q.MinY = info.VertexUnitRangeMinY;
                q.MaxY = info.VertexUnitRangeMaxY;
                q.CalculateUV = info.VertexUVRangeMinX - (info.VertexUVRangeMinX - info.VertexUVRangeMaxX) *
                    ((point - info.VertexUnitRangeMinX) / info.PolySizeX);
                q.LeftTopUV = new Vector2(q.CalculateUV, info.VertexUVRangeMaxY);
                q.RightTopUV = new Vector2(info.VertexUVRangeMaxX, info.VertexUVRangeMaxY);
                q.LeftBottomUV = new Vector2(q.CalculateUV, info.VertexUVRangeMinY);
                q.RightBottomUV = new Vector2(info.VertexUVRangeMaxX, info.VertexUVRangeMinY);
            }
            return InternalCreateQuad(q.MinX, q.MaxX, q.MinY, q.MaxY,
                q.LeftTopUV, q.RightTopUV, q.LeftBottomUV, q.RightBottomUV);
        }

        // RVA: 0x1E1D1A8
        protected override List<UIVertex> InternalCreateQuad(float minX, float maxX, float minY, float maxY,
            Vector2 leftTopUV, Vector2 rightTopUV, Vector2 leftBottomUV, Vector2 rightBottomUV)
        {
            cachedQuads.Clear();

            UIVertex lt = UIVertex.simpleVert, rt = UIVertex.simpleVert;
            UIVertex lb = UIVertex.simpleVert, rb = UIVertex.simpleVert;
            lt.position = new Vector2(minX, maxY);
            lt.uv0 = leftTopUV;
            rt.position = new Vector2(maxX, maxY);
            rt.uv0 = rightTopUV;
            lb.position = new Vector2(minX, minY);
            lb.uv0 = leftBottomUV;
            rb.position = new Vector2(maxX, minY);
            rb.uv0 = rightBottomUV;

            cachedQuads.Add(lb);
            cachedQuads.Add(lt);
            cachedQuads.Add(rt);
            cachedQuads.Add(rt);
            cachedQuads.Add(rb);
            cachedQuads.Add(lb);

            return cachedQuads;
        }

        // RVA: 0x1E1A0B0
        public GradationUGUIQuadCreator() { }
    }

    public class GradationTextViewQuadCreator : GradationQuadCreator
    {
        // RVA: 0x1E1B6E0
        public override List<UIVertex> CreateTopQuad(GradationVerticesInfo info, float point)
        {
            var q = cachedQuadData;
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
            {
                q.MinX = info.VertexUnitRangeMinX;
                q.MaxX = info.VertexUnitRangeMaxX;
                q.MinY = point;
                q.MaxY = info.VertexUnitRangeMaxY;
                q.Percentage = (point - info.VertexUnitRangeMaxY) / (info.VertexUnitRangeMaxY - info.VertexUnitRangeMinY);
                q.LeftTopUV = info.uv[1];
                q.RightTopUV = info.uv[2];
                q.LeftBottomUV = info.uv[1] + (info.uv[1] - info.uv[0]) * q.Percentage;
                q.RightBottomUV = info.uv[2] + (info.uv[2] - info.uv[3]) * q.Percentage;
            }
            if (Direction == GradationEffectDirection.Left || Direction == GradationEffectDirection.Right)
            {
                q.MinX = info.VertexUnitRangeMinX;
                q.MaxX = point;
                q.MinY = info.VertexUnitRangeMinY;
                q.MaxY = info.VertexUnitRangeMaxY;
                q.Percentage = (point - info.VertexUnitRangeMinX) / (info.VertexUnitRangeMinX - info.VertexUnitRangeMaxX);
                q.LeftTopUV = info.uv[1];
                q.RightTopUV = info.uv[1] + (info.uv[1] - info.uv[2]) * q.Percentage;
                q.LeftBottomUV = info.uv[0];
                q.RightBottomUV = info.uv[0] + (info.uv[0] - info.uv[3]) * q.Percentage;
            }
            return InternalCreateQuad(q.MinX, q.MaxX, q.MinY, q.MaxY,
                q.LeftTopUV, q.RightTopUV, q.LeftBottomUV, q.RightBottomUV);
        }

        // RVA: 0x1E1BAF4
        public override List<UIVertex> CreateMarginQuad(GradationVerticesInfo info, float point, float beforePoint)
        {
            var q = cachedQuadData;
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
            {
                q.MinX = info.VertexUnitRangeMinX;
                q.MaxX = info.VertexUnitRangeMaxX;
                q.MinY = point;
                q.MaxY = beforePoint;
                q.Percentage = (point - info.VertexUnitRangeMaxY) / (info.VertexUnitRangeMaxY - info.VertexUnitRangeMinY);
                q.BeforePercentage = (beforePoint - info.VertexUnitRangeMaxY) / (info.VertexUnitRangeMaxY - info.VertexUnitRangeMinY);
                q.LeftTopUV = info.uv[1] + (info.uv[1] - info.uv[0]) * q.BeforePercentage;
                q.RightTopUV = info.uv[2] + (info.uv[2] - info.uv[3]) * q.BeforePercentage;
                q.LeftBottomUV = info.uv[1] + (info.uv[1] - info.uv[0]) * q.Percentage;
                q.RightBottomUV = info.uv[2] + (info.uv[2] - info.uv[3]) * q.Percentage;
            }
            if (Direction == GradationEffectDirection.Left || Direction == GradationEffectDirection.Right)
            {
                q.MinX = beforePoint;
                q.MaxX = point;
                q.MinY = info.VertexUnitRangeMinY;
                q.MaxY = info.VertexUnitRangeMaxY;
                q.Percentage = (point - info.VertexUnitRangeMinX) / (info.VertexUnitRangeMinX - info.VertexUnitRangeMaxX);
                q.BeforePercentage = (beforePoint - info.VertexUnitRangeMinX) / (info.VertexUnitRangeMinX - info.VertexUnitRangeMaxX);
                q.LeftTopUV = info.uv[1] + (info.uv[1] - info.uv[2]) * q.BeforePercentage;
                q.RightTopUV = info.uv[1] + (info.uv[1] - info.uv[2]) * q.Percentage;
                q.LeftBottomUV = info.uv[0] + (info.uv[0] - info.uv[3]) * q.BeforePercentage;
                q.RightBottomUV = info.uv[0] + (info.uv[0] - info.uv[3]) * q.Percentage;
            }
            return InternalCreateQuad(q.MinX, q.MaxX, q.MinY, q.MaxY,
                q.LeftTopUV, q.RightTopUV, q.LeftBottomUV, q.RightBottomUV);
        }

        // RVA: 0x1E1C054
        public override List<UIVertex> CreateBottomQuad(GradationVerticesInfo info, float point)
        {
            var q = cachedQuadData;
            if (Direction == GradationEffectDirection.Up || Direction == GradationEffectDirection.Down)
            {
                q.MinX = info.VertexUnitRangeMinX;
                q.MaxX = info.VertexUnitRangeMaxX;
                q.MinY = info.VertexUnitRangeMinY;
                q.MaxY = point;
                q.Percentage = (point - info.VertexUnitRangeMaxY) / (info.VertexUnitRangeMaxY - info.VertexUnitRangeMinY);
                q.LeftTopUV = info.uv[1] + (info.uv[1] - info.uv[0]) * q.Percentage;
                q.RightTopUV = info.uv[2] + (info.uv[2] - info.uv[3]) * q.Percentage;
                q.LeftBottomUV = info.uv[0];
                q.RightBottomUV = info.uv[3];
            }
            if (Direction == GradationEffectDirection.Left || Direction == GradationEffectDirection.Right)
            {
                q.MinX = point;
                q.MaxX = info.VertexUnitRangeMaxX;
                q.MinY = info.VertexUnitRangeMinY;
                q.MaxY = info.VertexUnitRangeMaxY;
                q.Percentage = (point - info.VertexUnitRangeMinX) / (info.VertexUnitRangeMinX - info.VertexUnitRangeMaxX);
                q.LeftTopUV = info.uv[1] + (info.uv[1] - info.uv[2]) * q.Percentage;
                q.RightTopUV = info.uv[2];
                q.LeftBottomUV = info.uv[0] + (info.uv[0] - info.uv[3]) * q.Percentage;
                q.RightBottomUV = info.uv[3];
            }
            return InternalCreateQuad(q.MinX, q.MaxX, q.MinY, q.MaxY,
                q.LeftTopUV, q.RightTopUV, q.LeftBottomUV, q.RightBottomUV);
        }

        // RVA: 0x1E1C468
        protected override List<UIVertex> InternalCreateQuad(float minX, float maxX, float minY, float maxY,
            Vector2 leftTopUV, Vector2 rightTopUV, Vector2 leftBottomUV, Vector2 rightBottomUV)
        {
            cachedQuads.Clear();

            UIVertex lt = UIVertex.simpleVert, rt = UIVertex.simpleVert;
            UIVertex lb = UIVertex.simpleVert, rb = UIVertex.simpleVert;
            lt.position = new Vector2(minX, maxY);
            lt.uv0 = leftTopUV;
            rt.position = new Vector2(maxX, maxY);
            rt.uv0 = rightTopUV;
            lb.position = new Vector2(minX, minY);
            lb.uv0 = leftBottomUV;
            rb.position = new Vector2(maxX, minY);
            rb.uv0 = rightBottomUV;

            cachedQuads.Add(lb);
            cachedQuads.Add(lt);
            cachedQuads.Add(rt);
            cachedQuads.Add(rt);
            cachedQuads.Add(rb);
            cachedQuads.Add(lb);

            return cachedQuads;
        }

        // RVA: 0x1E1A0AC
        public GradationTextViewQuadCreator() { }
    }
}
