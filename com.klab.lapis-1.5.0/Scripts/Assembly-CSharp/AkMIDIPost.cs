// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkMIDIPost（Wwise MIDI Post，继承 AkMIDIEvent，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkMIDIPost : AkMIDIEvent
{
    private new IntPtr swigCPtr;   // 0x20（派生对象自身的 SWIG 指针）

    // RVA: 0x1590B2C
    internal AkMIDIPost(IntPtr cPtr, bool cMemoryOwn)
        : base(AkSoundEnginePINVOKE.CSharp_AkMIDIPost_SWIGUpcast(cPtr), cMemoryOwn)
    {
        swigCPtr = cPtr;
    }

    // RVA: 0x1590BC8
    internal static IntPtr getCPtr(AkMIDIPost obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1590C18
    internal override void setCPtr(IntPtr cPtr)
    {
        Dispose();
        base.setCPtr(AkSoundEnginePINVOKE.CSharp_AkMIDIPost_SWIGUpcast(cPtr));
        swigCPtr = cPtr;
    }

    // RVA: 0x1590CAC（析构函数 → Finalize）
    ~AkMIDIPost()
    {
        Dispose();
    }

    // RVA: 0x1590D14
    public override void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkMIDIPost(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
            base.Dispose();   // 0x1590DE4
        }
    }

    // RVA: 0x1590E48
    public uint uOffset
    {
        set { AkSoundEnginePINVOKE.CSharp_AkMIDIPost_uOffset_set(swigCPtr, value); }
        // RVA: 0x1590EC4
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIPost_uOffset_get(swigCPtr); }
    }

    // RVA: 0x1590F30
    public AKRESULT PostOnEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uNumPosts)
    {
        ulong id = AkSoundEngine.GetAkGameObjectID(in_gameObjectID);   // 0x1590F9C
        AkSoundEngine.PreGameObjectAPICall(in_gameObjectID, id);       // 0x1590FAC

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkMIDIPost_PostOnEvent(swigCPtr, in_eventID, id, in_uNumPosts);   // 0x1590FF8
    }

    // RVA: 0x15910EC
    public void Clone(AkMIDIPost other)
    {
        AkSoundEnginePINVOKE.CSharp_AkMIDIPost_Clone(swigCPtr, getCPtr(other));   // 0x1591190
    }

    // RVA: 0x1591194
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkMIDIPost_GetSizeOf();   // 0x15911F0
    }

    // RVA: 0x15911F4
    public AkMIDIPost()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkMIDIPost(), true)
    {
    }
}
