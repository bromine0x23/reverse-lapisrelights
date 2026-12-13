using UnityEngine;

namespace Jigbox
{
    public class IndexedRectTransform
    {
        private int index;                      // 0x10
        private RectTransform rectTransform;    // 0x18

        // RVA: 0x1CAEC50 / 0x1CAEC58
        public int Index { get => index; set => index = value; }
        // RVA: 0x1CAEC60 / 0x1CAEC68
        public RectTransform RectTransform { get => rectTransform; set => rectTransform = value; }

        // RVA: 0x1CAEC70
        public IndexedRectTransform(int i, RectTransform t)
        {
            index = i;
            rectTransform = t;
        }

        // RVA: 0x1CAECAC
        public void SetCellTransform(Vector2 position, Vector2 sizeDelta)
        {
            if (rectTransform == null) return;
            rectTransform.anchoredPosition = position;
            rectTransform.sizeDelta = sizeDelta;
        }

        // RVA: 0x1CAED88
        public void SetCellTransform(Vector2 position, Vector2 sizeDelta, Vector2 pivot)
        {
            if (rectTransform == null) return;
            rectTransform.anchoredPosition = position;
            rectTransform.pivot = pivot;
            rectTransform.sizeDelta = sizeDelta;
        }

        // RVA: 0x1CAEE90
        public void SetCellTransform(Vector2 position, Vector2 sizeDelta, Vector2 pivot,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            if (rectTransform == null) return;
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.anchoredPosition = position;
            rectTransform.pivot = pivot;
            rectTransform.sizeDelta = sizeDelta;
        }
    }
}
