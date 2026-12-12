// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkExternalSourceInfoArray（AkBaseArray<T> 原生数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  说明：元素含原生 szFile 字符串，故额外覆写 ReleaseAllocatedMemory 以释放。
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkExternalSourceInfoArray : AkBaseArray<AkExternalSourceInfo>
{
    // RVA: 0x1FD87C4
    public AkExternalSourceInfoArray(int count)
        : base(count)
    {
    }

    // RVA: 0x1FD8824
    protected override int StructureSize
    {
        get { return AkExternalSourceInfo.GetSizeOf(); }   // 0x1FD8880
    }

    // RVA: 0x1FD8884
    protected override void DefaultConstructAtIntPtr(IntPtr address)
    {
        // 汇编直接尾调用 PINVOKE 的 Clear，未构造临时包装对象。
        AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_Clear(address);   // 0x1FD88E8
    }

    // RVA: 0x1FD88EC
    protected override void ReleaseAllocatedMemoryFromReferenceAtIntPtr(IntPtr address)
    {
        // 释放元素持有的原生 szFile 字符串（写入 null）。
        AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_szFile_set(address, null);   // 0x1FD8954
    }

    // RVA: 0x1FD8958
    protected override AkExternalSourceInfo CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return new AkExternalSourceInfo(address, false);
    }

    // RVA: 0x1FD89C0
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkExternalSourceInfo other)
    {
        AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_Clone(
            address, AkExternalSourceInfo.getCPtr(other));
    }
}
