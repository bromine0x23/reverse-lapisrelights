// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1ACE530
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class SwitchToggleWrap
{
    // RVA: 0x1ACE37C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SwitchToggle), typeof(Toggle), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("graphicOff", get_graphicOff, set_graphicOff);
        L.EndClass();
    }

    // RVA: 0x1ACDDB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ACDFF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicOff(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Graphic ret = ((SwitchToggle)o).graphicOff;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index graphicOff on a nil value"); }
    }

    // RVA: 0x1ACE194
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_graphicOff(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SwitchToggle)o).graphicOff = (Graphic)ToLua.CheckObject<Graphic>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index graphicOff on a nil value"); }
    }
}
