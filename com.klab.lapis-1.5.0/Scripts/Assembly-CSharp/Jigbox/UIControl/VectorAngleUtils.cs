using UnityEngine;

namespace Jigbox.UIControl
{
    public static class VectorAngleUtils
    {
        private static readonly Vector3 OriginDirection; // 0x0

        // RVA: 0x1ED409C
        public static float GetAngle(Vector3 vector)
        {
            float angle = Mathf.Acos(Vector3.Dot(OriginDirection, vector));
            return vector.x > 0f ? -angle : angle;
        }

        // RVA: 0x1ED41D0
        public static float GetAngle(Vector3 v1, Vector3 v2)
        {
            float dot = Vector3.Dot(v1, v2);
            return Vector3.Cross(v1, v2).z > 0f ? Mathf.Acos(dot) : -Mathf.Acos(dot);
        }

        // RVA: 0x1ED430C
        public static float ToEuler(float angle) => angle / (float)System.Math.PI * 180f;

        // RVA: 0x1ED4328
        static VectorAngleUtils()
        {
            OriginDirection = Vector3.up;
        }
    }
}
