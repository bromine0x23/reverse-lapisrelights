// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScreenRaycastData（全局命名空间，结构体）
//  来源：dump_model.json + IDA ARM64（finger-ray.json）
// =============================================================================

using UnityEngine;

public struct ScreenRaycastData
{
    public bool Is2D;           // 0x0
    public RaycastHit Hit3D;    // 0x4
    public RaycastHit2D Hit2D;  // 0x30

    // RVA: 0x194D8B0
    public GameObject GameObject
    {
        get
        {
            if (Is2D)
            {
                if (Hit2D.collider != null) return Hit2D.collider.gameObject;
            }
            else if (Hit3D.collider != null)
            {
                return Hit3D.collider.gameObject;
            }
            return null;
        }
    }
}
