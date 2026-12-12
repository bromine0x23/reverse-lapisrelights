// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkChannelEmitterArray（Wwise 声道发射器原生缓冲，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：元素布局 = AkTransform（OrientationFront、OrientationTop、Position）+ uint，
//        共 40 字节；写入顺序与原生结构一致。
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkChannelEmitterArray : IDisposable
{
    public IntPtr m_Buffer;          // 0x10
    private IntPtr m_Current;        // 0x18
    private uint m_MaxCount;         // 0x20
    public uint Count { get; private set; }   // 0x24

    // RVA: 0x1FCE0F8
    public AkChannelEmitterArray(uint in_Count)
    {
        m_Buffer = Marshal.AllocHGlobal((int)(in_Count * 40));   // 0x1FCE16C
        m_Current = m_Buffer;                                    // 0x1FCE170
        m_MaxCount = in_Count;                                   // 0x1FCE174
        Count = 0;
    }

    // RVA: 0x1FCE198
    public void Dispose()
    {
        if (m_Buffer != IntPtr.Zero)   // 0x1FCE1D8
        {
            Marshal.FreeHGlobal(m_Buffer);   // 0x1FCE20C
            m_Buffer = IntPtr.Zero;
            m_MaxCount = 0;
        }
    }

    // RVA: 0x1FCE224（析构函数 → Finalize）
    ~AkChannelEmitterArray()
    {
        Dispose();
    }

    // RVA: 0x1FCE28C
    public void Reset()
    {
        Count = 0;                    // 0x1FCE290
        m_Current = m_Buffer;         // 0x1FCE294
    }

    // RVA: 0x1FCE29C
    public void Add(Vector3 in_Pos, Vector3 in_Forward, Vector3 in_Top, uint in_ChannelMask)
    {
        if (Count >= m_MaxCount)   // 0x1FCE304
        {
            throw new IndexOutOfRangeException("Out of range access in AkChannelEmitterArray");   // 0x1FCE648
        }

        // 逐字段写入：先写浮点（BitConverter 转位模式后 Marshal.WriteInt32），
        // 每次写 4 字节并前移 m_Current；顺序为 Forward、Top、Pos、ChannelMask。
        Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Forward.x), 0));
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Forward.y), 0));
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Forward.z), 0));
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Top.x), 0));
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Top.y), 0));
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Top.z), 0));
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Pos.x), 0));
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Pos.y), 0));
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Pos.z), 0));
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Marshal.WriteInt32(m_Current, (int)in_ChannelMask);   // 0x1FCE5F8
        m_Current = (IntPtr)(m_Current.ToInt64() + 4);

        Count++;   // 0x1FCE624
    }
}
