// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScreenRaycaster（全局命名空间）
//  来源：dump_model.json + IDA ARM64（finger-ray.json）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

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
            Cameras = new List<Camera>(new Camera[] { Camera.main });
    }

    // RVA: 0x194DAAC
    public bool Raycast(Vector2 screenPos, out ScreenRaycastData hitData)
    {
        for (int i = 0; i < Cameras.Count; i++)
        {
            Camera camera = Cameras[i];
            if (camera != null && camera.enabled && camera.gameObject.activeInHierarchy)
            {
                if (Raycast(camera, screenPos, out hitData)) return true;
            }
        }
        hitData = default;
        return false;
    }

    // RVA: 0x194DBF0
    private bool Raycast(Camera cam, Vector2 screenPos, out ScreenRaycastData hitData)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        hitData = default;

        if (UsePhysics2D && cam.orthographic)
        {
            hitData.Hit2D = Physics2D.Raycast(ray.origin, Vector2.zero,
                float.PositiveInfinity, ~(int)IgnoreLayerMask);
            if (hitData.Hit2D.collider != null)
            {
                hitData.Is2D = true;
                return true;
            }
        }

        hitData.Is2D = false;
        if (RayThickness > 0f)
        {
            return Physics.SphereCast(ray, RayThickness * 0.5f, out hitData.Hit3D,
                float.PositiveInfinity, ~(int)IgnoreLayerMask);
        }
        return Physics.Raycast(ray, out hitData.Hit3D, float.PositiveInfinity, ~(int)IgnoreLayerMask);
    }

    // RVA: 0x194DEB8
    public ScreenRaycaster() : base()
    {
        VisualizeRaycasts = true;
        UsePhysics2D = true;
    }
}
