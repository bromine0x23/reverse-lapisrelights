// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkBaseArray<T>（Wwise 原生数组基类，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（泛型实例共享实现）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public abstract class AkBaseArray<T> : IDisposable
{
    private int capacity;    // 0x10（<Capacity>k__BackingField）
    private IntPtr m_Buffer; // 0x18

    // RVA: 0x28CC2AC
    public int Capacity
    {
        get { return capacity; }
        // RVA: 0x28CC2B4
        private set { capacity = value; }
    }

    protected abstract int StructureSize { get; }

    // RVA: 0x28CBFCC
    public AkBaseArray(int capacity)
    {
        m_Buffer = Marshal.AllocHGlobal(StructureSize * capacity);   // 0x28CC05C
        if (m_Buffer != IntPtr.Zero)                                 // 0x28CC06C
        {
            Capacity = capacity;                                     // 0x28CC088
            for (int i = 0; i < capacity; i++)                       // 0x28CC090
            {
                DefaultConstructAtIntPtr(GetObjectPtr(i));           // 0x28CC0C8
            }
        }
    }

    // RVA: 0x28CC0EC
    public void Dispose()
    {
        if (m_Buffer != IntPtr.Zero)                                 // 0x28CC134
        {
            for (int i = 0; i < Count(); i++)                        // 0x28CC154
            {
                ReleaseAllocatedMemoryFromReferenceAtIntPtr(GetObjectPtr(i));   // 0x28CC18C
            }

            Marshal.FreeHGlobal(m_Buffer);                           // 0x28CC1E0
            m_Buffer = IntPtr.Zero;                                  // 0x28CC1E4
            Capacity = 0;                                            // 0x28CC20C
        }
    }

    // RVA: 0x28CC220（析构函数 → Finalize）
    ~AkBaseArray()
    {
        Dispose();
    }

    // RVA: 0x28CC2BC
    public virtual int Count()
    {
        return Capacity;   // 0x28CC2D0
    }

    // RVA: 0x28CC2E0（空方法）
    protected virtual void DefaultConstructAtIntPtr(IntPtr address)
    {
    }

    // RVA: 0x28CC2E4（空方法）
    protected virtual void ReleaseAllocatedMemoryFromReferenceAtIntPtr(IntPtr address)
    {
    }

    protected abstract T CreateNewReferenceFromIntPtr(IntPtr address);
    protected abstract void CloneIntoReferenceFromIntPtr(IntPtr address, T other);

    // RVA: 0x28CC2E8
    public T this[int index]
    {
        get { return CreateNewReferenceFromIntPtr(GetObjectPtr(index)); }          // 0x28CC328
        // RVA: 0x28CC330
        set { CloneIntoReferenceFromIntPtr(GetObjectPtr(index), value); }         // 0x28CC378
    }

    // RVA: 0x28CC380
    public IntPtr GetBuffer()
    {
        return m_Buffer;
    }

    // RVA: 0x28CC388
    protected IntPtr GetObjectPtr(int index)
    {
        if (Count() <= index)   // 0x28CC3E4
        {
            throw new IndexOutOfRangeException("Out of range access in " + GetType().Name);   // 0x28CC470
        }

        return new IntPtr(m_Buffer.ToInt64() + StructureSize * index);   // 0x28CC424
    }
}
