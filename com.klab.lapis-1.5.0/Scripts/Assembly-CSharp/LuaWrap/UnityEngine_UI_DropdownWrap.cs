// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1CFF2BC
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnityEngine_UI_DropdownWrap
{
    // RVA: 0x1CFEB88
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Dropdown), typeof(Selectable), null);
        L.RegFunction("SetValueWithoutNotify", SetValueWithoutNotify);
        L.RegFunction("RefreshShownValue", RefreshShownValue);
        L.RegFunction("AddOptions", AddOptions);
        L.RegFunction("ClearOptions", ClearOptions);
        L.RegFunction("OnPointerClick", OnPointerClick);
        L.RegFunction("OnSubmit", OnSubmit);
        L.RegFunction("OnCancel", OnCancel);
        L.RegFunction("Show", Show);
        L.RegFunction("Hide", Hide);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("template", get_template, set_template);
        L.RegVar("captionText", get_captionText, set_captionText);
        L.RegVar("captionImage", get_captionImage, set_captionImage);
        L.RegVar("itemText", get_itemText, set_itemText);
        L.RegVar("itemImage", get_itemImage, set_itemImage);
        L.RegVar("options", get_options, set_options);
        L.RegVar("onValueChanged", get_onValueChanged, set_onValueChanged);
        L.RegVar("alphaFadeSpeed", get_alphaFadeSpeed, set_alphaFadeSpeed);
        L.RegVar("value", get_value, set_value);
        L.EndClass();
    }

    // RVA: 0x1CFB4D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetValueWithoutNotify(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.SetValueWithoutNotify(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFB6AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RefreshShownValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
            obj.RefreshShownValue();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFB834
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddOptions(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                if (TypeChecker.CheckTypes<List<Dropdown.OptionData>>(L, 2))
                {
                    Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
                    List<Dropdown.OptionData> arg0 = (List<Dropdown.OptionData>)ToLua.ToObject(L, 2);
                    obj.AddOptions(arg0);
                    return 0;
                }
                else if (TypeChecker.CheckTypes<List<string>>(L, 2))
                {
                    Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
                    List<string> arg0 = (List<string>)ToLua.ToObject(L, 2);
                    obj.AddOptions(arg0);
                    return 0;
                }
                else if (TypeChecker.CheckTypes<List<Sprite>>(L, 2))
                {
                    Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
                    List<Sprite> arg0 = (List<Sprite>)ToLua.ToObject(L, 2);
                    obj.AddOptions(arg0);
                    return 0;
                }
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.UI.Dropdown.AddOptions");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFBD3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearOptions(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
            obj.ClearOptions();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFC554
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Show(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
            obj.Show();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFC6DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Hide(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
            obj.Hide();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFC864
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

    // RVA: 0x1CFBEC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerClick(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerClick(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFC0F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnSubmit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnSubmit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFC324
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnCancel(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dropdown obj = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnCancel(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CFCAA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_template(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RectTransform ret = ((Dropdown)o).template;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index template on a nil value"); }
    }

    // RVA: 0x1CFD9BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_template(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown)o).template = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index template on a nil value"); }
    }

    // RVA: 0x1CFCC50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_captionText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Text ret = ((Dropdown)o).captionText;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index captionText on a nil value"); }
    }

    // RVA: 0x1CFDBD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_captionText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown)o).captionText = (Text)ToLua.CheckObject<Text>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index captionText on a nil value"); }
    }

    // RVA: 0x1CFCDF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_captionImage(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Image ret = ((Dropdown)o).captionImage;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index captionImage on a nil value"); }
    }

    // RVA: 0x1CFDDD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_captionImage(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown)o).captionImage = (Image)ToLua.CheckObject<Image>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index captionImage on a nil value"); }
    }

    // RVA: 0x1CFCF90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_itemText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Text ret = ((Dropdown)o).itemText;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index itemText on a nil value"); }
    }

    // RVA: 0x1CFDFD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_itemText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown)o).itemText = (Text)ToLua.CheckObject<Text>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index itemText on a nil value"); }
    }

    // RVA: 0x1CFD130
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_itemImage(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Image ret = ((Dropdown)o).itemImage;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index itemImage on a nil value"); }
    }

    // RVA: 0x1CFE1CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_itemImage(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown)o).itemImage = (Image)ToLua.CheckObject<Image>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index itemImage on a nil value"); }
    }

    // RVA: 0x1CFD2D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_options(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            List<Dropdown.OptionData> ret = ((Dropdown)o).options;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index options on a nil value"); }
    }

    // RVA: 0x1CFE3C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_options(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown)o).options = (List<Dropdown.OptionData>)ToLua.CheckObject(L, 2, typeof(List<Dropdown.OptionData>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index options on a nil value"); }
    }

    // RVA: 0x1CFD488
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Dropdown.DropdownEvent ret = ((Dropdown)o).onValueChanged;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x1CFE600
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown)o).onValueChanged = (Dropdown.DropdownEvent)ToLua.CheckObject<Dropdown.DropdownEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x1CFD628
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_alphaFadeSpeed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Dropdown)o).alphaFadeSpeed;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alphaFadeSpeed on a nil value"); }
    }

    // RVA: 0x1CFE7E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_alphaFadeSpeed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown)o).alphaFadeSpeed = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alphaFadeSpeed on a nil value"); }
    }

    // RVA: 0x1CFD7F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_value(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Dropdown)o).value;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index value on a nil value"); }
    }

    // RVA: 0x1CFE9B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_value(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dropdown)o).value = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index value on a nil value"); }
    }

}
