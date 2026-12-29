// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1731748
using System;
using LuaInterface;

public class UINumberFlipWrap
{
    // RVA: 0x17314EC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UINumberFlip), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("Play", Play);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("duration", get_duration, set_duration);
        L.RegVar("startInterval", get_startInterval, set_startInterval);
        L.EndClass();
    }

    // RVA: 0x1730948
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UINumberFlip obj = (UINumberFlip)ToLua.CheckObject<UINumberFlip>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            Action arg1 = (Action)ToLua.CheckDelegate<Action>(L, 3);
            obj.Play(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1730B70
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

    // RVA: 0x1730DB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_duration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UINumberFlip)o).duration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x1730F84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startInterval(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UINumberFlip)o).startInterval);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startInterval on a nil value"); }
    }

    // RVA: 0x1731154
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_duration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UINumberFlip)o).duration = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x1731320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startInterval(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UINumberFlip)o).startInterval = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startInterval on a nil value"); }
    }
}
