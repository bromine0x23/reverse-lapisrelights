using System;
using LuaInterface;
using Oz.Framework.EventListenerModule;
using UnityEngine;
using UnityEngine.EventSystems;

public class Oz_Framework_EventListenerModule_EventListenerManagerWrap
{
    // RVA: 0x239A778
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EventListenerManager), null, null);
        L.RegFunction("AddUIListener", AddUIListener);
        L.RegFunction("RemoveUIListener", RemoveUIListener);
        L.RegFunction("AddToggleListener", AddToggleListener);
        L.RegFunction("RemoveToggleListener", RemoveToggleListener);
        L.RegFunction("ExecuteEvents", ExecuteEvents);
        L.RegFunction("AddAnimListener", AddAnimListener);
        L.RegFunction("RemoveAnimListener", RemoveAnimListener);
        L.RegFunction("AddAnimListenerEventID", AddAnimListenerEventID);
        L.RegFunction("RemoveAnimListenerEventID", RemoveAnimListenerEventID);
        L.RegFunction("AddFingerGestureListener", AddFingerGestureListener);
        L.RegFunction("RemoveFingerGestureListener", RemoveFingerGestureListener);
        L.RegFunction("AddFingerListener", AddFingerListener);
        L.RegFunction("RemoveFingerListener", RemoveFingerListener);
        L.RegFunction("AddPlayableDirectorListener", AddPlayableDirectorListener);
        L.RegFunction("RemovePlayableDirectorListener", RemovePlayableDirectorListener);
        L.RegFunction("AddTimelineMarkerListener", AddTimelineMarkerListener);
        L.RegFunction("RemoveTimelineMarkerListener", RemoveTimelineMarkerListener);
        L.RegFunction("AddCinemachineEventListener", AddCinemachineEventListener);
        L.RegFunction("RemoveCinemachineEventListener", RemoveCinemachineEventListener);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x2397F1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddUIListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            int type = (int)LuaDLL.luaL_checknumber(L, 4);
            EventListenerManager.AddUIListener(go, luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2398144
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveUIListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            int type = (int)LuaDLL.luaL_checknumber(L, 4);
            EventListenerManager.RemoveUIListener(go, luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239836C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddToggleListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            EventListenerManager.AddToggleListener(go, luaFunction, luaObject);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2398554
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveToggleListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            EventListenerManager.RemoveToggleListener(go, luaFunction, luaObject);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239873C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ExecuteEvents(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            BaseEventData eventData = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            int type = (int)LuaDLL.luaL_checknumber(L, 3);
            LuaDLL.lua_pushboolean(L, EventListenerManager.ExecuteEvents(go, eventData, type));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23989A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddAnimListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            int type = (int)LuaDLL.luaL_checknumber(L, 4);
            EventListenerManager.AddAnimListener(go, luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2398BCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAnimListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            int type = (int)LuaDLL.luaL_checknumber(L, 4);
            EventListenerManager.RemoveAnimListener(go, luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2398DF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddAnimListenerEventID(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            string eventName = ToLua.CheckString(L, 4);
            EventListenerManager.AddAnimListenerEventID(go, luaFunction, luaObject, eventName);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2398FF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAnimListenerEventID(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            string eventName = ToLua.CheckString(L, 4);
            EventListenerManager.RemoveAnimListenerEventID(go, luaFunction, luaObject, eventName);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23991FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddFingerGestureListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 1);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 2);
            int type = (int)LuaDLL.luaL_checknumber(L, 3);
            EventListenerManager.AddFingerGestureListener(luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23993A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveFingerGestureListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 1);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 2);
            int type = (int)LuaDLL.luaL_checknumber(L, 3);
            EventListenerManager.RemoveFingerGestureListener(luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2399544
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddFingerListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 1);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 2);
            int type = (int)LuaDLL.luaL_checknumber(L, 3);
            EventListenerManager.AddFingerListener(luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23996E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveFingerListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 1);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 2);
            int type = (int)LuaDLL.luaL_checknumber(L, 3);
            EventListenerManager.RemoveFingerListener(luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239988C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddPlayableDirectorListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            int type = (int)LuaDLL.luaL_checknumber(L, 4);
            EventListenerManager.AddPlayableDirectorListener(go, luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2399AB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemovePlayableDirectorListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            int type = (int)LuaDLL.luaL_checknumber(L, 4);
            EventListenerManager.RemovePlayableDirectorListener(go, luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2399CDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddTimelineMarkerListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            string eventName = ToLua.CheckString(L, 4);
            EventListenerManager.AddTimelineMarkerListener(go, luaFunction, luaObject, eventName);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2399EE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveTimelineMarkerListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            string eventName = ToLua.CheckString(L, 4);
            EventListenerManager.RemoveTimelineMarkerListener(go, luaFunction, luaObject, eventName);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239A0E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddCinemachineEventListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            int type = (int)LuaDLL.luaL_checknumber(L, 4);
            EventListenerManager.AddCinemachineEventListener(go, luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239A30C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveCinemachineEventListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject go = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaFunction luaFunction = ToLua.CheckLuaFunction(L, 2);
            LuaTable luaObject = ToLua.CheckLuaTable(L, 3);
            int type = (int)LuaDLL.luaL_checknumber(L, 4);
            EventListenerManager.RemoveCinemachineEventListener(go, luaFunction, luaObject, type);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239A534
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239AD68
    public Oz_Framework_EventListenerModule_EventListenerManagerWrap() { }
}
