// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20F7B88
using System;
using Cinemachine;
using LuaInterface;
using UnityEngine;

public class Cinemachine_CinemachineImpulseSourceWrap
{
    // RVA: 0x20F7954
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(CinemachineImpulseSource), typeof(MonoBehaviour), null);
        L.RegFunction("GenerateImpulseAt", GenerateImpulseAt);
        L.RegFunction("GenerateImpulse", GenerateImpulse);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("m_ImpulseDefinition", get_m_ImpulseDefinition, set_m_ImpulseDefinition);
        L.EndClass();
    }

    // RVA: 0x20F6D94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateImpulseAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            CinemachineImpulseSource obj = (CinemachineImpulseSource)ToLua.CheckObject<CinemachineImpulseSource>(L, 1);
            Vector3 arg0 = ToLua.ToVector3(L, 2);
            Vector3 arg1 = ToLua.ToVector3(L, 3);
            obj.GenerateImpulseAt(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F6F90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateImpulse(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 1)
            {
                CinemachineImpulseSource obj = (CinemachineImpulseSource)ToLua.CheckObject<CinemachineImpulseSource>(L, 1);
                obj.GenerateImpulse();
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                if (TypeChecker.CheckTypes<float>(L, 2))
                {
                    CinemachineImpulseSource obj = (CinemachineImpulseSource)ToLua.CheckObject<CinemachineImpulseSource>(L, 1);
                    float arg0 = (float)LuaDLL.lua_tonumber(L, 2);
                    obj.GenerateImpulse(arg0);
                    return 0;
                }
                else if (TypeChecker.CheckTypes<Vector3>(L, 2))
                {
                    CinemachineImpulseSource obj = (CinemachineImpulseSource)ToLua.CheckObject<CinemachineImpulseSource>(L, 1);
                    Vector3 arg0 = ToLua.ToVector3(L, 2);
                    obj.GenerateImpulse(arg0);
                    return 0;
                }
                else
                    return LuaDLL.luaL_throw(L, "invalid arguments to method: Cinemachine.CinemachineImpulseSource.GenerateImpulse");
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: Cinemachine.CinemachineImpulseSource.GenerateImpulse");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F7388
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

    // RVA: 0x20F75CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_ImpulseDefinition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CinemachineImpulseDefinition ret = ((CinemachineImpulseSource)o).m_ImpulseDefinition;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ImpulseDefinition on a nil value"); }
    }

    // RVA: 0x20F776C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_ImpulseDefinition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CinemachineImpulseSource)o).m_ImpulseDefinition = (CinemachineImpulseDefinition)ToLua.CheckObject<CinemachineImpulseDefinition>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ImpulseDefinition on a nil value"); }
    }

}
