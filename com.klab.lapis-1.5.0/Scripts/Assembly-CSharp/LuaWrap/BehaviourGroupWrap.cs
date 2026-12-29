// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1998F38
using System;
using System.Collections.Generic;
using LuaInterface;

public class BehaviourGroupWrap
{
    // RVA: 0x1998D1C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BehaviourGroup), typeof(object), null);
        L.RegFunction("New", _CreateBehaviourGroup);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("m_RandomType", get_m_RandomType, set_m_RandomType);
        L.RegVar("m_Behaviours", get_m_Behaviours, set_m_Behaviours);
        L.EndClass();
    }

    // RVA: 0x19983C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateBehaviourGroup(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: BehaviourGroup.New");
            ToLua.PushObject(L, new BehaviourGroup());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1998578
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_RandomType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((BehaviourGroup)o).m_RandomType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_RandomType on a nil value"); }
    }

    // RVA: 0x1998734
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_Behaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((BehaviourGroup)o).m_Behaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_Behaviours on a nil value"); }
    }

    // RVA: 0x19988DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_RandomType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BehaviourGroup)o).m_RandomType = (BehaviourRandomType)ToLua.CheckObject(L, 2, typeof(BehaviourRandomType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_RandomType on a nil value"); }
    }

    // RVA: 0x1998AF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_Behaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BehaviourGroup)o).m_Behaviours = (List<BehaviourData>)ToLua.CheckObject(L, 2, typeof(List<BehaviourData>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_Behaviours on a nil value"); }
    }
}
