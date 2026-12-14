// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1D00364
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_Dropdown_OptionDataWrap
{
    // RVA: 0x1D00148
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Dropdown.OptionData), typeof(object), null);
        L.RegFunction("New", _CreateUnityEngine_UI_Dropdown_OptionData);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("text", get_text, set_text);
        L.RegVar("image", get_image, set_image);
        L.EndClass();
    }

    // RVA: 0x1CFF5D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_UI_Dropdown_OptionData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 0)
            {
                ToLua.PushObject(L, new Dropdown.OptionData());
                return 1;
            }
            else if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                string arg0 = ToLua.ToString(L, 1);
                ToLua.PushObject(L, new Dropdown.OptionData(arg0));
                return 1;
            }
            else if (count == 1 && TypeChecker.CheckTypes<Sprite>(L, 1))
            {
                Sprite arg0 = (Sprite)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, new Dropdown.OptionData(arg0));
                return 1;
            }
            else if (count == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                Sprite arg1 = (Sprite)ToLua.CheckObject(L, 2, typeof(Sprite));
                ToLua.PushObject(L, new Dropdown.OptionData(arg0, arg1));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.UI.Dropdown.OptionData.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFFA30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((Dropdown.OptionData)o).text;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index text on a nil value"); }
    }

    // RVA: 0x1CFFBF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_image(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Dropdown.OptionData)o).image);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index image on a nil value"); }
    }

    // RVA: 0x1CFFD9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown.OptionData)o).text = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index text on a nil value"); }
    }

    // RVA: 0x1CFFF40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_image(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown.OptionData)o).image = (Sprite)ToLua.CheckObject(L, 2, typeof(Sprite));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index image on a nil value"); }
    }
}
