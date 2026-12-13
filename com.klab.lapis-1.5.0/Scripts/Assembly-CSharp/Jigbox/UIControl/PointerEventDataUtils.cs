using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.UIControl
{
    public static class PointerEventDataUtils
    {
        // RVA: 0x1ED1A44
        public static Vector3 GetWorldPoint(PointerEventData eventData)
        {
            Vector3 worldPoint = default;
            if (eventData == null || eventData.pointerCurrentRaycast.gameObject == null) return worldPoint;

            var rect = eventData.pointerCurrentRaycast.gameObject.transform as RectTransform;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                rect, eventData.position, eventData.pressEventCamera, out worldPoint);
            return worldPoint;
        }

        // RVA: 0x1ED1B38
        public static Vector3 GetLocalPoint(PointerEventData eventData)
        {
            Vector2 localPoint = default;
            if (eventData == null || eventData.pointerCurrentRaycast.gameObject == null) return localPoint;

            var rect = eventData.pointerCurrentRaycast.gameObject.transform as RectTransform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rect, eventData.position, eventData.pressEventCamera, out localPoint);
            return localPoint;
        }

        // RVA: 0x1ED1C54
        public static Vector3 GetLocalPoint(PointerEventData eventData, RectTransform target)
        {
            Vector2 localPoint = default;
            if (eventData == null) return localPoint;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                target, eventData.position, eventData.pressEventCamera, out localPoint);
            return localPoint;
        }
    }
}
