// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkExternalSourceInfo（Wwise 外部源信息 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkExternalSourceInfo : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1FD7BBC
    internal AkExternalSourceInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD7BFC
    internal static IntPtr getCPtr(AkExternalSourceInfo obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1FD7C4C
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD7C80（析构函数 → Finalize）
    ~AkExternalSourceInfo()
    {
        Dispose();
    }

    // RVA: 0x1FD7CF0
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkExternalSourceInfo(swigCPtr);   // 0x1FD7D88
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FD7E1C
    public AkExternalSourceInfo()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkExternalSourceInfo__SWIG_0();   // 0x1FD7E74
        swigCMemOwn = true;
    }

    // RVA: 0x1FD7EA0
    public AkExternalSourceInfo(IntPtr in_pInMemory, uint in_uiMemorySize, uint in_iExternalSrcCookie, uint in_idCodec)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkExternalSourceInfo__SWIG_1(
            in_pInMemory, in_uiMemorySize, in_iExternalSrcCookie, in_idCodec);   // 0x1FD7F20
        swigCMemOwn = true;
    }

    // RVA: 0x1FD7F54
    public AkExternalSourceInfo(string in_pszFileName, uint in_iExternalSrcCookie, uint in_idCodec)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkExternalSourceInfo__SWIG_2(
            in_pszFileName, in_iExternalSrcCookie, in_idCodec);   // 0x1FD7FCC
        swigCMemOwn = true;
    }

    // RVA: 0x1FD8000
    public AkExternalSourceInfo(uint in_idFile, uint in_iExternalSrcCookie, uint in_idCodec)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkExternalSourceInfo__SWIG_3(
            in_idFile, in_iExternalSrcCookie, in_idCodec);   // 0x1FD8078
        swigCMemOwn = true;
    }

    // RVA: 0x1FD80AC
    public void Clear()
    {
        AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_Clear(swigCPtr);
    }

    // RVA: 0x1FD8118
    public void Clone(AkExternalSourceInfo other)
    {
        AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_Clone(swigCPtr, getCPtr(other));
    }

    // RVA: 0x1FD81C0
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_GetSizeOf();
    }

    // RVA: 0x1FD8220
    public uint iExternalSrcCookie
    {
        set { AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_iExternalSrcCookie_set(swigCPtr, value); }
        // RVA: 0x1FD829C
        get { return AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_iExternalSrcCookie_get(swigCPtr); }
    }

    // RVA: 0x1FD8308
    public uint idCodec
    {
        set { AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_idCodec_set(swigCPtr, value); }
        // RVA: 0x1FD8384
        get { return AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_idCodec_get(swigCPtr); }
    }

    // RVA: 0x1FD83F0
    public string szFile
    {
        set { AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_szFile_set(swigCPtr, value); }
        // RVA: 0x1FD846C
        get
        {
            return AkSoundEngine.StringFromIntPtrOSString(
                AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_szFile_get(swigCPtr));   // 0x1FD8508
        }
    }

    // RVA: 0x1FD850C
    public IntPtr pInMemory
    {
        set { AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_pInMemory_set(swigCPtr, value); }
        // RVA: 0x1FD8588
        get { return AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_pInMemory_get(swigCPtr); }
    }

    // RVA: 0x1FD85F4
    public uint uiMemorySize
    {
        set { AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_uiMemorySize_set(swigCPtr, value); }
        // RVA: 0x1FD8670
        get { return AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_uiMemorySize_get(swigCPtr); }
    }

    // RVA: 0x1FD86DC
    public uint idFile
    {
        set { AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_idFile_set(swigCPtr, value); }
        // RVA: 0x1FD8758
        get { return AkSoundEnginePINVOKE.CSharp_AkExternalSourceInfo_idFile_get(swigCPtr); }
    }
}
