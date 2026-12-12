// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEnumFlagAttribute（Wwise 枚举位标志绘制属性，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

// dump 中另带 [AttributeUsage]，但其构造参数不在元数据中，未还原。
public class AkEnumFlagAttribute : PropertyAttribute
{
    public Type Type;   // 0x18

    // RVA: 0x1FD4C98
    public AkEnumFlagAttribute(Type type)
    {
        Type = type;   // 0x1FD4CB4
    }
}
