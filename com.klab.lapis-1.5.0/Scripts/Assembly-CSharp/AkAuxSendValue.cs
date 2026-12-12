// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAuxSendValue（Wwise AuxSend 值，SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 14 个成员（含析构函数）。
// =============================================================================

using System;
using UnityEngine;

public class AkAuxSendValue : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1FC54DC
    internal AkAuxSendValue(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;   // 0x1FC5504
        swigCPtr = cPtr;            // 0x1FC5508
    }

    // RVA: 0x1FC5C40
    internal static IntPtr getCPtr(AkAuxSendValue obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;   // 0x1FC5C74
    }

    // RVA: 0x1FC5C90
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();                  // 0x1FC5CB0（虚调用 slot 6）
        swigCPtr = cPtr;            // 0x1FC5CB4
    }

    // RVA: 0x1FC5CC4（析构函数 → Finalize）
    ~AkAuxSendValue()
    {
        Dispose();
    }

    // RVA: 0x1FC5D34
    public virtual void Dispose()
    {
        lock (this)                                     // 0x1FC5D7C
        {
            if (swigCPtr != IntPtr.Zero)                // 0x1FC5D8C
            {
                if (swigCMemOwn)                        // 0x1FC5D94
                {
                    swigCMemOwn = false;                // 0x1FC5D9C
                    AkSoundEnginePINVOKE.CSharp_delete_AkAuxSendValue(swigCPtr);   // 0x1FC5DCC
                }

                swigCPtr = IntPtr.Zero;                 // 0x1FC5DD0
            }

            GC.SuppressFinalize(this);                  // 0x1FC5DFC
        }
    }

    // RVA: 0x1FC5E60
    public ulong listenerID
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_listenerID_set(swigCPtr, value); }
        // RVA: 0x1FC5EDC
        get { return AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_listenerID_get(swigCPtr); }
    }

    // RVA: 0x1FC5F48
    public uint auxBusID
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_auxBusID_set(swigCPtr, value); }
        // RVA: 0x1FC5FC4
        get { return AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_auxBusID_get(swigCPtr); }
    }

    // RVA: 0x1FC6030
    public float fControlValue
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_fControlValue_set(swigCPtr, value); }
        // RVA: 0x1FC60AC
        get { return AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_fControlValue_get(swigCPtr); }
    }

    // RVA: 0x1FC6118
    public void Set(GameObject listener, uint id, float value)
    {
        ulong gameObjectID = AkSoundEngine.GetAkGameObjectID(listener);   // 0x1FC6188
        AkSoundEngine.PreGameObjectAPICall(listener, gameObjectID);       // 0x1FC619C

        AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_Set(swigCPtr, gameObjectID, id, value);   // 0x1FC61E8
    }

    // RVA: 0x1FC61EC
    public bool IsSame(GameObject listener, uint id)
    {
        ulong gameObjectID = AkSoundEngine.GetAkGameObjectID(listener);   // 0x1FC6254
        AkSoundEngine.PreGameObjectAPICall(listener, gameObjectID);       // 0x1FC6268

        return AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_IsSame(swigCPtr, gameObjectID, id);   // 0x1FC62AC
    }

    // RVA: 0x1FC62B0
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_GetSizeOf();     // 0x1FC630C
    }
}
