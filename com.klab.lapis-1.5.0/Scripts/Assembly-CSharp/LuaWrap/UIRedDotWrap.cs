// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIRedDotWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class UIRedDotWrap
{
    // RVA: 0x17367D8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIRedDot), typeof(MonoBehaviour), null);
        L.RegFunction("InitNode", InitNode);
        L.RegFunction("SetDotEnable", SetDotEnable);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("m_BranchPath", get_m_BranchPath, set_m_BranchPath);
        L.RegVar("IsEnable", get_IsEnable, set_IsEnable);
        L.EndClass();
    }

    // RVA: 0x1735B00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InitNode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIRedDot obj = (UIRedDot)ToLua.CheckObject<UIRedDot>(L, 1);
            string path = ToLua.CheckString(L, 2);
            obj.InitNode(path);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1735CBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDotEnable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIRedDot obj = (UIRedDot)ToLua.CheckObject<UIRedDot>(L, 1);
            bool active = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetDotEnable(active);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1735E98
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x17360DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_BranchPath(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((UIRedDot)o).m_BranchPath);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_BranchPath on a nil value");
        }
    }

    // RVA: 0x17362A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsEnable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((UIRedDot)o).IsEnable;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index IsEnable on a nil value");
        }
    }

    // RVA: 0x1736468
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_BranchPath(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIRedDot)o).m_BranchPath = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_BranchPath on a nil value");
        }
    }

    // RVA: 0x173660C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsEnable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIRedDot)o).IsEnable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index IsEnable on a nil value");
        }
    }

    // RVA: 0x1736A74
    public UIRedDotWrap()
    {
    }
}
