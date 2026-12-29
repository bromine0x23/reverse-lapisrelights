using System;
using Jigbox.Components;
using Jigbox.Delegatable;
using Jigbox.TextView;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class Jigbox_Components_TextViewWrap
{
    // RVA: 0x1EDEBE8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TextView), typeof(MaskableGraphic), null);
        L.RegFunction("AddOverflowEvent", AddOverflowEvent);
        L.RegFunction("AddTextParseErrorEvent", AddTextParseErrorEvent);
        L.RegFunction("SetInitializer", SetInitializer);
        L.RegFunction("SetDefaultFont", SetDefaultFont);
        L.RegFunction("SetVerticesDirty", SetVerticesDirty);
        L.RegFunction("SetClipRect", SetClipRect);
        L.RegFunction("Cull", Cull);
        L.RegFunction("RequireProcess", RequireProcess);
        L.RegFunction("BeginUpdateProperties", BeginUpdateProperties);
        L.RegFunction("EndUpdateProperties", EndUpdateProperties);
        L.RegFunction("GetPreferredWidth", GetPreferredWidth);
        L.RegFunction("GetPreferredHeight", GetPreferredHeight);
        L.RegFunction("ParseText", ParseText);
        L.RegFunction("RequestFontAndCreateGlyph", RequestFontAndCreateGlyph);
        L.RegFunction("CalculateLayout", CalculateLayout);
        L.RegFunction("CreateGlyphs", CreateGlyphs);
        L.RegFunction("Repopulate", Repopulate);
        L.RegFunction("UpdateLayoutedGlyph", UpdateLayoutedGlyph);
        L.RegFunction("UpdateText", UpdateText);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegConstant("UnlimitedVisibleLength", TextView.UnlimitedVisibleLength);
        L.RegConstant("DefaultGlyphScaleX", TextView.DefaultGlyphScaleX);
        L.RegVar("GlyphScaleX", get_GlyphScaleX, null);
        L.RegVar("AlreadyCalculatedLayout", get_AlreadyCalculatedLayout, null);
        L.RegVar("WillUpdateVertices", get_WillUpdateVertices, set_WillUpdateVertices);
        L.RegVar("ExtensibilityProvider", get_ExtensibilityProvider, set_ExtensibilityProvider);
        L.RegVar("InlineImageProvider", get_InlineImageProvider, set_InlineImageProvider);
        L.RegVar("Font", get_Font, set_Font);
        L.RegVar("FontSize", get_FontSize, set_FontSize);
        L.RegVar("Alignment", get_Alignment, set_Alignment);
        L.RegVar("VerticalAlignment", get_VerticalAlignment, set_VerticalAlignment);
        L.RegVar("Justify", get_Justify, set_Justify);
        L.RegVar("Text", get_Text, set_Text);
        L.RegVar("CharacterSpacing", get_CharacterSpacing, set_CharacterSpacing);
        L.RegVar("SpacingUnit", get_SpacingUnit, set_SpacingUnit);
        L.RegVar("TrimLineTailSpacing", get_TrimLineTailSpacing, set_TrimLineTailSpacing);
        L.RegVar("IsLineHeightFixed", get_IsLineHeightFixed, set_IsLineHeightFixed);
        L.RegVar("LineHeight", get_LineHeight, set_LineHeight);
        L.RegVar("VisibleLength", get_VisibleLength, set_VisibleLength);
        L.RegVar("HorizontalOverflow", get_HorizontalOverflow, set_HorizontalOverflow);
        L.RegVar("VerticalOverflow", get_VerticalOverflow, set_VerticalOverflow);
        L.RegVar("TreatNewLineAsLineBreak", get_TreatNewLineAsLineBreak, set_TreatNewLineAsLineBreak);
        L.RegVar("LineBreakRule", get_LineBreakRule, set_LineBreakRule);
        L.RegVar("UseBurasage", get_UseBurasage, set_UseBurasage);
        L.RegVar("LineGap", get_LineGap, null);
        L.RegVar("IsBold", get_IsBold, set_IsBold);
        L.RegVar("IsItalic", get_IsItalic, set_IsItalic);
        L.RegVar("DefaultFontStyle", get_DefaultFontStyle, null);
        L.RegVar("EllipsisEnabled", get_EllipsisEnabled, set_EllipsisEnabled);
        L.RegVar("SqueezeEnabled", get_SqueezeEnabled, set_SqueezeEnabled);
        L.RegVar("ShrinkEnabled", get_ShrinkEnabled, set_ShrinkEnabled);
        L.RegVar("LanguageType", get_LanguageType, set_LanguageType);
        L.RegVar("MaxIndex", get_MaxIndex, null);
        L.RegVar("VisibleMinIndex", get_VisibleMinIndex, null);
        L.RegVar("VisibleMaxIndex", get_VisibleMaxIndex, null);
        L.RegVar("VisibleLineStart", get_VisibleLineStart, set_VisibleLineStart);
        L.RegVar("OnOverflowTextLines", get_OnOverflowTextLines, null);
        L.RegVar("OnTextParseError", get_OnTextParseError, null);
        L.RegVar("mainTexture", get_mainTexture, null);
        L.EndClass();
    }

    // RVA: 0x1ED4930
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddOverflowEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.AddOverflowEvent((EventDelegate<TextViewOverflow>.Callback)ToLua.CheckDelegate<EventDelegate<TextViewOverflow>.Callback>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED4B10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddTextParseErrorEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.AddTextParseErrorEvent((EventDelegate<string>.Callback)ToLua.CheckDelegate<EventDelegate<string>.Callback>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED4CF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInitializer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextView.SetInitializer((Action<TextView>)ToLua.CheckDelegate<Action<TextView>>(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED4EC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDefaultFont(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextView.SetDefaultFont((Font)ToLua.CheckObject(L, 1, typeof(Font)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED50CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVerticesDirty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.SetVerticesDirty();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED5284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetClipRect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.SetClipRect(StackTraits<Rect>.Check(L, 2), LuaDLL.luaL_checkboolean(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED5518
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Cull(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.Cull(StackTraits<Rect>.Check(L, 2), LuaDLL.luaL_checkboolean(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED57AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RequireProcess(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
                obj.RequireProcess((WorkflowProcess)ToLua.CheckObject(L, 2, typeof(WorkflowProcess)));
                return 0;
            }
            if (count == 3)
            {
                var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
                obj.RequireProcess((WorkflowProcess)ToLua.CheckObject(L, 2, typeof(WorkflowProcess)), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jigbox.Components.TextView.RequireProcess");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED5C08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BeginUpdateProperties(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.BeginUpdateProperties();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED5D90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EndUpdateProperties(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.EndUpdateProperties();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED5F18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPreferredWidth(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
                LuaDLL.lua_pushnumber(L, obj.GetPreferredWidth());
                return 1;
            }
            if (count == 2)
            {
                var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
                LuaDLL.lua_pushnumber(L, obj.GetPreferredWidth((PreferredWidthType)ToLua.CheckObject(L, 2, typeof(PreferredWidthType))));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jigbox.Components.TextView.GetPreferredWidth");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED62A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPreferredHeight(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
                LuaDLL.lua_pushnumber(L, obj.GetPreferredHeight());
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<bool>(L, 2))
            {
                var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
                LuaDLL.lua_pushnumber(L, obj.GetPreferredHeight(LuaDLL.lua_toboolean(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<PreferredHeightType>(L, 2))
            {
                var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
                LuaDLL.lua_pushnumber(L, obj.GetPreferredHeight((PreferredHeightType)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jigbox.Components.TextView.GetPreferredHeight");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED6764
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ParseText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.ParseText();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED68EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RequestFontAndCreateGlyph(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            LuaDLL.lua_pushboolean(L, obj.RequestFontAndCreateGlyph());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED6AB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayout(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
                obj.CalculateLayout();
                return 0;
            }
            if (count == 2)
            {
                var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
                obj.CalculateLayout(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jigbox.Components.TextView.CalculateLayout");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED6D80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreateGlyphs(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            LuaDLL.lua_pushboolean(L, obj.CreateGlyphs());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED6F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Repopulate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.Repopulate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED70CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateLayoutedGlyph(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.UpdateLayoutedGlyph();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED7254
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (TextView)ToLua.CheckObject<TextView>(L, 1);
            obj.UpdateText();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED73DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ED7620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GlyphScaleX(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TextView)o).GlyphScaleX);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index GlyphScaleX on a nil value"); }
    }

    // RVA: 0x1ED7800
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AlreadyCalculatedLayout(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).AlreadyCalculatedLayout);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AlreadyCalculatedLayout on a nil value"); }
    }

    // RVA: 0x1ED79D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_WillUpdateVertices(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).WillUpdateVertices);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index WillUpdateVertices on a nil value"); }
    }

    // RVA: 0x1ED7B9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ExtensibilityProvider(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).ExtensibilityProvider);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExtensibilityProvider on a nil value"); }
    }

    // RVA: 0x1ED7D3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_InlineImageProvider(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).InlineImageProvider);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index InlineImageProvider on a nil value"); }
    }

    // RVA: 0x1ED7EDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Font(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((TextView)o).Font);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Font on a nil value"); }
    }

    // RVA: 0x1ED8084
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FontSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TextView)o).FontSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index FontSize on a nil value"); }
    }

    // RVA: 0x1ED8258
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Alignment(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).Alignment);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Alignment on a nil value"); }
    }

    // RVA: 0x1ED8414
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VerticalAlignment(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).VerticalAlignment);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VerticalAlignment on a nil value"); }
    }

    // RVA: 0x1ED85D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Justify(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).Justify);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Justify on a nil value"); }
    }

    // RVA: 0x1ED878C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((TextView)o).Text);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Text on a nil value"); }
    }

    // RVA: 0x1ED8950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CharacterSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TextView)o).CharacterSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CharacterSpacing on a nil value"); }
    }

    // RVA: 0x1ED8B20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SpacingUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).SpacingUnit);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SpacingUnit on a nil value"); }
    }

    // RVA: 0x1ED8CDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TrimLineTailSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).TrimLineTailSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TrimLineTailSpacing on a nil value"); }
    }

    // RVA: 0x1ED8EA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsLineHeightFixed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).IsLineHeightFixed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsLineHeightFixed on a nil value"); }
    }

    // RVA: 0x1ED906C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LineHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TextView)o).LineHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LineHeight on a nil value"); }
    }

    // RVA: 0x1ED923C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VisibleLength(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TextView)o).VisibleLength);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VisibleLength on a nil value"); }
    }

    // RVA: 0x1ED9400
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_HorizontalOverflow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).HorizontalOverflow);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index HorizontalOverflow on a nil value"); }
    }

    // RVA: 0x1ED95BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VerticalOverflow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).VerticalOverflow);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VerticalOverflow on a nil value"); }
    }

    // RVA: 0x1ED9778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TreatNewLineAsLineBreak(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).TreatNewLineAsLineBreak);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TreatNewLineAsLineBreak on a nil value"); }
    }

    // RVA: 0x1ED9940
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LineBreakRule(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).LineBreakRule);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LineBreakRule on a nil value"); }
    }

    // RVA: 0x1ED9AFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UseBurasage(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).UseBurasage);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index UseBurasage on a nil value"); }
    }

    // RVA: 0x1ED9CC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LineGap(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TextView)o).LineGap);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LineGap on a nil value"); }
    }

    // RVA: 0x1ED9EA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsBold(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).IsBold);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsBold on a nil value"); }
    }

    // RVA: 0x1EDA06C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsItalic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).IsItalic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsItalic on a nil value"); }
    }

    // RVA: 0x1EDA234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DefaultFontStyle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).DefaultFontStyle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DefaultFontStyle on a nil value"); }
    }

    // RVA: 0x1EDA400
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EllipsisEnabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).EllipsisEnabled);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EllipsisEnabled on a nil value"); }
    }

    // RVA: 0x1EDA5D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SqueezeEnabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).SqueezeEnabled);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SqueezeEnabled on a nil value"); }
    }

    // RVA: 0x1EDA7A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ShrinkEnabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextView)o).ShrinkEnabled);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShrinkEnabled on a nil value"); }
    }

    // RVA: 0x1EDA97C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LanguageType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).LanguageType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LanguageType on a nil value"); }
    }

    // RVA: 0x1EDAB38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaxIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TextView)o).MaxIndex);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MaxIndex on a nil value"); }
    }

    // RVA: 0x1EDAD0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VisibleMinIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TextView)o).VisibleMinIndex);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VisibleMinIndex on a nil value"); }
    }

    // RVA: 0x1EDAEE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VisibleMaxIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TextView)o).VisibleMaxIndex);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VisibleMaxIndex on a nil value"); }
    }

    // RVA: 0x1EDB0B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VisibleLineStart(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TextView)o).VisibleLineStart);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VisibleLineStart on a nil value"); }
    }

    // RVA: 0x1EDB278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnOverflowTextLines(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((TextView)o).OnOverflowTextLines);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnOverflowTextLines on a nil value"); }
    }

    // RVA: 0x1EDB418
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnTextParseError(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((TextView)o).OnTextParseError);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnTextParseError on a nil value"); }
    }

    // RVA: 0x1EDB5B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mainTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextView)o).mainTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mainTexture on a nil value"); }
    }

    // RVA: 0x1EDB79C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_WillUpdateVertices(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).WillUpdateVertices = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index WillUpdateVertices on a nil value"); }
    }

    // RVA: 0x1EDB968
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ExtensibilityProvider(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).ExtensibilityProvider = (ExtensibilityProvider)ToLua.CheckObject<ExtensibilityProvider>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExtensibilityProvider on a nil value"); }
    }

    // RVA: 0x1EDBB64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_InlineImageProvider(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).InlineImageProvider = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index InlineImageProvider on a nil value"); }
    }

    // RVA: 0x1EDBD60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Font(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).Font = (Font)ToLua.CheckObject(L, 2, typeof(Font));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Font on a nil value"); }
    }

    // RVA: 0x1EDBF7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_FontSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).FontSize = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index FontSize on a nil value"); }
    }

    // RVA: 0x1EDC150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Alignment(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).Alignment = (TextAlign)ToLua.CheckObject(L, 2, typeof(TextAlign));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Alignment on a nil value"); }
    }

    // RVA: 0x1EDC374
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_VerticalAlignment(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).VerticalAlignment = (TextVerticalAlign)ToLua.CheckObject(L, 2, typeof(TextVerticalAlign));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VerticalAlignment on a nil value"); }
    }

    // RVA: 0x1EDC598
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Justify(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).Justify = (TextJustify)ToLua.CheckObject(L, 2, typeof(TextJustify));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Justify on a nil value"); }
    }

    // RVA: 0x1EDC7BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).Text = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Text on a nil value"); }
    }

    // RVA: 0x1EDC970
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CharacterSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).CharacterSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CharacterSpacing on a nil value"); }
    }

    // RVA: 0x1EDCB44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SpacingUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).SpacingUnit = (SpacingUnit)ToLua.CheckObject(L, 2, typeof(SpacingUnit));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SpacingUnit on a nil value"); }
    }

    // RVA: 0x1EDCD68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_TrimLineTailSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).TrimLineTailSpacing = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TrimLineTailSpacing on a nil value"); }
    }

    // RVA: 0x1EDCF3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsLineHeightFixed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).IsLineHeightFixed = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsLineHeightFixed on a nil value"); }
    }

    // RVA: 0x1EDD110
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LineHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).LineHeight = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LineHeight on a nil value"); }
    }

    // RVA: 0x1EDD2E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_VisibleLength(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).VisibleLength = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VisibleLength on a nil value"); }
    }

    // RVA: 0x1EDD4B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_HorizontalOverflow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).HorizontalOverflow = (HorizontalWrapMode)ToLua.CheckObject(L, 2, typeof(HorizontalWrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index HorizontalOverflow on a nil value"); }
    }

    // RVA: 0x1EDD6DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_VerticalOverflow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).VerticalOverflow = (VerticalWrapMode)ToLua.CheckObject(L, 2, typeof(VerticalWrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VerticalOverflow on a nil value"); }
    }

    // RVA: 0x1EDD900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_TreatNewLineAsLineBreak(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).TreatNewLineAsLineBreak = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TreatNewLineAsLineBreak on a nil value"); }
    }

    // RVA: 0x1EDDAD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LineBreakRule(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).LineBreakRule = (TextLineBreakRule)ToLua.CheckObject(L, 2, typeof(TextLineBreakRule));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LineBreakRule on a nil value"); }
    }

    // RVA: 0x1EDDCF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_UseBurasage(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).UseBurasage = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index UseBurasage on a nil value"); }
    }

    // RVA: 0x1EDDECC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsBold(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).IsBold = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsBold on a nil value"); }
    }

    // RVA: 0x1EDE0A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsItalic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).IsItalic = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsItalic on a nil value"); }
    }

    // RVA: 0x1EDE274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EllipsisEnabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).EllipsisEnabled = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EllipsisEnabled on a nil value"); }
    }

    // RVA: 0x1EDE448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SqueezeEnabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).SqueezeEnabled = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SqueezeEnabled on a nil value"); }
    }

    // RVA: 0x1EDE61C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ShrinkEnabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).ShrinkEnabled = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShrinkEnabled on a nil value"); }
    }

    // RVA: 0x1EDE7F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LanguageType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).LanguageType = (TextLanguageType)ToLua.CheckObject(L, 2, typeof(TextLanguageType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LanguageType on a nil value"); }
    }

    // RVA: 0x1EDEA14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_VisibleLineStart(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TextView)o).VisibleLineStart = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VisibleLineStart on a nil value"); }
    }

    // RVA: 0x1EDFFCC
    public Jigbox_Components_TextViewWrap() { }
}
