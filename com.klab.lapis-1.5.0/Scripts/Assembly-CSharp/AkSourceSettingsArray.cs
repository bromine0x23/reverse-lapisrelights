// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSourceSettingsArray（AkBaseArray<T> 原生数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkSourceSettingsArray : AkBaseArray<AkSourceSettings>
{
    // RVA: 0x1CB47A8
    public AkSourceSettingsArray(int count)
        : base(count)
    {
    }

    // RVA: 0x1CB4808
    protected override int StructureSize
    {
        get { return AkSourceSettings.GetSizeOf(); }   // 0x1CB4864
    }

    // RVA: 0x1CB4868
    protected override void DefaultConstructAtIntPtr(IntPtr address)
    {
        // 汇编直接尾调用 PINVOKE 的 Clear，未构造临时包装对象。
        AkSoundEnginePINVOKE.CSharp_AkSourceSettings_Clear(address);   // 0x1CB48CC
    }

    // RVA: 0x1CB48D0
    protected override AkSourceSettings CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return new AkSourceSettings(address, false);
    }

    // RVA: 0x1CB4938
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkSourceSettings other)
    {
        AkSoundEnginePINVOKE.CSharp_AkSourceSettings_Clone(address, AkSourceSettings.getCPtr(other));
    }
}
