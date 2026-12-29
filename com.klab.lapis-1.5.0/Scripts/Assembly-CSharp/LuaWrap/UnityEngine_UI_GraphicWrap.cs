// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1D06730
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class UnityEngine_UI_GraphicWrap
{
    // RVA: 0x1D05D8C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Graphic), typeof(UIBehaviour), null);
        L.RegFunction("SetAllDirty", SetAllDirty);
        L.RegFunction("SetLayoutDirty", SetLayoutDirty);
        L.RegFunction("SetVerticesDirty", SetVerticesDirty);
        L.RegFunction("SetMaterialDirty", SetMaterialDirty);
        L.RegFunction("OnCullingChanged", OnCullingChanged);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("LayoutComplete", LayoutComplete);
        L.RegFunction("GraphicUpdateComplete", GraphicUpdateComplete);
        L.RegFunction("SetNativeSize", SetNativeSize);
        L.RegFunction("Raycast", Raycast);
        L.RegFunction("PixelAdjustPoint", PixelAdjustPoint);
        L.RegFunction("GetPixelAdjustedRect", GetPixelAdjustedRect);
        L.RegFunction("CrossFadeColor", CrossFadeColor);
        L.RegFunction("CrossFadeAlpha", CrossFadeAlpha);
        L.RegFunction("RegisterDirtyLayoutCallback", RegisterDirtyLayoutCallback);
        L.RegFunction("UnregisterDirtyLayoutCallback", UnregisterDirtyLayoutCallback);
        L.RegFunction("RegisterDirtyVerticesCallback", RegisterDirtyVerticesCallback);
        L.RegFunction("UnregisterDirtyVerticesCallback", UnregisterDirtyVerticesCallback);
        L.RegFunction("RegisterDirtyMaterialCallback", RegisterDirtyMaterialCallback);
        L.RegFunction("UnregisterDirtyMaterialCallback", UnregisterDirtyMaterialCallback);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("defaultGraphicMaterial", get_defaultGraphicMaterial, null);
        L.RegVar("color", get_color, set_color);
        L.RegVar("raycastTarget", get_raycastTarget, set_raycastTarget);
        L.RegVar("depth", get_depth, null);
        L.RegVar("rectTransform", get_rectTransform, null);
        L.RegVar("canvas", get_canvas, null);
        L.RegVar("canvasRenderer", get_canvasRenderer, null);
        L.RegVar("defaultMaterial", get_defaultMaterial, null);
        L.RegVar("material", get_material, set_material);
        L.RegVar("materialForRendering", get_materialForRendering, null);
        L.RegVar("mainTexture", get_mainTexture, null);
        L.EndClass();
    }

    // RVA: 0x1D01914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllDirty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            obj.SetAllDirty();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D01ACC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutDirty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            obj.SetLayoutDirty();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D01C84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVerticesDirty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            obj.SetVerticesDirty();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D01E3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaterialDirty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            obj.SetMaterialDirty();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D01FF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnCullingChanged(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            obj.OnCullingChanged();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D02404
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LayoutComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            obj.LayoutComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D025BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GraphicUpdateComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            obj.GraphicUpdateComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D02774
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetNativeSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            obj.SetNativeSize();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D021AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            CanvasUpdate arg0 = (CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate));
            obj.Rebuild(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D0292C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Raycast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            Vector2 arg0 = ToLua.ToVector2(L, 2);
            Camera arg1 = (Camera)ToLua.CheckObject(L, 3, typeof(Camera));
            bool ret = obj.Raycast(arg0, arg1);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D02BE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PixelAdjustPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            Vector2 arg0 = ToLua.ToVector2(L, 2);
            Vector2 ret = obj.PixelAdjustPoint(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D02DA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPixelAdjustedRect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            Rect ret = obj.GetPixelAdjustedRect();
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D02F4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFadeColor(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 6)
            {
                Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
                Color arg0 = ToLua.ToColor(L, 2);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
                bool arg2 = LuaDLL.luaL_checkboolean(L, 4);
                bool arg3 = LuaDLL.luaL_checkboolean(L, 5);
                bool arg4 = LuaDLL.luaL_checkboolean(L, 6);
                obj.CrossFadeColor(arg0, arg1, arg2, arg3, arg4);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 5)
            {
                Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
                Color arg0 = ToLua.ToColor(L, 2);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
                bool arg2 = LuaDLL.luaL_checkboolean(L, 4);
                bool arg3 = LuaDLL.luaL_checkboolean(L, 5);
                obj.CrossFadeColor(arg0, arg1, arg2, arg3);
                return 0;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.UI.Graphic.CrossFadeColor");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D033DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFadeAlpha(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            bool arg2 = LuaDLL.luaL_checkboolean(L, 4);
            obj.CrossFadeAlpha(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D03628
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegisterDirtyLayoutCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            UnityAction arg0 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            obj.RegisterDirtyLayoutCallback(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D03808
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnregisterDirtyLayoutCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            UnityAction arg0 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            obj.UnregisterDirtyLayoutCallback(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D039E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegisterDirtyVerticesCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            UnityAction arg0 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            obj.RegisterDirtyVerticesCallback(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D03BC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnregisterDirtyVerticesCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            UnityAction arg0 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            obj.UnregisterDirtyVerticesCallback(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D03DA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegisterDirtyMaterialCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            UnityAction arg0 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            obj.RegisterDirtyMaterialCallback(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D03F88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnregisterDirtyMaterialCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic obj = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            UnityAction arg0 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            obj.UnregisterDirtyMaterialCallback(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D04168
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

    // RVA: 0x1D043AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultGraphicMaterial(IntPtr L)
    {
        try
        {
            Material ret = Graphic.defaultGraphicMaterial;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D04500
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_color(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Color ret = ((Graphic)o).color;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index color on a nil value"); }
    }

    // RVA: 0x1D05774
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_color(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Graphic)o).color = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index color on a nil value"); }
    }

    // RVA: 0x1D046E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_raycastTarget(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Graphic)o).raycastTarget;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index raycastTarget on a nil value"); }
    }

    // RVA: 0x1D05954
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_raycastTarget(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Graphic)o).raycastTarget = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index raycastTarget on a nil value"); }
    }

    // RVA: 0x1D048E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_depth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Graphic)o).depth;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index depth on a nil value"); }
    }

    // RVA: 0x1D04ABC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rectTransform(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RectTransform ret = ((Graphic)o).rectTransform;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rectTransform on a nil value"); }
    }

    // RVA: 0x1D04C74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canvas(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Canvas ret = ((Graphic)o).canvas;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index canvas on a nil value"); }
    }

    // RVA: 0x1D04E2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canvasRenderer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CanvasRenderer ret = ((Graphic)o).canvasRenderer;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index canvasRenderer on a nil value"); }
    }

    // RVA: 0x1D04FE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultMaterial(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Material ret = ((Graphic)o).defaultMaterial;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index defaultMaterial on a nil value"); }
    }

    // RVA: 0x1D051C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_material(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Material ret = ((Graphic)o).material;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index material on a nil value"); }
    }

    // RVA: 0x1D05B5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_material(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Graphic)o).material = (Material)ToLua.CheckObject<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index material on a nil value"); }
    }

    // RVA: 0x1D053AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_materialForRendering(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Material ret = ((Graphic)o).materialForRendering;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index materialForRendering on a nil value"); }
    }

    // RVA: 0x1D05590
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mainTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Texture ret = ((Graphic)o).mainTexture;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mainTexture on a nil value"); }
    }

}
