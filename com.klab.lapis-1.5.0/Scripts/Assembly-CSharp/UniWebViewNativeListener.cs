// Lapis Re:Lights 1.5.0 — dump.cs + ARM64 libil2cpp.so
using System;
using System.Collections.Generic;
using UnityEngine;

public class UniWebViewNativeListener : MonoBehaviour
{
    private static Dictionary<string, UniWebViewNativeListener> listeners;
    [HideInInspector] public UniWebView webView;
    [HideInInspector] public UniWebViewSafeBrowsing safeBrowsing;

    // RVA: 0x189E40C
    public static void AddListener(UniWebViewNativeListener target)
    {
        listeners.Add(target.Name, target);
    }

    // RVA: 0x18A4D5C
    public static void RemoveListener(string name)
    {
        listeners.Remove(name);
    }

    // RVA: 0x18A8918
    public static UniWebViewNativeListener GetListener(string name)
    {
        listeners.TryGetValue(name, out UniWebViewNativeListener listener);
        return listener;
    }

    // RVA: 0x189D864
    public string Name { get { return gameObject.name; } }

    // RVA: 0x18AA3DC
    public void PageStarted(string url)
    {
        UniWebViewLogger.Instance.Info("Page Started Event. Url: " + url);
        webView.InternalOnPageStarted(url);
    }

    // RVA: 0x18AA488
    public void PageFinished(string result)
    {
        UniWebViewLogger.Instance.Info("Page Finished Event. Url: " + result);
        webView.InternalOnPageFinished(JsonUtility.FromJson<UniWebViewNativeResultPayload>(result));
    }

    // RVA: 0x18AA534
    public void PageErrorReceived(string result)
    {
        UniWebViewLogger.Instance.Info("Page Error Received Event. Result: " + result);
        webView.InternalOnPageErrorReceived(JsonUtility.FromJson<UniWebViewNativeResultPayload>(result));
    }

    // RVA: 0x18AA5E0
    public void PageProgressChanged(string result)
    {
        if (float.TryParse(result, out float progress))
            webView.InternalOnPageProgressChanged(progress);
    }

    // RVA: 0x18AA634
    public void ShowTransitionFinished(string identifer)
    {
        UniWebViewLogger.Instance.Info("Show Transition Finished Event. Identifier: " + identifer);
        webView.InternalOnShowTransitionFinished(identifer);
    }

    // RVA: 0x18AA6C8
    public void HideTransitionFinished(string identifer)
    {
        UniWebViewLogger.Instance.Info("Hide Transition Finished Event. Identifier: " + identifer);
        webView.InternalOnHideTransitionFinished(identifer);
    }

    // RVA: 0x18AA75C
    public void AnimateToFinished(string identifer)
    {
        UniWebViewLogger.Instance.Info("Animate To Finished Event. Identifier: " + identifer);
        webView.InternalOnAnimateToFinished(identifer);
    }

    // RVA: 0x18AA7F0
    public void AddJavaScriptFinished(string result)
    {
        UniWebViewLogger.Instance.Info("Add JavaScript Finished Event. Result: " + result);
        webView.InternalOnAddJavaScriptFinished(JsonUtility.FromJson<UniWebViewNativeResultPayload>(result));
    }

    // RVA: 0x18AA89C
    public void EvalJavaScriptFinished(string result)
    {
        UniWebViewLogger.Instance.Info("Eval JavaScript Finished Event. Result: " + result);
        webView.InternalOnEvalJavaScriptFinished(JsonUtility.FromJson<UniWebViewNativeResultPayload>(result));
    }

    // RVA: 0x18AA948
    public void MessageReceived(string result)
    {
        UniWebViewLogger.Instance.Info("Message Received Event. Result: " + result);
        webView.InternalOnMessageReceived(result);
    }

    // RVA: 0x18AA9DC
    public void WebViewDone(string param)
    {
        UniWebViewLogger.Instance.Info("Web View Done Event.");
        webView.InternalOnShouldClose();
    }

    // RVA: 0x18AAA44
    public void WebContentProcessDidTerminate(string param)
    {
        UniWebViewLogger.Instance.Info("Web Content Process Terminate Event.");
        webView.InternalWebContentProcessDidTerminate();
    }

    // RVA: 0x18AAAC0
    public void SafeBrowsingFinished(string param)
    {
        UniWebViewLogger.Instance.Info("Safe Browsing Finished.");
        safeBrowsing.InternalSafeBrowsingFinished();
    }

    // RVA: 0x18AABF8
    public void MultipleWindowOpened(string param)
    {
        UniWebViewLogger.Instance.Info("MultipleWindowOpened Event. Multi Window: " + param);
        webView.InternalMultipleWindowOpened(param);
    }

    // RVA: 0x18AACA4
    public void MultipleWindowClosed(string param)
    {
        UniWebViewLogger.Instance.Info("MultipleWindowClose Event. Multi Window: " + param);
        webView.InternalMultipleWindowClosed(param);
    }

    // RVA: 0x18AAD50
    public UniWebViewNativeListener()
    {
    }

    // RVA: 0x18AAD58
    static UniWebViewNativeListener()
    {
        listeners = new Dictionary<string, UniWebViewNativeListener>();
    }
}
