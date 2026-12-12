// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkVertexArray（Wwise 顶点数组，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;

[Obsolete]
public class AkVertexArray : AkBaseArray<AkVertex>
{
    // RVA: 0x1CBDD54
    public AkVertexArray(int count)
        : base(count)
    {
    }

    // RVA: 0x1CBDDB4（0xC）
    protected override int StructureSize
    {
        get { return AkVertex.GetSizeOf(); }
    }

    // RVA: 0x1CBDDBC（返回 null）
    protected override AkVertex CreateNewReferenceFromIntPtr(IntPtr address)
    {
        return null;
    }

    // RVA: 0x1CBDDC4（空方法）
    protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkVertex other)
    {
    }
}
