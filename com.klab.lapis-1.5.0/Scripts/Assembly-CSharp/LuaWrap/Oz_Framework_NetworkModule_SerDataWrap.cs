// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25B7464
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_SerDataWrap
{
    // RVA: 0x25B7110
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SerData), typeof(object), null);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_SerData);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("selfArea", get_selfArea, set_selfArea);
        L.RegVar("self", get_self, set_self);
        L.RegVar("suggestArea", get_suggestArea, set_suggestArea);
        L.RegVar("suggest", get_suggest, set_suggest);
        L.RegVar("list", get_list, set_list);
        L.EndClass();
    }

    // RVA: 0x25B5D4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_SerData(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Framework.NetworkModule.SerData.New");
            ToLua.PushObject(L, new SerData());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B5F04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selfArea(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerData)o).selfArea;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selfArea on a nil value"); }
    }

    // RVA: 0x25B60C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_self(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerData)o).self;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index self on a nil value"); }
    }

    // RVA: 0x25B628C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_suggestArea(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerData)o).suggestArea;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index suggestArea on a nil value"); }
    }

    // RVA: 0x25B6450
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_suggest(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerData)o).suggest;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index suggest on a nil value"); }
    }

    // RVA: 0x25B6614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_list(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            List<SerDistrict> arg0 = ((SerData)o).list;
            ToLua.PushSealed(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index list on a nil value"); }
    }

    // RVA: 0x25B67BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_selfArea(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerData)o).selfArea = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selfArea on a nil value"); }
    }

    // RVA: 0x25B6988
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_self(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerData)o).self = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index self on a nil value"); }
    }

    // RVA: 0x25B6B54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_suggestArea(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerData)o).suggestArea = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index suggestArea on a nil value"); }
    }

    // RVA: 0x25B6D20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_suggest(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerData)o).suggest = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index suggest on a nil value"); }
    }

    // RVA: 0x25B6EEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_list(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerData)o).list = (List<SerDistrict>)ToLua.CheckObject(L, 2, typeof(List<SerDistrict>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index list on a nil value"); }
    }
}
