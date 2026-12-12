// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkPlaylist（Wwise 播放列表，继承 AkPlaylistArray，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
//  说明：派生类自带一份 swigCPtr（0x20），基类指针经 SWIGUpcast 保存到 0x10。
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkPlaylist : AkPlaylistArray
{
    private IntPtr swigCPtr;    // 0x20

    // RVA: 0x1596F3C
    internal AkPlaylist(IntPtr cPtr, bool cMemoryOwn)
        : base(AkSoundEnginePINVOKE.CSharp_AkPlaylist_SWIGUpcast(cPtr), cMemoryOwn)
    {
        swigCPtr = cPtr;
    }

    // RVA: 0x1597018
    internal new static IntPtr getCPtr(AkPlaylist obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1597068
    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(AkSoundEnginePINVOKE.CSharp_AkPlaylist_SWIGUpcast(cPtr));
        swigCPtr = cPtr;
    }

    // RVA: 0x1597130（析构函数 → Finalize）
    ~AkPlaylist()
    {
        Dispose();
    }

    // RVA: 0x1597208
    public override void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkPlaylist(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
            base.Dispose();   // 0x15972D8（仍在 lock 内）
        }
    }

    // RVA: 0x1597468
    public AKRESULT Enqueue(
        uint in_audioNodeID,
        int in_msDelay,
        IntPtr in_pCustomInfo,
        uint in_cExternals,
        AkExternalSourceInfoArray in_pExternalSources)
    {
        // 汇编内联 GetBuffer() 读取数组 0x18 处原生缓冲（0x15974CC）。
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylist_Enqueue__SWIG_0(
            swigCPtr, in_audioNodeID, in_msDelay, in_pCustomInfo, in_cExternals, in_pExternalSources.GetBuffer());
    }

    // RVA: 0x1597520
    public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, IntPtr in_pCustomInfo, uint in_cExternals)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylist_Enqueue__SWIG_1(
            swigCPtr, in_audioNodeID, in_msDelay, in_pCustomInfo, in_cExternals);
    }

    // RVA: 0x15975BC
    public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, IntPtr in_pCustomInfo)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylist_Enqueue__SWIG_2(
            swigCPtr, in_audioNodeID, in_msDelay, in_pCustomInfo);
    }

    // RVA: 0x1597650
    public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylist_Enqueue__SWIG_3(
            swigCPtr, in_audioNodeID, in_msDelay);
    }

    // RVA: 0x15976D4
    public AKRESULT Enqueue(uint in_audioNodeID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylist_Enqueue__SWIG_4(swigCPtr, in_audioNodeID);
    }

    // RVA: 0x1597750
    public AkPlaylist()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkPlaylist(), true)
    {
    }
}
