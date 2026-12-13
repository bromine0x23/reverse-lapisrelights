// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SoutManager
//  来源：dump_model.json + IDA ARM64（0x17D9800）
// =============================================================================

using Oz.Framework.UIModule;
using UnityEngine;

public class SoutManager
{
    // RVA: 0x17D9800
    public static void ShowWebView()
    {
        GameObject prefab = Resources.Load<GameObject>("UIVersionControl/PanelWebview");
        GameObject instance = Object.Instantiate(prefab);
        UIManager.AttachToLayer(instance, "LOADING");

        if (instance == null || instance.transform == null)
        {
            return;
        }

        Transform target = instance.transform.Find("ChoiceRoot/Root/UniWebView");
        if (target == null)
        {
            return;
        }

        UniWebView webView = target.GetComponent<UniWebView>();
        if (webView == null)
        {
            return;
        }

        webView.Load("https://www.baidu.com", false, null);
        webView.Show(false, UniWebViewTransitionEdge.None, 0.4f, null);
    }

    // RVA: 0x17D992C
    public SoutManager() { }
}
