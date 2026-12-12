// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkChannelEmitter（Wwise 声道发射器 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
//  说明：无公开无参构造，仅由原生侧（如 AkChannelEmitterArray）分配后包装。
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkChannelEmitter : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1FCDC70
    internal AkChannelEmitter(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1FCDCB0
    internal static IntPtr getCPtr(AkChannelEmitter obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1FCDD00
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FCDD34（析构函数 → Finalize）
    ~AkChannelEmitter()
    {
        Dispose();
    }

    // RVA: 0x1FCDDA4
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkChannelEmitter(swigCPtr);   // 0x1FCDE3C
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FCDED0
    public AkTransform position
    {
        set { AkSoundEnginePINVOKE.CSharp_AkChannelEmitter_position_set(swigCPtr, AkTransform.getCPtr(value)); }
        // RVA: 0x1FCDF60
        get
        {
            IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkChannelEmitter_position_get(swigCPtr);   // 0x1FCE010

            // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x1FCDFD0）。
            return cPtr == IntPtr.Zero ? null : new AkTransform(cPtr, false);
        }
    }

    // RVA: 0x1FCE010
    public uint uInputChannels
    {
        set { AkSoundEnginePINVOKE.CSharp_AkChannelEmitter_uInputChannels_set(swigCPtr, value); }
        // RVA: 0x1FCE08C
        get { return AkSoundEnginePINVOKE.CSharp_AkChannelEmitter_uInputChannels_get(swigCPtr); }
    }
}
