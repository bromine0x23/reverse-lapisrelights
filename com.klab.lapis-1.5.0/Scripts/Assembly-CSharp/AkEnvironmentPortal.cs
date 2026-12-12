// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEnvironmentPortal（Wwise 环境门户，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 4 个方法。
// =============================================================================

using UnityEngine;

[AddComponentMenu("Wwise/AkEnvironmentPortal")]
[RequireComponent(typeof(BoxCollider))]
[ExecuteInEditMode]
public class AkEnvironmentPortal : MonoBehaviour
{
    public const int MAX_ENVIRONMENTS_PER_PORTAL = 2;

    public Vector3 axis;                     // 0x18
    public AkEnvironment[] environments;     // 0x28
    private BoxCollider m_BoxCollider;       // 0x30

    // RVA: 0x1FD5030
    private BoxCollider BoxCollider
    {
        get
        {
            if (!m_BoxCollider)                          // 0x1FD5094
            {
                m_BoxCollider = GetComponent<BoxCollider>();   // 0x1FD50B4
            }

            return m_BoxCollider;
        }
    }

    // RVA: 0x1FD50C4
    public bool EnvironmentsShareAuxBus
    {
        get
        {
            if (environments[0] == null)                 // 0x1FD513C
            {
                return environments[1] == null;          // 0x1FD5190
            }

            if (environments[1] == null)                 // 0x1FD51B0
            {
                return false;                            // 0x1FD51B8
            }

            if (environments[0].data == null)            // 0x1FD51FC
            {
                return environments[1].data == null;     // 0x1FD5200
            }

            if (environments[1].data == null)            // 0x1FD51FC
            {
                return false;
            }

            return environments[0].data.Id == environments[1].data.Id;   // 0x1FD5244
        }
    }

    // RVA: 0x1FD5268
    public float GetAuxSendValueForPosition(Vector3 in_position, int index)
    {
        Vector3 scaledSize = Vector3.Scale(BoxCollider.size, transform.lossyScale);   // 0x1FD534C
        float axisLength = Vector3.Dot(scaledSize, axis);                             // 0x1FD535C

        Vector3 direction = Vector3.Normalize(transform.rotation * axis);             // 0x1FD53DC
        Vector3 center = transform.position - direction * (axisLength * 0.5f);        // 0x1FD5448

        float projected = Vector3.Dot(in_position - center, direction);               // 0x1FD5478
        float clamped = Mathf.Clamp(projected, 0f, axisLength);                       // 0x1FD54B0

        float value = index == 0 ? axisLength - clamped : clamped;                    // 0x1FD54C8
        return (value * value) / (axisLength * axisLength);                            // 0x1FD54EC
    }

    // RVA: 0x1FD54F8
    public AkEnvironmentPortal()
    {
        axis = Vector3.right;                                            // 0x1FD5554
        environments = new AkEnvironment[MAX_ENVIRONMENTS_PER_PORTAL];   // 0x1FD5570
    }
}
