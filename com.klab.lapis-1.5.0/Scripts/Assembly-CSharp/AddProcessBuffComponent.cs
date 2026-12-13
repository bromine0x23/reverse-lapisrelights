// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AddProcessBuffComponent
//  来源：dump_model.json + IDA ARM64（smallbatch6.json）
// =============================================================================

using SeanLib.PostProcessV2;
using UnityEngine;

public class AddProcessBuffComponent : MonoBehaviour
{
    // RVA: 0x163BB54
    private void Awake()
    {
        if (Camera.main != null && Camera.main.gameObject != null)
        {
            ProcessBuffer buffer = Camera.main.gameObject.AddComponent<ProcessBuffer>();
            buffer.ScreenCap = true;
        }
    }

    // RVA: 0x163BC54
    public AddProcessBuffComponent() : base() { }
}
