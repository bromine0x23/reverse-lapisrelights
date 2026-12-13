// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  World2ScreenPos
//  来源：dump_model.json + IDA ARM64（smallbatch2.json）
// =============================================================================

using UnityEngine;

public class World2ScreenPos : MonoBehaviour
{
    public Camera ARCamera;    // 0x18
    public Camera UICamera;    // 0x20
    public Transform Target;   // 0x28

    // RVA: 0x2C77110
    private void Update()
    {
        Vector3 screen = ARCamera.WorldToScreenPoint(Target.position);
        transform.position = UICamera.ScreenToWorldPoint(screen);
    }

    // RVA: 0x2C771C4
    public World2ScreenPos() : base() { }
}
