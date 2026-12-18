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

        [SerializeField] protected GradationEffectDirection direction; // 0x20
        [SerializeField] protected ColorEffectType type;               // 0x24
        [SerializeField] protected bool rangeByVertices;               // 0x28
        [SerializeField] protected Color startColor;                   // 0x2C
        [SerializeField] protected Color endColor;                     // 0x3C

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

            vertexHelper.GetUIVertexStream(cachedVerticesStream);
            CalculateRange();
            ModifyVertices();
            vertexHelper.Clear();
            vertexHelper.AddUIVertexTriangleStream(cachedVerticesStream);
            cachedVerticesStream.Clear();
        }

        // RVA: 0x1E193EC
        protected virtual void ModifyVertices()
        {
            for (int i = 0; i < cachedVerticesStream.Count; i++)
            {
                UIVertex vertex = cachedVerticesStream[i];
                float rate = GetRate(vertex.position);
                Color composition = Color.Lerp(startColor, endColor, rate);
                vertex.color = GetColor(vertex.color, composition);
                cachedVerticesStream[i] = vertex;
            }
        }

        // RVA: 0x1E19654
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

        // RVA: 0x1E19998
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
