// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UniWebViewSafeBrowsing / UniWebViewSafeBrowingComponent
//  来源：dump_model.json + IDA ARM64（smallbatch24.json）
// =============================================================================

using System;
using UnityEngine;

public class UniWebViewSafeBrowsing : UnityEngine.Object
{
    public delegate void OnSafeBrowsingFinishedDelegate(UniWebViewSafeBrowsing browsing);

    private OnSafeBrowsingFinishedDelegate OnSafeBrowsingFinished;   // 0x18
    private string id;                                               // 0x20
    private UniWebViewNativeListener listener;                       // 0x28
    private string url;                                              // 0x30

    public void add_OnSafeBrowsingFinished(OnSafeBrowsingFinishedDelegate value)
    {
        OnSafeBrowsingFinished += value;
    }

    public void remove_OnSafeBrowsingFinished(OnSafeBrowsingFinishedDelegate value)
    {
        OnSafeBrowsingFinished -= value;
    }

    // RVA: 0x18AAE70
    public static UniWebViewSafeBrowsing Create(string url)
    {
        UniWebViewSafeBrowsing browsing = new UniWebViewSafeBrowsing();
        browsing.Init(url);
        browsing.url = url;
        return browsing;
    }

    // RVA: 0x18AAEF0
    public void Show()
    {
        UniWebViewInterface.SafeBrowsingShow(listener.Name);
    }

    // RVA: 0x18AB274
    public void Dismiss()
    {
    }

    // RVA: 0x18AB278
    public void SetToolbarColor(Color color)
    {
        UniWebViewInterface.SafeBrowsingSetToolbarColor(listener.Name, color.r, color.g, color.b);
    }

    // RVA: 0x18AB31C
    public void SetToolbarItemColor(Color color)
    {
    }

    // RVA: 0x18AB0BC
    private UniWebViewSafeBrowsing() : base()
    {
        id = Guid.NewGuid().ToString();
        GameObject go = new GameObject(id);
        listener = go.AddComponent<UniWebViewNativeListener>();
        listener.safeBrowsing = this;
    }

    // RVA: 0x18AB1E8
    private void Init(string url)
    {
        UniWebViewInterface.SafeBrowsingInit(listener.Name, url);
    }

    // RVA: 0x18AAB28
    internal void InternalSafeBrowsingFinished()
    {
        if (OnSafeBrowsingFinished != null)
        {
            OnSafeBrowsingFinished(this);
        }

        if (listener != null)
        {
            UniWebViewNativeListener.RemoveListener(listener.Name);
            UnityEngine.Object.Destroy(listener.gameObject);
        }
    }
}

public class UniWebViewSafeBrowingComponent : MonoBehaviour
{
    private string url;   // 0x18

    // RVA: 0x18AADD4
    private void Start()
    {
        if (string.IsNullOrEmpty(url))
        {
            Debug.LogError("The `url` is empty or null. Set a valid url in the prefab before you initialize it.");
            return;
        }

        UniWebViewSafeBrowsing.Create(url).Show();
    }

    // RVA: 0x18AAF6C
    public UniWebViewSafeBrowingComponent() : base() { }
}
