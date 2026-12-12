// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriangleArray（Wwise 三角形数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkTriangleArray : AkBaseArray<AkTriangle>
{
    // RVA: 0x1CB7344
    public AkTriangleArray(int count)
        : base(count)
    {
    }

    // RVA: 0x1CBBB78
    protected override int StructureSize
    {
        get { return AkTriangle.GetSizeOf(); }
    }

    // RVA: 0x1CBBBD8
    protected override void DefaultConstructAtIntPtr(IntPtr address)
    {
        new AkTriangle(address, false).Clear();
    }

    // RVA: 0x1CBBC40
    protected override AkTriangle CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return new AkTriangle(address, false);
    }

    // RVA: 0x1CBBCA8
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkTriangle other)
    {
        AkSoundEnginePINVOKE.CSharp_AkTriangle_Clone(address, AkTriangle.getCPtr(other));
    }
}
