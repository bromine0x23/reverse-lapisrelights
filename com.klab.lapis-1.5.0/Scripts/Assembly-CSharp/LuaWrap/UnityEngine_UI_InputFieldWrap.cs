using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UnityEngine_UI_InputFieldWrap
{
    // RVA: 0x1D1BF34
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(InputField), typeof(Selectable), null);
        L.RegFunction("SetTextWithoutNotify", SetTextWithoutNotify);
        L.RegFunction("MoveTextEnd", MoveTextEnd);
        L.RegFunction("MoveTextStart", MoveTextStart);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("OnPointerDown", OnPointerDown);
        L.RegFunction("ProcessEvent", ProcessEvent);
        L.RegFunction("OnUpdateSelected", OnUpdateSelected);
        L.RegFunction("ForceLabelUpdate", ForceLabelUpdate);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("LayoutComplete", LayoutComplete);
        L.RegFunction("GraphicUpdateComplete", GraphicUpdateComplete);
        L.RegFunction("ActivateInputField", ActivateInputField);
        L.RegFunction("OnSelect", OnSelect);
        L.RegFunction("OnPointerClick", OnPointerClick);
        L.RegFunction("DeactivateInputField", DeactivateInputField);
        L.RegFunction("OnDeselect", OnDeselect);
        L.RegFunction("OnSubmit", OnSubmit);
        L.RegFunction("CalculateLayoutInputHorizontal", CalculateLayoutInputHorizontal);
        L.RegFunction("CalculateLayoutInputVertical", CalculateLayoutInputVertical);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("shouldHideMobileInput", get_shouldHideMobileInput, set_shouldHideMobileInput);
        L.RegVar("shouldActivateOnSelect", get_shouldActivateOnSelect, set_shouldActivateOnSelect);
        L.RegVar("text", get_text, set_text);
        L.RegVar("isFocused", get_isFocused, null);
        L.RegVar("caretBlinkRate", get_caretBlinkRate, set_caretBlinkRate);
        L.RegVar("caretWidth", get_caretWidth, set_caretWidth);
        L.RegVar("textComponent", get_textComponent, set_textComponent);
        L.RegVar("placeholder", get_placeholder, set_placeholder);
        L.RegVar("caretColor", get_caretColor, set_caretColor);
        L.RegVar("customCaretColor", get_customCaretColor, set_customCaretColor);
        L.RegVar("selectionColor", get_selectionColor, set_selectionColor);
        L.RegVar("onEndEdit", get_onEndEdit, set_onEndEdit);
        L.RegVar("onValueChanged", get_onValueChanged, set_onValueChanged);
        L.RegVar("onValidateInput", get_onValidateInput, set_onValidateInput);
        L.RegVar("characterLimit", get_characterLimit, set_characterLimit);
        L.RegVar("contentType", get_contentType, set_contentType);
        L.RegVar("lineType", get_lineType, set_lineType);
        L.RegVar("inputType", get_inputType, set_inputType);
        L.RegVar("touchScreenKeyboard", get_touchScreenKeyboard, null);
        L.RegVar("keyboardType", get_keyboardType, set_keyboardType);
        L.RegVar("characterValidation", get_characterValidation, set_characterValidation);
        L.RegVar("readOnly", get_readOnly, set_readOnly);
        L.RegVar("multiLine", get_multiLine, null);
        L.RegVar("asteriskChar", get_asteriskChar, set_asteriskChar);
        L.RegVar("wasCanceled", get_wasCanceled, null);
        L.RegVar("caretPosition", get_caretPosition, set_caretPosition);
        L.RegVar("selectionAnchorPosition", get_selectionAnchorPosition, set_selectionAnchorPosition);
        L.RegVar("selectionFocusPosition", get_selectionFocusPosition, set_selectionFocusPosition);
        L.RegVar("minWidth", get_minWidth, null);
        L.RegVar("preferredWidth", get_preferredWidth, null);
        L.RegVar("flexibleWidth", get_flexibleWidth, null);
        L.RegVar("minHeight", get_minHeight, null);
        L.RegVar("preferredHeight", get_preferredHeight, null);
        L.RegVar("flexibleHeight", get_flexibleHeight, null);
        L.RegVar("layoutPriority", get_layoutPriority, null);
        L.RegFunction("OnValidateInput", UnityEngine_UI_InputField_OnValidateInput);
        L.EndClass();
    }

    // RVA: 0x1D1243C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTextWithoutNotify(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.SetTextWithoutNotify(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D125F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MoveTextEnd(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.MoveTextEnd(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D127C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MoveTextStart(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.MoveTextStart(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D12998
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.OnBeginDrag((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D12BC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.OnDrag((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D12DF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.OnEndDrag((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D13028
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.OnPointerDown((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D13258
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ProcessEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.ProcessEvent((Event)ToLua.CheckObject(L, 2, typeof(Event)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D13474
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnUpdateSelected(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.OnUpdateSelected((BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D136A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForceLabelUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.ForceLabelUpdate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D1382C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.Rebuild((CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D13A84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LayoutComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.LayoutComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D13C3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GraphicUpdateComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.GraphicUpdateComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D13DF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ActivateInputField(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.ActivateInputField();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D13F7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnSelect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.OnSelect((BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D141AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerClick(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.OnPointerClick((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D143DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeactivateInputField(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.DeactivateInputField();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D14564
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDeselect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.OnDeselect((BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D14794
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnSubmit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.OnSubmit((BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D149C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.CalculateLayoutInputHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D14B7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            InputField target = (InputField)ToLua.CheckObject<InputField>(L, 1);
            target.CalculateLayoutInputVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D14D34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D14F78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shouldHideMobileInput(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((InputField)obj).shouldHideMobileInput);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shouldHideMobileInput on a nil value"); }
    }

    // RVA: 0x1D1514C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shouldActivateOnSelect(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((InputField)obj).shouldActivateOnSelect);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shouldActivateOnSelect on a nil value"); }
    }

    // RVA: 0x1D15354
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_text(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((InputField)obj).text);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index text on a nil value"); }
    }

    // RVA: 0x1D15518
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isFocused(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((InputField)obj).isFocused);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isFocused on a nil value"); }
    }

    // RVA: 0x1D156E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_caretBlinkRate(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((InputField)obj).caretBlinkRate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index caretBlinkRate on a nil value"); }
    }

    // RVA: 0x1D158B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_caretWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((InputField)obj).caretWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index caretWidth on a nil value"); }
    }

    // RVA: 0x1D15A74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_textComponent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).textComponent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index textComponent on a nil value"); }
    }

    // RVA: 0x1D15C14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_placeholder(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).placeholder);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index placeholder on a nil value"); }
    }

    // RVA: 0x1D15DB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_caretColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).caretColor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index caretColor on a nil value"); }
    }

    // RVA: 0x1D15F60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_customCaretColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((InputField)obj).customCaretColor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index customCaretColor on a nil value"); }
    }

    // RVA: 0x1D16128
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selectionColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).selectionColor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index selectionColor on a nil value"); }
    }

    // RVA: 0x1D162D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onEndEdit(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InputField)obj).onEndEdit);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onEndEdit on a nil value"); }
    }

    // RVA: 0x1D16474
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onValueChanged(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InputField)obj).onValueChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x1D16614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onValidateInput(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).onValidateInput);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onValidateInput on a nil value"); }
    }

    // RVA: 0x1D167B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_characterLimit(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((InputField)obj).characterLimit);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index characterLimit on a nil value"); }
    }

    // RVA: 0x1D16978
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_contentType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).contentType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index contentType on a nil value"); }
    }

    // RVA: 0x1D16B34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lineType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).lineType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lineType on a nil value"); }
    }

    // RVA: 0x1D16CF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inputType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).inputType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index inputType on a nil value"); }
    }

    // RVA: 0x1D16EAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_touchScreenKeyboard(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InputField)obj).touchScreenKeyboard);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index touchScreenKeyboard on a nil value"); }
    }

    // RVA: 0x1D1704C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_keyboardType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).keyboardType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index keyboardType on a nil value"); }
    }

    // RVA: 0x1D17208
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_characterValidation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((InputField)obj).characterValidation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index characterValidation on a nil value"); }
    }

    // RVA: 0x1D173C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_readOnly(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((InputField)obj).readOnly);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index readOnly on a nil value"); }
    }

    // RVA: 0x1D1758C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_multiLine(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((InputField)obj).multiLine);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index multiLine on a nil value"); }
    }

    // RVA: 0x1D17760
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_asteriskChar(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((InputField)obj).asteriskChar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index asteriskChar on a nil value"); }
    }

    // RVA: 0x1D17924
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wasCanceled(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((InputField)obj).wasCanceled);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index wasCanceled on a nil value"); }
    }

    // RVA: 0x1D17AEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_caretPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((InputField)obj).caretPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index caretPosition on a nil value"); }
    }

    // RVA: 0x1D17CC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selectionAnchorPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((InputField)obj).selectionAnchorPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index selectionAnchorPosition on a nil value"); }
    }

    // RVA: 0x1D17E94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selectionFocusPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((InputField)obj).selectionFocusPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index selectionFocusPosition on a nil value"); }
    }

    // RVA: 0x1D18068
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((InputField)obj).minWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minWidth on a nil value"); }
    }

    // RVA: 0x1D1827C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((InputField)obj).preferredWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index preferredWidth on a nil value"); }
    }

    // RVA: 0x1D18490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((InputField)obj).flexibleWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index flexibleWidth on a nil value"); }
    }

    // RVA: 0x1D186A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((InputField)obj).minHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minHeight on a nil value"); }
    }

    // RVA: 0x1D188B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((InputField)obj).preferredHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index preferredHeight on a nil value"); }
    }

    // RVA: 0x1D18ACC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((InputField)obj).flexibleHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index flexibleHeight on a nil value"); }
    }

    // RVA: 0x1D18CE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layoutPriority(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((InputField)obj).layoutPriority);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layoutPriority on a nil value"); }
    }

    // RVA: 0x1D18EE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shouldHideMobileInput(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).shouldHideMobileInput = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shouldHideMobileInput on a nil value"); }
    }

    // RVA: 0x1D190BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shouldActivateOnSelect(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).shouldActivateOnSelect = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shouldActivateOnSelect on a nil value"); }
    }

    // RVA: 0x1D192C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_text(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).text = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index text on a nil value"); }
    }

    // RVA: 0x1D19478
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_caretBlinkRate(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).caretBlinkRate = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index caretBlinkRate on a nil value"); }
    }

    // RVA: 0x1D1964C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_caretWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).caretWidth = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index caretWidth on a nil value"); }
    }

    // RVA: 0x1D19820
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_textComponent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).textComponent = (Text)ToLua.CheckObject<Text>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index textComponent on a nil value"); }
    }

    // RVA: 0x1D19A1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_placeholder(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).placeholder = (Graphic)ToLua.CheckObject<Graphic>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index placeholder on a nil value"); }
    }

    // RVA: 0x1D19C18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_caretColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).caretColor = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index caretColor on a nil value"); }
    }

    // RVA: 0x1D19DC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_customCaretColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).customCaretColor = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index customCaretColor on a nil value"); }
    }

    // RVA: 0x1D19F98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_selectionColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).selectionColor = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index selectionColor on a nil value"); }
    }

    // RVA: 0x1D1A144
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onEndEdit(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).onEndEdit = (InputField.SubmitEvent)ToLua.CheckObject<InputField.SubmitEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onEndEdit on a nil value"); }
    }

    // RVA: 0x1D1A340
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onValueChanged(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).onValueChanged = (InputField.OnChangeEvent)ToLua.CheckObject<InputField.OnChangeEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x1D1A53C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onValidateInput(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).onValidateInput = (InputField.OnValidateInput)ToLua.CheckDelegate<InputField.OnValidateInput>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onValidateInput on a nil value"); }
    }

    // RVA: 0x1D1A71C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_characterLimit(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).characterLimit = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index characterLimit on a nil value"); }
    }

    // RVA: 0x1D1A8F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_contentType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).contentType = (InputField.ContentType)ToLua.CheckObject(L, 2, typeof(InputField.ContentType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index contentType on a nil value"); }
    }

    // RVA: 0x1D1AB14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lineType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).lineType = (InputField.LineType)ToLua.CheckObject(L, 2, typeof(InputField.LineType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lineType on a nil value"); }
    }

    // RVA: 0x1D1AD38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_inputType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).inputType = (InputField.InputType)ToLua.CheckObject(L, 2, typeof(InputField.InputType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index inputType on a nil value"); }
    }

    // RVA: 0x1D1AF5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_keyboardType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).keyboardType = (TouchScreenKeyboardType)ToLua.CheckObject(L, 2, typeof(TouchScreenKeyboardType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index keyboardType on a nil value"); }
    }

    // RVA: 0x1D1B180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_characterValidation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).characterValidation = (InputField.CharacterValidation)ToLua.CheckObject(L, 2, typeof(InputField.CharacterValidation));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index characterValidation on a nil value"); }
    }

    // RVA: 0x1D1B3A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_readOnly(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).readOnly = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index readOnly on a nil value"); }
    }

    // RVA: 0x1D1B570
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_asteriskChar(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).asteriskChar = (char)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index asteriskChar on a nil value"); }
    }

    // RVA: 0x1D1B750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_caretPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).caretPosition = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index caretPosition on a nil value"); }
    }

    // RVA: 0x1D1B924
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_selectionAnchorPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).selectionAnchorPosition = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index selectionAnchorPosition on a nil value"); }
    }

    // RVA: 0x1D1BAF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_selectionFocusPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((InputField)obj).selectionFocusPosition = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index selectionFocusPosition on a nil value"); }
    }

    // RVA: 0x1D1BCCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_UI_InputField_OnValidateInput(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<InputField.OnValidateInput>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<InputField.OnValidateInput>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D1D2AC
    public UnityEngine_UI_InputFieldWrap() { }
}
