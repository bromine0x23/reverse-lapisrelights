using UnityEngine;

namespace Jigbox.UIControl
{
    public static class VectorAngleUtils
    {
        private static readonly Vector3 basis; // 0x0

        // RVA: 0x1ED409C
        public static float GetAngle(Vector3 vector)
        {
            float dot = Vector3.Dot(basis, vector);
            return Mathf.Acos(dot) * (180f / (float)System.Math.PI);
        }

        // RVA: 0x1ED41D0
        public static float GetAngle(Vector3 v1, Vector3 v2)
        {
            float dot = Vector3.Dot(v1, v2);
            float angle = Mathf.Acos(dot) * (180f / (float)System.Math.PI);
            return Vector3.Cross(v1, v2).z > 0f ? angle : 360f - angle;
        }

        // RVA: 0x1ED430C
        // [推断] 仅用于角度单位换算，未定位原始常量
        public static float ToEuler(float angle) => angle / 360f * 2f * (float)System.Math.PI;

        // RVA: 0x1ED4328
        static VectorAngleUtils()
        {
            basis = Vector3.up;
        }
    }
}
