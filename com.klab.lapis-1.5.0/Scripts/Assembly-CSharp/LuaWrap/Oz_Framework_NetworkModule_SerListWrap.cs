// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25BB660
using System;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_SerListWrap
{
    // RVA: 0x25BB2A4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SerList), typeof(object), null);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_SerList);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("id", get_id, set_id);
        L.RegVar("name", get_name, set_name);
        L.RegVar("host", get_host, set_host);
        L.RegVar("port", get_port, set_port);
        L.RegVar("status", get_status, set_status);
        L.RegVar("isNew", get_isNew, set_isNew);
        L.EndClass();
    }

    // RVA: 0x25B9BDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_SerList(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Framework.NetworkModule.SerList.New");
            ToLua.PushObject(L, new SerList());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B9D94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_id(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerList)o).id;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index id on a nil value"); }
    }

    // RVA: 0x25B9F58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_name(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerList)o).name;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index name on a nil value"); }
    }

    // RVA: 0x25BA11C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_host(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerList)o).host;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index host on a nil value"); }
    }

    // RVA: 0x25BA2E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_port(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerList)o).port;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index port on a nil value"); }
    }

    // RVA: 0x25BA4A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_status(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerList)o).status;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index status on a nil value"); }
    }

    // RVA: 0x25BA668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isNew(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerList)o).isNew;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isNew on a nil value"); }
    }

    // RVA: 0x25BA82C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_id(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerList)o).id = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index id on a nil value"); }
    }

    // RVA: 0x25BA9F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_name(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerList)o).name = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index name on a nil value"); }
    }

    // RVA: 0x25BAB9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_host(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerList)o).host = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index host on a nil value"); }
    }

    // RVA: 0x25BAD40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_port(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerList)o).port = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index port on a nil value"); }
    }

    // RVA: 0x25BAF0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_status(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerList)o).status = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index status on a nil value"); }
    }

    // RVA: 0x25BB0D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isNew(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerList)o).isNew = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isNew on a nil value"); }
    }
}
