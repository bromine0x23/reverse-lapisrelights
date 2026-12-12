// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkReflectionPathInfoArray（AkBaseArray<T> 原生数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  说明：该数组未覆写 DefaultConstructAtIntPtr，沿用基类空实现。
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkReflectionPathInfoArray : AkBaseArray<AkReflectionPathInfo>
{
    // RVA: 0x159C448
    public AkReflectionPathInfoArray(int count)
        : base(count)
    {
    }

    // RVA: 0x159C4A8
    protected override int StructureSize
    {
        get { return AkReflectionPathInfo.GetSizeOf(); }   // 0x159C504
    }

    // RVA: 0x159C508
    protected override AkReflectionPathInfo CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return new AkReflectionPathInfo(address, false);
    }

    // RVA: 0x159C570
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkReflectionPathInfo other)
    {
        AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_Clone(
            address, AkReflectionPathInfo.getCPtr(other));
    }
}
