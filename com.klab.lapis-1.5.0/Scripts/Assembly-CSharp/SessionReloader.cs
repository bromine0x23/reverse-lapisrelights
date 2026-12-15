// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SessionReloader
//  销毁当前 ARSession，延迟一帧后创建新的 sessionPrefab 并绑定控制按钮。
// =============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class SessionReloader : MonoBehaviour
{
    public ARSession session;
    public GameObject sessionPrefab;
    public Button pauseButton;
    public Button resumeButton;
    public Button resetButton;

    // RVA: 0x17D5B1C
    public void ReloadSession()
    {
        if (session != null)
        {
            StartCoroutine(DoReload());
        }
    }

    // RVA: 0x17D5BB4
    private IEnumerator DoReload()
    {
        Object.Destroy(session.gameObject);
        yield return null;
        if (sessionPrefab != null)
        {
            GameObject go = Object.Instantiate(sessionPrefab);
            session = go.GetComponent<ARSession>();
            resetButton.onClick.AddListener(session.Reset);
            // RVA: 0x17D5C58
            pauseButton.onClick.AddListener(() => session.enabled = false);
            // RVA: 0x17D5C78
            resumeButton.onClick.AddListener(() => session.enabled = true);
        }
    }

    // RVA: 0x17D5C50
    public SessionReloader()
    {
    }
}
