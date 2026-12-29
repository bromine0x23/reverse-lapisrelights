// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x173509C
using System;
using LuaInterface;

public class UIPointDiscoverWrap
{
    // RVA: 0x1734EA8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIPointDiscover), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onDiscover", get_onDiscover, set_onDiscover);
        L.RegFunction("OnDiscover", UIPointDiscover_OnDiscover);
        L.EndClass();
    }

    // RVA: 0x1734690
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

    // RVA: 0x17348D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onDiscover(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIPointDiscover)o).onDiscover);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onDiscover on a nil value"); }
    }

    // RVA: 0x1734A74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onDiscover(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIPointDiscover)o).onDiscover = (UIPointDiscover.OnDiscover)ToLua.CheckDelegate<UIPointDiscover.OnDiscover>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onDiscover on a nil value"); }
    }

    // RVA: 0x1734C40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UIPointDiscover_OnDiscover(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                UIPointDiscover.OnDiscover arg0 = (UIPointDiscover.OnDiscover)DelegateTraits<UIPointDiscover.OnDiscover>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                UIPointDiscover.OnDiscover arg0 = (UIPointDiscover.OnDiscover)DelegateTraits<UIPointDiscover.OnDiscover>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
