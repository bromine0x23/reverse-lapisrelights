// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSourceSettings（Wwise 源设置 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkSourceSettings : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1CB4098
    internal AkSourceSettings(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1CB40D8
    internal static IntPtr getCPtr(AkSourceSettings obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1CB4128
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1CB415C（析构函数 → Finalize）
    ~AkSourceSettings()
    {
        Dispose();
    }

    // RVA: 0x1CB41CC
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkSourceSettings(swigCPtr);   // 0x1CB4264
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1CB42F8
    public uint sourceID
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSourceSettings_sourceID_set(swigCPtr, value); }
        // RVA: 0x1CB4374
        get { return AkSoundEnginePINVOKE.CSharp_AkSourceSettings_sourceID_get(swigCPtr); }
    }

    // RVA: 0x1CB43E0
    public IntPtr pMediaMemory
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSourceSettings_pMediaMemory_set(swigCPtr, value); }
        // RVA: 0x1CB445C
        get { return AkSoundEnginePINVOKE.CSharp_AkSourceSettings_pMediaMemory_get(swigCPtr); }
    }

    // RVA: 0x1CB44C8
    public uint uMediaSize
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSourceSettings_uMediaSize_set(swigCPtr, value); }
        // RVA: 0x1CB4544
        get { return AkSoundEnginePINVOKE.CSharp_AkSourceSettings_uMediaSize_get(swigCPtr); }
    }

    // RVA: 0x1CB45B0
    public void Clear()
    {
        AkSoundEnginePINVOKE.CSharp_AkSourceSettings_Clear(swigCPtr);
    }

    // RVA: 0x1CB461C
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkSourceSettings_GetSizeOf();
    }

    // RVA: 0x1CB467C
    public void Clone(AkSourceSettings other)
    {
        AkSoundEnginePINVOKE.CSharp_AkSourceSettings_Clone(swigCPtr, getCPtr(other));
    }

    // RVA: 0x1CB4724
    public AkSourceSettings()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkSourceSettings();   // 0x1CB477C
        swigCMemOwn = true;
    }
}
