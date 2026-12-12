// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.IMarqueeView
//  来源：Il2CppDumper 元数据（接口方法无 RVA）
// =============================================================================

using System;
using UnityEngine;

namespace Jigbox.Components
{
    public interface IMarqueeView : IMarqueeViewProperty
    {
        Action CompleteLayoutCallback { get; set; }
        void MarkLayoutForRebuild();
        void AddContent(GameObject content);
    }
}
