// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ObjectScaleResolution
//  来源：dump_model.json + IDA ARM64（smallbatch2.json）
// =============================================================================

using UnityEngine;

public class ObjectScaleResolution : MonoBehaviour
{
    public float ratio;          // 0x18
    private Vector3 scale;       // 0x1C
    public bool isSpine;         // 0x28

    // RVA: 0x16A655C
    private void Awake()
    {
        scale = transform.localScale;
    }

    // RVA: 0x16A6598
    private void Update()
    {
        ratio = (float)Screen.height / Screen.width;
        Vector3 s = scale * ratio * this.ratio;
        float spineScale = isSpine ? 0.01f : 1f;
        transform.localScale = s * spineScale;
    }

    // RVA: 0x16A66D4
    public ObjectScaleResolution() : base()
    {
        ratio = 1.78f;
        isSpine = true;
    }
}
