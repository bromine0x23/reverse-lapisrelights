// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23D2CB8
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_CanvasWrap
{
    // RVA: 0x23D2214
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Canvas), typeof(Behaviour), null);
        L.RegFunction("GetDefaultCanvasMaterial", GetDefaultCanvasMaterial);
        L.RegFunction("GetETC1SupportedCanvasMaterial", GetETC1SupportedCanvasMaterial);
        L.RegFunction("ForceUpdateCanvases", ForceUpdateCanvases);
        L.RegFunction("New", _CreateUnityEngine_Canvas);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("renderMode", get_renderMode, set_renderMode);
        L.RegVar("isRootCanvas", get_isRootCanvas, null);
        L.RegVar("pixelRect", get_pixelRect, null);
        L.RegVar("scaleFactor", get_scaleFactor, set_scaleFactor);
        L.RegVar("referencePixelsPerUnit", get_referencePixelsPerUnit, set_referencePixelsPerUnit);
        L.RegVar("overridePixelPerfect", get_overridePixelPerfect, set_overridePixelPerfect);
        L.RegVar("pixelPerfect", get_pixelPerfect, set_pixelPerfect);
        L.RegVar("planeDistance", get_planeDistance, set_planeDistance);
        L.RegVar("renderOrder", get_renderOrder, null);
        L.RegVar("overrideSorting", get_overrideSorting, set_overrideSorting);
        L.RegVar("sortingOrder", get_sortingOrder, set_sortingOrder);
        L.RegVar("targetDisplay", get_targetDisplay, set_targetDisplay);
        L.RegVar("sortingLayerID", get_sortingLayerID, set_sortingLayerID);
        L.RegVar("cachedSortingLayerValue", get_cachedSortingLayerValue, null);
        L.RegVar("additionalShaderChannels", get_additionalShaderChannels, set_additionalShaderChannels);
        L.RegVar("sortingLayerName", get_sortingLayerName, set_sortingLayerName);
        L.RegVar("rootCanvas", get_rootCanvas, null);
        L.RegVar("renderingDisplaySize", get_renderingDisplaySize, null);
        L.RegVar("worldCamera", get_worldCamera, set_worldCamera);
        L.RegVar("normalizedSortingGridSize", get_normalizedSortingGridSize, set_normalizedSortingGridSize);
        L.RegVar("preWillRenderCanvases", get_preWillRenderCanvases, set_preWillRenderCanvases);
        L.RegVar("willRenderCanvases", get_willRenderCanvases, set_willRenderCanvases);
        L.RegFunction("WillRenderCanvases", UnityEngine_Canvas_WillRenderCanvases);
        L.EndClass();
    }

    // RVA: 0x23CD6AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Canvas(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Canvas.New");
            ToLua.PushSealed(L, new Canvas());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23CD86C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDefaultCanvasMaterial(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Material ret = Canvas.GetDefaultCanvasMaterial();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23CD9B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetETC1SupportedCanvasMaterial(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Material ret = Canvas.GetETC1SupportedCanvasMaterial();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23CDAF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForceUpdateCanvases(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Canvas.ForceUpdateCanvases();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23CDC20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23CDE64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RenderMode ret = ((Canvas)o).renderMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index renderMode on a nil value"); }
    }

    // RVA: 0x23D021C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).renderMode = (RenderMode)ToLua.CheckObject(L, 2, typeof(RenderMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index renderMode on a nil value"); }
    }

    // RVA: 0x23CE014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isRootCanvas(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Canvas)o).isRootCanvas;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isRootCanvas on a nil value"); }
    }

    // RVA: 0x23CE1CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect ret = ((Canvas)o).pixelRect;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelRect on a nil value"); }
    }

    // RVA: 0x23CE364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scaleFactor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Canvas)o).scaleFactor;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scaleFactor on a nil value"); }
    }

    // RVA: 0x23D0424
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scaleFactor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).scaleFactor = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scaleFactor on a nil value"); }
    }

    // RVA: 0x23CE528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_referencePixelsPerUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Canvas)o).referencePixelsPerUnit;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index referencePixelsPerUnit on a nil value"); }
    }

    // RVA: 0x23D05DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_referencePixelsPerUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).referencePixelsPerUnit = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index referencePixelsPerUnit on a nil value"); }
    }

    // RVA: 0x23CEA5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_planeDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Canvas)o).planeDistance;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index planeDistance on a nil value"); }
    }

    // RVA: 0x23D0B04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_planeDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).planeDistance = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index planeDistance on a nil value"); }
    }

    // RVA: 0x23CFEA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_normalizedSortingGridSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Canvas)o).normalizedSortingGridSize;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedSortingGridSize on a nil value"); }
    }

    // RVA: 0x23D193C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_normalizedSortingGridSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).normalizedSortingGridSize = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedSortingGridSize on a nil value"); }
    }

    // RVA: 0x23CE6EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_overridePixelPerfect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Canvas)o).overridePixelPerfect;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index overridePixelPerfect on a nil value"); }
    }

    // RVA: 0x23D0794
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_overridePixelPerfect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).overridePixelPerfect = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index overridePixelPerfect on a nil value"); }
    }

    // RVA: 0x23CE8A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelPerfect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Canvas)o).pixelPerfect;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelPerfect on a nil value"); }
    }

    // RVA: 0x23D094C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pixelPerfect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).pixelPerfect = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelPerfect on a nil value"); }
    }

    // RVA: 0x23CEDD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_overrideSorting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Canvas)o).overrideSorting;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index overrideSorting on a nil value"); }
    }

    // RVA: 0x23D0CBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_overrideSorting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).overrideSorting = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index overrideSorting on a nil value"); }
    }

    // RVA: 0x23CEC20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderOrder(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Canvas)o).renderOrder;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index renderOrder on a nil value"); }
    }

    // RVA: 0x23CEF90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortingOrder(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Canvas)o).sortingOrder;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingOrder on a nil value"); }
    }

    // RVA: 0x23D0E74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sortingOrder(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).sortingOrder = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingOrder on a nil value"); }
    }

    // RVA: 0x23CF148
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetDisplay(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Canvas)o).targetDisplay;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index targetDisplay on a nil value"); }
    }

    // RVA: 0x23D102C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetDisplay(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).targetDisplay = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index targetDisplay on a nil value"); }
    }

    // RVA: 0x23CF300
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortingLayerID(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Canvas)o).sortingLayerID;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingLayerID on a nil value"); }
    }

    // RVA: 0x23D11E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sortingLayerID(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).sortingLayerID = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingLayerID on a nil value"); }
    }

    // RVA: 0x23CF4B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cachedSortingLayerValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Canvas)o).cachedSortingLayerValue;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cachedSortingLayerValue on a nil value"); }
    }

    // RVA: 0x23CF670
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_additionalShaderChannels(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            AdditionalCanvasShaderChannels ret = ((Canvas)o).additionalShaderChannels;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index additionalShaderChannels on a nil value"); }
    }

    // RVA: 0x23D139C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_additionalShaderChannels(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).additionalShaderChannels = (AdditionalCanvasShaderChannels)ToLua.CheckObject(L, 2, typeof(AdditionalCanvasShaderChannels));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index additionalShaderChannels on a nil value"); }
    }

    // RVA: 0x23CF820
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortingLayerName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((Canvas)o).sortingLayerName;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingLayerName on a nil value"); }
    }

    // RVA: 0x23D15A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sortingLayerName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).sortingLayerName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingLayerName on a nil value"); }
    }

    // RVA: 0x23CF9D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rootCanvas(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Canvas ret = ((Canvas)o).rootCanvas;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rootCanvas on a nil value"); }
    }

    // RVA: 0x23CFB74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderingDisplaySize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Canvas)o).renderingDisplaySize;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index renderingDisplaySize on a nil value"); }
    }

    // RVA: 0x23CFD04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_worldCamera(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Camera ret = ((Canvas)o).worldCamera;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index worldCamera on a nil value"); }
    }

    // RVA: 0x23D173C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_worldCamera(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Canvas)o).worldCamera = (Camera)ToLua.CheckObject(L, 2, typeof(Camera));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index worldCamera on a nil value"); }
    }

    // RVA: 0x23D0064
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preWillRenderCanvases(IntPtr L)
    {
        try
        {
            ToLua.Push(L, new EventObject(typeof(Canvas.WillRenderCanvases)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D1AF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_preWillRenderCanvases(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_isuserdata(L, 2) != 0)
            {
                EventObject ev = ToLua.ToObject(L, 2) as EventObject;
                if (ev != null)
                {
                    if (ev.op == EventOp.Add)
                        Canvas.preWillRenderCanvases += (Canvas.WillRenderCanvases)ev.func;
                    else if (ev.op == EventOp.Sub)
                        Canvas.preWillRenderCanvases -= (Canvas.WillRenderCanvases)ev.func;
                    return 0;
                }
            }
            return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Canvas.preWillRenderCanvases' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Canvas'");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D0140
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_willRenderCanvases(IntPtr L)
    {
        try
        {
            ToLua.Push(L, new EventObject(typeof(Canvas.WillRenderCanvases)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D1D50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_willRenderCanvases(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_isuserdata(L, 2) != 0)
            {
                EventObject ev = ToLua.ToObject(L, 2) as EventObject;
                if (ev != null)
                {
                    if (ev.op == EventOp.Add)
                        Canvas.willRenderCanvases += (Canvas.WillRenderCanvases)ev.func;
                    else if (ev.op == EventOp.Sub)
                        Canvas.willRenderCanvases -= (Canvas.WillRenderCanvases)ev.func;
                    return 0;
                }
            }
            return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Canvas.willRenderCanvases' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Canvas'");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D1FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Canvas_WillRenderCanvases(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                Canvas.WillRenderCanvases arg0 = (Canvas.WillRenderCanvases)DelegateTraits<Canvas.WillRenderCanvases>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                Canvas.WillRenderCanvases arg0 = (Canvas.WillRenderCanvases)DelegateTraits<Canvas.WillRenderCanvases>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
