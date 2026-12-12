// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkDiffractionPathInfoArray（AkBaseArray<T> 原生数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  说明：该数组未覆写 DefaultConstructAtIntPtr，沿用基类空实现。
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkDiffractionPathInfoArray : AkBaseArray<AkDiffractionPathInfo>
{
    // RVA: 0x1FD2884
    public AkDiffractionPathInfoArray(int count)
        : base(count)
    {
    }

    // RVA: 0x1FD28E4
    protected override int StructureSize
    {
        get { return AkDiffractionPathInfo.GetSizeOf(); }   // 0x1FD2940
    }

    // RVA: 0x1FD2944
    protected override AkDiffractionPathInfo CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return new AkDiffractionPathInfo(address, false);
    }

    // RVA: 0x1FD29AC
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkDiffractionPathInfo other)
    {
        AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_Clone(
            address, AkDiffractionPathInfo.getCPtr(other));
    }
}
