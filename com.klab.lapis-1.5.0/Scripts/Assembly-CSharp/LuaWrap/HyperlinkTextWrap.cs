// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x175B2E8
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class HyperlinkTextWrap
{
    // RVA: 0x175AE84
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(HyperlinkText), typeof(Text), null);
        L.RegFunction("GenerateHyperlink", GenerateHyperlink);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("hostText", get_hostText, set_hostText);
        L.RegVar("templateText", get_templateText, set_templateText);
        L.RegVar("hyperlinkText", get_hyperlinkText, set_hyperlinkText);
        L.RegVar("hyperlinkColor", get_hyperlinkColor, set_hyperlinkColor);
        L.RegVar("outlineColor", get_outlineColor, set_outlineColor);
        L.RegVar("param", get_param, set_param);
        L.RegVar("onClickHyperlink", get_onClickHyperlink, set_onClickHyperlink);
        L.EndClass();
    }

    // RVA: 0x17592DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateHyperlink(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (HyperlinkText)ToLua.CheckObject<HyperlinkText>(L, 1);
            obj.GenerateHyperlink();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1759460
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object left = ToLua.ToObject(L, 1);
            object right = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)left == (UnityEngine.Object)right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17596A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hostText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, (object)((HyperlinkText)o).hostText);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hostText on a nil value"); }
    }

    // RVA: 0x1759844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_templateText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, (object)((HyperlinkText)o).templateText);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index templateText on a nil value"); }
    }

    // RVA: 0x17599E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hyperlinkText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((HyperlinkText)o).hyperlinkText);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hyperlinkText on a nil value"); }
    }

    // RVA: 0x1759BA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hyperlinkColor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Color value = ((HyperlinkText)o).hyperlinkColor;
            ToLua.Push(L, value);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hyperlinkColor on a nil value"); }
    }

    // RVA: 0x1759D54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_outlineColor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Color value = ((HyperlinkText)o).outlineColor;
            ToLua.Push(L, value);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index outlineColor on a nil value"); }
    }

    // RVA: 0x1759F00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_param(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, (UnityEngine.Object)((HyperlinkText)o).param);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index param on a nil value"); }
    }

    // RVA: 0x175A0A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onClickHyperlink(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((HyperlinkText)o).onClickHyperlink);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onClickHyperlink on a nil value"); }
    }

    // RVA: 0x175A240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hostText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (Text)ToLua.CheckObject<Text>(L, 2);
            ((HyperlinkText)o).hostText = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hostText on a nil value"); }
    }

    // RVA: 0x175A428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_templateText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (Text)ToLua.CheckObject<Text>(L, 2);
            ((HyperlinkText)o).templateText = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index templateText on a nil value"); }
    }

    // RVA: 0x175A610
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hyperlinkText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HyperlinkText)o).hyperlinkText = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hyperlinkText on a nil value"); }
    }

    // RVA: 0x175A7B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hyperlinkColor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HyperlinkText)o).hyperlinkColor = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hyperlinkColor on a nil value"); }
    }

    // RVA: 0x175A964
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_outlineColor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HyperlinkText)o).outlineColor = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index outlineColor on a nil value"); }
    }

    // RVA: 0x175AB14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_param(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HyperlinkText)o).param = ToLua.ToVarObject(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index param on a nil value"); }
    }

    // RVA: 0x175ACB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onClickHyperlink(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HyperlinkText)o).onClickHyperlink = (Action<object>)ToLua.CheckDelegate<Action<object>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onClickHyperlink on a nil value"); }
    }

    // RVA: 0x175B2E8
    public HyperlinkTextWrap()
    {
    }
}
