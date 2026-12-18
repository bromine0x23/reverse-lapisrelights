// Lapis Re:Lights 1.5.0 — dump.cs + ARM64 libil2cpp.so
using System;
using UnityEngine;

public class UniWebViewInterface
{
    private static readonly AndroidJavaClass plugin;
    private static bool correctPlatform;

    // RVA: 0x18A8AE0
    static UniWebViewInterface()
    {
        correctPlatform = Application.platform == RuntimePlatform.Android;
        new GameObject("UniWebViewAndroidStaticListener").AddComponent<UniWebViewAndroidStaticListener>();
        plugin = new AndroidJavaClass("com.onevcat.uniwebview.UniWebViewInterface");
        CheckPlatform();
        plugin.CallStatic("prepare");
    }

    // RVA: 0x18A8D1C
    public static void SetLogLevel(int level)
    {
        CheckPlatform();
        plugin.CallStatic("setLogLevel", level);
    }

    // RVA: 0x189E4A4
    public static void Init(string name, int x, int y, int width, int height)
    {
        CheckPlatform();
        plugin.CallStatic("init", name, x, y, width, height);
    }

    // RVA: 0x18A4DE0
    public static void Destroy(string name)
    {
        CheckPlatform();
        plugin.CallStatic("destroy", name);
    }

    // RVA: 0x189F1D4
    public static void Load(string name, string url, bool skipEncoding, string readAccessURL)
    {
        CheckPlatform();
        plugin.CallStatic("load", name, url);
    }

    // RVA: 0x189F388
    public static void LoadHTMLString(string name, string html, string baseUrl, bool skipEncoding)
    {
        CheckPlatform();
        plugin.CallStatic("loadHTMLString", name, html, baseUrl);
    }

    // RVA: 0x189F554
    public static void Reload(string name)
    {
        CheckPlatform();
        plugin.CallStatic("reload", name);
    }

    // RVA: 0x189F6C0
    public static void Stop(string name)
    {
        CheckPlatform();
        plugin.CallStatic("stop", name);
    }

    // RVA: 0x189D888
    public static string GetUrl(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<string>("getUrl", name);
    }

    // RVA: 0x189DD0C
    public static void SetFrame(string name, int x, int y, int width, int height)
    {
        CheckPlatform();
        plugin.CallStatic("setFrame", name, x, y, width, height);
    }

    // RVA: 0x18A8E2C
    public static void SetPosition(string name, int x, int y)
    {
        CheckPlatform();
        plugin.CallStatic("setPosition", name, x, y);
    }

    // RVA: 0x18A8FB0
    public static void SetSize(string name, int width, int height)
    {
        CheckPlatform();
        plugin.CallStatic("setSize", name, width, height);
    }

    // RVA: 0x189FE4C
    public static bool Show(string name, bool fade, int edge, float duration, string identifier)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("show", name, fade, edge, duration, identifier);
    }

    // RVA: 0x18A0070
    public static bool Hide(string name, bool fade, int edge, float duration, string identifier)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("hide", name, fade, edge, duration, identifier);
    }

    // RVA: 0x18A0424
    public static bool AnimateTo(string name, int x, int y, int width, int height, float duration, float delay, string identifier)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("animateTo", name, x, y, width, height, duration, delay, identifier);
    }

    // RVA: 0x18A0810
    public static void AddJavaScript(string name, string jsString, string identifier)
    {
        CheckPlatform();
        plugin.CallStatic("addJavaScript", name, jsString, identifier);
    }

    // RVA: 0x18A0A70
    public static void EvaluateJavaScript(string name, string jsString, string identifier)
    {
        CheckPlatform();
        plugin.CallStatic("evaluateJavaScript", name, jsString, identifier);
    }

    // RVA: 0x18A0CA8
    public static void AddUrlScheme(string name, string scheme)
    {
        CheckPlatform();
        plugin.CallStatic("addUrlScheme", name, scheme);
    }

    // RVA: 0x18A0EAC
    public static void RemoveUrlScheme(string name, string scheme)
    {
        CheckPlatform();
        plugin.CallStatic("removeUrlScheme", name, scheme);
    }

    // RVA: 0x18A10B0
    public static void AddSslExceptionDomain(string name, string domain)
    {
        CheckPlatform();
        plugin.CallStatic("addSslExceptionDomain", name, domain);
    }

    // RVA: 0x18A12B4
    public static void RemoveSslExceptionDomain(string name, string domain)
    {
        CheckPlatform();
        plugin.CallStatic("removeSslExceptionDomain", name, domain);
    }

    // RVA: 0x18A3680
    public static void AddPermissionTrustDomain(string name, string domain)
    {
        CheckPlatform();
        plugin.CallStatic("addPermissionTrustDomain", name, domain);
    }

    // RVA: 0x18A3828
    public static void RemovePermissionTrustDomain(string name, string domain)
    {
        CheckPlatform();
        plugin.CallStatic("removePermissionTrustDomain", name, domain);
    }

    // RVA: 0x18A1490
    public static void SetHeaderField(string name, string key, string value)
    {
        CheckPlatform();
        plugin.CallStatic("setHeaderField", name, key, value);
    }

    // RVA: 0x18A166C
    public static void SetUserAgent(string name, string userAgent)
    {
        CheckPlatform();
        plugin.CallStatic("setUserAgent", name, userAgent);
    }

    // RVA: 0x18A1804
    public static string GetUserAgent(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<string>("getUserAgent", name);
    }

    // RVA: 0x18A1964
    public static void SetAllowAutoPlay(bool flag)
    {
        CheckPlatform();
        plugin.CallStatic("setAllowAutoPlay", flag);
    }

    // RVA: 0x18A1C54
    public static void SetAllowJavaScriptOpenWindow(bool flag)
    {
        CheckPlatform();
        plugin.CallStatic("setAllowJavaScriptOpenWindow", flag);
    }

    // RVA: 0x18A1AE0
    public static void SetJavaScriptEnabled(bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setJavaScriptEnabled", enabled);
    }

    // RVA: 0x18A1DE0
    public static void CleanCache(string name)
    {
        CheckPlatform();
        plugin.CallStatic("cleanCache", name);
    }

    // RVA: 0x18A1F2C
    public static void ClearCookies()
    {
        CheckPlatform();
        plugin.CallStatic("clearCookies");
    }

    // RVA: 0x18A20C0
    public static void SetCookie(string url, string cookie, bool skipEncoding)
    {
        CheckPlatform();
        plugin.CallStatic("setCookie", url, cookie);
    }

    // RVA: 0x18A2254
    public static string GetCookie(string url, string key, bool skipEncoding)
    {
        CheckPlatform();
        return plugin.CallStatic<string>("getCookie", url, key);
    }

    // RVA: 0x18A23EC
    public static void ClearHttpAuthUsernamePassword(string host, string realm)
    {
        CheckPlatform();
        plugin.CallStatic("clearHttpAuthUsernamePassword", host, realm);
    }

    // RVA: 0x18A25C8
    public static void SetBackgroundColor(string name, float r, float g, float b, float a)
    {
        CheckPlatform();
        plugin.CallStatic("setBackgroundColor", name, r, g, b, a);
    }

    // RVA: 0x18A29DC
    public static void SetWebViewAlpha(string name, float alpha)
    {
        CheckPlatform();
        plugin.CallStatic("setWebViewAlpha", name, alpha);
    }

    // RVA: 0x18A2858
    public static float GetWebViewAlpha(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<float>("getWebViewAlpha", name);
    }

    // RVA: 0x18A2BB4
    public static void SetShowSpinnerWhileLoading(string name, bool show)
    {
        CheckPlatform();
        plugin.CallStatic("setShowSpinnerWhileLoading", name, show);
    }

    // RVA: 0x18A2D88
    public static void SetSpinnerText(string name, string text)
    {
        CheckPlatform();
        plugin.CallStatic("setSpinnerText", name, text);
    }

    // RVA: 0x189F7B0
    public static bool CanGoBack(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("canGoBack", name);
    }

    // RVA: 0x189F924
    public static bool CanGoForward(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("canGoForward", name);
    }

    // RVA: 0x189FA1C
    public static void GoBack(string name)
    {
        CheckPlatform();
        plugin.CallStatic("goBack", name);
    }

    // RVA: 0x189FB88
    public static void GoForward(string name)
    {
        CheckPlatform();
        plugin.CallStatic("goForward", name);
    }

    // RVA: 0x189FD04
    public static void SetOpenLinksInExternalBrowser(string name, bool flag)
    {
        CheckPlatform();
        plugin.CallStatic("setOpenLinksInExternalBrowser", name, flag);
    }

    // RVA: 0x18A2F30
    public static void SetHorizontalScrollBarEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setHorizontalScrollBarEnabled", name, enabled);
    }

    // RVA: 0x18A3104
    public static void SetVerticalScrollBarEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setVerticalScrollBarEnabled", name, enabled);
    }

    // RVA: 0x18A32D8
    public static void SetBouncesEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setBouncesEnabled", name, enabled);
    }

    // RVA: 0x18A34AC
    public static void SetZoomEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setZoomEnabled", name, enabled);
    }

    // RVA: 0x18A39DC
    public static void SetUseWideViewPort(string name, bool use)
    {
        CheckPlatform();
        plugin.CallStatic("setUseWideViewPort", name, use);
    }

    // RVA: 0x18A3BB0
    public static void SetLoadWithOverviewMode(string name, bool overview)
    {
        CheckPlatform();
        plugin.CallStatic("setLoadWithOverviewMode", name, overview);
    }

    // RVA: 0x18A9134
    public static void SetImmersiveModeEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setImmersiveModeEnabled", name, enabled);
    }

    // RVA: 0x18A3D9C
    public static void SetUserInteractionEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setUserInteractionEnabled", name, enabled);
    }

    // RVA: 0x18A3F48
    public static void SetWebContentsDebuggingEnabled(bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setWebContentsDebuggingEnabled", enabled);
    }

    // RVA: 0x18A41B4
    public static void SetAllowHTTPAuthPopUpWindow(string name, bool flag)
    {
        CheckPlatform();
        plugin.CallStatic("setAllowHTTPAuthPopUpWindow", name, flag);
    }

    // RVA: 0x18A48F4
    public static void Print(string name)
    {
        CheckPlatform();
        plugin.CallStatic("print", name);
    }

    // RVA: 0x18A4A88
    public static void ScrollTo(string name, int x, int y, bool animated)
    {
        CheckPlatform();
        plugin.CallStatic("scrollTo", name, x, y, animated);
    }

    // RVA: 0x18A4388
    public static void SetCalloutEnabled(string name, bool flag)
    {
        CheckPlatform();
        plugin.CallStatic("setCalloutEnabled", name, flag);
    }

    // RVA: 0x18A455C
    public static void SetSupportMultipleWindows(string name, bool flag)
    {
        CheckPlatform();
        plugin.CallStatic("setSupportMultipleWindows", name, flag);
    }

    // RVA: 0x18A4730
    public static void SetDefaultFontSize(string name, int size)
    {
        CheckPlatform();
        plugin.CallStatic("setDefaultFontSize", name, size);
    }

    // RVA: 0x189DFC0
    public static float NativeScreenWidth()
    {
        CheckPlatform();
        return plugin.CallStatic<float>("screenWidth");
    }

    // RVA: 0x189E0E4
    public static float NativeScreenHeight()
    {
        CheckPlatform();
        return plugin.CallStatic<float>("screenHeight");
    }

    // RVA: 0x18A927C
    public static void SafeBrowsingInit(string name, string url)
    {
        CheckPlatform();
        plugin.CallStatic("safeBrowsingInit", name, url);
    }

    // RVA: 0x18A9398
    public static void SafeBrowsingSetToolbarColor(string name, float r, float g, float b)
    {
        CheckPlatform();
        plugin.CallStatic("safeBrowsingSetToolbarColor", name, r, g, b);
    }

    // RVA: 0x18A956C
    public static void SafeBrowsingShow(string name)
    {
        CheckPlatform();
        plugin.CallStatic("safeBrowsingShow", name);
    }

    // RVA: 0x18A8C74
    public static void CheckPlatform()
    {
        if (!correctPlatform)
            throw new InvalidOperationException("Method can only be performed on Android.");
    }

    // RVA: 0x18A965C
    public UniWebViewInterface()
    {
    }
}
