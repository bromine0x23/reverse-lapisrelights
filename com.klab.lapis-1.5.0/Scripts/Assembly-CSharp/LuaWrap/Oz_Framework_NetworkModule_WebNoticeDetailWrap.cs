// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25BEB80
using System;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_WebNoticeDetailWrap
{
    // RVA: 0x25BE7C4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(WebNoticeDetail), typeof(object), null);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_WebNoticeDetail);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("delete", get_delete, set_delete);
        L.RegVar("expire", get_expire, set_expire);
        L.RegVar("id", get_id, set_id);
        L.RegVar("type", get_type, set_type);
        L.RegVar("noticeTime", get_noticeTime, set_noticeTime);
        L.RegVar("beginAt", get_beginAt, set_beginAt);
        L.EndClass();
    }

    // RVA: 0x25BD0CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_WebNoticeDetail(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Framework.NetworkModule.WebNoticeDetail.New");
            ToLua.PushObject(L, new WebNoticeDetail());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BD284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_delete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool arg0 = ((WebNoticeDetail)o).delete;
            LuaDLL.lua_pushboolean(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index delete on a nil value"); }
    }

    // RVA: 0x25BD44C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_expire(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool arg0 = ((WebNoticeDetail)o).expire;
            LuaDLL.lua_pushboolean(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index expire on a nil value"); }
    }

    // RVA: 0x25BD614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_id(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((WebNoticeDetail)o).id;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index id on a nil value"); }
    }

    // RVA: 0x25BD7D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_type(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((WebNoticeDetail)o).type;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index type on a nil value"); }
    }

    // RVA: 0x25BD99C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_noticeTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((WebNoticeDetail)o).noticeTime;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index noticeTime on a nil value"); }
    }

    // RVA: 0x25BDB60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_beginAt(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((WebNoticeDetail)o).beginAt;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index beginAt on a nil value"); }
    }

    // RVA: 0x25BDD24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_delete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebNoticeDetail)o).delete = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index delete on a nil value"); }
    }

    // RVA: 0x25BDEF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_expire(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebNoticeDetail)o).expire = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index expire on a nil value"); }
    }

    // RVA: 0x25BE0BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_id(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebNoticeDetail)o).id = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index id on a nil value"); }
    }

    // RVA: 0x25BE288
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_type(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebNoticeDetail)o).type = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index type on a nil value"); }
    }

    // RVA: 0x25BE454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_noticeTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebNoticeDetail)o).noticeTime = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index noticeTime on a nil value"); }
    }

    // RVA: 0x25BE5F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_beginAt(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebNoticeDetail)o).beginAt = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index beginAt on a nil value"); }
    }
}
