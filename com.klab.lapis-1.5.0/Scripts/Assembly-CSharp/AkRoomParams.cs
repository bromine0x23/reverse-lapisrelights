// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRoomParams（Wwise 房间参数 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkRoomParams : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x159FFD8
    internal AkRoomParams(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x15A0018
    internal static IntPtr getCPtr(AkRoomParams obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x15A0068
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x15A009C（析构函数 → Finalize）
    ~AkRoomParams()
    {
        Dispose();
    }

    // RVA: 0x15A010C
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkRoomParams(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x159D4D8
    public AkRoomParams()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkRoomParams();
        swigCMemOwn = true;
    }

    // RVA: 0x159D55C
    public Vector3 Up
    {
        set { AkSoundEnginePINVOKE.CSharp_AkRoomParams_Up_set(swigCPtr, value); }
        // RVA: 0x15A0238
        get { return AkSoundEnginePINVOKE.CSharp_AkRoomParams_Up_get(swigCPtr); }
    }

    // RVA: 0x159D5F0
    public Vector3 Front
    {
        set { AkSoundEnginePINVOKE.CSharp_AkRoomParams_Front_set(swigCPtr, value); }
        // RVA: 0x15A02A4
        get { return AkSoundEnginePINVOKE.CSharp_AkRoomParams_Front_get(swigCPtr); }
    }

    // RVA: 0x159D684
    public uint ReverbAuxBus
    {
        set { AkSoundEnginePINVOKE.CSharp_AkRoomParams_ReverbAuxBus_set(swigCPtr, value); }
        // RVA: 0x15A0310
        get { return AkSoundEnginePINVOKE.CSharp_AkRoomParams_ReverbAuxBus_get(swigCPtr); }
    }

    // RVA: 0x159D700
    public float ReverbLevel
    {
        set { AkSoundEnginePINVOKE.CSharp_AkRoomParams_ReverbLevel_set(swigCPtr, value); }
        // RVA: 0x15A037C
        get { return AkSoundEnginePINVOKE.CSharp_AkRoomParams_ReverbLevel_get(swigCPtr); }
    }

    // RVA: 0x159D77C
    public float WallOcclusion
    {
        set { AkSoundEnginePINVOKE.CSharp_AkRoomParams_WallOcclusion_set(swigCPtr, value); }
        // RVA: 0x15A03E8
        get { return AkSoundEnginePINVOKE.CSharp_AkRoomParams_WallOcclusion_get(swigCPtr); }
    }

    // RVA: 0x159D7F8
    public float RoomGameObj_AuxSendLevelToSelf
    {
        set { AkSoundEnginePINVOKE.CSharp_AkRoomParams_RoomGameObj_AuxSendLevelToSelf_set(swigCPtr, value); }
        // RVA: 0x15A0454
        get { return AkSoundEnginePINVOKE.CSharp_AkRoomParams_RoomGameObj_AuxSendLevelToSelf_get(swigCPtr); }
    }

    // RVA: 0x159D874
    public bool RoomGameObj_KeepRegistered
    {
        set { AkSoundEnginePINVOKE.CSharp_AkRoomParams_RoomGameObj_KeepRegistered_set(swigCPtr, value); }
        // RVA: 0x15A04C0
        get { return AkSoundEnginePINVOKE.CSharp_AkRoomParams_RoomGameObj_KeepRegistered_get(swigCPtr); }
    }
}
