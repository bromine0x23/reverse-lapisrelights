// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  PantsBillboardingController
//  来源：dump_model.json + IDA ARM64（smallbatch5.json）
// =============================================================================

using UnityEngine;

public class PantsBillboardingController : MonoBehaviour
{
    public Transform character;            // 0x18
    public float angleFov;                 // 0x20
    public float angle;                    // 0x24
    public Renderer render;                // 0x28
    private Camera billboard_camera;       // 0x30
    public Material material;              // 0x38

    // RVA: 0x19B6238
    private void Start()
    {
        if (transform == null || transform.parent == null) return;

        character = transform.parent;
        render = gameObject.GetComponent<Renderer>();

        GameObject cameraObject = GameObject.Find("Main Camera");
        if (cameraObject != null)
            billboard_camera = cameraObject.GetComponent<Camera>();
    }

    // RVA: 0x19B6300
    private void Update()
    {
        if (character == null) return;

        Vector3 right = character.transform.right;
        if (billboard_camera == null) return;

        Vector3 cameraPosition = billboard_camera.transform.position;
        Vector3 characterPosition = character.transform.position;
        Vector3 direction = (characterPosition - cameraPosition).normalized;

        angle = Vector3.Dot(-right, direction);

        if (material != null)
            material.SetFloat("_AngleConstrain", Mathf.Abs(angle));

        if (render != null)
            render.enabled = angle < angleFov;
    }

    // RVA: 0x19B64C8
    public PantsBillboardingController() : base()
    {
        angleFov = -0.1f;
    }
}
