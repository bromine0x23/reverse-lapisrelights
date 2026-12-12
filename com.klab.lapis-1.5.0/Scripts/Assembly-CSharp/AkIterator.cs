// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkIterator（Wwise 播放列表迭代器 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkIterator : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1FDCB58
    internal AkIterator(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1FDCB98
    internal static IntPtr getCPtr(AkIterator obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1FDCBE8
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FDCC1C（析构函数 → Finalize）
    ~AkIterator()
    {
        Dispose();
    }

    // RVA: 0x1FDCC8C
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkIterator(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FDCDB8
    public AkPlaylistItem pItem
    {
        set { AkSoundEnginePINVOKE.CSharp_AkIterator_pItem_set(swigCPtr, AkPlaylistItem.getCPtr(value)); }
        // RVA: 0x1FDCE48
        get
        {
            IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkIterator_pItem_get(swigCPtr);   // 0x1FDCEA8

            // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x1FDCEB8）。
            return cPtr == IntPtr.Zero ? null : new AkPlaylistItem(cPtr, false);
        }
    }

    // RVA: 0x1FDCEF8（返回对象不拥有原生内存，swigCMemOwn=false）
    public AkIterator NextIter()
    {
        return new AkIterator(AkSoundEnginePINVOKE.CSharp_AkIterator_NextIter(swigCPtr), false);
    }

    // RVA: 0x1FDCF98
    public AkIterator PrevIter()
    {
        return new AkIterator(AkSoundEnginePINVOKE.CSharp_AkIterator_PrevIter(swigCPtr), false);
    }

    // RVA: 0x1FDD038（无判空）
    public AkPlaylistItem GetItem()
    {
        return new AkPlaylistItem(AkSoundEnginePINVOKE.CSharp_AkIterator_GetItem(swigCPtr), false);
    }

    // RVA: 0x1FDD0D8
    public bool IsEqualTo(AkIterator in_rOp)
    {
        return AkSoundEnginePINVOKE.CSharp_AkIterator_IsEqualTo(swigCPtr, getCPtr(in_rOp));
    }

    // RVA: 0x1FDD180
    public bool IsDifferentFrom(AkIterator in_rOp)
    {
        return AkSoundEnginePINVOKE.CSharp_AkIterator_IsDifferentFrom(swigCPtr, getCPtr(in_rOp));
    }

    // RVA: 0x1FDD228
    public AkIterator()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkIterator();
        swigCMemOwn = true;
    }
}
