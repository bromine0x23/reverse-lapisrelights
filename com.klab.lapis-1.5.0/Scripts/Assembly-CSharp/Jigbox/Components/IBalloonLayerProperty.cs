// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.IBalloonLayerProperty
//  来源：Il2CppDumper 元数据（接口方法无 RVA）
// =============================================================================

using UnityEngine;

namespace Jigbox.Components
{
    public interface IBalloonLayerProperty
    {
        RectTransform BalloonRectTransform { get; }
        bool UseInputBlocker { get; }
        bool CloseOnClickInputBlocker { get; }
        void NoticeOnClose();
    }
}
