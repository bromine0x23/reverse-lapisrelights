// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UISpriteFontWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class UISpriteFontWrap
{
    // RVA: 0x1E052A0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UISpriteFont), typeof(MonoBehaviour), null);
        L.RegFunction("Create", Create);
        L.RegFunction("SetText", SetText);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Align", get_Align, set_Align);
        L.RegVar("RootNum", get_RootNum, set_RootNum);
        L.RegVar("PreFix", get_PreFix, set_PreFix);
        L.RegVar("Sprites", get_Sprites, set_Sprites);
        L.RegVar("m_RefreshFont", get_m_RefreshFont, set_m_RefreshFont);
        L.EndClass();
    }

    // RVA: 0x1E03B88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UISpriteFont obj = (UISpriteFont)ToLua.CheckObject<UISpriteFont>(L, 1);
            obj.Create();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E03D08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UISpriteFont obj = (UISpriteFont)ToLua.CheckObject<UISpriteFont>(L, 1);
            string text = ToLua.CheckString(L, 2);
            obj.SetText(text);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E03EB8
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E040FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Align(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISpriteFont)o).Align);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Align on a nil value");
        }
    }

    // RVA: 0x1E042B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RootNum(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed<GameObject>(L, ((UISpriteFont)o).RootNum);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RootNum on a nil value");
        }
    }

    // RVA: 0x1E04460
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PreFix(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((UISpriteFont)o).PreFix);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index PreFix on a nil value");
        }
    }

    // RVA: 0x1E04624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Sprites(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISpriteFont)o).Sprites);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Sprites on a nil value");
        }
    }

    // RVA: 0x1E047C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_RefreshFont(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((UISpriteFont)o).m_RefreshFont);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_RefreshFont on a nil value");
        }
    }

    // RVA: 0x1E04988
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Align(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISpriteFont)o).Align =
                (UISpriteFont.AlignMode)ToLua.CheckObject(
                    L, 2, typeof(UISpriteFont.AlignMode));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Align on a nil value");
        }
    }

    // RVA: 0x1E04BA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_RootNum(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISpriteFont)o).RootNum =
                (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RootNum on a nil value");
        }
    }

    // RVA: 0x1E04DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_PreFix(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISpriteFont)o).PreFix = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index PreFix on a nil value");
        }
    }

    // RVA: 0x1E04F50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Sprites(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISpriteFont)o).Sprites = ToLua.CheckObjectArray<Sprite>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Sprites on a nil value");
        }
    }

    // RVA: 0x1E050FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_RefreshFont(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISpriteFont)o).m_RefreshFont = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_RefreshFont on a nil value");
        }
    }

    // RVA: 0x1E05674
    public UISpriteFontWrap() : base()
    {
    }
}
