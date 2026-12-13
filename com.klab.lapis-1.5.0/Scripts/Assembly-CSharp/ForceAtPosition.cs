// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ForceAtPosition / SmoothDampPoint
//  来源：dump_model.json + IDA ARM64（smallbatch7.json）
// =============================================================================

using UnityEngine;

public class ForceAtPosition : MonoBehaviour
{
    public Vector3 force;              // 0x18
    public Vector3 offset;             // 0x24
    public ForceMode mode;             // 0x30
    private Vector3 m_Position;        // 0x34
    private Quaternion m_Rotation;     // 0x40
    private Rigidbody m_Rigidbody;     // 0x50

    // RVA: 0x1A35D70
    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Position = transform.position;
        m_Rotation = transform.rotation;
    }

    // RVA: 0x1A35E0C
    public void Apply()
    {
        if (m_Rigidbody != null)
            m_Rigidbody.AddForceAtPosition(force, transform.position + offset, ForceMode.Acceleration);
    }

    // RVA: 0x1A35F74
    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(transform.position + offset, 0.05f);
        Gizmos.DrawLine(transform.position + offset, transform.position + offset + force);
    }

    // RVA: 0x1A360D4
    public ForceAtPosition() : base() { }
}

public class SmoothDampPoint : MonoBehaviour
{
    public Transform _target;       // 0x18
    public float _smoothTime;       // 0x20
    private Vector3 _velocity;      // 0x24

    // RVA: 0x17D7834
    public void SmoothDamp(Transform target, float smoothTime = 0.3f)
    {
        _target = target;
        _smoothTime = smoothTime;
        _velocity = Vector3.zero;
    }

    // RVA: 0x17D78C4
    public void Reset(Vector3 initPosition)
    {
        transform.position = initPosition;
        _velocity = Vector3.zero;
    }

    // RVA: 0x17D7978
    private void Update()
    {
        if (_target != null &&
            (_target.position - transform.position).sqrMagnitude > 0.1f)
        {
            transform.position = Vector3.SmoothDamp(transform.position, _target.position, ref _velocity, _smoothTime);
        }
    }

    // RVA: 0x17D7B84
    public SmoothDampPoint() : base() { }
}
