// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：FingerHoverEvent
//  来源：dump_model.json + IDA ARM64（fingerwraps.json）
// =============================================================================

using System;
using LuaInterface;

public class FingerHoverEventWrap
{
    // RVA: 0x1A34330
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(FingerHoverEvent), typeof(FingerEvent), null);
        L.RegFunction("New", _CreateFingerHoverEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Phase", get_Phase, null);
        L.EndClass();
    }

    // RVA: 0x1A33FC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateFingerHoverEvent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 0)
            {
                FingerHoverEvent obj = new FingerHoverEvent();
                ToLua.PushObject(L, obj);
                return 1;
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: FingerHoverEvent.New");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A34174
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Phase(IntPtr L)
    {
        try
        {
            FingerHoverEvent arg0 = (FingerHoverEvent)ToLua.ToObject(L, 1);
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

    // RVA: 0x1A344C0
    public FingerHoverEventWrap() : base() { }
}
