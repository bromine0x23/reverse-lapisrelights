// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：DragGesture / TapGesture
//  来源：dump_model.json + IDA ARM64（gesturewraps.json / fgl-listener.json）
// =============================================================================

using System;
using LuaInterface;

public class DragGestureWrap
{
    // RVA: 0x1744E58
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(DragGesture), typeof(ContinuousGesture), null);
        L.RegFunction("New", _CreateDragGesture);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("DeltaMove", get_DeltaMove, null);
        L.RegVar("TotalMove", get_TotalMove, null);
        L.EndClass();
    }

    // RVA: 0x174495C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateDragGesture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 0)
            {
                DragGesture obj = new DragGesture();
                ToLua.PushObject(L, obj);
                return 1;
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: DragGesture.New");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1744B10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DeltaMove(IntPtr L)
    {
        try
        {
            DragGesture arg0 = (DragGesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException(
                    "attempt to index DeltaMove on a nil value"));
            }

            ToLua.Push(L, arg0.DeltaMove);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1744CB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TotalMove(IntPtr L)
    {
        try
        {
            DragGesture arg0 = (DragGesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException(
                    "attempt to index TotalMove on a nil value"));
            }

            ToLua.Push(L, arg0.TotalMove);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x174502C
    public DragGestureWrap() : base() { }
}

public class TapGestureWrap
{
    // RVA: 0x1444A70
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TapGesture), typeof(DiscreteGesture), null);
        L.RegFunction("New", _CreateTapGesture);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Taps", get_Taps, null);
        L.EndClass();
    }

    // RVA: 0x14446F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateTapGesture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 0)
            {
                TapGesture obj = new TapGesture();
                ToLua.PushObject(L, obj);
                return 1;
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: TapGesture.New");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x14448AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Taps(IntPtr L)
    {
        try
        {
            TapGesture arg0 = (TapGesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException(
                    "attempt to index Taps on a nil value"));
            }

            LuaDLL.lua_pushnumber(L, arg0.Taps);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1444C00
    public TapGestureWrap() : base() { }
}
