// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x21BF39C
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnityEngine_UI_SliderWrap
{
    // RVA: 0x21BEB68
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Slider), typeof(Selectable), null);
        L.RegFunction("SetValueWithoutNotify", SetValueWithoutNotify);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("LayoutComplete", LayoutComplete);
        L.RegFunction("GraphicUpdateComplete", GraphicUpdateComplete);
        L.RegFunction("OnPointerDown", OnPointerDown);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnMove", OnMove);
        L.RegFunction("FindSelectableOnLeft", FindSelectableOnLeft);
        L.RegFunction("FindSelectableOnRight", FindSelectableOnRight);
        L.RegFunction("FindSelectableOnUp", FindSelectableOnUp);
        L.RegFunction("FindSelectableOnDown", FindSelectableOnDown);
        L.RegFunction("OnInitializePotentialDrag", OnInitializePotentialDrag);
        L.RegFunction("SetDirection", SetDirection);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("fillRect", get_fillRect, set_fillRect);
        L.RegVar("handleRect", get_handleRect, set_handleRect);
        L.RegVar("direction", get_direction, set_direction);
        L.RegVar("minValue", get_minValue, set_minValue);
        L.RegVar("maxValue", get_maxValue, set_maxValue);
        L.RegVar("wholeNumbers", get_wholeNumbers, set_wholeNumbers);
        L.RegVar("value", get_value, set_value);
        L.RegVar("normalizedValue", get_normalizedValue, set_normalizedValue);
        L.RegVar("onValueChanged", get_onValueChanged, set_onValueChanged);
        L.EndClass();
    }

    // RVA: 0x21BAD48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetValueWithoutNotify(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetValueWithoutNotify(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BAF50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            CanvasUpdate arg0 = (CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate));
            obj.Rebuild(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BB1A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LayoutComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            obj.LayoutComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BB360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GraphicUpdateComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            obj.GraphicUpdateComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BB518
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerDown(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BB748
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BC2E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnInitializePotentialDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnInitializePotentialDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BB978
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnMove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            AxisEventData arg0 = (AxisEventData)ToLua.CheckObject<AxisEventData>(L, 2);
            obj.OnMove(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BBBA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnLeft(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            Selectable ret = obj.FindSelectableOnLeft();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BBD78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnRight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            Selectable ret = obj.FindSelectableOnRight();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BBF48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            Selectable ret = obj.FindSelectableOnUp();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BC118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            Selectable ret = obj.FindSelectableOnDown();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BC518
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDirection(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Slider obj = (Slider)ToLua.CheckObject<Slider>(L, 1);
            Slider.Direction arg0 = (Slider.Direction)ToLua.CheckObject(L, 2, typeof(Slider.Direction));
            bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
            obj.SetDirection(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BC780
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

    // RVA: 0x21BC9C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fillRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RectTransform ret = ((Slider)o).fillRect;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillRect on a nil value"); }
    }

    // RVA: 0x21BD9CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fillRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Slider)o).fillRect = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillRect on a nil value"); }
    }

    // RVA: 0x21BCB6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_handleRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RectTransform ret = ((Slider)o).handleRect;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index handleRect on a nil value"); }
    }

    // RVA: 0x21BDBE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_handleRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Slider)o).handleRect = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index handleRect on a nil value"); }
    }

    // RVA: 0x21BCD14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_direction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Slider.Direction ret = ((Slider)o).direction;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index direction on a nil value"); }
    }

    // RVA: 0x21BDE04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_direction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Slider)o).direction = (Slider.Direction)ToLua.CheckObject(L, 2, typeof(Slider.Direction));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index direction on a nil value"); }
    }

    // RVA: 0x21BCED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Slider)o).minValue;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minValue on a nil value"); }
    }

    // RVA: 0x21BE028
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_minValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Slider)o).minValue = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minValue on a nil value"); }
    }

    // RVA: 0x21BD0A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Slider)o).maxValue;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index maxValue on a nil value"); }
    }

    // RVA: 0x21BE1FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Slider)o).maxValue = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index maxValue on a nil value"); }
    }

    // RVA: 0x21BD438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_value(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Slider)o).value;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index value on a nil value"); }
    }

    // RVA: 0x21BE5A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_value(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Slider)o).value = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index value on a nil value"); }
    }

    // RVA: 0x21BD64C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_normalizedValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Slider)o).normalizedValue;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedValue on a nil value"); }
    }

    // RVA: 0x21BE7AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_normalizedValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Slider)o).normalizedValue = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedValue on a nil value"); }
    }

    // RVA: 0x21BD270
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wholeNumbers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Slider)o).wholeNumbers;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wholeNumbers on a nil value"); }
    }

    // RVA: 0x21BE3D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wholeNumbers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Slider)o).wholeNumbers = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wholeNumbers on a nil value"); }
    }

    // RVA: 0x21BD82C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Slider.SliderEvent ret = ((Slider)o).onValueChanged;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x21BE980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Slider)o).onValueChanged = (Slider.SliderEvent)ToLua.CheckObject<Slider.SliderEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

}
