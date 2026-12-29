// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：ContinuousGesture / DiscreteGesture
//  来源：dump_model.json + IDA ARM64（gesturewraps.json）
// =============================================================================

using System;
using LuaInterface;

public class ContinuousGestureWrap
{
    // RVA: 0x21E4120
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ContinuousGesture), typeof(Gesture), null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Phase", get_Phase, null);
        L.EndClass();
    }

    // RVA: 0x21E3F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Phase(IntPtr L)
    {
        try
        {
            ContinuousGesture arg0 = (ContinuousGesture)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException(
                    "attempt to index Phase on a nil value"));
            }

            ToLua.Push(L, arg0.Phase);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x21E4270
    public ContinuousGestureWrap() : base() { }
}

public class DiscreteGestureWrap
{
    // RVA: 0x1744184
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(DiscreteGesture), typeof(Gesture), null);
        L.RegFunction("New", _CreateDiscreteGesture);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1743FCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateDiscreteGesture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 0)
            {
                DiscreteGesture obj = new DiscreteGesture();
                ToLua.PushObject(L, obj);
                return 1;
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: DiscreteGesture.New");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x17442D0
    public DiscreteGestureWrap() : base() { }
}
