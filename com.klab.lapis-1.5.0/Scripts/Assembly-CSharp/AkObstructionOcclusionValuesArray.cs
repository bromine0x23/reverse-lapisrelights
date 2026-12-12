// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkObstructionOcclusionValuesArray（AkBaseArray<T> 原生数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkObstructionOcclusionValuesArray : AkBaseArray<AkObstructionOcclusionValues>
{
    // RVA: 0x159578C
    public AkObstructionOcclusionValuesArray(int count)
        : base(count)
    {
    }

    // RVA: 0x15957EC
    protected override int StructureSize
    {
        get { return AkObstructionOcclusionValues.GetSizeOf(); }   // 0x1595848
    }

    // RVA: 0x159584C
    protected override void DefaultConstructAtIntPtr(IntPtr address)
    {
        // 汇编直接尾调用 PINVOKE 的 Clear，未构造临时包装对象。
        AkSoundEnginePINVOKE.CSharp_AkObstructionOcclusionValues_Clear(address);   // 0x15958B0
    }

    // RVA: 0x15958B4
    protected override AkObstructionOcclusionValues CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return new AkObstructionOcclusionValues(address, false);
    }

    // RVA: 0x159591C
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkObstructionOcclusionValues other)
    {
        AkSoundEnginePINVOKE.CSharp_AkObstructionOcclusionValues_Clone(
            address, AkObstructionOcclusionValues.getCPtr(other));   // 0x15959BC
    }
}
