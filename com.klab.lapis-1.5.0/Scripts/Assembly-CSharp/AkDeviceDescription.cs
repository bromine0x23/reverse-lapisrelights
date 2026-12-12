// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkDeviceDescription（Wwise 音频设备描述 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkDeviceDescription : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1FD08A8
    internal AkDeviceDescription(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD08E8
    internal static IntPtr getCPtr(AkDeviceDescription obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1FD0938
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD096C（析构函数 → Finalize）
    ~AkDeviceDescription()
    {
        Dispose();
    }

    // RVA: 0x1FD09DC
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkDeviceDescription(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FD0B08
    public uint idDevice
    {
        set { AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_idDevice_set(swigCPtr, value); }
        // RVA: 0x1FD0B84
        get { return AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_idDevice_get(swigCPtr); }
    }

    // RVA: 0x1FD0BF0
    public string deviceName
    {
        set { AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_deviceName_set(swigCPtr, value); }
        // RVA: 0x1FD0C6C
        get
        {
            return AkSoundEngine.StringFromIntPtrOSString(
                AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_deviceName_get(swigCPtr));   // 0x1FD0D08
        }
    }

    // RVA: 0x1FD0D0C
    public AkAudioDeviceState deviceStateMask
    {
        set { AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_deviceStateMask_set(swigCPtr, (int)value); }
        // RVA: 0x1FD0D88
        get { return (AkAudioDeviceState)AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_deviceStateMask_get(swigCPtr); }
    }

    // RVA: 0x1FD0DF4
    public bool isDefaultDevice
    {
        set { AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_isDefaultDevice_set(swigCPtr, value); }
        // RVA: 0x1FD0E70
        get { return AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_isDefaultDevice_get(swigCPtr); }
    }

    // RVA: 0x1FD0EDC
    public void Clear()
    {
        AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_Clear(swigCPtr);
    }

    // RVA: 0x1FD0F48
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_GetSizeOf();
    }

    // RVA: 0x1FD0FA8
    public void Clone(AkDeviceDescription other)
    {
        AkSoundEnginePINVOKE.CSharp_AkDeviceDescription_Clone(swigCPtr, getCPtr(other));
    }

    // RVA: 0x1FD1050
    public AkDeviceDescription()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkDeviceDescription();
        swigCMemOwn = true;
    }
}
