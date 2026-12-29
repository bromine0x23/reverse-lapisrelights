// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：FingerEvent
//  来源：dump_model.json + IDA ARM64（fingerwraps.json）
// =============================================================================

using System;
using LuaInterface;

public class FingerEventWrap
{
    // RVA: 0x1A2F1B4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(FingerEvent), typeof(System.Object), null);
        L.RegFunction("New", _CreateFingerEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Name", get_Name, null);
        L.RegVar("Detector", get_Detector, null);
        L.RegVar("Finger", get_Finger, null);
        L.RegVar("Position", get_Position, null);
        L.RegVar("Selection", get_Selection, null);
        L.RegVar("Raycast", get_Raycast, null);
        L.EndClass();
    }

    // RVA: 0x1A2E5BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateFingerEvent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 0)
            {
                FingerEvent obj = new FingerEvent();
                ToLua.PushObject(L, obj);
                return 1;
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: FingerEvent.New");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A2E770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Name(IntPtr L)
    {
        try
        {
            FingerEvent arg0 = (FingerEvent)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index Name on a nil value"));
            }

            LuaDLL.lua_pushstring(L, arg0.Name);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A2E934
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Detector(IntPtr L)
    {
        try
        {
            FingerEvent arg0 = (FingerEvent)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index Detector on a nil value"));
            }

            ToLua.PushObject(L, arg0.Detector);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A2EAD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Finger(IntPtr L)
    {
        try
        {
            FingerEvent arg0 = (FingerEvent)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index Finger on a nil value"));
            }

            ToLua.PushObject(L, arg0.Finger);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A2EC74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Position(IntPtr L)
    {
        try
        {
            FingerEvent arg0 = (FingerEvent)ToLua.ToObject(L, 1);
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

    // RVA: 0x1A2EE50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Selection(IntPtr L)
    {
        try
        {
            FingerEvent arg0 = (FingerEvent)ToLua.ToObject(L, 1);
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

    // RVA: 0x1A2EFF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Raycast(IntPtr L)
    {
        try
        {
            FingerEvent arg0 = (FingerEvent)ToLua.ToObject(L, 1);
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

    // RVA: 0x1A2F498
    public FingerEventWrap() : base() { }
}
