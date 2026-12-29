// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25B9BD4
using System;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_SerInfoWrap
{
    // RVA: 0x25B9818
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SerInfo), typeof(object), null);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_SerInfo);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("code", get_code, set_code);
        L.RegVar("desc", get_desc, set_desc);
        L.RegVar("news", get_news, set_news);
        L.RegVar("certify", get_certify, set_certify);
        L.RegVar("survey", get_survey, set_survey);
        L.RegVar("data", get_data, set_data);
        L.EndClass();
    }

    // RVA: 0x25B81A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_SerInfo(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Framework.NetworkModule.SerInfo.New");
            ToLua.PushObject(L, new SerInfo());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B8360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_code(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerInfo)o).code;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index code on a nil value"); }
    }

    // RVA: 0x25B8524
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_desc(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerInfo)o).desc;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index desc on a nil value"); }
    }

    // RVA: 0x25B86E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_news(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerInfo)o).news;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index news on a nil value"); }
    }

    // RVA: 0x25B88AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_certify(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerInfo)o).certify;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index certify on a nil value"); }
    }

    // RVA: 0x25B8A70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_survey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerInfo)o).survey;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index survey on a nil value"); }
    }

    // RVA: 0x25B8C34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_data(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SerInfo)o).data);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index data on a nil value"); }
    }

    // RVA: 0x25B8DD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_code(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerInfo)o).code = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index code on a nil value"); }
    }

    // RVA: 0x25B8FA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_desc(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerInfo)o).desc = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index desc on a nil value"); }
    }

    // RVA: 0x25B9144
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_news(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerInfo)o).news = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index news on a nil value"); }
    }

    // RVA: 0x25B92E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_certify(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerInfo)o).certify = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index certify on a nil value"); }
    }

    // RVA: 0x25B948C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_survey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerInfo)o).survey = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index survey on a nil value"); }
    }

    // RVA: 0x25B9630
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_data(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerInfo)o).data = (SerData)ToLua.CheckObject<SerData>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index data on a nil value"); }
    }
}
