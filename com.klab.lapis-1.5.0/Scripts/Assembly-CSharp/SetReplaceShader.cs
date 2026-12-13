// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SetReplaceShader
//  来源：dump_model.json + IDA ARM64（smallbatch6.json）
// =============================================================================

using UnityEngine;

public class SetReplaceShader : MonoBehaviour
{
    public Shader shader;   // 0x18

    // RVA: 0x17D5F3C
    private void Start()
    {
        Camera cam = GetComponent<Camera>();
        cam.SetReplacementShader(shader, "RenderType");
    }

    // RVA: 0x17D5FAC
    private void OnValidate()
    {
        Camera cam = GetComponent<Camera>();
        cam.SetReplacementShader(shader, "RenderType");
    }

    // RVA: 0x17D601C
    public SetReplaceShader() : base() { }
}
