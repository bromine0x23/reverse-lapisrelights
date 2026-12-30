// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SupportChecker
//  检查 AR 可用性/摄像头授权状态并按状态派发 AREvents.OnStateChanged。
//  来源：dump_model.json + IDA ARM64（含编译器生成迭代器 MoveNext RVA）。
// =============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class SupportChecker : MonoBehaviour
{
    [UnityEngine.SerializeField] private ARSession m_Session;

    public ARSession session
    {
        // RVA: 0x1ACB86C
        get { return m_Session; }

        // RVA: 0x1ACB874
        set { m_Session = value; }
    }

    // RVA: 0x1ACB87C
    private void Log(string message)
    {
    }

    // RVA: 0x1ACB880（<CheckSupport>d__5.MoveNext 0x1ACBA1C）
    private IEnumerator CheckSupport()
    {
        yield return ARSession.CheckAvailability();

        if (WebCamTexture.devices.Length == 0)
        {
            AREvents.OnStateChanged.Dispatch(1);
            yield break;
        }

        if (ARSession.state == ARSessionState.NeedsInstall)
        {
            AREvents.OnStateChanged.Dispatch((int)ARSession.state);
        }

        if (ARSession.state >= ARSessionState.Ready)
        {
            m_Session.enabled = true;
            yield break;
        }

        if (ARSession.state == ARSessionState.Unsupported)
        {
            Camera.main.transform.localPosition = new Vector3(0f, 1.29f, 1.45f);
            Camera.main.transform.localRotation = Quaternion.Euler(18.82f, 180f, 0f);
            AREvents.OnStateChanged.Dispatch(1);
        }
        else
        {
            AREvents.OnStateChanged.Dispatch(1);
        }
    }

    // RVA: 0x1ACB91C（<Install>d__6.MoveNext 0x1ACBDAC）
    private IEnumerator Install()
    {
        if (ARSession.state == ARSessionState.NeedsInstall)
        {
            yield return ARSession.Install();
        }
        if (ARSession.state == ARSessionState.Ready)
        {
            m_Session.enabled = true;
        }
    }

    // RVA: 0x1ACB9B8
    public void OnInstallButtonPressed()
    {
        StartCoroutine(Install());
    }

    // RVA: 0x1ACB9E4
    private void OnEnable()
    {
        StartCoroutine(CheckSupport());
    }

    // RVA: 0x1ACBA10
    public SupportChecker()
    {
    }
}
