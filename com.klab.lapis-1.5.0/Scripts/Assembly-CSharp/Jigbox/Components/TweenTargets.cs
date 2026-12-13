using Jigbox.Tween;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public interface ITweenAlphaTarget
    {
        float Alpha { set; }
    }

    public interface ITweenColorTarget
    {
        Color Color { set; }
    }

    public class TweenAlphaTargetCanvasGroup : ITweenAlphaTarget
    {
        private CanvasGroup canvasGroup; // 0x10

        // RVA: 0x1C9F530
        public TweenAlphaTargetCanvasGroup(GameObject gameObject)
        {
            canvasGroup = gameObject.GetComponent<CanvasGroup>();
        }

        // RVA: 0x1C9F824
        public float Alpha
        {
            set
            {
                if (canvasGroup == null) return;
                if (canvasGroup.alpha == value) return;
                canvasGroup.alpha = value;
            }
        }
    }

    public sealed class TweenColorTargetGraphic : ITweenColorTarget, ITweenAlphaTarget
    {
        private Graphic graphic; // 0x10

        // RVA: 0x1C9F4B8
        public TweenColorTargetGraphic(GameObject gameObject)
        {
            graphic = gameObject.GetComponent<Graphic>();
        }

        // RVA: 0x1C9FCF8
        public Color Color
        {
            set
            {
                if (graphic == null) return;
                if (graphic.color == value) return;
                graphic.color = value;
            }
        }

        // RVA: 0x1C9FDCC
        public float Alpha
        {
            set
            {
                if (graphic == null) return;
                if (graphic.color.a == value) return;
                Color color = graphic.color;
                color.a = value;
                graphic.color = color;
            }
        }
    }

    public sealed class TweenColorTargetGraphics : ITweenColorTarget
    {
        private GraphicComponentInfo info; // 0x10

        // RVA: 0x1C9FA1C
        public TweenColorTargetGraphics(GameObject gameObject)
        {
            info = new GraphicComponentInfo();
            info.FindGraphicComponents(gameObject, true);
        }

        // RVA: 0x1C9FEB4
        public Color Color
        {
            set => info?.SetColor(value);
        }
    }

    public sealed class TweenColorTargetRenderer : ITweenColorTarget, ITweenAlphaTarget
    {
        private Renderer renderer; // 0x10

        // RVA: 0x1C9F440
        public TweenColorTargetRenderer(GameObject gameObject)
        {
            renderer = gameObject.GetComponent<Renderer>();
        }

        // RVA: 0x1C9FED0
        public Color Color
        {
            set
            {
                if (renderer == null) return;
                Material material = renderer.material;
                if (material == null) return;
                if (material.color == value) return;
                material.color = value;
            }
        }

        // RVA: 0x1C9FFE0
        public float Alpha
        {
            set
            {
                if (renderer == null) return;
                Material material = renderer.material;
                if (material == null) return;
                if (material.color.a == value) return;

                Color color = material.color;
                color.a = value;
                material.color = color;
            }
        }
    }
}
