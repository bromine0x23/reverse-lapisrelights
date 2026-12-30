// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ApplySpringBoneResultJob（运行时回写弹簧骨骼旋转的 Job，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Unity.Collections;
using UnityEngine.Jobs;

// dump 中另有 [BurstCompile]；该属性来自 Unity.Burst 包，此处省略。
public struct ApplySpringBoneResultJob : UnityEngine.Jobs.IJobParallelForTransform
{
    public NativeArray<SpringBoneTransformBuffer> BoneTransforms;   // 0x0

    // RVA: 0x1CC1954 (Slot: 4)
    void UnityEngine.Jobs.IJobParallelForTransform.Execute(int index, TransformAccess transform)
    {
        // 父骨骼尚未写回时跳过（0x1CC19B8–0x1CC19D4）。
        var buffer = BoneTransforms[index];
        if (buffer.ParentIndex != -1 && !BoneTransforms[buffer.ParentIndex].IsSetted)
        {
            return;
        }

        transform.rotation = buffer.Rotation;   // 0x1CC19E8
        buffer.IsSetted = true;                 // 0x1CC19F0
        BoneTransforms[index] = buffer;
    }
}
