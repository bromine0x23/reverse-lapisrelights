// Lapis Re:Lights 1.5.0 — dump.cs + ARM64 libil2cpp.so
using System;
using System.Collections.Generic;
using UnityEngine;

public class UniWebView : MonoBehaviour
{
    public delegate void PageStartedDelegate(UniWebView webView, string url);
    public delegate void PageFinishedDelegate(UniWebView webView, int statusCode, string url);
    public delegate void PageErrorReceivedDelegate(UniWebView webView, int errorCode, string errorMessage);
    public delegate void PageProgressChangedDelegate(UniWebView webView, float progress);
    public delegate void MessageReceivedDelegate(UniWebView webView, UniWebViewMessage message);
    public delegate bool ShouldCloseDelegate(UniWebView webView);
    public delegate void OrientationChangedDelegate(UniWebView webView, ScreenOrientation orientation);
    public delegate void OnWebContentProcessTerminatedDelegate(UniWebView webView);
    public delegate void MultipleWindowOpenedDelegate(UniWebView webView, string multipleWindowId);
    public delegate void MultipleWindowClosedDelegate(UniWebView webView, string multipleWindowId);

    // RVA: 0x189C9FC / 0x189CAA0
    public event PageStartedDelegate OnPageStarted;
    // RVA: 0x189CB44 / 0x189CBE8
    public event PageFinishedDelegate OnPageFinished;
    // RVA: 0x189CC8C / 0x189CD30
    public event PageErrorReceivedDelegate OnPageErrorReceived;
    // RVA: 0x189CDD4 / 0x189CE78
    public event PageProgressChangedDelegate OnPageProgressChanged;
    // RVA: 0x189CF1C / 0x189CFC0
    public event MessageReceivedDelegate OnMessageReceived;
    // RVA: 0x189D064 / 0x189D108
    public event ShouldCloseDelegate OnShouldClose;
    // RVA: 0x189D1AC / 0x189D250
    public event OrientationChangedDelegate OnOrientationChanged;
    // RVA: 0x189D2F4 / 0x189D398
    public event OnWebContentProcessTerminatedDelegate OnWebContentProcessTerminated;
    // RVA: 0x189D43C / 0x189D4E0
    public event MultipleWindowOpenedDelegate OnMultipleWindowOpened;
    // RVA: 0x189D584 / 0x189D628
    public event MultipleWindowClosedDelegate OnMultipleWindowClosed;

    private string id;
    private UniWebViewNativeListener listener;
    private bool isPortrait;
    [SerializeField] private string urlOnStart;
    [SerializeField] private bool showOnStart;
    [SerializeField] private bool fullScreen;
    [SerializeField] private bool useToolbar;
    [SerializeField] private UniWebViewToolbarPosition toolbarPosition;
    private Dictionary<string, Action> actions;
    private Dictionary<string, Action<UniWebViewNativeResultPayload>> payloadActions;
    [SerializeField] private Rect frame;
    [SerializeField] private RectTransform referenceRectTransform;
    private bool started;
    private bool backButtonEnabled;
    private Color backgroundColor;

    public Rect Frame
    {
        // RVA: 0x189D6CC
        get { return frame; }
        // RVA: 0x189D6D8
        set { frame = value; UpdateFrame(); }
    }

    public RectTransform ReferenceRectTransform
    {
        // RVA: 0x189D7D8
        get { return referenceRectTransform; }
        // RVA: 0x189D7E0
        set { referenceRectTransform = value; UpdateFrame(); }
    }

    public string Url
    {
        // RVA: 0x189D7E8
        get { return UniWebViewInterface.GetUrl(listener.Name); }
    }

    // RVA: 0x189D6E4
    public void UpdateFrame()
    {
        Rect rect = NextFrameRect();
        UniWebViewInterface.SetFrame(listener.Name, (int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height);
    }

    // RVA: 0x189D980
    private Rect NextFrameRect()
    {
        if (referenceRectTransform == null)
        {
            UniWebViewLogger.Instance.Info("Using Frame setting to determine web view frame.");
            return frame;
        }
        UniWebViewLogger.Instance.Info("Using reference RectTransform to determine web view frame.");
        var corners = new Vector3[4];
        referenceRectTransform.GetWorldCorners(corners);
        Canvas canvas = GameObject.Find("Launcher/Canvas").GetComponentInParent<Canvas>();
        if (canvas == null) return frame;
        if (canvas.renderMode == RenderMode.ScreenSpaceCamera || canvas.renderMode == RenderMode.WorldSpace)
        {
            Camera camera = canvas.worldCamera;
            if (camera == null)
            {
                UniWebViewLogger.Instance.Critical("You need a render camera \n                        or event camera to use RectTransform to determine correct \n                        frame for UniWebView.");
                UniWebViewLogger.Instance.Info("No camera found. Fall back to ScreenSpaceOverlay mode.");
            }
            else
            {
                for (int i = 0; i < corners.Length; i++)
                    corners[i] = camera.WorldToScreenPoint(corners[i]);
            }
        }
        float sx = UniWebViewInterface.NativeScreenWidth() / Screen.width;
        float sy = UniWebViewInterface.NativeScreenHeight() / Screen.height;
        Vector3 topLeft = corners[1], bottomRight = corners[3];
        return new Rect(topLeft.x * sx, (Screen.height - topLeft.y) * sy,
            (bottomRight.x - topLeft.x) * sx, (topLeft.y - bottomRight.y) * sy);
    }

    // RVA: 0x189E208
    private void Awake()
    {
        GameObject go = new GameObject(id);
        listener = go.AddComponent<UniWebViewNativeListener>();
        go.transform.parent = transform;
        listener.webView = this;
        UniWebViewNativeListener.AddListener(listener);
        Rect rect = fullScreen ? new Rect(0, 0, Screen.width, Screen.height) : NextFrameRect();
        UniWebViewInterface.Init(listener.Name, (int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height);
        isPortrait = Screen.height >= Screen.width;
    }

    // RVA: 0x189E6B8
    private void Start()
    {
        if (showOnStart) Show();
        if (!string.IsNullOrEmpty(urlOnStart)) Load(urlOnStart);
        started = true;
        if (referenceRectTransform != null) UpdateFrame();
    }

    // RVA: 0x189E970
    private void Update()
    {
        bool portrait = Screen.height >= Screen.width;
        if (isPortrait != portrait)
        {
            isPortrait = portrait;
            OnOrientationChanged?.Invoke(this, portrait ? ScreenOrientation.Portrait : ScreenOrientation.LandscapeLeft);
            if (referenceRectTransform != null) UpdateFrame();
        }
        if (backButtonEnabled && Input.GetKeyUp(KeyCode.Escape))
        {
            UniWebViewLogger.Instance.Info("Received Back button, handling GoBack or close web view.");
            if (CanGoBack) GoBack();
            else InternalOnShouldClose();
        }
    }

    // RVA: 0x189F03C
    private void OnEnable()
    {
        if (started) Show();
    }

    // RVA: 0x189F060
    private void OnDisable()
    {
        if (started) Hide();
    }

    // RVA: 0x189E8E0
    public void Load(string url, bool skipEncoding = false, string readAccessURL = null)
    {
        UniWebViewInterface.Load(listener.Name, url, false, null);
    }

    // RVA: 0x189F2F0
    public void LoadHTMLString(string htmlString, string baseUrl, bool skipEncoding = false)
    {
        UniWebViewInterface.LoadHTMLString(listener.Name, htmlString, baseUrl, false);
    }

    // RVA: 0x189F4D8
    public void Reload()
    {
        UniWebViewInterface.Reload(listener.Name);
    }

    // RVA: 0x189F644
    public void Stop()
    {
        UniWebViewInterface.Stop(listener.Name);
    }

    public bool CanGoBack
    {
        // RVA: 0x189EEBC
        get { return UniWebViewInterface.CanGoBack(listener.Name); }
    }

    public bool CanGoForward
    {
        // RVA: 0x189F8A8
        get { return UniWebViewInterface.CanGoForward(listener.Name); }
    }

    // RVA: 0x189EF38
    public void GoBack()
    {
        UniWebViewInterface.GoBack(listener.Name);
    }

    // RVA: 0x189FB0C
    public void GoForward()
    {
        UniWebViewInterface.GoForward(listener.Name);
    }

    // RVA: 0x189FC78
    public void SetOpenLinksInExternalBrowser(bool flag)
    {
        UniWebViewInterface.SetOpenLinksInExternalBrowser(listener.Name, flag);
    }

    // RVA: 0x189E790
    public bool Show(bool fade = false, UniWebViewTransitionEdge edge = 0, float duration = 0.4f, Action completionHandler = null)
    {
        string identifier = Guid.NewGuid().ToString();
        if (!UniWebViewInterface.Show(listener.Name, fade, (int)edge, duration, identifier)) return false;
        if (completionHandler != null)
        {
            if (edge == UniWebViewTransitionEdge.None && !fade) completionHandler();
            else actions.Add(identifier, completionHandler);
        }
        return true;
    }

    // RVA: 0x189F084
    public bool Hide(bool fade = false, UniWebViewTransitionEdge edge = 0, float duration = 0.4f, Action completionHandler = null)
    {
        string identifier = Guid.NewGuid().ToString();
        if (!UniWebViewInterface.Hide(listener.Name, fade, (int)edge, duration, identifier)) return false;
        if (completionHandler != null)
        {
            if (edge == UniWebViewTransitionEdge.None && !fade) completionHandler();
            else actions.Add(identifier, completionHandler);
        }
        return true;
    }

    // RVA: 0x18A0290
    public bool AnimateTo(Rect frame, float duration, float delay = 0, Action completionHandler = null)
    {
        string identifier = Guid.NewGuid().ToString();
        if (!UniWebViewInterface.AnimateTo(listener.Name, (int)frame.x, (int)frame.y, (int)frame.width, (int)frame.height, duration, delay, identifier)) return false;
        this.frame = frame;
        if (completionHandler != null) actions.Add(identifier, completionHandler);
        return true;
    }

    // RVA: 0x18A0700
    public void AddJavaScript(string jsString, Action<UniWebViewNativeResultPayload> completionHandler = null)
    {
        string identifier = Guid.NewGuid().ToString();
        UniWebViewInterface.AddJavaScript(listener.Name, jsString, identifier);
        if (completionHandler != null) payloadActions.Add(identifier, completionHandler);
    }

    // RVA: 0x18A0960
    public void EvaluateJavaScript(string jsString, Action<UniWebViewNativeResultPayload> completionHandler = null)
    {
        string identifier = Guid.NewGuid().ToString();
        UniWebViewInterface.EvaluateJavaScript(listener.Name, jsString, identifier);
        if (completionHandler != null) payloadActions.Add(identifier, completionHandler);
    }

    // RVA: 0x18A0BC0
    public void AddUrlScheme(string scheme)
    {
        if (scheme == null)
        {
            UniWebViewLogger.Instance.Critical("The scheme should not be null.");
            return;
        }
        if (scheme.Contains("://"))
        {
            UniWebViewLogger.Instance.Critical("The scheme should not include invalid characters '://'");
            return;
        }
        UniWebViewInterface.AddUrlScheme(listener.Name, scheme);
    }

    // RVA: 0x18A0DC4
    public void RemoveUrlScheme(string scheme)
    {
        if (scheme == null)
        {
            UniWebViewLogger.Instance.Critical("The scheme should not be null.");
            return;
        }
        if (scheme.Contains("://"))
        {
            UniWebViewLogger.Instance.Critical("The scheme should not include invalid characters '://'");
            return;
        }
        UniWebViewInterface.RemoveUrlScheme(listener.Name, scheme);
    }

    // RVA: 0x18A0FC8
    public void AddSslExceptionDomain(string domain)
    {
        if (domain == null)
        {
            UniWebViewLogger.Instance.Critical("The domain should not be null.");
            return;
        }
        if (domain.Contains("://"))
        {
            UniWebViewLogger.Instance.Critical("The domain should not include invalid characters '://'");
            return;
        }
        UniWebViewInterface.AddSslExceptionDomain(listener.Name, domain);
    }

    // RVA: 0x18A11CC
    public void RemoveSslExceptionDomain(string domain)
    {
        if (domain == null)
        {
            UniWebViewLogger.Instance.Critical("The domain should not be null.");
            return;
        }
        if (domain.Contains("://"))
        {
            UniWebViewLogger.Instance.Critical("The domain should not include invalid characters '://'");
            return;
        }
        UniWebViewInterface.RemoveSslExceptionDomain(listener.Name, domain);
    }

    // RVA: 0x18A13D0
    public void SetHeaderField(string key, string value)
    {
        if (key == null)
        {
            UniWebViewLogger.Instance.Critical("Header key should not be null.");
            return;
        }
        UniWebViewInterface.SetHeaderField(listener.Name, key, value);
    }

    // RVA: 0x18A15E0
    public void SetUserAgent(string agent)
    {
        UniWebViewInterface.SetUserAgent(listener.Name, agent);
    }

    // RVA: 0x18A1788
    public string GetUserAgent()
    {
        return UniWebViewInterface.GetUserAgent(listener.Name);
    }

    // RVA: 0x18A18FC
    public void SetContentInsetAdjustmentBehavior(UniWebViewContentInsetAdjustmentBehavior behavior)
    {
        // Android: RET
    }

    // RVA: 0x18A1900
    public static void SetAllowAutoPlay(bool flag)
    {
        UniWebViewInterface.SetAllowAutoPlay(flag);
    }

    // RVA: 0x18A1A74
    public static void SetAllowInlinePlay(bool flag)
    {
        // Android: RET
    }

    // RVA: 0x18A1A78
    public static void SetAllowUniversalAccessFromFileURLs(bool flag)
    {
        // Android: RET
    }

    // RVA: 0x18A1A7C
    public static void SetJavaScriptEnabled(bool enabled)
    {
        UniWebViewInterface.SetJavaScriptEnabled(enabled);
    }

    // RVA: 0x18A1BF0
    public static void SetAllowJavaScriptOpenWindow(bool flag)
    {
        UniWebViewInterface.SetAllowJavaScriptOpenWindow(flag);
    }

    // RVA: 0x18A1D64
    public void CleanCache()
    {
        UniWebViewInterface.CleanCache(listener.Name);
    }

    // RVA: 0x18A1ED0
    public static void ClearCookies()
    {
        UniWebViewInterface.ClearCookies();
    }

    // RVA: 0x18A2048
    public static void SetCookie(string url, string cookie, bool skipEncoding = false)
    {
        UniWebViewInterface.SetCookie(url, cookie, false);
    }

    // RVA: 0x18A21DC
    public static string GetCookie(string url, string key, bool skipEncoding = false)
    {
        return UniWebViewInterface.GetCookie(url, key, false);
    }

    // RVA: 0x18A2378
    public static void ClearHttpAuthUsernamePassword(string host, string realm)
    {
        UniWebViewInterface.ClearHttpAuthUsernamePassword(host, realm);
    }

    public Color BackgroundColor
    {
        // RVA: 0x18A2508
        get { return backgroundColor; }
        // RVA: 0x18A2514
        set { backgroundColor = value; UniWebViewInterface.SetBackgroundColor(listener.Name, value.r, value.g, value.b, value.a); }
    }

    public float Alpha
    {
        // RVA: 0x18A27DC
        get { return UniWebViewInterface.GetWebViewAlpha(listener.Name); }
        // RVA: 0x18A2950
        set { UniWebViewInterface.SetWebViewAlpha(listener.Name, value); }
    }

    // RVA: 0x18A2B28
    public void SetShowSpinnerWhileLoading(bool flag)
    {
        UniWebViewInterface.SetShowSpinnerWhileLoading(listener.Name, flag);
    }

    // RVA: 0x18A2CFC
    public void SetSpinnerText(string text)
    {
        UniWebViewInterface.SetSpinnerText(listener.Name, text);
    }

    // RVA: 0x18A2EA4
    public void SetHorizontalScrollBarEnabled(bool enabled)
    {
        UniWebViewInterface.SetHorizontalScrollBarEnabled(listener.Name, enabled);
    }

    // RVA: 0x18A3078
    public void SetVerticalScrollBarEnabled(bool enabled)
    {
        UniWebViewInterface.SetVerticalScrollBarEnabled(listener.Name, enabled);
    }

    // RVA: 0x18A324C
    public void SetBouncesEnabled(bool enabled)
    {
        UniWebViewInterface.SetBouncesEnabled(listener.Name, enabled);
    }

    // RVA: 0x18A3420
    public void SetZoomEnabled(bool enabled)
    {
        UniWebViewInterface.SetZoomEnabled(listener.Name, enabled);
    }

    // RVA: 0x18A35F4
    public void AddPermissionTrustDomain(string domain)
    {
        UniWebViewInterface.AddPermissionTrustDomain(listener.Name, domain);
    }

    // RVA: 0x18A379C
    public void RemovePermissionTrustDomain(string domain)
    {
        UniWebViewInterface.RemovePermissionTrustDomain(listener.Name, domain);
    }

    // RVA: 0x18A3944
    public void SetBackButtonEnabled(bool enabled)
    {
        backButtonEnabled = enabled;
    }

    // RVA: 0x18A3950
    public void SetUseWideViewPort(bool flag)
    {
        UniWebViewInterface.SetUseWideViewPort(listener.Name, flag);
    }

    // RVA: 0x18A3B24
    public void SetLoadWithOverviewMode(bool flag)
    {
        UniWebViewInterface.SetLoadWithOverviewMode(listener.Name, flag);
    }

    // RVA: 0x18A006C
    public void SetShowToolbar(bool show, bool animated = false, bool onTop = true, bool adjustInset = false)
    {
        // Android: RET
    }

    // RVA: 0x18A3CF8
    public void SetToolbarDoneButtonText(string text)
    {
        // Android: RET
    }

    // RVA: 0x18A3CFC
    public void SetToolbarGoBackButtonText(string text)
    {
        // Android: RET
    }

    // RVA: 0x18A3D00
    public void SetToolbarGoForwardButtonText(string text)
    {
        // Android: RET
    }

    // RVA: 0x18A3D04
    public void SetToolbarTintColor(Color color)
    {
        // Android: RET
    }

    // RVA: 0x18A3D08
    public void SetToolbarTextColor(Color color)
    {
        // Android: RET
    }

    // RVA: 0x18A3D0C
    public void SetShowToolbarNavigationButtons(bool show)
    {
        // Android: RET
    }

    // RVA: 0x18A3D10
    public void SetUserInteractionEnabled(bool enabled)
    {
        UniWebViewInterface.SetUserInteractionEnabled(listener.Name, enabled);
    }

    // RVA: 0x18A3EE4
    public static void SetWebContentsDebuggingEnabled(bool enabled)
    {
        UniWebViewInterface.SetWebContentsDebuggingEnabled(enabled);
    }

    // RVA: 0x18A4058
    public void SetWindowUserResizeEnabled(bool enabled)
    {
        // Android: RET
    }

    // RVA: 0x18A405C
    public void GetHTMLContent(Action<string> handler)
    {
        EvaluateJavaScript("document.documentElement.outerHTML", payload => handler?.Invoke(payload.data));
    }

    // RVA: 0x18A4120
    public void SetAllowBackForwardNavigationGestures(bool flag)
    {
        // Android: RET
    }

    // RVA: 0x18A4124
    public void SetAllowFileAccessFromFileURLs(bool flag)
    {
        // Android: RET
    }

    // RVA: 0x18A4128
    public void SetAllowHTTPAuthPopUpWindow(bool flag)
    {
        UniWebViewInterface.SetAllowHTTPAuthPopUpWindow(listener.Name, flag);
    }

    // RVA: 0x18A42FC
    public void SetCalloutEnabled(bool enabled)
    {
        UniWebViewInterface.SetCalloutEnabled(listener.Name, enabled);
    }

    // RVA: 0x18A44D0
    public void SetSupportMultipleWindows(bool enabled)
    {
        UniWebViewInterface.SetSupportMultipleWindows(listener.Name, enabled);
    }

    // RVA: 0x18A46A4
    public void SetDefaultFontSize(int size)
    {
        UniWebViewInterface.SetDefaultFontSize(listener.Name, size);
    }

    // RVA: 0x18A4874
    public void SetDragInteractionEnabled(bool enabled)
    {
        // Android: RET
    }

    // RVA: 0x18A4878
    public void Print()
    {
        UniWebViewInterface.Print(listener.Name);
    }

    // RVA: 0x18A49E4
    public void ScrollTo(int x, int y, bool animated)
    {
        UniWebViewInterface.ScrollTo(listener.Name, x, y, animated);
    }

    // RVA: 0x18A4C60
    private void OnDestroy()
    {
        UniWebViewNativeListener.RemoveListener(listener.Name);
        UniWebViewInterface.Destroy(listener.Name);
        UnityEngine.Object.Destroy(listener.gameObject);
    }

    // RVA: 0x18A4ED0
    internal void InternalOnShowTransitionFinished(string identifier)
    {
        if (actions.TryGetValue(identifier, out var action))
        {
            action();
            actions.Remove(identifier);
        }
    }

    // RVA: 0x18A4F74
    internal void InternalOnHideTransitionFinished(string identifier)
    {
        if (actions.TryGetValue(identifier, out var action))
        {
            action();
            actions.Remove(identifier);
        }
    }

    // RVA: 0x18A5018
    internal void InternalOnAnimateToFinished(string identifier)
    {
        if (actions.TryGetValue(identifier, out var action))
        {
            action();
            actions.Remove(identifier);
        }
    }

    // RVA: 0x18A50BC
    internal void InternalOnAddJavaScriptFinished(UniWebViewNativeResultPayload payload)
    {
        string identifier = payload.identifier;
        if (payloadActions.TryGetValue(identifier, out var action))
        {
            action(payload);
            payloadActions.Remove(identifier);
        }
    }

    // RVA: 0x18A5174
    internal void InternalOnEvalJavaScriptFinished(UniWebViewNativeResultPayload payload)
    {
        string identifier = payload.identifier;
        if (payloadActions.TryGetValue(identifier, out var action))
        {
            action(payload);
            payloadActions.Remove(identifier);
        }
    }

    // RVA: 0x18A522C
    internal void InternalOnPageFinished(UniWebViewNativeResultPayload payload)
    {
        if (OnPageFinished == null) return;
        if (int.TryParse(payload.resultCode, out int code))
            OnPageFinished(this, code, payload.data);
        else
            UniWebViewLogger.Instance.Critical("Invalid status code received: " + payload.resultCode);
    }

    // RVA: 0x18A5730
    internal void InternalOnPageStarted(string url)
    {
        OnPageStarted?.Invoke(this, url);
    }

    // RVA: 0x18A5B34
    internal void InternalOnPageErrorReceived(UniWebViewNativeResultPayload payload)
    {
        if (OnPageErrorReceived == null) return;
        if (int.TryParse(payload.resultCode, out int code))
            OnPageErrorReceived(this, code, payload.data);
        else
            UniWebViewLogger.Instance.Critical("Invalid error code received: " + payload.resultCode);
    }

    // RVA: 0x18A6038
    internal void InternalOnPageProgressChanged(float progress)
    {
        OnPageProgressChanged?.Invoke(this, progress);
    }

    // RVA: 0x18A644C
    internal void InternalOnMessageReceived(string result)
    {
        OnMessageReceived?.Invoke(this, new UniWebViewMessage(result));
    }

    // RVA: 0x189EFB4
    internal void InternalOnShouldClose()
    {
        if (OnShouldClose == null || OnShouldClose(this)) UnityEngine.Object.Destroy(this);
    }

    // RVA: 0x18A72D0
    internal void InternalWebContentProcessDidTerminate()
    {
        OnWebContentProcessTerminated?.Invoke(this);
    }

    // RVA: 0x18A7678
    internal void InternalMultipleWindowOpened(string multiWindowId)
    {
        OnMultipleWindowOpened?.Invoke(this, multiWindowId);
    }

    // RVA: 0x18A7A7C
    internal void InternalMultipleWindowClosed(string multiWindowId)
    {
        OnMultipleWindowClosed?.Invoke(this, multiWindowId);
    }

    // RVA: 0x18A7E80
    public UniWebView()
    {
        id = Guid.NewGuid().ToString();
        actions = new Dictionary<string, Action>();
        payloadActions = new Dictionary<string, Action<UniWebViewNativeResultPayload>>();
        backButtonEnabled = true;
        backgroundColor = Color.white;
    }
}
