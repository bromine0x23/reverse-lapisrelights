// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkResourceMonitorDataSummary（Wwise SWIG 资源监控摘要包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;

public class AkResourceMonitorDataSummary : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x159C614
    internal AkResourceMonitorDataSummary(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x159C654
    internal static IntPtr getCPtr(AkResourceMonitorDataSummary obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x159C6A4
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x159C6D8
    ~AkResourceMonitorDataSummary()
    {
        Dispose();
    }

    // RVA: 0x159C748
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkResourceMonitorDataSummary(swigCPtr);   // 0x159C7E0
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x159C874
    public float totalCPU
    {
        set { AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_totalCPU_set(swigCPtr, value); }   // 0x159C8F0
        // RVA: 0x159C8F0
        get { return AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_totalCPU_get(swigCPtr); }
    }

    // RVA: 0x159C95C
    public float pluginCPU
    {
        set { AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_pluginCPU_set(swigCPtr, value); }   // 0x159C9D8
        // RVA: 0x159C9D8
        get { return AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_pluginCPU_get(swigCPtr); }
    }

    // RVA: 0x159CA44
    public uint physicalVoices
    {
        set { AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_physicalVoices_set(swigCPtr, value); }   // 0x159CAC0
        // RVA: 0x159CAC0
        get { return AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_physicalVoices_get(swigCPtr); }
    }

    // RVA: 0x159CB2C
    public uint virtualVoices
    {
        set { AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_virtualVoices_set(swigCPtr, value); }   // 0x159CBA8
        // RVA: 0x159CBA8
        get { return AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_virtualVoices_get(swigCPtr); }
    }

    // RVA: 0x159CC14
    public uint totalVoices
    {
        set { AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_totalVoices_set(swigCPtr, value); }   // 0x159CC90
        // RVA: 0x159CC90
        get { return AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_totalVoices_get(swigCPtr); }
    }

    // RVA: 0x159CCFC
    public uint nbActiveEvents
    {
        set { AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_nbActiveEvents_set(swigCPtr, value); }   // 0x159CD78
        // RVA: 0x159CD78
        get { return AkSoundEnginePINVOKE.CSharp_AkResourceMonitorDataSummary_nbActiveEvents_get(swigCPtr); }
    }

    // RVA: 0x159CDE4
    public AkResourceMonitorDataSummary()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkResourceMonitorDataSummary();   // 0x159CE38
        swigCMemOwn = true;
    }
}
