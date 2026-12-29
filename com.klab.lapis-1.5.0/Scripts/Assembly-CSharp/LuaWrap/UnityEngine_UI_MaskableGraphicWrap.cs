// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x21A71BC
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_MaskableGraphicWrap
{
    // RVA: 0x21A6DB8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MaskableGraphic), typeof(Graphic), null);
        L.RegFunction("GetModifiedMaterial", GetModifiedMaterial);
        L.RegFunction("Cull", Cull);
        L.RegFunction("SetClipRect", SetClipRect);
        L.RegFunction("SetClipSoftness", SetClipSoftness);
        L.RegFunction("RecalculateClipping", RecalculateClipping);
        L.RegFunction("RecalculateMasking", RecalculateMasking);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onCullStateChanged", get_onCullStateChanged, set_onCullStateChanged);
        L.RegVar("maskable", get_maskable, set_maskable);
        L.RegVar("isMaskingGraphic", get_isMaskingGraphic, set_isMaskingGraphic);
        L.EndClass();
    }

    // RVA: 0x21A53F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetModifiedMaterial(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MaskableGraphic obj = (MaskableGraphic)ToLua.CheckObject<MaskableGraphic>(L, 1);
            Material arg0 = (Material)ToLua.CheckObject<Material>(L, 2);
            Material ret = obj.GetModifiedMaterial(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A563C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Cull(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            MaskableGraphic obj = (MaskableGraphic)ToLua.CheckObject<MaskableGraphic>(L, 1);
            Rect arg0 = StackTraits<Rect>.Check(L, 2);
            bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
            obj.Cull(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A58D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetClipRect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            MaskableGraphic obj = (MaskableGraphic)ToLua.CheckObject<MaskableGraphic>(L, 1);
            Rect arg0 = StackTraits<Rect>.Check(L, 2);
            bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
            obj.SetClipRect(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A5B64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetClipSoftness(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MaskableGraphic obj = (MaskableGraphic)ToLua.CheckObject<MaskableGraphic>(L, 1);
            Vector2 arg0 = ToLua.ToVector2(L, 2);
            obj.SetClipSoftness(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A5D44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RecalculateClipping(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MaskableGraphic obj = (MaskableGraphic)ToLua.CheckObject<MaskableGraphic>(L, 1);
            obj.RecalculateClipping();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A5EFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RecalculateMasking(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MaskableGraphic obj = (MaskableGraphic)ToLua.CheckObject<MaskableGraphic>(L, 1);
            obj.RecalculateMasking();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A60B4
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

    // RVA: 0x21A62F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onCullStateChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            MaskableGraphic.CullStateChangedEvent ret = ((MaskableGraphic)o).onCullStateChanged;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onCullStateChanged on a nil value"); }
    }

    // RVA: 0x21A6498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maskable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((MaskableGraphic)o).maskable;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index maskable on a nil value"); }
    }

    // RVA: 0x21A6660
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isMaskingGraphic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((MaskableGraphic)o).isMaskingGraphic;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isMaskingGraphic on a nil value"); }
    }

    // RVA: 0x21A6828
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onCullStateChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MaskableGraphic)o).onCullStateChanged = (MaskableGraphic.CullStateChangedEvent)ToLua.CheckObject<MaskableGraphic.CullStateChangedEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onCullStateChanged on a nil value"); }
    }

    // RVA: 0x21A6A10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maskable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MaskableGraphic)o).maskable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index maskable on a nil value"); }
    }

    // RVA: 0x21A6BE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isMaskingGraphic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MaskableGraphic)o).isMaskingGraphic = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isMaskingGraphic on a nil value"); }
    }

}
