// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23E3624
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_BaseRaycasterWrap
{
    // RVA: 0x23E3348
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BaseRaycaster), typeof(UIBehaviour), null);
        L.RegFunction("Raycast", Raycast);
        L.RegFunction("ToString", ToString);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("eventCamera", get_eventCamera, null);
        L.RegVar("sortOrderPriority", get_sortOrderPriority, null);
        L.RegVar("renderOrderPriority", get_renderOrderPriority, null);
        L.RegVar("rootRaycaster", get_rootRaycaster, null);
        L.EndClass();
    }

    // RVA: 0x23E249C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Raycast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            BaseRaycaster obj = (BaseRaycaster)ToLua.CheckObject<BaseRaycaster>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            List<RaycastResult> arg1 = (List<RaycastResult>)ToLua.CheckObject(L, 3, typeof(List<RaycastResult>));
            obj.Raycast(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E2768
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BaseRaycaster obj = (BaseRaycaster)ToLua.CheckObject<BaseRaycaster>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E2958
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

    // RVA: 0x23E2B9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_eventCamera(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Camera ret = ((BaseRaycaster)o).eventCamera;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index eventCamera on a nil value"); }
    }

    // RVA: 0x23E2D88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortOrderPriority(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((BaseRaycaster)o).sortOrderPriority;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortOrderPriority on a nil value"); }
    }

    // RVA: 0x23E2F90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderOrderPriority(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((BaseRaycaster)o).renderOrderPriority;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index renderOrderPriority on a nil value"); }
    }

    // RVA: 0x23E3198
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rootRaycaster(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            BaseRaycaster ret = ((BaseRaycaster)o).rootRaycaster;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rootRaycaster on a nil value"); }
    }

}
