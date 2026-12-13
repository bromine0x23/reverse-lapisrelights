// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AutoRotation
//  来源：dump_model.json + IDA ARM64（smallbatch7.json）
// =============================================================================

using UnityEngine;

public class AutoRotation : MonoBehaviour
{
    public float[] speedSingle;   // 0x18
    public float agent;           // 0x20
    public float speedTotal;      // 0x24

    // RVA: 0x198C510
    private void Start()
    {
        agent = 0f;
    }

    // RVA: 0x198C518
    private void Update()
    {
        agent += Time.deltaTime * speedTotal;

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child != null)
                child.localEulerAngles = new Vector3(0f, agent * speedSingle[0], 0f);
        }
    }

    // RVA: 0x198C67C
    public AutoRotation() : base() { }
}
