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

        [SerializeField] protected GradationEffectDirection direction; // 0x20
        [SerializeField] protected GradationTargetType targetType;     // 0x24
        [SerializeField] protected bool rangeByVertices;               // 0x28
        [SerializeField] private Gradient gradient;                    // 0x30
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
            set => gradient = value;
        }

        // RVA: 0x1E19E5C
        protected virtual bool IsNeededAddVertices
        {
            get
            {
                if (gradient.colorKeys.Length > 2) return true;
                if (gradient.colorKeys.Length < 2) return false;
                return !Mathf.Approximately(gradient.colorKeys[0].time, 0f) ||
                       !Mathf.Approximately(gradient.colorKeys[gradient.colorKeys.Length - 1].time, 1f);
            }
        }

        // RVA: 0x1E19FD8
        public virtual void RefreshQuadCreator()
        {
            if (TargetType == GradationTargetType.TextView)
                QuadCreator = new GradationTextViewQuadCreator();
            if (TargetType == GradationTargetType.UGUI)
                QuadCreator = new GradationUGUIQuadCreator();
            QuadCreator.Direction = Direction;
        }

        // RVA: 0x1E1A0B4
        public override void ModifyMesh(VertexHelper vertexHelper)
        {
            if (!IsActive()) return;

            if (QuadCreator == null) RefreshQuadCreator();
            vertexHelper.GetUIVertexStream(cachedVerticesStream);
            CalculateRange();
            ModifyVertices();
            vertexHelper.Clear();
            vertexHelper.AddUIVertexTriangleStream(cachedVerticesStream);
            cachedVerticesStream.Clear();
        }

        // RVA: 0x1E1A1E8
        protected virtual void ModifyVertices()
        {
            if (IsNeededAddVertices) AddVertices();
            for (int i = 0; i < cachedVerticesStream.Count; i++)
            {
                UIVertex vertex = cachedVerticesStream[i];
                vertex.color = gradient.Evaluate(GetRate(vertex.position));
                cachedVerticesStream[i] = vertex;
            }
        }

        // RVA: 0x1E1A404
        protected virtual void AddVertices()
        {
            var stream = new List<UIVertex>();
            CalculateGradientPoints();
            for (int i = 0; i < cachedVerticesStream.Count / 6; i++)
                stream.AddRange(ModifyVertexQuad(cachedVerticesStream.GetRange(i * 6, 6)));
            cachedVerticesStream = stream;
        }

        // RVA: 0x1E1A598
        protected virtual void CalculateGradientPoints()
        {
            GradientColorKey[] keys = gradient.colorKeys;
            if (direction == GradationEffectDirection.Up || direction == GradationEffectDirection.Left)
            {
                var reversed = new GradientColorKey[keys.Length];
                for (int i = 0; i < keys.Length; i++)
                    reversed[i] = new GradientColorKey(keys[i].color, 1f - keys[i].time);
                System.Array.Reverse(reversed);
                keys = reversed;
            }

            gradientPoints.Clear();
            int first = Mathf.Approximately(keys[0].time, 0f) ? 1 : 0;
            int end = keys.Length;
            if (Mathf.Approximately(keys[end - 1].time, 1f)) end--;
            for (int i = first; i < end; i++)
            {
                if (direction == GradationEffectDirection.Up || direction == GradationEffectDirection.Down)
                    gradientPoints.Add(rangeMax + keys[i].time * (rangeMin - rangeMax));
                else
                    gradientPoints.Add(rangeMin + keys[i].time * (rangeMax - rangeMin));
            }
        }

        // RVA: 0x1E1A884
        protected virtual void CalculateRange()
        {
            if (rangeByVertices)
            {
                float minX = float.MaxValue, minY = float.MaxValue;
                float maxX = float.MinValue, maxY = float.MinValue;
                foreach (var vertex in cachedVerticesStream)
                {
                    minX = Mathf.Min(minX, vertex.position.x);
                    minY = Mathf.Min(minY, vertex.position.y);
                    maxX = Mathf.Max(maxX, vertex.position.x);
                    maxY = Mathf.Max(maxY, vertex.position.y);
                }
                bool vertical = direction == GradationEffectDirection.Up || direction == GradationEffectDirection.Down;
                rangeMin = vertical ? minY : minX;
                rangeMax = vertical ? maxY : maxX;
                return;
            }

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

            switch (direction)
            {
                case GradationEffectDirection.Up:
                    return (position.y - rangeMin) / length;
                case GradationEffectDirection.Down:
                    return 1f - (position.y - rangeMin) / length;
                case GradationEffectDirection.Left:
                    return 1f - (position.x - rangeMin) / length;
                case GradationEffectDirection.Right:
                    return (position.x - rangeMin) / length;
                default:
                    return 0f;
            }
        }

        // RVA: 0x1E1AD24
        protected virtual List<UIVertex> ModifyVertexQuad(List<UIVertex> vertexUnit)
        {
            float? beforePoint = null;
            cachedVerticesInfo.Clear();
            cachedVerticesInfo.CalculateInfo(vertexUnit);
            cachedQuads.Clear();
            for (int i = 0; i < gradientPoints.Count; i++)
            {
                float point = gradientPoints[i];
                bool last = i == gradientPoints.Count - 1;
                bool outside = false;
                if (direction == GradationEffectDirection.Left || direction == GradationEffectDirection.Right)
                    outside = point > cachedVerticesInfo.VertexUnitRangeMaxX || point < cachedVerticesInfo.VertexUnitRangeMinX;
                else if (direction == GradationEffectDirection.Up || direction == GradationEffectDirection.Down)
                    outside = point > cachedVerticesInfo.VertexUnitRangeMaxY || point < cachedVerticesInfo.VertexUnitRangeMinY;

                if (outside)
                {
                    if (last && cachedQuads.Count != 0)
                        cachedQuads.AddRange(QuadCreator.CreateBottomQuad(cachedVerticesInfo, beforePoint.Value));
                    continue;
                }

                if (!beforePoint.HasValue)
                    cachedQuads.AddRange(QuadCreator.CreateTopQuad(cachedVerticesInfo, point));
                if (beforePoint.HasValue)
                    cachedQuads.AddRange(QuadCreator.CreateMarginQuad(cachedVerticesInfo, point, beforePoint.Value));
                if (last)
                    cachedQuads.AddRange(QuadCreator.CreateBottomQuad(cachedVerticesInfo, point));
                beforePoint = point;
            }
            return cachedQuads.Count == 0 ? vertexUnit : cachedQuads;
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
