// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23E5F7C
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_EventSystemWrap
{
    // RVA: 0x23E5A40
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EventSystem), typeof(UIBehaviour), null);
        L.RegFunction("UpdateModules", UpdateModules);
        L.RegFunction("SetSelectedGameObject", SetSelectedGameObject);
        L.RegFunction("RaycastAll", RaycastAll);
        L.RegFunction("IsPointerOverGameObject", IsPointerOverGameObject);
        L.RegFunction("ToString", ToString);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("current", get_current, set_current);
        L.RegVar("sendNavigationEvents", get_sendNavigationEvents, set_sendNavigationEvents);
        L.RegVar("pixelDragThreshold", get_pixelDragThreshold, set_pixelDragThreshold);
        L.RegVar("currentInputModule", get_currentInputModule, null);
        L.RegVar("firstSelectedGameObject", get_firstSelectedGameObject, set_firstSelectedGameObject);
        L.RegVar("currentSelectedGameObject", get_currentSelectedGameObject, null);
        L.RegVar("isFocused", get_isFocused, null);
        L.RegVar("alreadySelecting", get_alreadySelecting, null);
        L.EndClass();
    }

    // RVA: 0x23E362C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateModules(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            EventSystem obj = (EventSystem)ToLua.CheckObject<EventSystem>(L, 1);
            obj.UpdateModules();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E37B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSelectedGameObject(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 3)
            {
                EventSystem obj = (EventSystem)ToLua.CheckObject<EventSystem>(L, 1);
                GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
                BaseEventData arg1 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 3);
                obj.SetSelectedGameObject(arg0, arg1);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                EventSystem obj = (EventSystem)ToLua.CheckObject<EventSystem>(L, 1);
                GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
                obj.SetSelectedGameObject(arg0);
                return 0;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.EventSystems.EventSystem.SetSelectedGameObject");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E3BB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RaycastAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            EventSystem obj = (EventSystem)ToLua.CheckObject<EventSystem>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            List<RaycastResult> arg1 = (List<RaycastResult>)ToLua.CheckObject(L, 3, typeof(List<RaycastResult>));
            obj.RaycastAll(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E3E50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsPointerOverGameObject(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                EventSystem obj = (EventSystem)ToLua.CheckObject<EventSystem>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                bool ret = obj.IsPointerOverGameObject(arg0);
                LuaDLL.lua_pushboolean(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                EventSystem obj = (EventSystem)ToLua.CheckObject<EventSystem>(L, 1);
                bool ret = obj.IsPointerOverGameObject();
                LuaDLL.lua_pushboolean(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.EventSystems.EventSystem.IsPointerOverGameObject");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E4164
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            EventSystem obj = (EventSystem)ToLua.CheckObject<EventSystem>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E4354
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

    // RVA: 0x23E4598
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_current(IntPtr L)
    {
        try
        {
            EventSystem ret = EventSystem.current;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E52F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_current(IntPtr L)
    {
        try
        {
            EventSystem.current = (EventSystem)ToLua.CheckObject(L, 2, typeof(EventSystem));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E46EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sendNavigationEvents(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((EventSystem)o).sendNavigationEvents;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sendNavigationEvents on a nil value"); }
    }

    // RVA: 0x23E54A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sendNavigationEvents(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EventSystem)o).sendNavigationEvents = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sendNavigationEvents on a nil value"); }
    }

    // RVA: 0x23E48B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelDragThreshold(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((EventSystem)o).pixelDragThreshold;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelDragThreshold on a nil value"); }
    }

    // RVA: 0x23E566C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pixelDragThreshold(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EventSystem)o).pixelDragThreshold = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelDragThreshold on a nil value"); }
    }

    // RVA: 0x23E4A78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_currentInputModule(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            BaseInputModule ret = ((EventSystem)o).currentInputModule;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index currentInputModule on a nil value"); }
    }

    // RVA: 0x23E4C18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_firstSelectedGameObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((EventSystem)o).firstSelectedGameObject;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index firstSelectedGameObject on a nil value"); }
    }

    // RVA: 0x23E5838
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_firstSelectedGameObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EventSystem)o).firstSelectedGameObject = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index firstSelectedGameObject on a nil value"); }
    }

    // RVA: 0x23E4DC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_currentSelectedGameObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((EventSystem)o).currentSelectedGameObject;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index currentSelectedGameObject on a nil value"); }
    }

    // RVA: 0x23E4F68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isFocused(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((EventSystem)o).isFocused;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isFocused on a nil value"); }
    }

    // RVA: 0x23E5130
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_alreadySelecting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((EventSystem)o).alreadySelecting;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alreadySelecting on a nil value"); }
    }

}
