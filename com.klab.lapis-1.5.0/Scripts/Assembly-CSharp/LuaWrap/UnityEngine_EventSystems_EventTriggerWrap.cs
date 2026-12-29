// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23E90C8
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_EventTriggerWrap
{
    // RVA: 0x23E8AD4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EventTrigger), typeof(MonoBehaviour), null);
        L.RegFunction("OnPointerEnter", OnPointerEnter);
        L.RegFunction("OnPointerExit", OnPointerExit);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnDrop", OnDrop);
        L.RegFunction("OnPointerDown", OnPointerDown);
        L.RegFunction("OnPointerUp", OnPointerUp);
        L.RegFunction("OnPointerClick", OnPointerClick);
        L.RegFunction("OnScroll", OnScroll);
        L.RegFunction("OnInitializePotentialDrag", OnInitializePotentialDrag);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("OnSelect", OnSelect);
        L.RegFunction("OnDeselect", OnDeselect);
        L.RegFunction("OnUpdateSelected", OnUpdateSelected);
        L.RegFunction("OnSubmit", OnSubmit);
        L.RegFunction("OnCancel", OnCancel);
        L.RegFunction("OnMove", OnMove);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("triggers", get_triggers, set_triggers);
        L.EndClass();
    }

    // RVA: 0x23E5F84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerEnter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerEnter(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E61B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerExit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerExit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E63E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E6614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrop(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E6844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerDown(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E6A74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerUp(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E6CA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerClick(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerClick(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E7334
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnScroll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnScroll(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E79C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnInitializePotentialDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnInitializePotentialDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E7BF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E7E24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnEndDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E6ED4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnSelect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnSelect(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E7104
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDeselect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnDeselect(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E7794
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnUpdateSelected(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnUpdateSelected(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E8054
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnSubmit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnSubmit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E8284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnCancel(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnCancel(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E7564
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnMove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventTrigger obj = (EventTrigger)ToLua.CheckObject<EventTrigger>(L, 1);
            AxisEventData arg0 = (AxisEventData)ToLua.CheckObject<AxisEventData>(L, 2);
            obj.OnMove(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E84B4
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

    // RVA: 0x23E86F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_triggers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            List<EventTrigger.Entry> ret = ((EventTrigger)o).triggers;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index triggers on a nil value"); }
    }

    // RVA: 0x23E88B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_triggers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EventTrigger)o).triggers = (List<EventTrigger.Entry>)ToLua.CheckObject(L, 2, typeof(List<EventTrigger.Entry>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index triggers on a nil value"); }
    }

}
