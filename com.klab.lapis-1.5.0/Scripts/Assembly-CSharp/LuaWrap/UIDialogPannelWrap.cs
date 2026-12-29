// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19D34F0
using System;
using Jigbox.Components;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UIDialogPannelWrap
{
    // RVA: 0x19D3074
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIDialogPannel), typeof(UIView), null);
        L.RegFunction("RegistEvent", RegistEvent);
        L.RegFunction("UnRegistEvent", UnRegistEvent);
        L.RegFunction("OnClickDialog", OnClickDialog);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("LeftRoot", get_LeftRoot, set_LeftRoot);
        L.RegVar("MarkLeft", get_MarkLeft, set_MarkLeft);
        L.RegVar("NameLeft", get_NameLeft, set_NameLeft);
        L.RegVar("DialogLeft", get_DialogLeft, set_DialogLeft);
        L.RegVar("DialogView", get_DialogView, set_DialogView);
        L.RegVar("DialogText", get_DialogText, set_DialogText);
        L.EndClass();
    }

    // RVA: 0x19D13B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIDialogPannel obj = (UIDialogPannel)ToLua.CheckObject<UIDialogPannel>(L, 1);
            obj.RegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D1564
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnRegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIDialogPannel obj = (UIDialogPannel)ToLua.CheckObject<UIDialogPannel>(L, 1);
            obj.UnRegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D1718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnClickDialog(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIDialogPannel obj = (UIDialogPannel)ToLua.CheckObject<UIDialogPannel>(L, 1);
            obj.OnClickDialog();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D18D0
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

    // RVA: 0x19D1B14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LeftRoot(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIDialogPannel)o).LeftRoot);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LeftRoot on a nil value"); }
    }

    // RVA: 0x19D1CBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MarkLeft(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIDialogPannel)o).MarkLeft);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MarkLeft on a nil value"); }
    }

    // RVA: 0x19D1E64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_NameLeft(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIDialogPannel)o).NameLeft);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index NameLeft on a nil value"); }
    }

    // RVA: 0x19D2004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DialogLeft(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIDialogPannel)o).DialogLeft);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DialogLeft on a nil value"); }
    }

    // RVA: 0x19D21A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DialogView(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIDialogPannel)o).DialogView);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DialogView on a nil value"); }
    }

    // RVA: 0x19D2344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DialogText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((UIDialogPannel)o).DialogText);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DialogText on a nil value"); }
    }

    // RVA: 0x19D2508
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LeftRoot(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDialogPannel)o).LeftRoot = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LeftRoot on a nil value"); }
    }

    // RVA: 0x19D2710
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_MarkLeft(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDialogPannel)o).MarkLeft = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MarkLeft on a nil value"); }
    }

    // RVA: 0x19D2918
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_NameLeft(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDialogPannel)o).NameLeft = (Text)ToLua.CheckObject<Text>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index NameLeft on a nil value"); }
    }

    // RVA: 0x19D2B00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DialogLeft(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDialogPannel)o).DialogLeft = (Text)ToLua.CheckObject<Text>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DialogLeft on a nil value"); }
    }

    // RVA: 0x19D2CE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DialogView(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDialogPannel)o).DialogView = (TextView)ToLua.CheckObject<TextView>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DialogView on a nil value"); }
    }

    // RVA: 0x19D2ED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DialogText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDialogPannel)o).DialogText = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DialogText on a nil value"); }
    }
}
