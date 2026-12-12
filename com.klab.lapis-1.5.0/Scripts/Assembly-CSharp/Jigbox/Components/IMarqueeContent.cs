// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.IMarqueeContent
//  来源：Il2CppDumper 元数据（接口方法无 RVA）
// =============================================================================

using System;

namespace Jigbox.Components
{
    public interface IMarqueeContent
    {
        int MarginFront { get; }
        int MarginBack { get; }
        Action OnMarginChanged { get; set; }
    }
}
