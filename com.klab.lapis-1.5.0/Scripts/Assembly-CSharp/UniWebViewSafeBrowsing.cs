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

    // RVA: 0x18AAF74 / 0x18AB018
    public event OnSafeBrowsingFinishedDelegate OnSafeBrowsingFinished;   // 0x18
    private string id;                                               // 0x20
    private UniWebViewNativeListener listener;                       // 0x28
    private string url;                                              // 0x30

    // RVA: 0x18AAE70
    public static UniWebViewSafeBrowsing Create(string url)
    {
        UniWebViewSafeBrowsing browsing = new UniWebViewSafeBrowsing();
        browsing.listener.safeBrowsing = browsing;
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
        // Android: RET
    }

    // RVA: 0x18AB278
    public void SetToolbarColor(Color color)
    {
        UniWebViewInterface.SafeBrowsingSetToolbarColor(listener.Name, color.r, color.g, color.b);
    }

    // RVA: 0x18AB31C
    public void SetToolbarItemColor(Color color)
    {
        // Android: RET
    }

    // RVA: 0x18AB0BC
    private UniWebViewSafeBrowsing() : base()
    {
        id = Guid.NewGuid().ToString();
        GameObject go = new GameObject(id);
        listener = go.AddComponent<UniWebViewNativeListener>();
        UniWebViewNativeListener.AddListener(listener);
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

        UniWebViewNativeListener.RemoveListener(listener.Name);
        UnityEngine.Object.Destroy(listener.gameObject);
    }
}

public class UniWebViewSafeBrowingComponent : MonoBehaviour
{
    [UnityEngine.SerializeField] private string url;   // 0x18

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
