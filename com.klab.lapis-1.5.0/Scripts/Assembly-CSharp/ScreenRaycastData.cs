// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScreenRaycastData（FingerGestures 低层射线命中数据，全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so
//  已还原：字段 Is2D / Hit3D / Hit2D、get_GameObject(0x194D8B0)。
// =============================================================================

using UnityEngine;

public struct ScreenRaycastData
{
    public bool Is2D;          // 0x0
    public RaycastHit Hit3D;   // 0x4
    public RaycastHit2D Hit2D; // 0x30

    // RVA: 0x194D8B0
    public GameObject GameObject
    {
        get
        {
            Component collider = Is2D ? (Component)Hit2D.collider : (Component)Hit3D.collider;
            return collider ? collider.gameObject : null;   // 0x194D92C（Object.op_Implicit）
        }
    }
}
