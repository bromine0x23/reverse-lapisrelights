// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Gravity（自定义重力组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class Gravity : MonoBehaviour
{
    public Vector3 gravitv;        // 0x18
    private Rigidbody m_Rigidbody; // 0x28

    // RVA: 0x1805474
    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();   // 0x18054B8
        m_Rigidbody.useGravity = false;            // 0x18054D4
    }

    // RVA: 0x18054DC
    private void FixedUpdate()
    {
        if (m_Rigidbody != null)   // 0x1805540
        {
            m_Rigidbody.AddForce(gravitv);   // 0x1805568
        }
    }

    // RVA: 0x180557C
    public Gravity()
    {
    }
}
