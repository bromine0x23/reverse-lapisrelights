// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：Gesture
//  来源：dump_model.json + IDA ARM64（gesturewrap.json）
// =============================================================================

using System;
using LuaInterface;

public class GestureWrap
{
    // RVA: 0x1930FA8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Gesture), typeof(object), null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Fingers", get_Fingers, null);
        L.RegVar("Recognizer", get_Recognizer, null);
        L.RegVar("StartTime", get_StartTime, null);
        L.RegVar("StartPosition", get_StartPosition, null);
        L.RegVar("Position", get_Position, null);
        L.RegVar("State", get_State, set_State);
        L.RegVar("PreviousState", get_PreviousState, null);
        L.RegVar("ElapsedTime", get_ElapsedTime, null);
        L.RegVar("StartSelection", get_StartSelection, null);
        L.RegVar("Selection", get_Selection, null);
        L.RegVar("Raycast", get_Raycast, null);
        L.RegVar("OnStateChanged", get_OnStateChanged, set_OnStateChanged);
        L.RegFunction("EventHandler", Gesture_EventHandler);
        L.EndClass();
    }

    // RVA: 0x192F438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Fingers(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index Fingers on a nil value"));
            }
            ToLua.PushObject(L, arg0.Fingers);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192F5D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Recognizer(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index Recognizer on a nil value"));
            }
            ToLua.PushObject(L, arg0.Recognizer);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192F778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_StartTime(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index StartTime on a nil value"));
            }
            LuaDLL.lua_pushnumber(L, arg0.StartTime);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192F948
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_StartPosition(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index StartPosition on a nil value"));
            }
            ToLua.Push(L, arg0.StartPosition);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192FAE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Position(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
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

    // RVA: 0x192FC88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_State(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index State on a nil value"));
            }
            ToLua.Push(L, arg0.State);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19307CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_State(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index State on a nil value"));
            }
            GestureRecognitionState arg1 = (GestureRecognitionState)ToLua.CheckObject(L, 2, typeof(GestureRecognitionState));
            arg0.State = arg1;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192FE44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PreviousState(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index PreviousState on a nil value"));
            }
            ToLua.Push(L, arg0.PreviousState);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1930000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ElapsedTime(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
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

    // RVA: 0x19301E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_StartSelection(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index StartSelection on a nil value"));
            }
            ToLua.PushObject(L, arg0.StartSelection);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x193038C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Selection(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index Selection on a nil value"));
            }
            ToLua.PushObject(L, arg0.Selection);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1930534
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Raycast(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index Raycast on a nil value"));
            }
            ToLua.PushValue(L, arg0.Raycast);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19306F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnStateChanged(IntPtr L)
    {
        try
        {
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index OnStateChanged on a nil value"));
            }
            ToLua.Push(L, new EventObject(typeof(Gesture.EventHandler)));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1930A04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnStateChanged(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            Gesture arg0 = (Gesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index OnStateChanged on a nil value"));
            }

            EventObject ev = ToLua.ToObject(L, 2) as EventObject;
            if (ev != null)
            {
                Gesture.EventHandler handler = ev.func as Gesture.EventHandler;
                if (ev.op == EventOp.Add) arg0.OnStateChanged += handler;
                else if (ev.op == EventOp.Sub) arg0.OnStateChanged -= handler;
                return 0;
            }

            Gesture.EventHandler arg1 = (Gesture.EventHandler)ToLua.ToObject(L, 2);
            if (arg1 != null) arg0.OnStateChanged += arg1;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1930D40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Gesture_EventHandler(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaFunction func = (LuaFunction)ToLua.CheckObject<LuaFunction>(L, 1);
            Gesture.EventHandler d = (Gesture.EventHandler)DelegateTraits<Gesture.EventHandler>.Create(func);
            ToLua.PushObject(L, d);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x193146C
    public GestureWrap() : base() { }
}
