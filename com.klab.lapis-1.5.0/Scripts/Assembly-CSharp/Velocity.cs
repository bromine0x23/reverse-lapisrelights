// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Velocity
//  Awake 记录初始位置/旋转与 Rigidbody；OnEnable 设置刚体速度；OnDisable 恢复初始变换。
// =============================================================================

using UnityEngine;

public class Velocity : MonoBehaviour
{
    public Vector3 velocity;
    public float power;
    private Vector3 m_Position;
    private Quaternion m_Rotation;
    private Rigidbody m_Rigidbody;

    // RVA: 0x2C6FE58
    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Position = transform.position;
        m_Rotation = transform.rotation;
    }

    // RVA: 0x2C6FEF4
    private void OnEnable()
    {
        if (m_Rigidbody != null)
        {
            m_Rigidbody.velocity = Vector3.Normalize(velocity) * power;
        }
    }

    // RVA: 0x2C6FFEC
    private void OnDisable()
    {
        transform.position = m_Position;
        transform.rotation = m_Rotation;
    }

    // RVA: 0x2C70044
    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + Vector3.Normalize(velocity) * power);
    }

    // RVA: 0x2C7017C
    public Velocity()
    {
    }
}
