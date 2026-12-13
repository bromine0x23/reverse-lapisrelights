// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ARUI_AnimEvent / FSMClearSignals / GyroscopeSystem
//  来源：dump_model.json + IDA ARM64（smallbatch4.json）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class ARUI_AnimEvent : MonoBehaviour
{
    // RVA: 0x162F5C8
    public void Close()
    {
        gameObject.SetActive(false);
    }

    // RVA: 0x162F5F0
    public ARUI_AnimEvent() : base() { }
}

public class FSMClearSignals : StateMachineBehaviour
{
    public string[] clearAtEnter;   // 0x18
    public string[] clearAtExit;    // 0x20

    // RVA: 0x1753E2C
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        for (int i = 0; i < clearAtEnter.Length; i++)
            animator.ResetTrigger(clearAtEnter[i]);
    }

    // RVA: 0x1753EAC
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        for (int i = 0; i < clearAtExit.Length; i++)
            animator.ResetTrigger(clearAtExit[i]);
    }

    // RVA: 0x1753F2C
    public FSMClearSignals() : base() { }
}

public class GyroscopeSystem : MonoBehaviour
{
    public bool transformSync;             // 0x18
    private bool gyinfo;                   // 0x19
    private Gyroscope go;                  // 0x20
    public List<Transform> ToRealWorld;    // 0x28
    public Vector3 a;                      // 0x30
    public Vector3 gravity;                // 0x3C

    // RVA: 0x1805D84
    private void Start()
    {
        gyinfo = SystemInfo.supportsGyroscope;
        go = Input.gyro;
        if (go != null) go.enabled = true;
    }

    // RVA: 0x1805DCC
    public void LateUpdate()
    {
        if (!gyinfo) return;

        a = go.attitude.eulerAngles;
        gravity = go.gravity;
        a = new Vector3(-a.x, -a.y, a.z);

        if (!transformSync) return;

        foreach (Transform t in ToRealWorld)
        {
            t.eulerAngles = a;
            t.Rotate(Vector3.right * 90f);
        }
    }

    // RVA: 0x1805FC0
    public GyroscopeSystem() : base() { }
}
