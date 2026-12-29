// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x21B99D8
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnityEngine_UI_SelectableWrap
{
    // RVA: 0x21B90C0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Selectable), typeof(UIBehaviour), null);
        L.RegFunction("AllSelectablesNoAlloc", AllSelectablesNoAlloc);
        L.RegFunction("IsInteractable", IsInteractable);
        L.RegFunction("FindSelectable", FindSelectable);
        L.RegFunction("FindSelectableOnLeft", FindSelectableOnLeft);
        L.RegFunction("FindSelectableOnRight", FindSelectableOnRight);
        L.RegFunction("FindSelectableOnUp", FindSelectableOnUp);
        L.RegFunction("FindSelectableOnDown", FindSelectableOnDown);
        L.RegFunction("OnMove", OnMove);
        L.RegFunction("OnPointerDown", OnPointerDown);
        L.RegFunction("OnPointerUp", OnPointerUp);
        L.RegFunction("OnPointerEnter", OnPointerEnter);
        L.RegFunction("OnPointerExit", OnPointerExit);
        L.RegFunction("OnSelect", OnSelect);
        L.RegFunction("OnDeselect", OnDeselect);
        L.RegFunction("Select", Select);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("allSelectablesArray", get_allSelectablesArray, null);
        L.RegVar("allSelectableCount", get_allSelectableCount, null);
        L.RegVar("navigation", get_navigation, set_navigation);
        L.RegVar("transition", get_transition, set_transition);
        L.RegVar("colors", get_colors, set_colors);
        L.RegVar("spriteState", get_spriteState, set_spriteState);
        L.RegVar("animationTriggers", get_animationTriggers, set_animationTriggers);
        L.RegVar("targetGraphic", get_targetGraphic, set_targetGraphic);
        L.RegVar("interactable", get_interactable, set_interactable);
        L.RegVar("image", get_image, set_image);
        L.RegVar("animator", get_animator, null);
        L.EndClass();
    }

    // RVA: 0x21B4E80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AllSelectablesNoAlloc(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Selectable[] arg0 = ToLua.CheckObjectArray<Selectable>(L, 1);
            int ret = Selectable.AllSelectablesNoAlloc(arg0);
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B502C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsInteractable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            bool ret = obj.IsInteractable();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B5220
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            Vector3 arg0 = ToLua.ToVector3(L, 2);
            Selectable ret = obj.FindSelectable(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B6A74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Select(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            obj.Select();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B6C2C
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

    // RVA: 0x21B53E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnLeft(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            Selectable ret = obj.FindSelectableOnLeft();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B55B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnRight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            Selectable ret = obj.FindSelectableOnRight();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B5784
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            Selectable ret = obj.FindSelectableOnUp();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B5954
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindSelectableOnDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            Selectable ret = obj.FindSelectableOnDown();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B5B24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnMove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            AxisEventData arg0 = (AxisEventData)ToLua.CheckObject<AxisEventData>(L, 2);
            obj.OnMove(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B5D54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerDown(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B5F84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerUp(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B61B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerEnter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerEnter(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B63E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerExit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerExit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B6614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnSelect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnSelect(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B6844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDeselect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Selectable obj = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnDeselect(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B6E70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allSelectablesArray(IntPtr L)
    {
        try
        {
            Selectable[] ret = Selectable.allSelectablesArray;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B6FC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allSelectableCount(IntPtr L)
    {
        try
        {
            int ret = Selectable.allSelectableCount;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B7158
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_navigation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Navigation ret = ((Selectable)o).navigation;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index navigation on a nil value"); }
    }

    // RVA: 0x21B80A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_navigation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Selectable)o).navigation = StackTraits<Navigation>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index navigation on a nil value"); }
    }

    // RVA: 0x21B7310
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_transition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Selectable.Transition ret = ((Selectable)o).transition;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index transition on a nil value"); }
    }

    // RVA: 0x21B82C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_transition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Selectable)o).transition = (Selectable.Transition)ToLua.CheckObject(L, 2, typeof(Selectable.Transition));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index transition on a nil value"); }
    }

    // RVA: 0x21B74CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_colors(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ColorBlock ret = ((Selectable)o).colors;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index colors on a nil value"); }
    }

    // RVA: 0x21B84E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_colors(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Selectable)o).colors = StackTraits<ColorBlock>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index colors on a nil value"); }
    }

    // RVA: 0x21B7688
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spriteState(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            SpriteState ret = ((Selectable)o).spriteState;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index spriteState on a nil value"); }
    }

    // RVA: 0x21B8704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_spriteState(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Selectable)o).spriteState = StackTraits<SpriteState>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index spriteState on a nil value"); }
    }

    // RVA: 0x21B783C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_animationTriggers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            AnimationTriggers ret = ((Selectable)o).animationTriggers;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index animationTriggers on a nil value"); }
    }

    // RVA: 0x21B890C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_animationTriggers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Selectable)o).animationTriggers = (AnimationTriggers)ToLua.CheckObject<AnimationTriggers>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index animationTriggers on a nil value"); }
    }

    // RVA: 0x21B79DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetGraphic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Graphic ret = ((Selectable)o).targetGraphic;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index targetGraphic on a nil value"); }
    }

    // RVA: 0x21B8B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetGraphic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Selectable)o).targetGraphic = (Graphic)ToLua.CheckObject<Graphic>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index targetGraphic on a nil value"); }
    }

    // RVA: 0x21B7B7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_interactable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Selectable)o).interactable;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index interactable on a nil value"); }
    }

    // RVA: 0x21B8D04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_interactable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Selectable)o).interactable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index interactable on a nil value"); }
    }

    // RVA: 0x21B7D44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_image(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Image ret = ((Selectable)o).image;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index image on a nil value"); }
    }

    // RVA: 0x21B8ED8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_image(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Selectable)o).image = (Image)ToLua.CheckObject<Image>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index image on a nil value"); }
    }

    // RVA: 0x21B7EF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_animator(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Animator ret = ((Selectable)o).animator;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index animator on a nil value"); }
    }

}
