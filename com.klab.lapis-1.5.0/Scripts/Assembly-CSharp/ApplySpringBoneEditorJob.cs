// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ApplySpringBoneEditorJob（编辑器下回写弹簧骨骼旋转的 Job，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Unity.Collections;
using UnityEngine.Jobs;

// dump 中另有 [BurstCompile]；该属性来自 Unity.Burst 包，此处省略。
public struct ApplySpringBoneEditorJob : UnityEngine.Jobs.IJobParallelForTransform
{
    [ReadOnly] public NativeArray<SpringBoneTransformBuffer> BoneTransforms;   // 0x0

    // RVA: 0x1CC1918 (Slot: 4)
    void UnityEngine.Jobs.IJobParallelForTransform.Execute(int index, TransformAccess transform)
    {
        transform.rotation = BoneTransforms[index].Rotation;   // 0x1CC1938
    }
}
