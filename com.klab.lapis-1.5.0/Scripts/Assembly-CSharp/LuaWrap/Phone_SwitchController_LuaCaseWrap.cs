// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19B8C08
using System;
using LuaInterface;

public class Phone_SwitchController_LuaCaseWrap
{
    // RVA: 0x19B8984
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Phone_SwitchController.LuaCase), typeof(object), null);
        L.RegFunction("New", _CreatePhone_SwitchController_LuaCase);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Text", get_Text, set_Text);
        L.RegVar("DialogId", get_DialogId, set_DialogId);
        L.RegVar("PrizeId", get_PrizeId, set_PrizeId);
        L.EndClass();
    }

    // RVA: 0x19B7D94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreatePhone_SwitchController_LuaCase(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) == 0)
        {
            Phone_SwitchController.LuaCase obj = new Phone_SwitchController.LuaCase();
            ToLua.PushObject(L, obj);
            return 1;
        }
        return LuaDLL.luaL_throw(L,
            "invalid arguments to ctor method: Phone_SwitchController.LuaCase.New");
    }

    // RVA: 0x19B7F4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((Phone_SwitchController.LuaCase)o).Text;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Text on a nil value"); }
    }

    // RVA: 0x19B8110
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DialogId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((Phone_SwitchController.LuaCase)o).DialogId;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DialogId on a nil value"); }
    }

    // RVA: 0x19B82D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PrizeId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((Phone_SwitchController.LuaCase)o).PrizeId;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PrizeId on a nil value"); }
    }

    // RVA: 0x19B8498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Phone_SwitchController.LuaCase)o).Text = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Text on a nil value"); }
    }

    // RVA: 0x19B863C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DialogId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Phone_SwitchController.LuaCase)o).DialogId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DialogId on a nil value"); }
    }

    // RVA: 0x19B87E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_PrizeId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Phone_SwitchController.LuaCase)o).PrizeId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PrizeId on a nil value"); }
    }

    // RVA: 0x19B8C08
    public Phone_SwitchController_LuaCaseWrap()
    {
    }
}
