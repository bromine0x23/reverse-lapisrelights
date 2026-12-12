// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.IBalloonLayoutProperty
//  来源：Il2CppDumper 元数据（接口方法无 RVA）
// =============================================================================

using UnityEngine;

namespace Jigbox.Components
{
    public interface IBalloonLayoutProperty
    {
        BalloonLayout BalloonLayout { get; }
        Vector2 BasePosition { get; }
        float BalloonLayoutPositionRate { get; }
        float Spacing { get; }
        Vector2 ContentPosition { get; }
        Vector2 ContentSize { get; }
        Vector2 ContentPivot { get; }
        Vector2 ContentLossyScale { get; }
        bool IsAutoLayout { get; }
        Vector2 AutoLayoutAreaPosition { get; }
        Vector2 AutoLayoutAreaSize { get; }
        Vector2 AutoLayoutAreaPivot { get; }
        Vector2 AutoLayoutAreaLossyScale { get; }
    }
}
