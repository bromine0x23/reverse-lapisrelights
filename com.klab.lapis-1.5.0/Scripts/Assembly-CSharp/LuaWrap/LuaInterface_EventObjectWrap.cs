// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface_EventObjectWrap
//  来源：dump_model.json + IDA ARM64（0x1F801E0 / 0x1F7FFFC / 0x1F7FE18）
// =============================================================================

using System;
using LuaInterface;

public class LuaInterface_EventObjectWrap
{
    // RVA: 0x1F801E0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EventObject), typeof(object), null);
        L.RegFunction("__add", op_Addition);
        L.RegFunction("__sub", op_Subtraction);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1F7FFFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Addition(IntPtr L)
    {
        try
        {
            EventObject arg0 = (EventObject)ToLua.CheckObject(L, 1, typeof(EventObject));
            arg0.func = ToLua.CheckDelegate(arg0.type, L, 2);
            arg0.op = EventOp.Add;
            ToLua.Push(L, arg0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7FE18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Subtraction(IntPtr L)
    {
        try
        {
            EventObject arg0 = (EventObject)ToLua.CheckObject(L, 1, typeof(EventObject));
            arg0.func = ToLua.CheckDelegate(arg0.type, L, 2);
            arg0.op = EventOp.Sub;
            ToLua.Push(L, arg0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F8036C
    public LuaInterface_EventObjectWrap() { }
}
