// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  CameraFovChange
//  来源：dump_model.json + IDA ARM64（smallbatch2.json）
// =============================================================================

using UnityEngine;

public class CameraFovChange : MonoBehaviour
{
    public float width;    // 0x18
    public float height;   // 0x1C
    public float r;        // 0x20
    private float fov;     // 0x24
    private Camera cam;    // 0x28

    // RVA: 0x19A3D10
    private void Awake()
    {
        cam = GetComponent<Camera>();

        if (fov < 0f)
        {
            float aspect = (Screen.width / (float)Screen.height);
            float target = width / height / aspect * r;
            fov = Mathf.Max(cam.fieldOfView, cam.fieldOfView * target);
        }
    }

    // RVA: 0x19A3E04
    private void LateUpdate()
    {
        float aspect = (Screen.width / (float)Screen.height);
        float target = width / height / aspect * r;
        fov = Mathf.Max(cam.fieldOfView, cam.fieldOfView * target);
        cam.fieldOfView = fov;
    }

    // RVA: 0x19A3EE4
    public CameraFovChange() : base()
    {
        width = 16f;
        height = 9f;
        r = 1f;
        fov = -1f;
    }
}
