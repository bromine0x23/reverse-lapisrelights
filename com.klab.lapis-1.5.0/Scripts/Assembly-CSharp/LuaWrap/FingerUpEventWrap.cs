// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：FingerUpEvent
//  来源：dump_model.json + IDA ARM64（fingerwraps.json）
// =============================================================================

using System;
using LuaInterface;

public class FingerUpEventWrap
{
    // RVA: 0x1A35BD8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(FingerUpEvent), typeof(FingerEvent), null);
        L.RegFunction("New", _CreateFingerUpEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("TimeHeldDown", get_TimeHeldDown, null);
        L.EndClass();
    }

    // RVA: 0x1A35854
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateFingerUpEvent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 0)
            {
                FingerUpEvent obj = new FingerUpEvent();
                ToLua.PushObject(L, obj);
                return 1;
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: FingerUpEvent.New");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A35A08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TimeHeldDown(IntPtr L)
    {
        try
        {
            FingerUpEvent arg0 = (FingerUpEvent)ToLua.ToObject(L, 1);
            if (arg0 == null)
            {
                return LuaDLL.toluaL_exception(L, new LuaException("attempt to index TimeHeldDown on a nil value"));
            }

            LuaDLL.lua_pushnumber(L, arg0.TimeHeldDown);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A35D68
    public FingerUpEventWrap() : base() { }
}
