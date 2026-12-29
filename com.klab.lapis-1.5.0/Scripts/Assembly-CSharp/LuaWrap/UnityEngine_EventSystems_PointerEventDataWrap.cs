// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24AA6EC
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_PointerEventDataWrap
{
    // RVA: 0x24A9CC4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(PointerEventData), typeof(BaseEventData), null);
        L.RegFunction("IsPointerMoving", IsPointerMoving);
        L.RegFunction("IsScrolling", IsScrolling);
        L.RegFunction("ToString", ToString);
        L.RegFunction("New", _CreateUnityEngine_EventSystems_PointerEventData);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("hovered", get_hovered, set_hovered);
        L.RegVar("pointerEnter", get_pointerEnter, set_pointerEnter);
        L.RegVar("lastPress", get_lastPress, null);
        L.RegVar("rawPointerPress", get_rawPointerPress, set_rawPointerPress);
        L.RegVar("pointerDrag", get_pointerDrag, set_pointerDrag);
        L.RegVar("pointerCurrentRaycast", get_pointerCurrentRaycast, set_pointerCurrentRaycast);
        L.RegVar("pointerPressRaycast", get_pointerPressRaycast, set_pointerPressRaycast);
        L.RegVar("eligibleForClick", get_eligibleForClick, set_eligibleForClick);
        L.RegVar("pointerId", get_pointerId, set_pointerId);
        L.RegVar("position", get_position, set_position);
        L.RegVar("delta", get_delta, set_delta);
        L.RegVar("pressPosition", get_pressPosition, set_pressPosition);
        L.RegVar("clickTime", get_clickTime, set_clickTime);
        L.RegVar("clickCount", get_clickCount, set_clickCount);
        L.RegVar("scrollDelta", get_scrollDelta, set_scrollDelta);
        L.RegVar("useDragThreshold", get_useDragThreshold, set_useDragThreshold);
        L.RegVar("dragging", get_dragging, set_dragging);
        L.RegVar("button", get_button, set_button);
        L.RegVar("enterEventCamera", get_enterEventCamera, null);
        L.RegVar("pressEventCamera", get_pressEventCamera, null);
        L.RegVar("pointerPress", get_pointerPress, set_pointerPress);
        L.EndClass();
    }

    // RVA: 0x24A4F84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_EventSystems_PointerEventData(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 1)
            {
                EventSystem arg0 = (EventSystem)ToLua.CheckObject<EventSystem>(L, 1);
                ToLua.PushObject(L, new PointerEventData(arg0));
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.EventSystems.PointerEventData.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24A51A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsPointerMoving(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PointerEventData obj = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 1);
            bool ret = obj.IsPointerMoving();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24A5368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsScrolling(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PointerEventData obj = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 1);
            bool ret = obj.IsScrolling();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24A552C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PointerEventData obj = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24A571C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hovered(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            List<GameObject> ret = ((PointerEventData)o).hovered;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hovered on a nil value"); }
    }

    // RVA: 0x24A7AE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hovered(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).hovered = (List<GameObject>)ToLua.CheckObject(L, 2, typeof(List<GameObject>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hovered on a nil value"); }
    }

    // RVA: 0x24A58C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerEnter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((PointerEventData)o).pointerEnter;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerEnter on a nil value"); }
    }

    // RVA: 0x24A5A6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lastPress(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((PointerEventData)o).lastPress;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index lastPress on a nil value"); }
    }

    // RVA: 0x24A5C14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rawPointerPress(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((PointerEventData)o).rawPointerPress;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rawPointerPress on a nil value"); }
    }

    // RVA: 0x24A5DBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((PointerEventData)o).pointerDrag;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerDrag on a nil value"); }
    }

    // RVA: 0x24A793C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerPress(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((PointerEventData)o).pointerPress;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerPress on a nil value"); }
    }

    // RVA: 0x24A7D08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pointerEnter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).pointerEnter = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerEnter on a nil value"); }
    }

    // RVA: 0x24A7F10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rawPointerPress(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).rawPointerPress = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rawPointerPress on a nil value"); }
    }

    // RVA: 0x24A8118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pointerDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).pointerDrag = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerDrag on a nil value"); }
    }

    // RVA: 0x24A9AA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pointerPress(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).pointerPress = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerPress on a nil value"); }
    }

    // RVA: 0x24A5F64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerCurrentRaycast(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult ret = ((PointerEventData)o).pointerCurrentRaycast;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerCurrentRaycast on a nil value"); }
    }

    // RVA: 0x24A8320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pointerCurrentRaycast(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).pointerCurrentRaycast = StackTraits<RaycastResult>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerCurrentRaycast on a nil value"); }
    }

    // RVA: 0x24A6120
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerPressRaycast(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RaycastResult ret = ((PointerEventData)o).pointerPressRaycast;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerPressRaycast on a nil value"); }
    }

    // RVA: 0x24A8528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pointerPressRaycast(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).pointerPressRaycast = StackTraits<RaycastResult>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerPressRaycast on a nil value"); }
    }

    // RVA: 0x24A62DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_eligibleForClick(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PointerEventData)o).eligibleForClick;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index eligibleForClick on a nil value"); }
    }

    // RVA: 0x24A8730
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_eligibleForClick(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).eligibleForClick = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index eligibleForClick on a nil value"); }
    }

    // RVA: 0x24A7080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useDragThreshold(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PointerEventData)o).useDragThreshold;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index useDragThreshold on a nil value"); }
    }

    // RVA: 0x24A94F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useDragThreshold(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).useDragThreshold = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index useDragThreshold on a nil value"); }
    }

    // RVA: 0x24A7248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dragging(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PointerEventData)o).dragging;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dragging on a nil value"); }
    }

    // RVA: 0x24A96C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_dragging(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).dragging = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dragging on a nil value"); }
    }

    // RVA: 0x24A64A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((PointerEventData)o).pointerId;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerId on a nil value"); }
    }

    // RVA: 0x24A88FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pointerId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).pointerId = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerId on a nil value"); }
    }

    // RVA: 0x24A6668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_position(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((PointerEventData)o).position;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index position on a nil value"); }
    }

    // RVA: 0x24A8AC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_position(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).position = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index position on a nil value"); }
    }

    // RVA: 0x24A6808
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_delta(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((PointerEventData)o).delta;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index delta on a nil value"); }
    }

    // RVA: 0x24A8C6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_delta(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).delta = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index delta on a nil value"); }
    }

    // RVA: 0x24A69A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pressPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((PointerEventData)o).pressPosition;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pressPosition on a nil value"); }
    }

    // RVA: 0x24A8E10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pressPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).pressPosition = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pressPosition on a nil value"); }
    }

    // RVA: 0x24A6EDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scrollDelta(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((PointerEventData)o).scrollDelta;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollDelta on a nil value"); }
    }

    // RVA: 0x24A934C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scrollDelta(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).scrollDelta = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollDelta on a nil value"); }
    }

    // RVA: 0x24A6B48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clickTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((PointerEventData)o).clickTime;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index clickTime on a nil value"); }
    }

    // RVA: 0x24A8FB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_clickTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).clickTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index clickTime on a nil value"); }
    }

    // RVA: 0x24A6D18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clickCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((PointerEventData)o).clickCount;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index clickCount on a nil value"); }
    }

    // RVA: 0x24A9180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_clickCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).clickCount = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index clickCount on a nil value"); }
    }

    // RVA: 0x24A7410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_button(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            PointerEventData.InputButton ret = ((PointerEventData)o).button;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index button on a nil value"); }
    }

    // RVA: 0x24A988C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_button(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PointerEventData)o).button = (PointerEventData.InputButton)ToLua.CheckObject(L, 2, typeof(PointerEventData.InputButton));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index button on a nil value"); }
    }

    // RVA: 0x24A75CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enterEventCamera(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Camera ret = ((PointerEventData)o).enterEventCamera;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enterEventCamera on a nil value"); }
    }

    // RVA: 0x24A7784
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pressEventCamera(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Camera ret = ((PointerEventData)o).pressEventCamera;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pressEventCamera on a nil value"); }
    }

}
