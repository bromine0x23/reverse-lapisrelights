// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：FingerMotionEvent
//  来源：dump_model.json + IDA ARM64（fingerwraps.json）
// =============================================================================

using System;
using LuaInterface;

public class FingerMotionEventWrap
{
    // RVA: 0x1A3535C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(FingerMotionEvent), typeof(FingerEvent), null);
        L.RegFunction("New", _CreateFingerMotionEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Position", get_Position, null);
        L.RegVar("Phase", get_Phase, null);
        L.RegVar("ElapsedTime", get_ElapsedTime, null);
        L.EndClass();
    }

    // RVA: 0x1A34C34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateFingerMotionEvent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 0)
            {
                FingerMotionEvent obj = new FingerMotionEvent();
                ToLua.PushObject(L, obj);
                return 1;
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: FingerMotionEvent.New");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A34DE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Position(IntPtr L)
    {
        try
        {
            FingerMotionEvent arg0 = (FingerMotionEvent)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index Position on a nil value"));
            }

            ToLua.Push(L, arg0.Position);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A34FC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Phase(IntPtr L)
    {
        try
        {
            FingerMotionEvent arg0 = (FingerMotionEvent)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index Phase on a nil value"));
            }

            ToLua.Push(L, arg0.Phase);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A35180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ElapsedTime(IntPtr L)
    {
        try
        {
            FingerMotionEvent arg0 = (FingerMotionEvent)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index ElapsedTime on a nil value"));
            }

            LuaDLL.lua_pushnumber(L, arg0.ElapsedTime);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A35574
    public FingerMotionEventWrap() : base() { }
}
