// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkObjectInfoArray（AkBaseArray<T> 原生数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkObjectInfoArray : AkBaseArray<AkObjectInfo>
{
    // RVA: 0x15945DC
    public AkObjectInfoArray(int count)
        : base(count)
    {
    }

    // RVA: 0x159463C
    protected override int StructureSize
    {
        get { return AkObjectInfo.GetSizeOf(); }   // 0x1594698
    }

    // RVA: 0x159469C
    protected override void DefaultConstructAtIntPtr(IntPtr address)
    {
        // 汇编直接尾调用 PINVOKE 的 Clear，未构造临时包装对象。
        AkSoundEnginePINVOKE.CSharp_AkObjectInfo_Clear(address);   // 0x1594700
    }

    // RVA: 0x1594704
    protected override AkObjectInfo CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return new AkObjectInfo(address, false);
    }

    // RVA: 0x159476C
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkObjectInfo other)
    {
        AkSoundEnginePINVOKE.CSharp_AkObjectInfo_Clone(address, AkObjectInfo.getCPtr(other));
    }
}
