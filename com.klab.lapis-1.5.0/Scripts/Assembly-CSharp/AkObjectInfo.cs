// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkObjectInfo（Wwise 对象层级信息 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkObjectInfo : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1593ECC
    internal AkObjectInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1593F0C
    internal static IntPtr getCPtr(AkObjectInfo obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1593F5C
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1593F90（析构函数 → Finalize）
    ~AkObjectInfo()
    {
        Dispose();
    }

    // RVA: 0x1594000
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkObjectInfo(swigCPtr);   // 0x1594098
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x159412C
    public uint objID
    {
        set { AkSoundEnginePINVOKE.CSharp_AkObjectInfo_objID_set(swigCPtr, value); }
        // RVA: 0x15941A8
        get { return AkSoundEnginePINVOKE.CSharp_AkObjectInfo_objID_get(swigCPtr); }
    }

    // RVA: 0x1594214
    public uint parentID
    {
        set { AkSoundEnginePINVOKE.CSharp_AkObjectInfo_parentID_set(swigCPtr, value); }
        // RVA: 0x1594290
        get { return AkSoundEnginePINVOKE.CSharp_AkObjectInfo_parentID_get(swigCPtr); }
    }

    // RVA: 0x15942FC
    public int iDepth
    {
        set { AkSoundEnginePINVOKE.CSharp_AkObjectInfo_iDepth_set(swigCPtr, value); }
        // RVA: 0x1594378
        get { return AkSoundEnginePINVOKE.CSharp_AkObjectInfo_iDepth_get(swigCPtr); }
    }

    // RVA: 0x15943E4
    public void Clear()
    {
        AkSoundEnginePINVOKE.CSharp_AkObjectInfo_Clear(swigCPtr);
    }

    // RVA: 0x1594450
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkObjectInfo_GetSizeOf();
    }

    // RVA: 0x15944B0
    public void Clone(AkObjectInfo other)
    {
        AkSoundEnginePINVOKE.CSharp_AkObjectInfo_Clone(swigCPtr, getCPtr(other));
    }

    // RVA: 0x1594558
    public AkObjectInfo()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkObjectInfo();   // 0x15945B0
        swigCMemOwn = true;
    }
}
