// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  BindEffectRender（后处理效果渲染类型标记属性，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

public class BindEffectRender : Attribute
{
    public Type renderType;   // 0x10

    // RVA: 0x199978C
    public BindEffectRender(Type renderType)
    {
        this.renderType = renderType;   // 0x19997A8
    }
}
