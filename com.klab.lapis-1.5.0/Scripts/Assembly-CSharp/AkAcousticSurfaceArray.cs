// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAcousticSurfaceArray（Wwise 声学表面数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkAcousticSurfaceArray : AkBaseArray<AkAcousticSurface>
{
    // RVA: 0x163C40C
    public AkAcousticSurfaceArray(int count)
        : base(count)
    {
    }

    // RVA: 0x163C46C
    protected override int StructureSize
    {
        get { return AkAcousticSurface.GetSizeOf(); }
    }

    // RVA: 0x163C4CC
    protected override void DefaultConstructAtIntPtr(IntPtr address)
    {
        new AkAcousticSurface(address, false).Clear();
    }

    // RVA: 0x163C534
    protected override AkAcousticSurface CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return new AkAcousticSurface(address, false);
    }

    // RVA: 0x163C59C
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkAcousticSurface other)
    {
        AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_Clone(address, AkAcousticSurface.getCPtr(other));
    }
}
