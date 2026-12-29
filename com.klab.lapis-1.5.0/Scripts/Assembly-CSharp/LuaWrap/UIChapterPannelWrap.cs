// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19CFF50
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UIChapterPannelWrap
{
    // RVA: 0x19CFA04
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIChapterPannel), typeof(UIView), null);
        L.RegFunction("Init", Init);
        L.RegFunction("HideTitleNum", HideTitleNum);
        L.RegFunction("RefreshView", RefreshView);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Number0", get_Number0, set_Number0);
        L.RegVar("Number1", get_Number1, set_Number1);
        L.RegVar("numbers", get_numbers, set_numbers);
        L.RegVar("ChapterTitle", get_ChapterTitle, set_ChapterTitle);
        L.RegVar("TitleKey", get_TitleKey, set_TitleKey);
        L.RegVar("number0", get_number0, set_number0);
        L.RegVar("number1", get_number1, set_number1);
        L.RegVar("listTitleNum", get_listTitleNum, set_listTitleNum);
        L.EndClass();
    }

    // RVA: 0x19CD5FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIChapterPannel obj = (UIChapterPannel)ToLua.CheckObject<UIChapterPannel>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19CD7B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HideTitleNum(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIChapterPannel obj = (UIChapterPannel)ToLua.CheckObject<UIChapterPannel>(L, 1);
            obj.HideTitleNum();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19CD934
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RefreshView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIChapterPannel obj = (UIChapterPannel)ToLua.CheckObject<UIChapterPannel>(L, 1);
            obj.RefreshView();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19CDAB8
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

    // RVA: 0x19CDCFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Number0(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIChapterPannel)o).Number0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Number0 on a nil value"); }
    }

    // RVA: 0x19CDEA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Number1(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIChapterPannel)o).Number1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Number1 on a nil value"); }
    }

    // RVA: 0x19CE04C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_numbers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIChapterPannel)o).numbers);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index numbers on a nil value"); }
    }

    // RVA: 0x19CE1F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ChapterTitle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIChapterPannel)o).ChapterTitle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ChapterTitle on a nil value"); }
    }

    // RVA: 0x19CE394
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TitleKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((UIChapterPannel)o).TitleKey);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TitleKey on a nil value"); }
    }

    // RVA: 0x19CE558
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_number0(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UIChapterPannel)o).number0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index number0 on a nil value"); }
    }

    // RVA: 0x19CE71C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_number1(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UIChapterPannel)o).number1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index number1 on a nil value"); }
    }

    // RVA: 0x19CE8E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_listTitleNum(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIChapterPannel)o).listTitleNum);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index listTitleNum on a nil value"); }
    }

    // RVA: 0x19CEA88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Number0(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIChapterPannel)o).Number0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Number0 on a nil value"); }
    }

    // RVA: 0x19CEC90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Number1(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIChapterPannel)o).Number1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Number1 on a nil value"); }
    }

    // RVA: 0x19CEE98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_numbers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIChapterPannel)o).numbers = (List<Sprite>)ToLua.CheckObject(L, 2, typeof(List<Sprite>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index numbers on a nil value"); }
    }

    // RVA: 0x19CF0BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ChapterTitle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIChapterPannel)o).ChapterTitle = (Text)ToLua.CheckObject<Text>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ChapterTitle on a nil value"); }
    }

    // RVA: 0x19CF2A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_TitleKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIChapterPannel)o).TitleKey = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TitleKey on a nil value"); }
    }

    // RVA: 0x19CF448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_number0(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIChapterPannel)o).number0 = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index number0 on a nil value"); }
    }

    // RVA: 0x19CF614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_number1(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIChapterPannel)o).number1 = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index number1 on a nil value"); }
    }

    // RVA: 0x19CF7E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_listTitleNum(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIChapterPannel)o).listTitleNum = (List<GameObject>)ToLua.CheckObject(L, 2, typeof(List<GameObject>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index listTitleNum on a nil value"); }
    }
}
