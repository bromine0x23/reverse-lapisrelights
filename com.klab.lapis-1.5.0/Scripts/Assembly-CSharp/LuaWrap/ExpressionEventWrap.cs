// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x174FFE8
using System;
using LuaInterface;

public class ExpressionEventWrap
{
    // RVA: 0x174FD8C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ExpressionEvent), typeof(object), null);
        L.RegFunction("New", _CreateExpressionEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Time", get_Time, null);
        L.RegVar("Expression", get_Expression, null);
        L.RegVar("MouthOpen", get_MouthOpen, null);
        L.RegVar("TransitionDuration", get_TransitionDuration, null);
        L.EndClass();
    }

    // RVA: 0x174F49C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateExpressionEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: ExpressionEvent.New");
            ToLua.PushObject(L, new ExpressionEvent());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174F668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Time(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ExpressionEvent)o).Time);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Time on a nil value"); }
    }

    // RVA: 0x174F838
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Expression(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ExpressionEvent)o).Expression);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Expression on a nil value"); }
    }

    // RVA: 0x174F9F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MouthOpen(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ExpressionEvent)o).MouthOpen);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MouthOpen on a nil value"); }
    }

    // RVA: 0x174FBBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TransitionDuration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ExpressionEvent)o).TransitionDuration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TransitionDuration on a nil value"); }
    }
}
