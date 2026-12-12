// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SpringColliderTransformBuffer（弹簧骨骼碰撞体变换缓冲，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

public struct SpringColliderTransformBuffer
{
    public Matrix4x4 GlobalMatrix;   // 0x0

    // RVA: 0x1D6EFC0
    public Vector3 Point(Vector3 localPoint)
    {
        return GlobalMatrix.MultiplyPoint3x4(localPoint);   // 0x1D6EFC4
    }
}
