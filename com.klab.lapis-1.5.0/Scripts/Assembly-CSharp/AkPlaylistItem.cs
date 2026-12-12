// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkPlaylistItem（Wwise 播放列表条目 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkPlaylistItem : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1597FE4
    internal AkPlaylistItem(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1597AB4
    internal static IntPtr getCPtr(AkPlaylistItem obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1598A04
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1598A38（析构函数 → Finalize）
    ~AkPlaylistItem()
    {
        Dispose();
    }

    // RVA: 0x1598AA8
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkPlaylistItem(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1598BD4
    public AkPlaylistItem()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkPlaylistItem__SWIG_0();   // 0x1598C2C
        swigCMemOwn = true;
    }

    // RVA: 0x1598C58
    public AkPlaylistItem(AkPlaylistItem in_rCopy)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkPlaylistItem__SWIG_1(getCPtr(in_rCopy));   // 0x1598CE8
        swigCMemOwn = true;
    }

    // RVA: 0x1598D18（返回值包装不拥有原生内存）
    public AkPlaylistItem Assign(AkPlaylistItem in_rCopy)
    {
        return new AkPlaylistItem(
            AkSoundEnginePINVOKE.CSharp_AkPlaylistItem_Assign(swigCPtr, getCPtr(in_rCopy)), false);
    }

    // RVA: 0x1598DF4
    public bool IsEqualTo(AkPlaylistItem in_rCopy)
    {
        return AkSoundEnginePINVOKE.CSharp_AkPlaylistItem_IsEqualTo(swigCPtr, getCPtr(in_rCopy));
    }

    // RVA: 0x1598E9C
    public AKRESULT SetExternalSources(uint in_nExternalSrc, AkExternalSourceInfoArray in_pExternalSrc)
    {
        // 汇编内联 GetBuffer()，读取数组对象 0x18 处的原生缓冲（0x1598EE8）。
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylistItem_SetExternalSources(
            swigCPtr, in_nExternalSrc, in_pExternalSrc.GetBuffer());
    }

    // RVA: 0x1598F2C
    public uint audioNodeID
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPlaylistItem_audioNodeID_set(swigCPtr, value); }
        // RVA: 0x1598FA8
        get { return AkSoundEnginePINVOKE.CSharp_AkPlaylistItem_audioNodeID_get(swigCPtr); }
    }

    // RVA: 0x1599014
    public int msDelay
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPlaylistItem_msDelay_set(swigCPtr, value); }
        // RVA: 0x1599090
        get { return AkSoundEnginePINVOKE.CSharp_AkPlaylistItem_msDelay_get(swigCPtr); }
    }

    // RVA: 0x15990FC
    public IntPtr pCustomInfo
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPlaylistItem_pCustomInfo_set(swigCPtr, value); }
        // RVA: 0x1599178
        get { return AkSoundEnginePINVOKE.CSharp_AkPlaylistItem_pCustomInfo_get(swigCPtr); }
    }
}
