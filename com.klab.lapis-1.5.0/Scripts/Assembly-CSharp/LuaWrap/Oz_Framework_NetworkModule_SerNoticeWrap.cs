// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25BD0C4
using System;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_SerNoticeWrap
{
    // RVA: 0x25BCD08
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SerNotice), typeof(object), null);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_SerNotice);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("black_start_ts", get_black_start_ts, set_black_start_ts);
        L.RegVar("black_end_ts", get_black_end_ts, set_black_end_ts);
        L.RegVar("black", get_black, set_black);
        L.RegVar("news", get_news, set_news);
        L.RegVar("desc", get_desc, set_desc);
        L.RegVar("code", get_code, set_code);
        L.EndClass();
    }

    // RVA: 0x25BB668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_SerNotice(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Framework.NetworkModule.SerNotice.New");
            ToLua.PushObject(L, new SerNotice());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BB820
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_black_start_ts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerNotice)o).black_start_ts;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index black_start_ts on a nil value"); }
    }

    // RVA: 0x25BB9E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_black_end_ts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerNotice)o).black_end_ts;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index black_end_ts on a nil value"); }
    }

    // RVA: 0x25BBBA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_black(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerNotice)o).black;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index black on a nil value"); }
    }

    // RVA: 0x25BBD6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_news(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerNotice)o).news;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index news on a nil value"); }
    }

    // RVA: 0x25BBF30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_desc(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((SerNotice)o).desc;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index desc on a nil value"); }
    }

    // RVA: 0x25BC0F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_code(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((SerNotice)o).code;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index code on a nil value"); }
    }

    // RVA: 0x25BC2B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_black_start_ts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerNotice)o).black_start_ts = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index black_start_ts on a nil value"); }
    }

    // RVA: 0x25BC484
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_black_end_ts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerNotice)o).black_end_ts = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index black_end_ts on a nil value"); }
    }

    // RVA: 0x25BC650
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_black(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerNotice)o).black = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index black on a nil value"); }
    }

    // RVA: 0x25BC7F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_news(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerNotice)o).news = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index news on a nil value"); }
    }

    // RVA: 0x25BC998
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_desc(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerNotice)o).desc = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index desc on a nil value"); }
    }

    // RVA: 0x25BCB3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_code(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SerNotice)o).code = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index code on a nil value"); }
    }
}
