using System.Collections.Generic;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class Gradation : BaseMeshEffect, IGradation
    {
        protected static List<UIVertex> cachedVerticesStream; // 0x0
        protected static float rangeMin;                     // 0x8
        protected static float rangeMax;                     // 0xC

        protected GradationEffectDirection direction; // 0x20
        protected ColorEffectType type;               // 0x24
        protected bool rangeByVertices;               // 0x28
        protected Color startColor;                   // 0x2C
        protected Color endColor;                     // 0x3C

        // RVA: 0x1E1910C / 0x1E19114
        public GradationEffectDirection Direction
        {
            get => direction;
            set
            {
                if (direction == value) return;
                direction = value;
                SetGraphicDirty();
            }
        }

        // RVA: 0x1E19138 / 0x1E19140
        public ColorEffectType Type
        {
            get => type;
            set
            {
                if (type == value) return;
                type = value;
                SetGraphicDirty();
            }
        }

        // RVA: 0x1E19164 / 0x1E1916C
        public bool RangeByVertices
        {
            get => rangeByVertices;
            set
            {
                if (rangeByVertices == value) return;
                rangeByVertices = value;
                SetGraphicDirty();
            }
        }

        // RVA: 0x1E1919C / 0x1E191A8
        public Color StartColor
        {
            get => startColor;
            set
            {
                if (startColor == value) return;
                startColor = value;
                SetGraphicDirty();
            }
        }

        // RVA: 0x1E19238 / 0x1E19244
        public Color EndColor
        {
            get => endColor;
            set
            {
                if (endColor == value) return;
                endColor = value;
                SetGraphicDirty();
            }
        }

        // RVA: 0x1E192D4
        public override void ModifyMesh(VertexHelper vertexHelper)
        {
            if (!IsActive()) return;

            cachedVerticesStream.Clear();
            vertexHelper.GetUIVertexStream(cachedVerticesStream);
            ModifyVertices();
            vertexHelper.Clear();
            vertexHelper.AddUIVertexTriangleStream(cachedVerticesStream);
        }

        // RVA: 0x1E193EC
        protected virtual void ModifyVertices()
        {
            if (cachedVerticesStream == null || cachedVerticesStream.Count == 0) return;

            CalculateRange();

            for (int i = 0; i < cachedVerticesStream.Count; i++)
            {
                UIVertex vertex = cachedVerticesStream[i];
                float rate = Mathf.Clamp01(GetRate(vertex.position));
                Color composition = Color.Lerp(startColor, endColor, rate);
                vertex.color = GetColor(vertex.color, composition);
                cachedVerticesStream[i] = vertex;
            }
        }

        // RVA: 0x1E19654
        // [推断] rangeByVertices 分支按字段语义还原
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

        // RVA: 0x1E19998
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

        // RVA: 0x1E19AF4
        protected virtual Color GetColor(Color vertexColor, Color compositionColor)
        {
            switch (type)
            {
                case ColorEffectType.Additive:
                    return GraphicComponentInfo.ColorAdditive(vertexColor,
                        GraphicComponentInfo.ConvertAdditiveColor(compositionColor));
                case ColorEffectType.Multiple:
                    return GraphicComponentInfo.ColorMultiply(vertexColor,
                        GraphicComponentInfo.ConvertMultiplyColor(compositionColor));
                default:
                    return compositionColor;
            }
        }

        // RVA: 0x1E19BDC
        protected virtual void SetGraphicDirty()
        {
            if (graphic != null) graphic.SetVerticesDirty();
        }

        // RVA: 0x1E19C90
        public Gradation()
        {
            direction = GradationEffectDirection.Down;
            startColor = Color.white;
            endColor = Color.white;
        }

        // RVA: 0x1E19CDC
        static Gradation()
        {
            cachedVerticesStream = new List<UIVertex>();
            rangeMin = 0f;
            rangeMax = 0f;
        }
    }
}
