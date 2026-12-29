// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25B81A0
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_SerDistrictWrap
{
    // RVA: 0x25B7F44
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SerDistrict), typeof(object), null);
        L.RegFunction("GetSerList", GetSerList);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_SerDistrict);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("name", get_name, set_name);
        L.RegVar("listData", get_listData, set_listData);
        L.EndClass();
    }

    // RVA: 0x25B746C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_SerDistrict(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Framework.NetworkModule.SerDistrict.New");
            ToLua.PushObject(L, new SerDistrict());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B7624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSerList(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SerDistrict obj = (SerDistrict)ToLua.CheckObject<SerDistrict>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            SerList arg1 = obj.GetSerList(arg0);
            ToLua.PushObject(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B7810
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_name(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerDistrict)o).name;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index name on a nil value"); }
    }

    // RVA: 0x25B79D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_listData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            List<SerList> arg0 = ((SerDistrict)o).listData;
            ToLua.PushSealed(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index listData on a nil value"); }
    }

    // RVA: 0x25B7B7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_name(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerDistrict)o).name = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index name on a nil value"); }
    }

    // RVA: 0x25B7D20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_listData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerDistrict)o).listData = (List<SerList>)ToLua.CheckObject(L, 2, typeof(List<SerList>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index listData on a nil value"); }
    }
}
