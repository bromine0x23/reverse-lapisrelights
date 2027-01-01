using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.UIControl
{
    public static class PointerEventDataUtils
    {
        // RVA: 0x1ED1A44
        public static Vector3 GetWorldPoint(PointerEventData eventData)
        {
            var rect = eventData.pointerPress.transform as RectTransform;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                rect, eventData.position, eventData.pressEventCamera, out Vector3 worldPoint);
            return worldPoint;
        }

        // RVA: 0x1ED1B38
        public static Vector3 GetLocalPoint(PointerEventData eventData)
        {
            var rect = eventData.pointerPress.transform as RectTransform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
            return localPoint;
        }

        // RVA: 0x1ED1C54
        public static Vector3 GetLocalPoint(PointerEventData eventData, RectTransform target)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                target, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
            return localPoint;
        }
    }
}
