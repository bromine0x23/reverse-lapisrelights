// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B88C3C
using System;
using LuaInterface;

public class ScenarioSaveLoadStringDataWrap
{
    // RVA: 0x1B88950
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScenarioSaveLoadStringData), typeof(object), null);
        L.RegFunction("New", _CreateScenarioSaveLoadStringData);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("ActorId", get_ActorId, set_ActorId);
        L.RegVar("Text", get_Text, set_Text);
        L.RegVar("PrizeId", get_PrizeId, set_PrizeId);
        L.RegVar("flag", get_flag, set_flag);
        L.EndClass();
    }

    // RVA: 0x1B879A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateScenarioSaveLoadStringData(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: ScenarioSaveLoadStringData.New");
            ToLua.PushObject(L, new ScenarioSaveLoadStringData());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B87B60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ActorId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ScenarioSaveLoadStringData)o).ActorId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ActorId on a nil value"); }
    }

    // RVA: 0x1B87D24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((ScenarioSaveLoadStringData)o).Text);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Text on a nil value"); }
    }

    // RVA: 0x1B87EE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PrizeId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((ScenarioSaveLoadStringData)o).PrizeId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PrizeId on a nil value"); }
    }

    // RVA: 0x1B880AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ScenarioSaveLoadStringData)o).flag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index flag on a nil value"); }
    }

    // RVA: 0x1B88270
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ActorId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioSaveLoadStringData)o).ActorId = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ActorId on a nil value"); }
    }

    // RVA: 0x1B8843C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioSaveLoadStringData)o).Text = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Text on a nil value"); }
    }

    // RVA: 0x1B885E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_PrizeId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioSaveLoadStringData)o).PrizeId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PrizeId on a nil value"); }
    }

    // RVA: 0x1B88784
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_flag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioSaveLoadStringData)o).flag = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index flag on a nil value"); }
    }
}
