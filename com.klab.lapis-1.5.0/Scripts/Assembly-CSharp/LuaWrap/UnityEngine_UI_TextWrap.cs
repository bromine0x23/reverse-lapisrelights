// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x21C5364
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_TextWrap
{
    // RVA: 0x21C48A4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Text), typeof(MaskableGraphic), null);
        L.RegFunction("FontTextureChanged", FontTextureChanged);
        L.RegFunction("GetGenerationSettings", GetGenerationSettings);
        L.RegFunction("GetTextAnchorPivot", GetTextAnchorPivot);
        L.RegFunction("CalculateLayoutInputHorizontal", CalculateLayoutInputHorizontal);
        L.RegFunction("CalculateLayoutInputVertical", CalculateLayoutInputVertical);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("cachedTextGenerator", get_cachedTextGenerator, null);
        L.RegVar("cachedTextGeneratorForLayout", get_cachedTextGeneratorForLayout, null);
        L.RegVar("mainTexture", get_mainTexture, null);
        L.RegVar("font", get_font, set_font);
        L.RegVar("text", get_text, set_text);
        L.RegVar("supportRichText", get_supportRichText, set_supportRichText);
        L.RegVar("resizeTextForBestFit", get_resizeTextForBestFit, set_resizeTextForBestFit);
        L.RegVar("resizeTextMinSize", get_resizeTextMinSize, set_resizeTextMinSize);
        L.RegVar("resizeTextMaxSize", get_resizeTextMaxSize, set_resizeTextMaxSize);
        L.RegVar("alignment", get_alignment, set_alignment);
        L.RegVar("alignByGeometry", get_alignByGeometry, set_alignByGeometry);
        L.RegVar("fontSize", get_fontSize, set_fontSize);
        L.RegVar("horizontalOverflow", get_horizontalOverflow, set_horizontalOverflow);
        L.RegVar("verticalOverflow", get_verticalOverflow, set_verticalOverflow);
        L.RegVar("lineSpacing", get_lineSpacing, set_lineSpacing);
        L.RegVar("fontStyle", get_fontStyle, set_fontStyle);
        L.RegVar("pixelsPerUnit", get_pixelsPerUnit, null);
        L.RegVar("minWidth", get_minWidth, null);
        L.RegVar("preferredWidth", get_preferredWidth, null);
        L.RegVar("flexibleWidth", get_flexibleWidth, null);
        L.RegVar("minHeight", get_minHeight, null);
        L.RegVar("preferredHeight", get_preferredHeight, null);
        L.RegVar("flexibleHeight", get_flexibleHeight, null);
        L.RegVar("layoutPriority", get_layoutPriority, null);
        L.EndClass();
    }

    // RVA: 0x21BF6B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FontTextureChanged(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Text obj = (Text)ToLua.CheckObject<Text>(L, 1);
            obj.FontTextureChanged();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BFC14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Text obj = (Text)ToLua.CheckObject<Text>(L, 1);
            obj.CalculateLayoutInputHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BFDCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Text obj = (Text)ToLua.CheckObject<Text>(L, 1);
            obj.CalculateLayoutInputVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BF838
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGenerationSettings(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Text obj = (Text)ToLua.CheckObject<Text>(L, 1);
            Vector2 arg0 = ToLua.ToVector2(L, 2);
            TextGenerationSettings ret = obj.GetGenerationSettings(arg0);
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BFA1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTextAnchorPivot(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextAnchor arg0 = (TextAnchor)ToLua.CheckObject(L, 1, typeof(TextAnchor));
            Vector2 ret = Text.GetTextAnchorPivot(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21BFF84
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

    // RVA: 0x21C01C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cachedTextGenerator(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            TextGenerator ret = ((Text)o).cachedTextGenerator;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cachedTextGenerator on a nil value"); }
    }

    // RVA: 0x21C0380
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cachedTextGeneratorForLayout(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            TextGenerator ret = ((Text)o).cachedTextGeneratorForLayout;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cachedTextGeneratorForLayout on a nil value"); }
    }

    // RVA: 0x21C0538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mainTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Texture ret = ((Text)o).mainTexture;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mainTexture on a nil value"); }
    }

    // RVA: 0x21C071C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_font(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Font ret = ((Text)o).font;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index font on a nil value"); }
    }

    // RVA: 0x21C2F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_font(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).font = (Font)ToLua.CheckObject(L, 2, typeof(Font));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index font on a nil value"); }
    }

    // RVA: 0x21C08D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((Text)o).text;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index text on a nil value"); }
    }

    // RVA: 0x21C3160
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).text = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index text on a nil value"); }
    }

    // RVA: 0x21C0ADC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportRichText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Text)o).supportRichText;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index supportRichText on a nil value"); }
    }

    // RVA: 0x21C3348
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_supportRichText(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).supportRichText = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index supportRichText on a nil value"); }
    }

    // RVA: 0x21C0CB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_resizeTextForBestFit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Text)o).resizeTextForBestFit;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index resizeTextForBestFit on a nil value"); }
    }

    // RVA: 0x21C351C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_resizeTextForBestFit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).resizeTextForBestFit = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index resizeTextForBestFit on a nil value"); }
    }

    // RVA: 0x21C0E84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_resizeTextMinSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Text)o).resizeTextMinSize;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index resizeTextMinSize on a nil value"); }
    }

    // RVA: 0x21C36F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_resizeTextMinSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).resizeTextMinSize = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index resizeTextMinSize on a nil value"); }
    }

    // RVA: 0x21C1058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_resizeTextMaxSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Text)o).resizeTextMaxSize;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index resizeTextMaxSize on a nil value"); }
    }

    // RVA: 0x21C38C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_resizeTextMaxSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).resizeTextMaxSize = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index resizeTextMaxSize on a nil value"); }
    }

    // RVA: 0x21C122C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_alignment(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            TextAnchor ret = ((Text)o).alignment;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alignment on a nil value"); }
    }

    // RVA: 0x21C3A98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_alignment(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).alignment = (TextAnchor)ToLua.CheckObject(L, 2, typeof(TextAnchor));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alignment on a nil value"); }
    }

    // RVA: 0x21C13F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_alignByGeometry(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Text)o).alignByGeometry;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alignByGeometry on a nil value"); }
    }

    // RVA: 0x21C3CBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_alignByGeometry(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).alignByGeometry = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alignByGeometry on a nil value"); }
    }

    // RVA: 0x21C15CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Text)o).fontSize;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fontSize on a nil value"); }
    }

    // RVA: 0x21C3E90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).fontSize = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fontSize on a nil value"); }
    }

    // RVA: 0x21C17A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalOverflow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            HorizontalWrapMode ret = ((Text)o).horizontalOverflow;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalOverflow on a nil value"); }
    }

    // RVA: 0x21C4064
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalOverflow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).horizontalOverflow = (HorizontalWrapMode)ToLua.CheckObject(L, 2, typeof(HorizontalWrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalOverflow on a nil value"); }
    }

    // RVA: 0x21C196C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalOverflow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            VerticalWrapMode ret = ((Text)o).verticalOverflow;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalOverflow on a nil value"); }
    }

    // RVA: 0x21C4288
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalOverflow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).verticalOverflow = (VerticalWrapMode)ToLua.CheckObject(L, 2, typeof(VerticalWrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalOverflow on a nil value"); }
    }

    // RVA: 0x21C1B38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lineSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Text)o).lineSpacing;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index lineSpacing on a nil value"); }
    }

    // RVA: 0x21C44AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lineSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).lineSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index lineSpacing on a nil value"); }
    }

    // RVA: 0x21C1D18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontStyle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            FontStyle ret = ((Text)o).fontStyle;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fontStyle on a nil value"); }
    }

    // RVA: 0x21C4680
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontStyle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Text)o).fontStyle = (FontStyle)ToLua.CheckObject(L, 2, typeof(FontStyle));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fontStyle on a nil value"); }
    }

    // RVA: 0x21C1EE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelsPerUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Text)o).pixelsPerUnit;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelsPerUnit on a nil value"); }
    }

    // RVA: 0x21C20C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Text)o).minWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minWidth on a nil value"); }
    }

    // RVA: 0x21C22D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Text)o).preferredWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index preferredWidth on a nil value"); }
    }

    // RVA: 0x21C24EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Text)o).flexibleWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index flexibleWidth on a nil value"); }
    }

    // RVA: 0x21C2700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Text)o).minHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minHeight on a nil value"); }
    }

    // RVA: 0x21C2914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Text)o).preferredHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index preferredHeight on a nil value"); }
    }

    // RVA: 0x21C2B28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Text)o).flexibleHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index flexibleHeight on a nil value"); }
    }

    // RVA: 0x21C2D3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layoutPriority(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Text)o).layoutPriority;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index layoutPriority on a nil value"); }
    }

}
