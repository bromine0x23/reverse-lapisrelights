// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x21B4E78
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnityEngine_UI_ScrollbarWrap
{
    // RVA: 0x21B46FC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Scrollbar), typeof(Selectable), null);
        L.RegFunction("SetValueWithoutNotify", SetValueWithoutNotify);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("LayoutComplete", LayoutComplete);
        L.RegFunction("GraphicUpdateComplete", GraphicUpdateComplete);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnPointerDown", OnPointerDown);
        L.RegFunction("OnPointerUp", OnPointerUp);
        L.RegFunction("OnMove", OnMove);
        L.RegFunction("FindSelectableOnLeft", FindSelectableOnLeft);
        L.RegFunction("FindSelectableOnRight", FindSelectableOnRight);
        L.RegFunction("FindSelectableOnUp", FindSelectableOnUp);
        L.RegFunction("FindSelectableOnDown", FindSelectableOnDown);
        L.RegFunction("OnInitializePotentialDrag", OnInitializePotentialDrag);
        L.RegFunction("SetDirection", SetDirection);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("handleRect", get_handleRect, set_handleRect);
        L.RegVar("direction", get_direction, set_direction);
        L.RegVar("value", get_value, set_value);
        L.RegVar("size", get_size, set_size);
        L.RegVar("numberOfSteps", get_numberOfSteps, set_numberOfSteps);
        L.RegVar("onValueChanged", get_onValueChanged, set_onValueChanged);
        L.EndClass();
    }

    // RVA: 0x21B1004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetValueWithoutNotify(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetValueWithoutNotify(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B120C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            CanvasUpdate arg0 = (CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate));
            obj.Rebuild(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B1464
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LayoutComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            obj.LayoutComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B161C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GraphicUpdateComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            obj.GraphicUpdateComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B17D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B1A04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B1C34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerDown(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B1E64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerUp(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B2A04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnInitializePotentialDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnInitializePotentialDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B2094
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnMove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            AxisEventData arg0 = (AxisEventData)ToLua.CheckObject<AxisEventData>(L, 2);
            obj.OnMove(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B22C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnLeft(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            Selectable ret = obj.FindSelectableOnLeft();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B2494
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnRight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            Selectable ret = obj.FindSelectableOnRight();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B2664
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            Selectable ret = obj.FindSelectableOnUp();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B2834
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            Selectable ret = obj.FindSelectableOnDown();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B2C34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDirection(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Scrollbar obj = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            Scrollbar.Direction arg0 = (Scrollbar.Direction)ToLua.CheckObject(L, 2, typeof(Scrollbar.Direction));
            bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
            obj.SetDirection(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B2E9C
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

    // RVA: 0x21B30E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_handleRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RectTransform ret = ((Scrollbar)o).handleRect;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index handleRect on a nil value"); }
    }

    // RVA: 0x21B3B58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_handleRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Scrollbar)o).handleRect = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index handleRect on a nil value"); }
    }

    // RVA: 0x21B3288
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_direction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Scrollbar.Direction ret = ((Scrollbar)o).direction;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index direction on a nil value"); }
    }

    // RVA: 0x21B3D74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_direction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Scrollbar)o).direction = (Scrollbar.Direction)ToLua.CheckObject(L, 2, typeof(Scrollbar.Direction));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index direction on a nil value"); }
    }

    // RVA: 0x21B3444
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_value(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Scrollbar)o).value;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index value on a nil value"); }
    }

    // RVA: 0x21B3F98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_value(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Scrollbar)o).value = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index value on a nil value"); }
    }

    // RVA: 0x21B3624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Scrollbar)o).size;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index size on a nil value"); }
    }

    // RVA: 0x21B416C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Scrollbar)o).size = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index size on a nil value"); }
    }

    // RVA: 0x21B37F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_numberOfSteps(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Scrollbar)o).numberOfSteps;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index numberOfSteps on a nil value"); }
    }

    // RVA: 0x21B4340
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_numberOfSteps(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Scrollbar)o).numberOfSteps = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index numberOfSteps on a nil value"); }
    }

    // RVA: 0x21B39B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Scrollbar.ScrollEvent ret = ((Scrollbar)o).onValueChanged;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x21B4514
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Scrollbar)o).onValueChanged = (Scrollbar.ScrollEvent)ToLua.CheckObject<Scrollbar.ScrollEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

}
