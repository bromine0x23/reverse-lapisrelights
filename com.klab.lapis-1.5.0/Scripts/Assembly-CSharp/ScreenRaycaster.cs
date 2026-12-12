// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScreenRaycaster（FingerGestures 屏幕射线检测器，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：Start(0x194D9C0)、Raycast(Vector2)(0x194DAAC)、
//          Raycast(Camera)(0x194DBF0)、ctor(0x194DEB8)。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("FingerGestures/Screen Raycaster")]
public class ScreenRaycaster : MonoBehaviour
{
    public List<Camera> Cameras;        // 0x18
    public LayerMask IgnoreLayerMask;   // 0x20
    public float RayThickness;          // 0x24
    public bool VisualizeRaycasts;      // 0x28
    public bool UsePhysics2D;           // 0x29

    // RVA: 0x194D9C0
    private void Start()
    {
        if (Cameras == null || Cameras.Count == 0)
        {
            Cameras = new List<Camera> { Camera.main };   // 0x194DA24/0x194DA78
        }
    }

    // RVA: 0x194DAAC
    public bool Raycast(Vector2 screenPos, out ScreenRaycastData hitData)
    {
        if (Cameras != null)
        {
            for (int i = 0; i < Cameras.Count; i++)    // 0x194DB0C
            {
                Camera cam = Cameras[i];
                if (cam != null && cam.enabled && cam.gameObject.activeInHierarchy)   // 0x194DB58–0x194DB8C
                {
                    if (Raycast(cam, screenPos, out hitData))
                    {
                        return true;
                    }
                }
            }
        }

        hitData = default(ScreenRaycastData);          // 0x194DBC8
        return false;
    }

    // RVA: 0x194DBF0
    private bool Raycast(Camera cam, Vector2 screenPos, out ScreenRaycastData hitData)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);     // 0x194DC8C
        hitData = default(ScreenRaycastData);          // 0x194DCAC

        if (UsePhysics2D && cam.orthographic)          // 0x194DCB0/0x194DCC0
        {
            RaycastHit2D hit = Physics2D.Raycast(
                ray.origin, Vector2.zero, float.PositiveInfinity, ~IgnoreLayerMask);   // 0x194DD7C

            if (hit.collider)                          // 0x194DDCC
            {
                hitData.Is2D = true;                   // 0x194DDD8
                hitData.Hit2D = hit;                   // 0x194DD94
                return true;                           // 0x194DDE8
            }
        }

        hitData.Is2D = false;                          // 0x194DDE0

        if (RayThickness > 0f)                         // 0x194DDE8
        {
            return Physics.SphereCast(ray.origin, RayThickness * 0.5f, ray.direction,
                out hitData.Hit3D, float.PositiveInfinity, ~IgnoreLayerMask);   // 0x194DE40
        }

        return Physics.Raycast(ray.origin, ray.direction,
            out hitData.Hit3D, float.PositiveInfinity, ~IgnoreLayerMask);       // 0x194DE90
    }

    // RVA: 0x194DEB8
    public ScreenRaycaster()
    {
        VisualizeRaycasts = true;   // 0x194DEC0（0x101 → 0x28/0x29）
        UsePhysics2D = true;
    }
}
