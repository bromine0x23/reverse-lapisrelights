// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24AE748
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_RaycastResultWrap
{
    // RVA: 0x24AE0DC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RaycastResult), null, null);
        L.RegFunction("Clear", Clear);
        L.RegFunction("ToString", ToString);
        L.RegFunction("New", _CreateUnityEngine_EventSystems_RaycastResult);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("module", get_module, set_module);
        L.RegVar("distance", get_distance, set_distance);
        L.RegVar("index", get_index, set_index);
        L.RegVar("depth", get_depth, set_depth);
        L.RegVar("sortingLayer", get_sortingLayer, set_sortingLayer);
        L.RegVar("sortingOrder", get_sortingOrder, set_sortingOrder);
        L.RegVar("worldPosition", get_worldPosition, set_worldPosition);
        L.RegVar("worldNormal", get_worldNormal, set_worldNormal);
        L.RegVar("screenPosition", get_screenPosition, set_screenPosition);
        L.RegVar("displayIndex", get_displayIndex, set_displayIndex);
        L.RegVar("gameObject", get_gameObject, set_gameObject);
        L.RegVar("isValid", get_isValid, null);
        L.EndClass();
    }

    // RVA: 0x24AAF8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_EventSystems_RaycastResult(IntPtr L)
    {
        try
        {
            ToLua.PushValue<RaycastResult>(L, default(RaycastResult));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AB034
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RaycastResult obj = (RaycastResult)ToLua.CheckObject(L, 1, typeof(RaycastResult));
            obj.Clear();
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AB240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RaycastResult obj = (RaycastResult)ToLua.CheckObject(L, 1, typeof(RaycastResult));
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AB454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_module(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            BaseRaycaster ret = ((RaycastResult)o).module;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index module on a nil value"); }
    }

    // RVA: 0x24AC8B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_module(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.module = (BaseRaycaster)ToLua.CheckObject<BaseRaycaster>(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index module on a nil value"); }
    }

    // RVA: 0x24AB5E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_distance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((RaycastResult)o).distance;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index distance on a nil value"); }
    }

    // RVA: 0x24ACAF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_distance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.distance = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index distance on a nil value"); }
    }

    // RVA: 0x24AB7B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((RaycastResult)o).index;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index index on a nil value"); }
    }

    // RVA: 0x24ACD40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.index = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index index on a nil value"); }
    }

    // RVA: 0x24AB978
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_depth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RaycastResult)o).depth;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index depth on a nil value"); }
    }

    // RVA: 0x24ACF84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_depth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.depth = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index depth on a nil value"); }
    }

    // RVA: 0x24ABB34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortingLayer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RaycastResult)o).sortingLayer;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingLayer on a nil value"); }
    }

    // RVA: 0x24AD1CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sortingLayer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.sortingLayer = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingLayer on a nil value"); }
    }

    // RVA: 0x24ABCF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortingOrder(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RaycastResult)o).sortingOrder;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingOrder on a nil value"); }
    }

    // RVA: 0x24AD410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sortingOrder(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.sortingOrder = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sortingOrder on a nil value"); }
    }

    // RVA: 0x24AC370
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_displayIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RaycastResult)o).displayIndex;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index displayIndex on a nil value"); }
    }

    // RVA: 0x24ADC74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_displayIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.displayIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index displayIndex on a nil value"); }
    }

    // RVA: 0x24ABEAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_worldPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((RaycastResult)o).worldPosition;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index worldPosition on a nil value"); }
    }

    // RVA: 0x24AD644
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_worldPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.worldPosition = ToLua.ToVector3(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index worldPosition on a nil value"); }
    }

    // RVA: 0x24AC044
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_worldNormal(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((RaycastResult)o).worldNormal;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index worldNormal on a nil value"); }
    }

    // RVA: 0x24AD858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_worldNormal(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.worldNormal = ToLua.ToVector3(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index worldNormal on a nil value"); }
    }

    // RVA: 0x24AC1DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_screenPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((RaycastResult)o).screenPosition;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index screenPosition on a nil value"); }
    }

    // RVA: 0x24ADA6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_screenPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.screenPosition = ToLua.ToVector2(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index screenPosition on a nil value"); }
    }

    // RVA: 0x24AC52C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_gameObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((RaycastResult)o).gameObject;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index gameObject on a nil value"); }
    }

    // RVA: 0x24ADE88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_gameObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult obj = (RaycastResult)o;
            obj.gameObject = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index gameObject on a nil value"); }
    }

    // RVA: 0x24AC6C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isValid(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((RaycastResult)o).isValid;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isValid on a nil value"); }
    }

}
