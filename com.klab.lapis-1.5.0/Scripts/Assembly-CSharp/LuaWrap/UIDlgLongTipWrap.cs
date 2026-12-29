// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19D428C
using System;
using LuaInterface;

public class UIDlgLongTipWrap
{
    // RVA: 0x19D4070
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIDlgLongTip), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onEndTween", get_onEndTween, set_onEndTween);
        L.RegVar("onStartTween", get_onStartTween, set_onStartTween);
        L.EndClass();
    }

    // RVA: 0x19D3754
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

    // RVA: 0x19D3998
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onEndTween(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIDlgLongTip)o).onEndTween);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onEndTween on a nil value"); }
    }

    // RVA: 0x19D3B38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onStartTween(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIDlgLongTip)o).onStartTween);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onStartTween on a nil value"); }
    }

    // RVA: 0x19D3CD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onEndTween(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDlgLongTip)o).onEndTween = (Action)ToLua.CheckDelegate<Action>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onEndTween on a nil value"); }
    }

    // RVA: 0x19D3EA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onStartTween(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDlgLongTip)o).onStartTween = (Action)ToLua.CheckDelegate<Action>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onStartTween on a nil value"); }
    }
}
