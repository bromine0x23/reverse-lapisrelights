// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1D0190C
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnityEngine_UI_GraphicRaycasterWrap
{
    // RVA: 0x1D015E4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(GraphicRaycaster), typeof(BaseRaycaster), null);
        L.RegFunction("Raycast", Raycast);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("sortOrderPriority", get_sortOrderPriority, null);
        L.RegVar("renderOrderPriority", get_renderOrderPriority, null);
        L.RegVar("ignoreReversedGraphics", get_ignoreReversedGraphics, set_ignoreReversedGraphics);
        L.RegVar("blockingObjects", get_blockingObjects, set_blockingObjects);
        L.RegVar("eventCamera", get_eventCamera, null);
        L.EndClass();
    }

    // RVA: 0x1D0036C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Raycast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GraphicRaycaster obj = (GraphicRaycaster)ToLua.CheckObject<GraphicRaycaster>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            List<RaycastResult> arg1 = (List<RaycastResult>)ToLua.CheckObject(L, 3, typeof(List<RaycastResult>));
            obj.Raycast(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D00638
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

    // RVA: 0x1D0087C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortOrderPriority(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((GraphicRaycaster)o).sortOrderPriority;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortOrderPriority on a nil value"); }
    }

    // RVA: 0x1D00A84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderOrderPriority(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((GraphicRaycaster)o).renderOrderPriority;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index renderOrderPriority on a nil value"); }
    }

    // RVA: 0x1D00C8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ignoreReversedGraphics(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((GraphicRaycaster)o).ignoreReversedGraphics;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ignoreReversedGraphics on a nil value"); }
    }

    // RVA: 0x1D00E54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_blockingObjects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GraphicRaycaster.BlockingObjects ret = ((GraphicRaycaster)o).blockingObjects;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index blockingObjects on a nil value"); }
    }

    // RVA: 0x1D01010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_eventCamera(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Camera ret = ((GraphicRaycaster)o).eventCamera;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index eventCamera on a nil value"); }
    }

    // RVA: 0x1D011FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ignoreReversedGraphics(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GraphicRaycaster)o).ignoreReversedGraphics = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ignoreReversedGraphics on a nil value"); }
    }

    // RVA: 0x1D013C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_blockingObjects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GraphicRaycaster)o).blockingObjects = (GraphicRaycaster.BlockingObjects)ToLua.CheckObject(L, 2, typeof(GraphicRaycaster.BlockingObjects));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index blockingObjects on a nil value"); }
    }

}
