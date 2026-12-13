// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.PositionTransformUtils
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace Jigbox.UIControl
{
    public static class PositionTransformUtils
    {
        // RVA: 0x1ED1D3C
        public static Vector2 WorldToScreen(Camera camera, Vector3 worldPosition)
        {
            return camera != null
                ? (Vector2)camera.WorldToScreenPoint(worldPosition)
                : (Vector2)worldPosition;
        }

        // RVA: 0x1ED1DF4
        public static Vector3 ScreenToWorld(Camera camera, Vector2 screenPoint,
            float distanceFromCamera)
        {
            Vector3 point = new Vector3(screenPoint.x, screenPoint.y, distanceFromCamera);
            return camera != null ? camera.ScreenToWorldPoint(point) : point;
        }

        // RVA: 0x1ED1E94
        public static Vector2 WorldToUILocal(Camera camera3d, Vector3 worldPosition,
            Camera cameraCanvas, RectTransform rectTransform)
        {
            Vector2 screenPoint = WorldToScreen(camera3d, worldPosition);
            Vector2 localPoint = Vector2.zero;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, screenPoint, cameraCanvas, out localPoint);
            return localPoint;
        }

        // RVA: 0x1ED1F60
        public static Vector3 WorldToUIWorld(Camera camera3d, Vector3 worldPosition,
            Camera cameraCanvas, RectTransform rectTransform)
        {
            Vector2 screenPoint = WorldToScreen(camera3d, worldPosition);
            Vector3 uiWorld = Vector3.zero;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                rectTransform, screenPoint, cameraCanvas, out uiWorld);
            return uiWorld;
        }

        // RVA: 0x1ED203C
        public static Vector3 UIWorldToWorld(Camera camera3d, float distanceFromCamera,
            Camera cameraCanvas, Vector3 rectTransformPosition)
        {
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(
                cameraCanvas, rectTransformPosition);
            return ScreenToWorld(camera3d, screenPoint, distanceFromCamera);
        }
    }
}
