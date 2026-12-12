// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.VectorDirectionUtils
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace Jigbox.UIControl
{
    public static class VectorDirectionUtils
    {
        private static readonly Vector2 LeftDirection; // 0x0
        private static readonly Vector2 UpDirection;   // 0x8

        public enum Direction
        {
            Left = 0,
            Right = 1,
            Up = 2,
            Down = 3,
        }

        // RVA: 0x1ED43A4
        public static Direction GetDirection(Vector2 vector)
        {
            vector.Normalize();

            if (Mathf.Abs(vector.x) > Mathf.Abs(vector.y))
            {
                return Vector2.Dot(LeftDirection, vector) < 0f ? Direction.Right : Direction.Left;
            }

            return Vector2.Dot(UpDirection, vector) < 0f ? Direction.Down : Direction.Up;
        }

        // RVA: 0x1ED451C
        static VectorDirectionUtils()
        {
            LeftDirection = Vector2.left;
            UpDirection = Vector2.up;
        }
    }
}
