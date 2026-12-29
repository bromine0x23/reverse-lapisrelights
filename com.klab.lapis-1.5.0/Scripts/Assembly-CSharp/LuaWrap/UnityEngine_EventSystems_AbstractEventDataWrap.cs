// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23E02CC
using System;
using LuaInterface;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_AbstractEventDataWrap
{
    // RVA: 0x23E00FC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AbstractEventData), typeof(object), null);
        L.RegFunction("Reset", Reset);
        L.RegFunction("Use", Use);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("used", get_used, null);
        L.EndClass();
    }

    // RVA: 0x23DFB90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AbstractEventData obj = (AbstractEventData)ToLua.CheckObject<AbstractEventData>(L, 1);
            obj.Reset();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DFD44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Use(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AbstractEventData obj = (AbstractEventData)ToLua.CheckObject<AbstractEventData>(L, 1);
            obj.Use();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DFEF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_used(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AbstractEventData)o).used;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index used on a nil value"); }
    }

}
