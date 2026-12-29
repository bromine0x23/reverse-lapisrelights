using System;
using LuaInterface;
using UnityEngine;

public class UniWebViewWrap
{
    // RVA: 0x18B9300
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UniWebView), typeof(MonoBehaviour), null);
        L.RegFunction("UpdateFrame", UpdateFrame);
        L.RegFunction("Load", Load);
        L.RegFunction("LoadHTMLString", LoadHTMLString);
        L.RegFunction("Reload", Reload);
        L.RegFunction("Stop", Stop);
        L.RegFunction("GoBack", GoBack);
        L.RegFunction("GoForward", GoForward);
        L.RegFunction("SetOpenLinksInExternalBrowser", SetOpenLinksInExternalBrowser);
        L.RegFunction("Show", Show);
        L.RegFunction("Hide", Hide);
        L.RegFunction("AnimateTo", AnimateTo);
        L.RegFunction("AddJavaScript", AddJavaScript);
        L.RegFunction("EvaluateJavaScript", EvaluateJavaScript);
        L.RegFunction("AddUrlScheme", AddUrlScheme);
        L.RegFunction("RemoveUrlScheme", RemoveUrlScheme);
        L.RegFunction("AddSslExceptionDomain", AddSslExceptionDomain);
        L.RegFunction("RemoveSslExceptionDomain", RemoveSslExceptionDomain);
        L.RegFunction("SetHeaderField", SetHeaderField);
        L.RegFunction("SetUserAgent", SetUserAgent);
        L.RegFunction("GetUserAgent", GetUserAgent);
        L.RegFunction("SetContentInsetAdjustmentBehavior", SetContentInsetAdjustmentBehavior);
        L.RegFunction("SetAllowAutoPlay", SetAllowAutoPlay);
        L.RegFunction("SetAllowInlinePlay", SetAllowInlinePlay);
        L.RegFunction("SetAllowUniversalAccessFromFileURLs", SetAllowUniversalAccessFromFileURLs);
        L.RegFunction("SetJavaScriptEnabled", SetJavaScriptEnabled);
        L.RegFunction("SetAllowJavaScriptOpenWindow", SetAllowJavaScriptOpenWindow);
        L.RegFunction("CleanCache", CleanCache);
        L.RegFunction("ClearCookies", ClearCookies);
        L.RegFunction("SetCookie", SetCookie);
        L.RegFunction("GetCookie", GetCookie);
        L.RegFunction("ClearHttpAuthUsernamePassword", ClearHttpAuthUsernamePassword);
        L.RegFunction("SetShowSpinnerWhileLoading", SetShowSpinnerWhileLoading);
        L.RegFunction("SetSpinnerText", SetSpinnerText);
        L.RegFunction("SetHorizontalScrollBarEnabled", SetHorizontalScrollBarEnabled);
        L.RegFunction("SetVerticalScrollBarEnabled", SetVerticalScrollBarEnabled);
        L.RegFunction("SetBouncesEnabled", SetBouncesEnabled);
        L.RegFunction("SetZoomEnabled", SetZoomEnabled);
        L.RegFunction("AddPermissionTrustDomain", AddPermissionTrustDomain);
        L.RegFunction("RemovePermissionTrustDomain", RemovePermissionTrustDomain);
        L.RegFunction("SetBackButtonEnabled", SetBackButtonEnabled);
        L.RegFunction("SetUseWideViewPort", SetUseWideViewPort);
        L.RegFunction("SetLoadWithOverviewMode", SetLoadWithOverviewMode);
        L.RegFunction("SetShowToolbar", SetShowToolbar);
        L.RegFunction("SetToolbarDoneButtonText", SetToolbarDoneButtonText);
        L.RegFunction("SetToolbarGoBackButtonText", SetToolbarGoBackButtonText);
        L.RegFunction("SetToolbarGoForwardButtonText", SetToolbarGoForwardButtonText);
        L.RegFunction("SetToolbarTintColor", SetToolbarTintColor);
        L.RegFunction("SetToolbarTextColor", SetToolbarTextColor);
        L.RegFunction("SetShowToolbarNavigationButtons", SetShowToolbarNavigationButtons);
        L.RegFunction("SetUserInteractionEnabled", SetUserInteractionEnabled);
        L.RegFunction("SetWebContentsDebuggingEnabled", SetWebContentsDebuggingEnabled);
        L.RegFunction("SetWindowUserResizeEnabled", SetWindowUserResizeEnabled);
        L.RegFunction("GetHTMLContent", GetHTMLContent);
        L.RegFunction("SetAllowBackForwardNavigationGestures", SetAllowBackForwardNavigationGestures);
        L.RegFunction("SetAllowFileAccessFromFileURLs", SetAllowFileAccessFromFileURLs);
        L.RegFunction("SetAllowHTTPAuthPopUpWindow", SetAllowHTTPAuthPopUpWindow);
        L.RegFunction("SetCalloutEnabled", SetCalloutEnabled);
        L.RegFunction("SetSupportMultipleWindows", SetSupportMultipleWindows);
        L.RegFunction("SetDefaultFontSize", SetDefaultFontSize);
        L.RegFunction("SetDragInteractionEnabled", SetDragInteractionEnabled);
        L.RegFunction("Print", Print);
        L.RegFunction("ScrollTo", ScrollTo);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Frame", get_Frame, set_Frame);
        L.RegVar("ReferenceRectTransform", get_ReferenceRectTransform, set_ReferenceRectTransform);
        L.RegVar("Url", get_Url, null);
        L.RegVar("CanGoBack", get_CanGoBack, null);
        L.RegVar("CanGoForward", get_CanGoForward, null);
        L.RegVar("BackgroundColor", get_BackgroundColor, set_BackgroundColor);
        L.RegVar("Alpha", get_Alpha, set_Alpha);
        L.RegVar("OnPageStarted", get_OnPageStarted, set_OnPageStarted);
        L.RegVar("OnPageFinished", get_OnPageFinished, set_OnPageFinished);
        L.RegVar("OnPageErrorReceived", get_OnPageErrorReceived, set_OnPageErrorReceived);
        L.RegVar("OnPageProgressChanged", get_OnPageProgressChanged, set_OnPageProgressChanged);
        L.RegVar("OnMessageReceived", get_OnMessageReceived, set_OnMessageReceived);
        L.RegVar("OnShouldClose", get_OnShouldClose, set_OnShouldClose);
        L.RegVar("OnOrientationChanged", get_OnOrientationChanged, set_OnOrientationChanged);
        L.RegVar("OnWebContentProcessTerminated", get_OnWebContentProcessTerminated, set_OnWebContentProcessTerminated);
        L.RegVar("OnMultipleWindowOpened", get_OnMultipleWindowOpened, set_OnMultipleWindowOpened);
        L.RegVar("OnMultipleWindowClosed", get_OnMultipleWindowClosed, set_OnMultipleWindowClosed);
        L.RegFunction("MultipleWindowClosedDelegate", UniWebView_MultipleWindowClosedDelegate);
        L.RegFunction("MultipleWindowOpenedDelegate", UniWebView_MultipleWindowOpenedDelegate);
        L.RegFunction("OnWebContentProcessTerminatedDelegate", UniWebView_OnWebContentProcessTerminatedDelegate);
        L.RegFunction("OrientationChangedDelegate", UniWebView_OrientationChangedDelegate);
        L.RegFunction("ShouldCloseDelegate", UniWebView_ShouldCloseDelegate);
        L.RegFunction("MessageReceivedDelegate", UniWebView_MessageReceivedDelegate);
        L.RegFunction("PageProgressChangedDelegate", UniWebView_PageProgressChangedDelegate);
        L.RegFunction("PageErrorReceivedDelegate", UniWebView_PageErrorReceivedDelegate);
        L.RegFunction("PageFinishedDelegate", UniWebView_PageFinishedDelegate);
        L.RegFunction("PageStartedDelegate", UniWebView_PageStartedDelegate);
        L.EndClass();
    }

    // RVA: 0x18AB6F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateFrame(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.UpdateFrame();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AB878
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Load(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.Load(ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3), ToLua.CheckString(L, 4));
                return 0;
            }
            if (count == 3)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.Load(ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.Load(ToLua.CheckString(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.Load");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18ABCA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadHTMLString(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.LoadHTMLString(ToLua.CheckString(L, 2), ToLua.CheckString(L, 3), LuaDLL.luaL_checkboolean(L, 4));
                return 0;
            }
            if (count == 3)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.LoadHTMLString(ToLua.CheckString(L, 2), ToLua.CheckString(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.LoadHTMLString");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18ABFE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reload(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.Reload();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AC16C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.Stop();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AC2F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GoBack(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.GoBack();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AC474
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GoForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.GoForward();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AC5F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetOpenLinksInExternalBrowser(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetOpenLinksInExternalBrowser(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AC7C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Show(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Show());
                return 1;
            }
            if (count == 5)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Show(LuaDLL.luaL_checkboolean(L, 2), (UniWebViewTransitionEdge)ToLua.CheckObject(L, 3, typeof(UniWebViewTransitionEdge)), (float)LuaDLL.luaL_checknumber(L, 4), (Action)ToLua.CheckDelegate<Action>(L, 5)));
                return 1;
            }
            if (count == 3)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Show(LuaDLL.luaL_checkboolean(L, 2), (UniWebViewTransitionEdge)ToLua.CheckObject(L, 3, typeof(UniWebViewTransitionEdge))));
                return 1;
            }
            if (count == 4)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Show(LuaDLL.luaL_checkboolean(L, 2), (UniWebViewTransitionEdge)ToLua.CheckObject(L, 3, typeof(UniWebViewTransitionEdge)), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Show(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.Show");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AD004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Hide(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Hide());
                return 1;
            }
            if (count == 5)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Hide(LuaDLL.luaL_checkboolean(L, 2), (UniWebViewTransitionEdge)ToLua.CheckObject(L, 3, typeof(UniWebViewTransitionEdge)), (float)LuaDLL.luaL_checknumber(L, 4), (Action)ToLua.CheckDelegate<Action>(L, 5)));
                return 1;
            }
            if (count == 3)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Hide(LuaDLL.luaL_checkboolean(L, 2), (UniWebViewTransitionEdge)ToLua.CheckObject(L, 3, typeof(UniWebViewTransitionEdge))));
                return 1;
            }
            if (count == 4)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Hide(LuaDLL.luaL_checkboolean(L, 2), (UniWebViewTransitionEdge)ToLua.CheckObject(L, 3, typeof(UniWebViewTransitionEdge)), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.Hide(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.Hide");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AD840
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AnimateTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.AnimateTo(StackTraits<Rect>.Check(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (Action)ToLua.CheckDelegate<Action>(L, 5)));
                return 1;
            }
            if (count == 4)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.AnimateTo(StackTraits<Rect>.Check(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                LuaDLL.lua_pushboolean(L, target.AnimateTo(StackTraits<Rect>.Check(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.AnimateTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18ADE70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddJavaScript(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.AddJavaScript(ToLua.CheckString(L, 2), (Action<UniWebViewNativeResultPayload>)ToLua.CheckDelegate<Action<UniWebViewNativeResultPayload>>(L, 3));
                return 0;
            }
            if (count == 2)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.AddJavaScript(ToLua.CheckString(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.AddJavaScript");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AE184
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EvaluateJavaScript(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.EvaluateJavaScript(ToLua.CheckString(L, 2), (Action<UniWebViewNativeResultPayload>)ToLua.CheckDelegate<Action<UniWebViewNativeResultPayload>>(L, 3));
                return 0;
            }
            if (count == 2)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.EvaluateJavaScript(ToLua.CheckString(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.EvaluateJavaScript");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AE498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddUrlScheme(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.AddUrlScheme(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AE648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveUrlScheme(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.RemoveUrlScheme(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AE7F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddSslExceptionDomain(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.AddSslExceptionDomain(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AE9A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveSslExceptionDomain(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.RemoveSslExceptionDomain(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AEB58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetHeaderField(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetHeaderField(ToLua.CheckString(L, 2), ToLua.CheckString(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AED20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetUserAgent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetUserAgent(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AEED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetUserAgent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            LuaDLL.lua_pushstring(L, target.GetUserAgent());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AF090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetContentInsetAdjustmentBehavior(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetContentInsetAdjustmentBehavior((UniWebViewContentInsetAdjustmentBehavior)ToLua.CheckObject(L, 2, typeof(UniWebViewContentInsetAdjustmentBehavior)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AF2A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllowAutoPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView.SetAllowAutoPlay(LuaDLL.luaL_checkboolean(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AF408
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllowInlinePlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView.SetAllowInlinePlay(LuaDLL.luaL_checkboolean(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AF564
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllowUniversalAccessFromFileURLs(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView.SetAllowUniversalAccessFromFileURLs(LuaDLL.luaL_checkboolean(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AF6C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetJavaScriptEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView.SetJavaScriptEnabled(LuaDLL.luaL_checkboolean(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AF824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllowJavaScriptOpenWindow(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView.SetAllowJavaScriptOpenWindow(LuaDLL.luaL_checkboolean(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AF988
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CleanCache(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.CleanCache();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AFB0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearCookies(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            UniWebView.ClearCookies();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AFC34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCookie(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                UniWebView.SetCookie(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                UniWebView.SetCookie(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.SetCookie");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18AFEA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCookie(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                LuaDLL.lua_pushstring(L, UniWebView.GetCookie(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushstring(L, UniWebView.GetCookie(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.GetCookie");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B014C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearHttpAuthUsernamePassword(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView.ClearHttpAuthUsernamePassword(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B02AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetShowSpinnerWhileLoading(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetShowSpinnerWhileLoading(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B047C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpinnerText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetSpinnerText(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B062C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetHorizontalScrollBarEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetHorizontalScrollBarEnabled(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B07FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVerticalScrollBarEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetVerticalScrollBarEnabled(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B09CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBouncesEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetBouncesEnabled(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B0B9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetZoomEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetZoomEnabled(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B0D6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddPermissionTrustDomain(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.AddPermissionTrustDomain(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B0F1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemovePermissionTrustDomain(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.RemovePermissionTrustDomain(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B10CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBackButtonEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetBackButtonEnabled(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B1298
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetUseWideViewPort(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetUseWideViewPort(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B1468
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLoadWithOverviewMode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetLoadWithOverviewMode(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B1638
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetShowToolbar(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.SetShowToolbar(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 4)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.SetShowToolbar(LuaDLL.luaL_checkboolean(L, 2), LuaDLL.luaL_checkboolean(L, 3), LuaDLL.luaL_checkboolean(L, 4));
                return 0;
            }
            if (count == 5)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.SetShowToolbar(LuaDLL.luaL_checkboolean(L, 2), LuaDLL.luaL_checkboolean(L, 3), LuaDLL.luaL_checkboolean(L, 4), LuaDLL.luaL_checkboolean(L, 5));
                return 0;
            }
            if (count == 3)
            {
                UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
                target.SetShowToolbar(LuaDLL.luaL_checkboolean(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UniWebView.SetShowToolbar");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B1B20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetToolbarDoneButtonText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetToolbarDoneButtonText(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B1CC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetToolbarGoBackButtonText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetToolbarGoBackButtonText(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B1E60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetToolbarGoForwardButtonText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetToolbarGoForwardButtonText(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B2000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetToolbarTintColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetToolbarTintColor(ToLua.ToColor(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B21A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetToolbarTextColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetToolbarTextColor(ToLua.ToColor(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B2340
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetShowToolbarNavigationButtons(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetShowToolbarNavigationButtons(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B2504
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetUserInteractionEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetUserInteractionEnabled(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B26D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetWebContentsDebuggingEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView.SetWebContentsDebuggingEnabled(LuaDLL.luaL_checkboolean(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B2838
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetWindowUserResizeEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetWindowUserResizeEnabled(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B29FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHTMLContent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.GetHTMLContent((Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B2BD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllowBackForwardNavigationGestures(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetAllowBackForwardNavigationGestures(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B2D9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllowFileAccessFromFileURLs(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetAllowFileAccessFromFileURLs(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B2F60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllowHTTPAuthPopUpWindow(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetAllowHTTPAuthPopUpWindow(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B3130
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCalloutEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetCalloutEnabled(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B3300
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSupportMultipleWindows(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetSupportMultipleWindows(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B34D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDefaultFontSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetDefaultFontSize((int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B36A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDragInteractionEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.SetDragInteractionEnabled(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B3864
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Print(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.Print();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B39E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScrollTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            UniWebView target = (UniWebView)ToLua.CheckObject<UniWebView>(L, 1);
            target.ScrollTo((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B3BFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B3E40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Frame(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((UniWebView)obj).Frame);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Frame on a nil value"); }
    }

    // RVA: 0x18B3FEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ReferenceRectTransform(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UniWebView)obj).ReferenceRectTransform);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ReferenceRectTransform on a nil value"); }
    }

    // RVA: 0x18B4194
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Url(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((UniWebView)obj).Url);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Url on a nil value"); }
    }

    // RVA: 0x18B4364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CanGoBack(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UniWebView)obj).CanGoBack);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index CanGoBack on a nil value"); }
    }

    // RVA: 0x18B4534
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CanGoForward(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UniWebView)obj).CanGoForward);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index CanGoForward on a nil value"); }
    }

    // RVA: 0x18B4704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BackgroundColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UniWebView)obj).BackgroundColor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index BackgroundColor on a nil value"); }
    }

    // RVA: 0x18B48A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Alpha(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UniWebView)obj).Alpha);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Alpha on a nil value"); }
    }

    // RVA: 0x18B4A84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnPageStarted(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.PageStartedDelegate)));
        return 1;
    }

    // RVA: 0x18B4B60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnPageFinished(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.PageFinishedDelegate)));
        return 1;
    }

    // RVA: 0x18B4C3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnPageErrorReceived(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.PageErrorReceivedDelegate)));
        return 1;
    }

    // RVA: 0x18B4D18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnPageProgressChanged(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.PageProgressChangedDelegate)));
        return 1;
    }

    // RVA: 0x18B4DF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnMessageReceived(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.MessageReceivedDelegate)));
        return 1;
    }

    // RVA: 0x18B4ED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnShouldClose(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.ShouldCloseDelegate)));
        return 1;
    }

    // RVA: 0x18B4FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnOrientationChanged(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.OrientationChangedDelegate)));
        return 1;
    }

    // RVA: 0x18B5088
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnWebContentProcessTerminated(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.OnWebContentProcessTerminatedDelegate)));
        return 1;
    }

    // RVA: 0x18B5164
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnMultipleWindowOpened(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.MultipleWindowOpenedDelegate)));
        return 1;
    }

    // RVA: 0x18B5240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnMultipleWindowClosed(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UniWebView.MultipleWindowClosedDelegate)));
        return 1;
    }

    // RVA: 0x18B531C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Frame(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((UniWebView)obj).Frame = StackTraits<Rect>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Frame on a nil value"); }
    }

    // RVA: 0x18B5510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ReferenceRectTransform(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((UniWebView)obj).ReferenceRectTransform = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ReferenceRectTransform on a nil value"); }
    }

    // RVA: 0x18B5720
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BackgroundColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((UniWebView)obj).BackgroundColor = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index BackgroundColor on a nil value"); }
    }

    // RVA: 0x18B58C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Alpha(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((UniWebView)obj).Alpha = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Alpha on a nil value"); }
    }

    // RVA: 0x18B5A98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnPageStarted(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnPageStarted' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnPageStarted += (UniWebView.PageStartedDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnPageStarted -= (UniWebView.PageStartedDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B5DD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnPageFinished(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnPageFinished' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnPageFinished += (UniWebView.PageFinishedDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnPageFinished -= (UniWebView.PageFinishedDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B6110
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnPageErrorReceived(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnPageErrorReceived' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnPageErrorReceived += (UniWebView.PageErrorReceivedDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnPageErrorReceived -= (UniWebView.PageErrorReceivedDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B644C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnPageProgressChanged(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnPageProgressChanged' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnPageProgressChanged += (UniWebView.PageProgressChangedDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnPageProgressChanged -= (UniWebView.PageProgressChangedDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B6788
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnMessageReceived(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnMessageReceived' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnMessageReceived += (UniWebView.MessageReceivedDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnMessageReceived -= (UniWebView.MessageReceivedDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B6AC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnShouldClose(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnShouldClose' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnShouldClose += (UniWebView.ShouldCloseDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnShouldClose -= (UniWebView.ShouldCloseDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B6E00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnOrientationChanged(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnOrientationChanged' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnOrientationChanged += (UniWebView.OrientationChangedDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnOrientationChanged -= (UniWebView.OrientationChangedDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B713C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnWebContentProcessTerminated(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnWebContentProcessTerminated' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnWebContentProcessTerminated += (UniWebView.OnWebContentProcessTerminatedDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnWebContentProcessTerminated -= (UniWebView.OnWebContentProcessTerminatedDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B7478
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnMultipleWindowOpened(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnMultipleWindowOpened' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnMultipleWindowOpened += (UniWebView.MultipleWindowOpenedDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnMultipleWindowOpened -= (UniWebView.MultipleWindowOpenedDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B77B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnMultipleWindowClosed(IntPtr L)
    {
        try
        {
            UniWebView target = (UniWebView)ToLua.CheckObject(L, 1, typeof(UniWebView));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UniWebView.OnMultipleWindowClosed' can only appear on the left hand side of += or -= when used outside of the type 'UniWebView'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnMultipleWindowClosed += (UniWebView.MultipleWindowClosedDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnMultipleWindowClosed -= (UniWebView.MultipleWindowClosedDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B7AF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_MultipleWindowClosedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.MultipleWindowClosedDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.MultipleWindowClosedDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B7D58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_MultipleWindowOpenedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.MultipleWindowOpenedDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.MultipleWindowOpenedDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B7FC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_OnWebContentProcessTerminatedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.OnWebContentProcessTerminatedDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.OnWebContentProcessTerminatedDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B8228
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_OrientationChangedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.OrientationChangedDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.OrientationChangedDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B8490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_ShouldCloseDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.ShouldCloseDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.ShouldCloseDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B86F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_MessageReceivedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.MessageReceivedDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.MessageReceivedDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B8960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_PageProgressChangedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.PageProgressChangedDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.PageProgressChangedDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B8BC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_PageErrorReceivedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.PageErrorReceivedDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.PageErrorReceivedDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B8E30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_PageFinishedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.PageFinishedDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.PageFinishedDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18B9098
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_PageStartedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<UniWebView.PageStartedDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<UniWebView.PageStartedDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18BACC8
    public UniWebViewWrap() { }
}
