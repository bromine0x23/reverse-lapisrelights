// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24C9FA4
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnityEngine_UI_ToggleWrap
{
    // RVA: 0x24C9AD0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Toggle), typeof(Selectable), null);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("LayoutComplete", LayoutComplete);
        L.RegFunction("GraphicUpdateComplete", GraphicUpdateComplete);
        L.RegFunction("SetIsOnWithoutNotify", SetIsOnWithoutNotify);
        L.RegFunction("OnPointerClick", OnPointerClick);
        L.RegFunction("OnSubmit", OnSubmit);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("toggleTransition", get_toggleTransition, set_toggleTransition);
        L.RegVar("graphic", get_graphic, set_graphic);
        L.RegVar("onValueChanged", get_onValueChanged, set_onValueChanged);
        L.RegVar("group", get_group, set_group);
        L.RegVar("isOn", get_isOn, set_isOn);
        L.EndClass();
    }

    // RVA: 0x24C7A70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Toggle obj = (Toggle)ToLua.CheckObject<Toggle>(L, 1);
            CanvasUpdate arg0 = (CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate));
            obj.Rebuild(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C7CC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LayoutComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Toggle obj = (Toggle)ToLua.CheckObject<Toggle>(L, 1);
            obj.LayoutComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C7E80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GraphicUpdateComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Toggle obj = (Toggle)ToLua.CheckObject<Toggle>(L, 1);
            obj.GraphicUpdateComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C8038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetIsOnWithoutNotify(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Toggle obj = (Toggle)ToLua.CheckObject<Toggle>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetIsOnWithoutNotify(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C820C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerClick(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Toggle obj = (Toggle)ToLua.CheckObject<Toggle>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerClick(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C843C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnSubmit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Toggle obj = (Toggle)ToLua.CheckObject<Toggle>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnSubmit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C866C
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

    // RVA: 0x24C88B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_toggleTransition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Toggle.ToggleTransition ret = ((Toggle)o).toggleTransition;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index toggleTransition on a nil value"); }
    }

    // RVA: 0x24C9114
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_toggleTransition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Toggle)o).toggleTransition = (Toggle.ToggleTransition)ToLua.CheckObject(L, 2, typeof(Toggle.ToggleTransition));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index toggleTransition on a nil value"); }
    }

    // RVA: 0x24C8A6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Graphic ret = ((Toggle)o).graphic;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index graphic on a nil value"); }
    }

    // RVA: 0x24C9330
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_graphic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Toggle)o).graphic = (Graphic)ToLua.CheckObject<Graphic>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index graphic on a nil value"); }
    }

    // RVA: 0x24C8C0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Toggle.ToggleEvent ret = ((Toggle)o).onValueChanged;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x24C9518
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Toggle)o).onValueChanged = (Toggle.ToggleEvent)ToLua.CheckObject<Toggle.ToggleEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x24C8DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_group(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToggleGroup ret = ((Toggle)o).group;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index group on a nil value"); }
    }

    // RVA: 0x24C9700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_group(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Toggle)o).group = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index group on a nil value"); }
    }

    // RVA: 0x24C8F4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isOn(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Toggle)o).isOn;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isOn on a nil value"); }
    }

    // RVA: 0x24C98FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isOn(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Toggle)o).isOn = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isOn on a nil value"); }
    }

}
