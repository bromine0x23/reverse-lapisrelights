// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.PointerEventDataUtils
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.UIControl
{
    public static class PointerEventDataUtils
    {
        // RVA: 0x1ED1A44
        public static Vector3 GetWorldPoint(PointerEventData eventData)
        {
            Vector3 worldPoint;
            RectTransform rectTransform = (RectTransform)eventData.pointerEnter.transform;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                rectTransform, eventData.position, eventData.pressEventCamera, out worldPoint);
            return worldPoint;
        }

        // RVA: 0x1ED1B38
        public static Vector3 GetLocalPoint(PointerEventData eventData)
        {
            Vector2 localPoint;
            RectTransform rectTransform = (RectTransform)eventData.pointerEnter.transform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, eventData.position, eventData.pressEventCamera, out localPoint);
            return localPoint;
        }

        // RVA: 0x1ED1C54
        public static Vector3 GetLocalPoint(PointerEventData eventData, RectTransform target)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                target, eventData.position, eventData.pressEventCamera, out localPoint);
            return localPoint;
        }
    }
}
