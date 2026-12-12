// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAcousticSurface（Wwise 声学表面 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkAcousticSurface : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x163BC5C
    internal AkAcousticSurface(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x163BC9C
    internal static IntPtr getCPtr(AkAcousticSurface obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x163BCEC
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x163BD20（析构函数 → Finalize）
    ~AkAcousticSurface()
    {
        Dispose();
    }

    // RVA: 0x163BD90
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkAcousticSurface(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x163BEBC
    public AkAcousticSurface()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkAcousticSurface();
        swigCMemOwn = true;
    }

    // RVA: 0x163BF40
    public uint textureID
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_textureID_set(swigCPtr, value); }
        // RVA: 0x163BFBC
        get { return AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_textureID_get(swigCPtr); }
    }

    // RVA: 0x163C028
    public float occlusion
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_occlusion_set(swigCPtr, value); }
        // RVA: 0x163C0A4
        get { return AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_occlusion_get(swigCPtr); }
    }

    // RVA: 0x163C110
    public string strName
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_strName_set(swigCPtr, value); }
        // RVA: 0x163C18C
        get
        {
            return AkSoundEngine.StringFromIntPtrString(
                AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_strName_get(swigCPtr));
        }
    }

    // RVA: 0x163C22C
    public void Clear()
    {
        AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_Clear(swigCPtr);
    }

    // RVA: 0x163C298
    public void DeleteName()
    {
        AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_DeleteName(swigCPtr);
    }

    // RVA: 0x163C304
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_GetSizeOf();
    }

    // RVA: 0x163C364
    public void Clone(AkAcousticSurface other)
    {
        AkSoundEnginePINVOKE.CSharp_AkAcousticSurface_Clone(swigCPtr, getCPtr(other));
    }
}
