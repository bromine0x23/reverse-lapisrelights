// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  EditorPlus.OnGizmos
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace EditorPlus
{
    public static class OnGizmos
    {
        // RVA: 0x17460F4
        public static void ForGizmo(Vector3 pos, Vector3 direction,
            float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
        {
            Gizmos.DrawRay(pos, direction);
            DrawArrowEnd(true, pos, direction, Gizmos.color, arrowHeadLength, arrowHeadAngle);
        }

        // RVA: 0x174642C
        public static void ForGizmo(Vector3 pos, Vector3 direction, Color color,
            float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
        {
            Gizmos.color = color;
            Gizmos.DrawRay(pos, direction);
            DrawArrowEnd(true, pos, direction, color, arrowHeadLength, arrowHeadAngle);
        }

        // RVA: 0x1746790
        public static void ForDebug(Vector3 pos, Vector3 direction,
            float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
        {
            Debug.DrawRay(pos, direction);
            DrawArrowEnd(false, pos, direction, Gizmos.color, arrowHeadLength, arrowHeadAngle);
        }

        // RVA: 0x1746AE8
        public static void ForDebug(Vector3 pos, Vector3 direction, Color color,
            float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
        {
            Debug.DrawRay(pos, direction, color);
            DrawArrowEnd(false, pos, direction, color, arrowHeadLength, arrowHeadAngle);
        }

        private static void DrawArrowEnd(bool gizmos, Vector3 pos, Vector3 direction,
            Color color, float arrowHeadLength, float arrowHeadAngle)
        {
            Vector3 right = Quaternion.LookRotation(direction)
                            * Quaternion.Euler(0f, 180f + arrowHeadAngle, 0f)
                            * Vector3.forward;
            Vector3 left = Quaternion.LookRotation(direction)
                           * Quaternion.Euler(0f, 180f - arrowHeadAngle, 0f)
                           * Vector3.forward;

            if (gizmos)
            {
                Gizmos.color = color;
                Gizmos.DrawRay(pos + direction, right * arrowHeadLength);
                Gizmos.DrawRay(pos + direction, left * arrowHeadLength);
            }
            else
            {
                Debug.DrawRay(pos + direction, right * arrowHeadLength, color);
                Debug.DrawRay(pos + direction, left * arrowHeadLength, color);
            }
        }
    }
}
