// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkMIDIPostArray（MIDI Post 原生缓冲区，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkMIDIPostArray
{
    private readonly int m_Count;    // 0x10
    private readonly int SIZE_OF;    // 0x14
    private IntPtr m_Buffer;         // 0x18

    // RVA: 0x1591268
    public AkMIDIPostArray(int size)
    {
        SIZE_OF = AkSoundEnginePINVOKE.CSharp_AkMIDIPost_GetSizeOf();   // 0x15912CC
        m_Buffer = IntPtr.Zero;                                        // 0x15912D8
        m_Count = size;                                                // 0x15912E0
        m_Buffer = Marshal.AllocHGlobal(SIZE_OF * size);               // 0x1591314
    }

    // RVA: 0x1591328
    public AkMIDIPost this[int index]
    {
        get
        {
            if (m_Count <= index)   // 0x159136C
            {
                throw new IndexOutOfRangeException("Out of range access in AkMIDIPostArray");
            }

            return new AkMIDIPost(GetObjectPtr(index), false);   // 0x15913C8
        }
        // RVA: 0x1591444
        set
        {
            if (m_Count <= index)   // 0x159148C
            {
                throw new IndexOutOfRangeException("Out of range access in AkMIDIPostArray");
            }

            AkSoundEnginePINVOKE.CSharp_AkMIDIPost_Clone(GetObjectPtr(index), AkMIDIPost.getCPtr(value));   // 0x1591518
        }
    }

    // RVA: 0x1591558（析构函数 → Finalize）
    ~AkMIDIPostArray()
    {
        Marshal.FreeHGlobal(m_Buffer);   // 0x15915B8
        m_Buffer = IntPtr.Zero;          // 0x15915BC
    }

    // RVA: 0x1591614
    public void PostOnEvent(uint in_eventID, GameObject gameObject)
    {
        ulong id = AkSoundEngine.GetAkGameObjectID(gameObject);   // 0x1591678
        AkSoundEngine.PreGameObjectAPICall(gameObject, id);       // 0x1591688

        AkSoundEnginePINVOKE.CSharp_AkMIDIPost_PostOnEvent(m_Buffer, in_eventID, id, (uint)m_Count);   // 0x15916D4
    }

    // RVA: 0x15916D8
    public void PostOnEvent(uint in_eventID, GameObject gameObject, int count)
    {
        if (m_Count <= count)   // 0x1591728
        {
            throw new IndexOutOfRangeException("Out of range access in AkMIDIPostArray");
        }

        ulong id = AkSoundEngine.GetAkGameObjectID(gameObject);   // 0x1591750
        AkSoundEngine.PreGameObjectAPICall(gameObject, id);       // 0x1591760

        AkSoundEnginePINVOKE.CSharp_AkMIDIPost_PostOnEvent(m_Buffer, in_eventID, id, (uint)count);   // 0x15917AC
    }

    // RVA: 0x15917EC
    public IntPtr GetBuffer()
    {
        return m_Buffer;
    }

    // RVA: 0x15917F4
    public int Count()
    {
        return m_Count;
    }

    // RVA: 0x1591408
    private IntPtr GetObjectPtr(int index)
    {
        return new IntPtr(m_Buffer.ToInt64() + SIZE_OF * index);   // 0x1591440
    }
}
