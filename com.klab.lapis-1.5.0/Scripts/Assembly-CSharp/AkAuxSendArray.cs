// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAuxSendArray（最多 4 条 AuxSend 的原生缓冲区包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 16 个成员。
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkAuxSendArray : IDisposable
{
    private const int MAX_COUNT = 4;

    private readonly int SIZE_OF_AKAUXSENDVALUE;   // 0x10
    private IntPtr m_Buffer;                       // 0x18
    private int m_Count;                           // 0x20

    // RVA: 0x1FC530C
    public AkAuxSendArray()
    {
        SIZE_OF_AKAUXSENDVALUE = AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_GetSizeOf();   // 0x1FC5368
        m_Buffer = Marshal.AllocHGlobal(SIZE_OF_AKAUXSENDVALUE * MAX_COUNT);               // 0x1FC53A8
        m_Count = 0;                                                                       // 0x1FC53AC
    }

    // RVA: 0x1FC53BC
    public AkAuxSendValue this[int index]
    {
        get
        {
            if (m_Count <= index)     // 0x1FC5400
            {
                throw new IndexOutOfRangeException("Out of range access in AkAuxSendArray");
            }

            return new AkAuxSendValue(GetObjectPtr(index), false);   // 0x1FC5460
        }
    }

    // RVA: 0x1FC551C
    public bool isFull
    {
        get
        {
            if (m_Count > MAX_COUNT - 1)   // 0x1FC5558
            {
                return true;
            }

            return m_Buffer == IntPtr.Zero;   // 0x1FC5570
        }
    }

    // RVA: 0x1FC5584
    public void Dispose()
    {
        if (m_Buffer != IntPtr.Zero)          // 0x1FC55C4
        {
            Marshal.FreeHGlobal(m_Buffer);    // 0x1FC55F8
            m_Buffer = IntPtr.Zero;           // 0x1FC55FC
            m_Count = 0;                      // 0x1FC5600
        }
    }

    // RVA: 0x1FC5610（析构函数 → Finalize）
    ~AkAuxSendArray()
    {
        Dispose();
    }

    // RVA: 0x1FC5678
    public void Reset()
    {
        m_Count = 0;   // 0x1FC5678
    }

    // RVA: 0x1FC5680
    public bool Add(GameObject in_listenerGameObj, uint in_AuxBusID, float in_fValue)
    {
        if (isFull)                                          // 0x1FC56D0
        {
            return false;
        }

        ulong id = AkSoundEngine.GetAkGameObjectID(in_listenerGameObj);   // 0x1FC5730
        AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_Set(
            GetObjectPtr(m_Count), id, in_AuxBusID, in_fValue);           // 0x1FC5770

        m_Count++;                                           // 0x1FC5780
        return true;
    }

    // RVA: 0x1FC5798
    public bool Add(uint in_AuxBusID, float in_fValue)
    {
        if (isFull)                                          // 0x1FC57E4
        {
            return false;
        }

        AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_Set(
            GetObjectPtr(m_Count), ulong.MaxValue, in_AuxBusID, in_fValue);   // 0x1FC5850

        m_Count++;                                           // 0x1FC5860
        return true;
    }

    // RVA: 0x1FC5878
    public bool Contains(GameObject in_listenerGameObj, uint in_AuxBusID)
    {
        if (m_Buffer == IntPtr.Zero)     // 0x1FC58D8
        {
            return false;
        }

        for (int i = 0; i < m_Count; i++)   // 0x1FC58E4
        {
            if (AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_IsSame(
                    GetObjectPtr(i),
                    AkSoundEngine.GetAkGameObjectID(in_listenerGameObj),
                    in_AuxBusID))       // 0x1FC5978
            {
                return true;
            }
        }

        return false;                    // 0x1FC5990
    }

    // RVA: 0x1FC59B8
    public bool Contains(uint in_AuxBusID)
    {
        if (m_Buffer == IntPtr.Zero)     // 0x1FC5A0C
        {
            return false;
        }

        for (int i = 0; i < m_Count; i++)   // 0x1FC5A18
        {
            if (AkSoundEnginePINVOKE.CSharp_AkAuxSendValue_IsSame(
                    GetObjectPtr(i), ulong.MaxValue, in_AuxBusID))   // 0x1FC5A78
            {
                return true;
            }
        }

        return false;                    // 0x1FC5A90
    }

    // RVA: 0x1FC5AB0
    public AKRESULT SetValues(GameObject gameObject)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectAuxSendValues(
            AkSoundEngine.GetAkGameObjectID(gameObject), m_Buffer, (uint)m_Count);   // 0x1FC5B64
    }

    // RVA: 0x1FC5B68
    public AKRESULT GetValues(GameObject gameObject)
    {
        uint count = MAX_COUNT;          // 0x1FC5BB4
        AKRESULT result = (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetGameObjectAuxSendValues(
            AkSoundEngine.GetAkGameObjectID(gameObject), m_Buffer, ref count);       // 0x1FC5C14

        m_Count = (int)count;            // 0x1FC5C1C
        return result;
    }

    // RVA: 0x1FC5C30
    public IntPtr GetBuffer()
    {
        return m_Buffer;
    }

    // RVA: 0x1FC5C38
    public int Count()
    {
        return m_Count;
    }

    // RVA: 0x1FC54A0
    private IntPtr GetObjectPtr(int index)
    {
        return new IntPtr(m_Buffer.ToInt64() + SIZE_OF_AKAUXSENDVALUE * index);   // 0x1FC54D8
    }
}
