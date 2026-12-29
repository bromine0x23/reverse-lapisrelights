// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：FingerDownEvent
//  来源：dump_model.json + IDA ARM64（fingerwraps.json）
// =============================================================================

using System;
using LuaInterface;

public class FingerDownEventWrap
{
    // RVA: 0x1A2D298
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(FingerDownEvent), typeof(FingerEvent), null);
        L.RegFunction("New", _CreateFingerDownEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1A2D0E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateFingerDownEvent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 0)
            {
                FingerDownEvent obj = new FingerDownEvent();
                ToLua.PushObject(L, obj);
                return 1;
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: FingerDownEvent.New");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1A2D3E4
    public FingerDownEventWrap() : base() { }
}
