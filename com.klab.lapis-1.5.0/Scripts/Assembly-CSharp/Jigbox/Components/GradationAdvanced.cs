using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class GradationAdvanced : BaseMeshEffect
    {
        protected static List<UIVertex> cachedVerticesStream; // 0x0
        protected static float rangeMin;                     // 0x8
        protected static float rangeMax;                     // 0xC

        protected GradationEffectDirection direction; // 0x20
        protected GradationTargetType targetType;     // 0x24
        protected bool rangeByVertices;               // 0x28
        private Gradient gradient;                    // 0x30
        protected GradationQuadCreator QuadCreator;   // 0x38
        protected List<float> gradientPoints;         // 0x40
        protected List<UIVertex> cachedQuads;         // 0x48
        protected GradationVerticesInfo cachedVerticesInfo; // 0x50

        // RVA: 0x1E19D64 / 0x1E19D6C
        public virtual GradationEffectDirection Direction
        {
            get => direction;
            set
            {
                if (direction == value) return;
                direction = value;
                RefreshQuadCreator();
                SetGraphicDirty();
            }
        }

        // RVA: 0x1E19DBC / 0x1E19DC4
        public virtual GradationTargetType TargetType
        {
            get => targetType;
            set
            {
                if (targetType == value) return;
                targetType = value;
                RefreshQuadCreator();
                SetGraphicDirty();
            }
        }

        // RVA: 0x1E19E14 / 0x1E19E1C
        public virtual bool RangeByVertices
        {
            get => rangeByVertices;
            set
            {
                if (rangeByVertices == value) return;
                rangeByVertices = value;
                SetGraphicDirty();
            }
        }

        // RVA: 0x1E19E4C / 0x1E19E54
        public virtual Gradient Gradient
        {
            get => gradient;
            set
            {
                if (gradient == value) return;
                gradient = value;
                SetGraphicDirty();
            }
        }

        // RVA: 0x1E19E5C
        // [推断] 需要补点时按渐变关键帧数量判断
        protected virtual bool IsNeededAddVertices
            => gradient == null || gradient.colorKeys.Length > 2;

        // RVA: 0x1E19FD8
        public virtual void RefreshQuadCreator()
        {
            if (targetType == GradationTargetType.TextView)
                QuadCreator = new GradationTextViewQuadCreator();
            else
                QuadCreator = new GradationUGUIQuadCreator();
            QuadCreator.Direction = direction;
        }

        // RVA: 0x1E1A0B4
        public override void ModifyMesh(VertexHelper vertexHelper)
        {
            if (!IsActive()) return;

            cachedVerticesStream.Clear();
            vertexHelper.GetUIVertexStream(cachedVerticesStream);
            ModifyVertices();
            vertexHelper.Clear();
            vertexHelper.AddUIVertexTriangleStream(cachedVerticesStream);
        }

        // RVA: 0x1E1A1E8
        // [推断] 顶点着色流程按调用序列还原
        protected virtual void ModifyVertices()
        {
            if (cachedVerticesStream == null || cachedVerticesStream.Count == 0) return;

            CalculateRange();
            CalculateGradientPoints();

            for (int i = 0; i + 3 < cachedVerticesStream.Count; i += 4)
            {
                var quad = cachedVerticesStream.GetRange(i, 4);
                cachedQuads = ModifyVertexQuad(quad);
                for (int j = 0; j < cachedQuads.Count && i + j < cachedVerticesStream.Count; j++)
                    cachedVerticesStream[i + j] = cachedQuads[j];
            }
        }

        // RVA: 0x1E1A404
        // [推断] 补点逻辑按四边形缓存结构还原
        protected virtual void AddVertices()
        {
            if (cachedVerticesInfo == null) return;
            cachedVerticesInfo.Clear();
            cachedVerticesInfo.CalculateInfo(cachedVerticesStream);
        }

        // RVA: 0x1E1A598
        protected virtual void CalculateGradientPoints()
        {
            if (gradientPoints == null) gradientPoints = new List<float>();
            gradientPoints.Clear();
            if (gradient == null) return;

            foreach (var key in gradient.colorKeys) gradientPoints.Add(key.time);
        }

        // RVA: 0x1E1A884
        // [推断] 范围计算与 Gradation 一致
        protected virtual void CalculateRange()
        {
            if (rangeByVertices)
            {
                float min = float.MaxValue;
                float max = float.MinValue;
                foreach (var vertex in cachedVerticesStream)
                {
                    float value = direction == GradationEffectDirection.Up ||
                                  direction == GradationEffectDirection.Down
                        ? vertex.position.y
                        : vertex.position.x;
                    min = Mathf.Min(min, value);
                    max = Mathf.Max(max, value);
                }
                rangeMin = min;
                rangeMax = max;
                return;
            }

            if (graphic == null) return;
            Rect rect = graphic.rectTransform.rect;
            if (direction == GradationEffectDirection.Up || direction == GradationEffectDirection.Down)
            {
                rangeMin = rect.yMin;
                rangeMax = rect.yMax;
            }
            else
            {
                rangeMin = rect.xMin;
                rangeMax = rect.xMax;
            }
        }

        // RVA: 0x1E1ABC8
        protected virtual float GetRate(Vector3 position)
        {
            float length = rangeMax - rangeMin;
            if (Mathf.Approximately(length, 0f)) return 0f;

            switch (direction)
            {
                case GradationEffectDirection.Up:
                    return (position.y - rangeMin) / length;
                case GradationEffectDirection.Down:
                    return 1f - (position.y - rangeMin) / length;
                case GradationEffectDirection.Left:
                    return (position.x - rangeMin) / length;
                case GradationEffectDirection.Right:
                    return 1f - (position.x - rangeMin) / length;
                default:
                    return 0f;
            }
        }

        // RVA: 0x1E1AD24
        // [推断] 四边形顶点按渐变采样着色
        protected virtual List<UIVertex> ModifyVertexQuad(List<UIVertex> vertexUnit)
        {
            if (gradient == null) return vertexUnit;

            for (int i = 0; i < vertexUnit.Count; i++)
            {
                UIVertex vertex = vertexUnit[i];
                float rate = Mathf.Clamp01(GetRate(vertex.position));
                Color color = gradient.Evaluate(rate);
                color.a *= vertex.color.a / 255f;
                vertex.color = color;
                vertexUnit[i] = vertex;
            }
            return vertexUnit;
        }

        // RVA: 0x1E1B3A0
        protected virtual void SetGraphicDirty()
        {
            if (graphic != null) graphic.SetVerticesDirty();
        }

        // RVA: 0x1E1B454
        public GradationAdvanced()
        {
            direction = GradationEffectDirection.Down;
            targetType = GradationTargetType.UGUI;
            gradient = new Gradient();
            gradientPoints = new List<float>();
            cachedQuads = new List<UIVertex>();
            cachedVerticesInfo = new GradationVerticesInfo();
            RefreshQuadCreator();
        }

        // RVA: 0x1E1B5AC
        static GradationAdvanced()
        {
            cachedVerticesStream = new List<UIVertex>();
            rangeMin = 0f;
            rangeMax = 0f;
        }
    }
}
