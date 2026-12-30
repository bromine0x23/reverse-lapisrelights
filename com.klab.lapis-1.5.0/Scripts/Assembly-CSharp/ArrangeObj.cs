// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArrangeObj
//  来源：dump_model.json + IDA ARM64（0x198AFC8 / 0x198AFD4）
// =============================================================================

using UnityEngine;

public class ArrangeObj : MonoBehaviour
{
    public GameObject light;            // 0x18
    public Vector3 objPos;              // 0x20
    public Vector3 objShift;            // 0x2C
    public Quaternion currentRotation;  // 0x38
    [UnityEngine.SerializeField] public float radian;                // 0x48
    public int mode;                    // 0x4C

    // RVA: 0x198AFC8
    private void Start()
    {
        mode = 1;
    }

    // RVA: 0x198AFD4
    protected void OnValidate()
    {
        if (mode == 1)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                child.localPosition = objPos + objShift * i;
            }
        }
        else if (mode == 2)
        {
            int count = transform.childCount;
            for (int i = 0; i < count; i++)
            {
                Transform child = transform.GetChild(i);
                float angle = i * (360f / count) * 0.0174532924f;
                objShift = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radian;
                child.localPosition = objPos + objShift;
                child.LookAt(transform.position, transform.up);
            }
        }
    }

    // RVA: 0x198B35C
    public ArrangeObj() : base()
    {
        radian = 1f;
        mode = 1;
    }
}
