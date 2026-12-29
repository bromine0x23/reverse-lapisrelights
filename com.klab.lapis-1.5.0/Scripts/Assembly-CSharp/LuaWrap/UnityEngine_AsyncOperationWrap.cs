// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1413254
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_AsyncOperationWrap
{
    // RVA: 0x1412F48
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AsyncOperation), typeof(YieldInstruction), null);
        L.RegFunction("New", _CreateUnityEngine_AsyncOperation);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("isDone", get_isDone, null);
        L.RegVar("progress", get_progress, null);
        L.RegVar("priority", get_priority, set_priority);
        L.RegVar("allowSceneActivation", get_allowSceneActivation, set_allowSceneActivation);
        L.RegVar("completed", get_completed, set_completed);
        L.EndClass();
    }

    // RVA: 0x1411E6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_AsyncOperation(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.AsyncOperation.New");
            ToLua.PushObject(L, new AsyncOperation());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1412024
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isDone(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AsyncOperation)o).isDone;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isDone on a nil value"); }
    }

    // RVA: 0x14121F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_progress(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AsyncOperation)o).progress;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index progress on a nil value"); }
    }

    // RVA: 0x14123D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_priority(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((AsyncOperation)o).priority;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index priority on a nil value"); }
    }

    // RVA: 0x14125AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allowSceneActivation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AsyncOperation)o).allowSceneActivation;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index allowSceneActivation on a nil value"); }
    }

    // RVA: 0x1412780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_completed(IntPtr L)
    {
        try
        {
            ToLua.Push(L, new EventObject(typeof(Action<AsyncOperation>)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x141285C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_priority(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AsyncOperation)o).priority = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index priority on a nil value"); }
    }

    // RVA: 0x1412A30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_allowSceneActivation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AsyncOperation)o).allowSceneActivation = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index allowSceneActivation on a nil value"); }
    }

    // RVA: 0x1412C04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_completed(IntPtr L)
    {
        try
        {
            AsyncOperation obj = (AsyncOperation)ToLua.CheckObject<AsyncOperation>(L, 1);
            if (LuaDLL.lua_isuserdata(L, 2) != 0)
            {
                EventObject ev = ToLua.ToObject(L, 2) as EventObject;
                if (ev != null)
                {
                    if (ev.op == EventOp.Add)
                        obj.completed += (Action<AsyncOperation>)ev.func;
                    else if (ev.op == EventOp.Sub)
                        obj.completed -= (Action<AsyncOperation>)ev.func;
                    return 0;
                }
            }
            return LuaDLL.luaL_throw(L, "The event 'UnityEngine.AsyncOperation.completed' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.AsyncOperation'");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
