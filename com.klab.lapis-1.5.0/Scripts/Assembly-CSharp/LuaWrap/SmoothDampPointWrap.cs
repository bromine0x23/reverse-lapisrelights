// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x17D8CD0
using System;
using LuaInterface;

public class SmoothDampPointWrap
{
    // RVA: 0x17D8A34
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SmoothDampPoint), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("SmoothDamp", SmoothDamp);
        L.RegFunction("Reset", Reset);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("_target", get__target, set__target);
        L.RegVar("_smoothTime", get__smoothTime, set__smoothTime);
        L.EndClass();
    }

    // RVA: 0x17D7B8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SmoothDamp(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                SmoothDampPoint obj = (SmoothDampPoint)ToLua.CheckObject<SmoothDampPoint>(L, 1);
                UnityEngine.Transform arg0 = (UnityEngine.Transform)ToLua.CheckObject<UnityEngine.Transform>(L, 2);
                obj.SmoothDamp(arg0, 0.3f);
                return 0;
            }
            else if (count == 3)
            {
                SmoothDampPoint obj = (SmoothDampPoint)ToLua.CheckObject<SmoothDampPoint>(L, 1);
                UnityEngine.Transform arg0 = (UnityEngine.Transform)ToLua.CheckObject<UnityEngine.Transform>(L, 2);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
                obj.SmoothDamp(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: SmoothDampPoint.SmoothDamp");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17D7F24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SmoothDampPoint obj = (SmoothDampPoint)ToLua.CheckObject<SmoothDampPoint>(L, 1);
            UnityEngine.Vector3 arg0 = ToLua.ToVector3(L, 2);
            obj.Reset(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17D80CC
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

    // RVA: 0x17D8310
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get__target(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SmoothDampPoint)o)._target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index _target on a nil value"); }
    }

    // RVA: 0x17D84B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get__smoothTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((SmoothDampPoint)o)._smoothTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index _smoothTime on a nil value"); }
    }

    // RVA: 0x17D8680
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set__target(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SmoothDampPoint)o)._target = (UnityEngine.Transform)ToLua.CheckObject<UnityEngine.Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index _target on a nil value"); }
    }

    // RVA: 0x17D8868
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set__smoothTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SmoothDampPoint)o)._smoothTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index _smoothTime on a nil value"); }
    }
}
