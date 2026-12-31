using UnityEngine;

namespace Jigbox
{
    public class IndexedRectTransform
    {

        // RVA: 0x1CAEC50 / 0x1CAEC58
        public int Index { get; set; }
        // RVA: 0x1CAEC60 / 0x1CAEC68
        public RectTransform RectTransform { get; set; }

        // RVA: 0x1CAEC70
        public IndexedRectTransform(int i, RectTransform t)
        {
            this.Index = i;
            this.RectTransform = t;
        }

        // RVA: 0x1CAECAC
        public void SetCellTransform(Vector2 position, Vector2 sizeDelta)
        {
            if (this.RectTransform == null) return;
            this.RectTransform.anchoredPosition = position;
            this.RectTransform.sizeDelta = sizeDelta;
        }

        // RVA: 0x1CAED88
        public void SetCellTransform(Vector2 position, Vector2 sizeDelta, Vector2 pivot)
        {
            if (this.RectTransform == null) return;
            this.RectTransform.anchoredPosition = position;
            this.RectTransform.pivot = pivot;
            this.RectTransform.sizeDelta = sizeDelta;
        }

        // RVA: 0x1CAEE90
        public void SetCellTransform(Vector2 position, Vector2 sizeDelta, Vector2 pivot,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            if (this.RectTransform == null) return;
            this.RectTransform.anchorMin = anchorMin;
            this.RectTransform.anchorMax = anchorMax;
            this.RectTransform.anchoredPosition = position;
            this.RectTransform.pivot = pivot;
            this.RectTransform.sizeDelta = sizeDelta;
        }
    }
}
