// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkPositionArray（Wwise 多位置原生缓冲，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：元素布局 = 3×Vector3（Forward、Top、Pos），共 36 字节。
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkPositionArray : IDisposable
{
    public IntPtr m_Buffer;          // 0x10
    private IntPtr m_Current;        // 0x18
    private uint m_MaxCount;         // 0x20
    public uint Count { get; private set; }   // 0x24

    // RVA: 0x15991E4
    public AkPositionArray(uint in_Count)
    {
        m_Buffer = Marshal.AllocHGlobal((int)(in_Count * 36));   // 0x1599258
        m_Current = m_Buffer;                                    // 0x159925C
        m_MaxCount = in_Count;                                   // 0x1599260
        Count = 0;
    }

    // RVA: 0x1599284
    public void Dispose()
    {
        if (m_Buffer != IntPtr.Zero)   // 0x15992C4
        {
            Marshal.FreeHGlobal(m_Buffer);   // 0x15992F8
            m_Buffer = IntPtr.Zero;
            m_MaxCount = 0;
        }
    }

    // RVA: 0x1599310（析构函数 → Finalize）
    ~AkPositionArray()
    {
        Dispose();
    }

    // RVA: 0x1599378
    public void Reset()
    {
        Count = 0;                    // 0x159937C
        m_Current = m_Buffer;         // 0x1599380
    }

    // RVA: 0x1599388
    public void Add(Vector3 in_Pos, Vector3 in_Forward, Vector3 in_Top)
    {
        if (Count >= m_MaxCount)   // 0x15993EC
        {
            throw new IndexOutOfRangeException("Out of range access in AkPositionArray");   // 0x1599708
        }

        // 逐字段写入浮点（BitConverter 转位模式后 Marshal.WriteInt32），
        // 顺序为 Forward、Top、Pos；每次写 4 字节并前移 m_Current。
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

        Count++;   // 0x15996E0
    }
}
