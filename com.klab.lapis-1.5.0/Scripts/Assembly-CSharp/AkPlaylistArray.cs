// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkPlaylistArray（Wwise 播放列表容器 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkPlaylistArray : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1596FD8
    internal AkPlaylistArray(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x15977C4
    internal static IntPtr getCPtr(AkPlaylistArray obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x15970FC
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1597198（析构函数 → Finalize）
    ~AkPlaylistArray()
    {
        Dispose();
    }

    // RVA: 0x159733C
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkPlaylistArray(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1597814
    public AkPlaylistArray()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkPlaylistArray();
        swigCMemOwn = true;
    }

    // RVA: 0x1597898
    public AkIterator Begin()
    {
        return new AkIterator(AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Begin(swigCPtr), true);
    }

    // RVA: 0x1597938
    public AkIterator End()
    {
        return new AkIterator(AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_End(swigCPtr), true);
    }

    // RVA: 0x15979D8
    public AkIterator FindEx(AkPlaylistItem in_Item)
    {
        return new AkIterator(
            AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_FindEx(swigCPtr, AkPlaylistItem.getCPtr(in_Item)), true);
    }

    // RVA: 0x1597B04
    public AkIterator Erase(AkIterator in_rIter)
    {
        return new AkIterator(
            AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Erase__SWIG_0(swigCPtr, AkIterator.getCPtr(in_rIter)), true);
    }

    // RVA: 0x1597BC8
    public void Erase(uint in_uIndex)
    {
        AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Erase__SWIG_1(swigCPtr, in_uIndex);
    }

    // RVA: 0x1597C44
    public AkIterator EraseSwap(AkIterator in_rIter)
    {
        return new AkIterator(
            AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_EraseSwap(swigCPtr, AkIterator.getCPtr(in_rIter)), true);
    }

    // RVA: 0x1597D08
    public bool IsGrowingAllowed()
    {
        return AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_IsGrowingAllowed(swigCPtr);
    }

    // RVA: 0x1597D74
    public AKRESULT Reserve(uint in_ulReserve)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Reserve(swigCPtr, in_ulReserve);
    }

    // RVA: 0x1597DF0
    public uint Reserved()
    {
        return AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Reserved(swigCPtr);
    }

    // RVA: 0x1597E5C
    public void Term()
    {
        AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Term(swigCPtr);
    }

    // RVA: 0x1597EC8
    public uint Length()
    {
        return AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Length(swigCPtr);
    }

    // RVA: 0x1597F34
    public AkPlaylistItem Data()
    {
        IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Data(swigCPtr);

        // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x1597FA4）。
        return cPtr == IntPtr.Zero ? null : new AkPlaylistItem(cPtr, false);
    }

    // RVA: 0x1598024
    public bool IsEmpty()
    {
        return AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_IsEmpty(swigCPtr);
    }

    // RVA: 0x1598090
    public AkPlaylistItem Exists(AkPlaylistItem in_Item)
    {
        IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Exists(
            swigCPtr, AkPlaylistItem.getCPtr(in_Item));

        // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x1598138）。
        return cPtr == IntPtr.Zero ? null : new AkPlaylistItem(cPtr, false);
    }

    // RVA: 0x159817C
    public AkPlaylistItem AddLast()
    {
        IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_AddLast__SWIG_0(swigCPtr);

        // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x15981EC）。
        return cPtr == IntPtr.Zero ? null : new AkPlaylistItem(cPtr, false);
    }

    // RVA: 0x159822C
    public AkPlaylistItem AddLast(AkPlaylistItem in_rItem)
    {
        IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_AddLast__SWIG_1(
            swigCPtr, AkPlaylistItem.getCPtr(in_rItem));

        // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x15982D4）。
        return cPtr == IntPtr.Zero ? null : new AkPlaylistItem(cPtr, false);
    }

    // RVA: 0x1598318（无判空）
    public AkPlaylistItem Last()
    {
        return new AkPlaylistItem(AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Last(swigCPtr), false);
    }

    // RVA: 0x15983B8
    public void RemoveLast()
    {
        AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_RemoveLast(swigCPtr);
    }

    // RVA: 0x1598424
    public AKRESULT Remove(AkPlaylistItem in_rItem)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Remove(
            swigCPtr, AkPlaylistItem.getCPtr(in_rItem));
    }

    // RVA: 0x15984CC
    public AKRESULT RemoveSwap(AkPlaylistItem in_rItem)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_RemoveSwap(
            swigCPtr, AkPlaylistItem.getCPtr(in_rItem));
    }

    // RVA: 0x1598574
    public void RemoveAll()
    {
        AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_RemoveAll(swigCPtr);
    }

    // RVA: 0x15985E0（无判空）
    public AkPlaylistItem ItemAtIndex(uint uiIndex)
    {
        return new AkPlaylistItem(
            AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_ItemAtIndex(swigCPtr, uiIndex), false);
    }

    // RVA: 0x1598690
    public AkPlaylistItem Insert(uint in_uIndex)
    {
        IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Insert(swigCPtr, in_uIndex);

        // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x159870C）。
        return cPtr == IntPtr.Zero ? null : new AkPlaylistItem(cPtr, false);
    }

    // RVA: 0x1598750
    public bool GrowArray()
    {
        return AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_GrowArray__SWIG_0(swigCPtr);
    }

    // RVA: 0x15987BC
    public bool GrowArray(uint in_uGrowBy)
    {
        return AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_GrowArray__SWIG_1(swigCPtr, in_uGrowBy);
    }

    // RVA: 0x1598838
    public bool Resize(uint in_uiSize)
    {
        return AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Resize(swigCPtr, in_uiSize);
    }

    // RVA: 0x15988B4
    public void Transfer(AkPlaylistArray in_rSource)
    {
        AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Transfer(swigCPtr, getCPtr(in_rSource));
    }

    // RVA: 0x159895C
    public AKRESULT Copy(AkPlaylistArray in_rSource)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkPlaylistArray_Copy(swigCPtr, getCPtr(in_rSource));
    }
}
