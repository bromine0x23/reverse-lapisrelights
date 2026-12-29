// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1A371D8
using System;
using LuaInterface;

public class ForceAtPositionWrap
{
    // RVA: 0x1A36F14
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ForceAtPosition), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("Apply", Apply);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("force", get_force, set_force);
        L.RegVar("offset", get_offset, set_offset);
        L.RegVar("mode", get_mode, set_mode);
        L.EndClass();
    }

    // RVA: 0x1A360DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Apply(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ForceAtPosition obj = (ForceAtPosition)ToLua.CheckObject<ForceAtPosition>(L, 1);
            obj.Apply();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1A36260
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

    // RVA: 0x1A364A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_force(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ForceAtPosition)o).force);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index force on a nil value"); }
    }

    // RVA: 0x1A36648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_offset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ForceAtPosition)o).offset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index offset on a nil value"); }
    }

    // RVA: 0x1A367EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ForceAtPosition)o).mode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mode on a nil value"); }
    }

    // RVA: 0x1A369A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_force(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ForceAtPosition)o).force = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index force on a nil value"); }
    }

    // RVA: 0x1A36B50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_offset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ForceAtPosition)o).offset = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index offset on a nil value"); }
    }

    // RVA: 0x1A36CF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_mode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ForceAtPosition)o).mode = (UnityEngine.ForceMode)ToLua.CheckObject(L, 2, typeof(UnityEngine.ForceMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mode on a nil value"); }
    }
}
