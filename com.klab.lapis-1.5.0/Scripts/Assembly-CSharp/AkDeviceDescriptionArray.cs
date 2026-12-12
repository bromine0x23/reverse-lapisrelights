// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkDeviceDescriptionArray（AkBaseArray<T> 原生数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  说明：dump 未列出 ReleaseAllocatedMemory 覆写，即不主动释放 deviceName 字符串。
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkDeviceDescriptionArray : AkBaseArray<AkDeviceDescription>
{
    // RVA: 0x1FD10D4
    public AkDeviceDescriptionArray(int count)
        : base(count)
    {
    }

    // RVA: 0x1FD1134
    protected override int StructureSize
    {
        get { return AkDeviceDescription.GetSizeOf(); }   // 0x1FD1190
    }

    // RVA: 0x1FD1194
    protected override void DefaultConstructAtIntPtr(IntPtr address)
    {
        // 汇编直接尾调用 PINVOKE 的 Clear，未构造临时包装对象。
        AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_Clear(address);   // 0x1FD11F8
    }

    // RVA: 0x1FD11FC
    protected override AkDeviceDescription CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return new AkDeviceDescription(address, false);
    }

    // RVA: 0x1FD1264
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkDeviceDescription other)
    {
        AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_Clone(
            address, AkDeviceDescription.getCPtr(other));
    }
}
