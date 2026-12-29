using System;
using LuaInterface;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Text;

public class TMPro_TMP_TextWrap
{
    // RVA: 0x1EC6470
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TMP_Text), typeof(MaskableGraphic), null);
        L.RegFunction("ForceMeshUpdate", ForceMeshUpdate);
        L.RegFunction("UpdateGeometry", UpdateGeometry);
        L.RegFunction("UpdateVertexData", UpdateVertexData);
        L.RegFunction("SetVertices", SetVertices);
        L.RegFunction("UpdateMeshPadding", UpdateMeshPadding);
        L.RegFunction("CrossFadeColor", CrossFadeColor);
        L.RegFunction("CrossFadeAlpha", CrossFadeAlpha);
        L.RegFunction("SetText", SetText);
        L.RegFunction("SetCharArray", SetCharArray);
        L.RegFunction("GetPreferredValues", GetPreferredValues);
        L.RegFunction("GetRenderedValues", GetRenderedValues);
        L.RegFunction("GetTextInfo", GetTextInfo);
        L.RegFunction("ComputeMarginSize", ComputeMarginSize);
        L.RegFunction("ClearMesh", ClearMesh);
        L.RegFunction("GetParsedText", GetParsedText);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("text", get_text, set_text);
        L.RegVar("textPreprocessor", get_textPreprocessor, set_textPreprocessor);
        L.RegVar("isRightToLeftText", get_isRightToLeftText, set_isRightToLeftText);
        L.RegVar("font", get_font, set_font);
        L.RegVar("fontSharedMaterial", get_fontSharedMaterial, set_fontSharedMaterial);
        L.RegVar("fontSharedMaterials", get_fontSharedMaterials, set_fontSharedMaterials);
        L.RegVar("fontMaterial", get_fontMaterial, set_fontMaterial);
        L.RegVar("fontMaterials", get_fontMaterials, set_fontMaterials);
        L.RegVar("color", get_color, set_color);
        L.RegVar("alpha", get_alpha, set_alpha);
        L.RegVar("enableVertexGradient", get_enableVertexGradient, set_enableVertexGradient);
        L.RegVar("colorGradient", get_colorGradient, set_colorGradient);
        L.RegVar("colorGradientPreset", get_colorGradientPreset, set_colorGradientPreset);
        L.RegVar("spriteAsset", get_spriteAsset, set_spriteAsset);
        L.RegVar("tintAllSprites", get_tintAllSprites, set_tintAllSprites);
        L.RegVar("styleSheet", get_styleSheet, set_styleSheet);
        L.RegVar("textStyle", get_textStyle, set_textStyle);
        L.RegVar("overrideColorTags", get_overrideColorTags, set_overrideColorTags);
        L.RegVar("faceColor", get_faceColor, set_faceColor);
        L.RegVar("outlineColor", get_outlineColor, set_outlineColor);
        L.RegVar("outlineWidth", get_outlineWidth, set_outlineWidth);
        L.RegVar("fontSize", get_fontSize, set_fontSize);
        L.RegVar("fontWeight", get_fontWeight, set_fontWeight);
        L.RegVar("pixelsPerUnit", get_pixelsPerUnit, null);
        L.RegVar("enableAutoSizing", get_enableAutoSizing, set_enableAutoSizing);
        L.RegVar("fontSizeMin", get_fontSizeMin, set_fontSizeMin);
        L.RegVar("fontSizeMax", get_fontSizeMax, set_fontSizeMax);
        L.RegVar("fontStyle", get_fontStyle, set_fontStyle);
        L.RegVar("isUsingBold", get_isUsingBold, null);
        L.RegVar("horizontalAlignment", get_horizontalAlignment, set_horizontalAlignment);
        L.RegVar("verticalAlignment", get_verticalAlignment, set_verticalAlignment);
        L.RegVar("alignment", get_alignment, set_alignment);
        L.RegVar("characterSpacing", get_characterSpacing, set_characterSpacing);
        L.RegVar("wordSpacing", get_wordSpacing, set_wordSpacing);
        L.RegVar("lineSpacing", get_lineSpacing, set_lineSpacing);
        L.RegVar("lineSpacingAdjustment", get_lineSpacingAdjustment, set_lineSpacingAdjustment);
        L.RegVar("paragraphSpacing", get_paragraphSpacing, set_paragraphSpacing);
        L.RegVar("characterWidthAdjustment", get_characterWidthAdjustment, set_characterWidthAdjustment);
        L.RegVar("enableWordWrapping", get_enableWordWrapping, set_enableWordWrapping);
        L.RegVar("wordWrappingRatios", get_wordWrappingRatios, set_wordWrappingRatios);
        L.RegVar("overflowMode", get_overflowMode, set_overflowMode);
        L.RegVar("isTextOverflowing", get_isTextOverflowing, null);
        L.RegVar("firstOverflowCharacterIndex", get_firstOverflowCharacterIndex, null);
        L.RegVar("linkedTextComponent", get_linkedTextComponent, set_linkedTextComponent);
        L.RegVar("isTextTruncated", get_isTextTruncated, null);
        L.RegVar("enableKerning", get_enableKerning, set_enableKerning);
        L.RegVar("extraPadding", get_extraPadding, set_extraPadding);
        L.RegVar("richText", get_richText, set_richText);
        L.RegVar("parseCtrlCharacters", get_parseCtrlCharacters, set_parseCtrlCharacters);
        L.RegVar("isOverlay", get_isOverlay, set_isOverlay);
        L.RegVar("isOrthographic", get_isOrthographic, set_isOrthographic);
        L.RegVar("enableCulling", get_enableCulling, set_enableCulling);
        L.RegVar("ignoreVisibility", get_ignoreVisibility, set_ignoreVisibility);
        L.RegVar("horizontalMapping", get_horizontalMapping, set_horizontalMapping);
        L.RegVar("verticalMapping", get_verticalMapping, set_verticalMapping);
        L.RegVar("mappingUvLineOffset", get_mappingUvLineOffset, set_mappingUvLineOffset);
        L.RegVar("renderMode", get_renderMode, set_renderMode);
        L.RegVar("geometrySortingOrder", get_geometrySortingOrder, set_geometrySortingOrder);
        L.RegVar("isTextObjectScaleStatic", get_isTextObjectScaleStatic, set_isTextObjectScaleStatic);
        L.RegVar("vertexBufferAutoSizeReduction", get_vertexBufferAutoSizeReduction, set_vertexBufferAutoSizeReduction);
        L.RegVar("firstVisibleCharacter", get_firstVisibleCharacter, set_firstVisibleCharacter);
        L.RegVar("maxVisibleCharacters", get_maxVisibleCharacters, set_maxVisibleCharacters);
        L.RegVar("maxVisibleWords", get_maxVisibleWords, set_maxVisibleWords);
        L.RegVar("maxVisibleLines", get_maxVisibleLines, set_maxVisibleLines);
        L.RegVar("useMaxVisibleDescender", get_useMaxVisibleDescender, set_useMaxVisibleDescender);
        L.RegVar("pageToDisplay", get_pageToDisplay, set_pageToDisplay);
        L.RegVar("margin", get_margin, set_margin);
        L.RegVar("textInfo", get_textInfo, null);
        L.RegVar("havePropertiesChanged", get_havePropertiesChanged, set_havePropertiesChanged);
        L.RegVar("isUsingLegacyAnimationComponent", get_isUsingLegacyAnimationComponent, set_isUsingLegacyAnimationComponent);
        L.RegVar("transform", get_transform, null);
        L.RegVar("rectTransform", get_rectTransform, null);
        L.RegVar("autoSizeTextContainer", get_autoSizeTextContainer, set_autoSizeTextContainer);
        L.RegVar("mesh", get_mesh, null);
        L.RegVar("isVolumetricText", get_isVolumetricText, set_isVolumetricText);
        L.RegVar("bounds", get_bounds, null);
        L.RegVar("textBounds", get_textBounds, null);
        L.RegVar("flexibleHeight", get_flexibleHeight, null);
        L.RegVar("flexibleWidth", get_flexibleWidth, null);
        L.RegVar("minWidth", get_minWidth, null);
        L.RegVar("minHeight", get_minHeight, null);
        L.RegVar("maxWidth", get_maxWidth, null);
        L.RegVar("maxHeight", get_maxHeight, null);
        L.RegVar("preferredWidth", get_preferredWidth, null);
        L.RegVar("preferredHeight", get_preferredHeight, null);
        L.RegVar("renderedWidth", get_renderedWidth, null);
        L.RegVar("renderedHeight", get_renderedHeight, null);
        L.RegVar("layoutPriority", get_layoutPriority, null);
        L.RegVar("OnFontAssetRequest", get_OnFontAssetRequest, set_OnFontAssetRequest);
        L.RegVar("OnSpriteAssetRequest", get_OnSpriteAssetRequest, set_OnSpriteAssetRequest);
        L.RegVar("OnPreRenderText", get_OnPreRenderText, set_OnPreRenderText);
        L.EndClass();
    }

    // RVA: 0x1EAFF9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForceMeshUpdate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.ForceMeshUpdate(LuaDLL.luaL_checkboolean(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.ForceMeshUpdate(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.ForceMeshUpdate();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TMP_Text.ForceMeshUpdate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB03FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateGeometry(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
            target.UpdateGeometry((Mesh)ToLua.CheckObject(L, 2, typeof(Mesh)), (int)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB0688
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateVertexData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.UpdateVertexData((TMP_VertexDataUpdateFlags)ToLua.CheckObject(L, 2, typeof(TMP_VertexDataUpdateFlags)));
                return 0;
            }
            if (count == 1)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.UpdateVertexData();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TMP_Text.UpdateVertexData");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB0A04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVertices(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
            target.SetVertices(ToLua.CheckStructArray<Vector3>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB0BF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateMeshPadding(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
            target.UpdateMeshPadding();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB0DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFadeColor(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 6)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.CrossFadeColor(ToLua.ToColor(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4), LuaDLL.luaL_checkboolean(L, 5), LuaDLL.luaL_checkboolean(L, 6));
                return 0;
            }
            if (count == 5)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.CrossFadeColor(ToLua.ToColor(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4), LuaDLL.luaL_checkboolean(L, 5));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TMP_Text.CrossFadeColor");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB123C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFadeAlpha(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
            target.CrossFadeAlpha((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB1488
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetText(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.ToString(L, 2));
                return 0;
            }
            if (count == 6)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, float, float>(L, 2))
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 5)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5));
                return 0;
            }
            if (count == 9)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (float)LuaDLL.luaL_checknumber(L, 7), (float)LuaDLL.luaL_checknumber(L, 8), (float)LuaDLL.luaL_checknumber(L, 9));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<bool>(L, 3))
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckString(L, 2), LuaDLL.lua_toboolean(L, 3));
                return 0;
            }
            if (count == 7)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (float)LuaDLL.luaL_checknumber(L, 7));
                return 0;
            }
            if (count == 8)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (float)LuaDLL.luaL_checknumber(L, 7), (float)LuaDLL.luaL_checknumber(L, 8));
                return 0;
            }
            if (count == 10)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (float)LuaDLL.luaL_checknumber(L, 7), (float)LuaDLL.luaL_checknumber(L, 8), (float)LuaDLL.luaL_checknumber(L, 9), (float)LuaDLL.luaL_checknumber(L, 10));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<char[], int, int>(L, 2))
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckCharBuffer(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<StringBuilder>(L, 2))
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText((StringBuilder)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckString(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<char[]>(L, 2))
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetText(ToLua.CheckCharBuffer(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TMP_Text.SetText");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB26B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCharArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetCharArray(ToLua.CheckCharBuffer(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            if (count == 2)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.SetCharArray(ToLua.CheckCharBuffer(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TMP_Text.SetCharArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB29E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPreferredValues(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                ToLua.Push(L, target.GetPreferredValues());
                return 1;
            }
            if (count == 3)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                ToLua.Push(L, target.GetPreferredValues((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                ToLua.Push(L, target.GetPreferredValues(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                ToLua.Push(L, target.GetPreferredValues(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TMP_Text.GetPreferredValues");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB2EF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRenderedValues(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                ToLua.Push(L, target.GetRenderedValues(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                ToLua.Push(L, target.GetRenderedValues());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TMP_Text.GetRenderedValues");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB31E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTextInfo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
            ToLua.PushObject(L, target.GetTextInfo(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB33E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ComputeMarginSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
            target.ComputeMarginSize();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB35A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearMesh(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.ClearMesh(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
                target.ClearMesh();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TMP_Text.ClearMesh");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB38CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetParsedText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TMP_Text target = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 1);
            LuaDLL.lua_pushstring(L, target.GetParsedText());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EB3AC0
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

    // RVA: 0x1EB3D04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_text(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((TMP_Text)obj).text);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index text on a nil value"); }
    }

    // RVA: 0x1EB3F0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_textPreprocessor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((TMP_Text)obj).textPreprocessor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index textPreprocessor on a nil value"); }
    }

    // RVA: 0x1EB40AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isRightToLeftText(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).isRightToLeftText);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isRightToLeftText on a nil value"); }
    }

    // RVA: 0x1EB4274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_font(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).font);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index font on a nil value"); }
    }

    // RVA: 0x1EB4414
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontSharedMaterial(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).fontSharedMaterial);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSharedMaterial on a nil value"); }
    }

    // RVA: 0x1EB45F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontSharedMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).fontSharedMaterials);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSharedMaterials on a nil value"); }
    }

    // RVA: 0x1EB47DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontMaterial(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).fontMaterial);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontMaterial on a nil value"); }
    }

    // RVA: 0x1EB498C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).fontMaterials);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontMaterials on a nil value"); }
    }

    // RVA: 0x1EB4B70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_color(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).color);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index color on a nil value"); }
    }

    // RVA: 0x1EB4D50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_alpha(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).alpha);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index alpha on a nil value"); }
    }

    // RVA: 0x1EB4F30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableVertexGradient(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).enableVertexGradient);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableVertexGradient on a nil value"); }
    }

    // RVA: 0x1EB50F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_colorGradient(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((TMP_Text)obj).colorGradient);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index colorGradient on a nil value"); }
    }

    // RVA: 0x1EB52B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_colorGradientPreset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).colorGradientPreset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index colorGradientPreset on a nil value"); }
    }

    // RVA: 0x1EB5450
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spriteAsset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).spriteAsset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spriteAsset on a nil value"); }
    }

    // RVA: 0x1EB55F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_tintAllSprites(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).tintAllSprites);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index tintAllSprites on a nil value"); }
    }

    // RVA: 0x1EB57B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_styleSheet(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).styleSheet);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index styleSheet on a nil value"); }
    }

    // RVA: 0x1EB5958
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_textStyle(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((TMP_Text)obj).textStyle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index textStyle on a nil value"); }
    }

    // RVA: 0x1EB5B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_overrideColorTags(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).overrideColorTags);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index overrideColorTags on a nil value"); }
    }

    // RVA: 0x1EB5CD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_faceColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((TMP_Text)obj).faceColor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index faceColor on a nil value"); }
    }

    // RVA: 0x1EB5E88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_outlineColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((TMP_Text)obj).outlineColor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index outlineColor on a nil value"); }
    }

    // RVA: 0x1EB6040
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_outlineWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).outlineWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index outlineWidth on a nil value"); }
    }

    // RVA: 0x1EB6220
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontSize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).fontSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSize on a nil value"); }
    }

    // RVA: 0x1EB63F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontWeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).fontWeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontWeight on a nil value"); }
    }

    // RVA: 0x1EB65AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelsPerUnit(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).pixelsPerUnit);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pixelsPerUnit on a nil value"); }
    }

    // RVA: 0x1EB678C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableAutoSizing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).enableAutoSizing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableAutoSizing on a nil value"); }
    }

    // RVA: 0x1EB6954
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontSizeMin(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).fontSizeMin);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSizeMin on a nil value"); }
    }

    // RVA: 0x1EB6B24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontSizeMax(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).fontSizeMax);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSizeMax on a nil value"); }
    }

    // RVA: 0x1EB6CF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontStyle(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).fontStyle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontStyle on a nil value"); }
    }

    // RVA: 0x1EB6EB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isUsingBold(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).isUsingBold);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isUsingBold on a nil value"); }
    }

    // RVA: 0x1EB7078
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalAlignment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).horizontalAlignment);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalAlignment on a nil value"); }
    }

    // RVA: 0x1EB7234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalAlignment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).verticalAlignment);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalAlignment on a nil value"); }
    }

    // RVA: 0x1EB73F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_alignment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).alignment);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index alignment on a nil value"); }
    }

    // RVA: 0x1EB75BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_characterSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).characterSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index characterSpacing on a nil value"); }
    }

    // RVA: 0x1EB778C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wordSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).wordSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index wordSpacing on a nil value"); }
    }

    // RVA: 0x1EB795C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lineSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).lineSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lineSpacing on a nil value"); }
    }

    // RVA: 0x1EB7B2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lineSpacingAdjustment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).lineSpacingAdjustment);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lineSpacingAdjustment on a nil value"); }
    }

    // RVA: 0x1EB7CFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_paragraphSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).paragraphSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index paragraphSpacing on a nil value"); }
    }

    // RVA: 0x1EB7ECC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_characterWidthAdjustment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).characterWidthAdjustment);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index characterWidthAdjustment on a nil value"); }
    }

    // RVA: 0x1EB809C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableWordWrapping(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).enableWordWrapping);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableWordWrapping on a nil value"); }
    }

    // RVA: 0x1EB8264
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wordWrappingRatios(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).wordWrappingRatios);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index wordWrappingRatios on a nil value"); }
    }

    // RVA: 0x1EB8434
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_overflowMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).overflowMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index overflowMode on a nil value"); }
    }

    // RVA: 0x1EB85F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isTextOverflowing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).isTextOverflowing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isTextOverflowing on a nil value"); }
    }

    // RVA: 0x1EB87C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_firstOverflowCharacterIndex(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TMP_Text)obj).firstOverflowCharacterIndex);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index firstOverflowCharacterIndex on a nil value"); }
    }

    // RVA: 0x1EB8988
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_linkedTextComponent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).linkedTextComponent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index linkedTextComponent on a nil value"); }
    }

    // RVA: 0x1EB8B28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isTextTruncated(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).isTextTruncated);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isTextTruncated on a nil value"); }
    }

    // RVA: 0x1EB8CF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableKerning(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).enableKerning);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableKerning on a nil value"); }
    }

    // RVA: 0x1EB8EB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_extraPadding(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).extraPadding);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index extraPadding on a nil value"); }
    }

    // RVA: 0x1EB9080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_richText(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).richText);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index richText on a nil value"); }
    }

    // RVA: 0x1EB9248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_parseCtrlCharacters(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).parseCtrlCharacters);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index parseCtrlCharacters on a nil value"); }
    }

    // RVA: 0x1EB9410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isOverlay(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).isOverlay);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isOverlay on a nil value"); }
    }

    // RVA: 0x1EB95D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isOrthographic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).isOrthographic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isOrthographic on a nil value"); }
    }

    // RVA: 0x1EB97A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableCulling(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).enableCulling);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableCulling on a nil value"); }
    }

    // RVA: 0x1EB9968
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ignoreVisibility(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).ignoreVisibility);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ignoreVisibility on a nil value"); }
    }

    // RVA: 0x1EB9B30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalMapping(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).horizontalMapping);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalMapping on a nil value"); }
    }

    // RVA: 0x1EB9CEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalMapping(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).verticalMapping);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalMapping on a nil value"); }
    }

    // RVA: 0x1EB9EA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mappingUvLineOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).mappingUvLineOffset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mappingUvLineOffset on a nil value"); }
    }

    // RVA: 0x1EBA078
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).renderMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderMode on a nil value"); }
    }

    // RVA: 0x1EBA234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_geometrySortingOrder(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).geometrySortingOrder);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index geometrySortingOrder on a nil value"); }
    }

    // RVA: 0x1EBA3F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isTextObjectScaleStatic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).isTextObjectScaleStatic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isTextObjectScaleStatic on a nil value"); }
    }

    // RVA: 0x1EBA5B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_vertexBufferAutoSizeReduction(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).vertexBufferAutoSizeReduction);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index vertexBufferAutoSizeReduction on a nil value"); }
    }

    // RVA: 0x1EBA780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_firstVisibleCharacter(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TMP_Text)obj).firstVisibleCharacter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index firstVisibleCharacter on a nil value"); }
    }

    // RVA: 0x1EBA944
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxVisibleCharacters(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TMP_Text)obj).maxVisibleCharacters);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxVisibleCharacters on a nil value"); }
    }

    // RVA: 0x1EBAB08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxVisibleWords(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TMP_Text)obj).maxVisibleWords);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxVisibleWords on a nil value"); }
    }

    // RVA: 0x1EBACCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxVisibleLines(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TMP_Text)obj).maxVisibleLines);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxVisibleLines on a nil value"); }
    }

    // RVA: 0x1EBAE90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useMaxVisibleDescender(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).useMaxVisibleDescender);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useMaxVisibleDescender on a nil value"); }
    }

    // RVA: 0x1EBB058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pageToDisplay(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TMP_Text)obj).pageToDisplay);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pageToDisplay on a nil value"); }
    }

    // RVA: 0x1EBB21C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_margin(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).margin);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index margin on a nil value"); }
    }

    // RVA: 0x1EBB3FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_textInfo(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((TMP_Text)obj).textInfo);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index textInfo on a nil value"); }
    }

    // RVA: 0x1EBB59C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_havePropertiesChanged(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).havePropertiesChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index havePropertiesChanged on a nil value"); }
    }

    // RVA: 0x1EBB764
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isUsingLegacyAnimationComponent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).isUsingLegacyAnimationComponent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isUsingLegacyAnimationComponent on a nil value"); }
    }

    // RVA: 0x1EBB92C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_transform(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).transform);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index transform on a nil value"); }
    }

    // RVA: 0x1EBBADC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rectTransform(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((TMP_Text)obj).rectTransform);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rectTransform on a nil value"); }
    }

    // RVA: 0x1EBBC94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autoSizeTextContainer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).autoSizeTextContainer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index autoSizeTextContainer on a nil value"); }
    }

    // RVA: 0x1EBBE9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mesh(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((TMP_Text)obj).mesh);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mesh on a nil value"); }
    }

    // RVA: 0x1EBC088
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isVolumetricText(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TMP_Text)obj).isVolumetricText);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isVolumetricText on a nil value"); }
    }

    // RVA: 0x1EBC250
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bounds(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).bounds);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bounds on a nil value"); }
    }

    // RVA: 0x1EBC414
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_textBounds(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TMP_Text)obj).textBounds);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index textBounds on a nil value"); }
    }

    // RVA: 0x1EBC5D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).flexibleHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index flexibleHeight on a nil value"); }
    }

    // RVA: 0x1EBC7A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).flexibleWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index flexibleWidth on a nil value"); }
    }

    // RVA: 0x1EBC978
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).minWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minWidth on a nil value"); }
    }

    // RVA: 0x1EBCB48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).minHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minHeight on a nil value"); }
    }

    // RVA: 0x1EBCD18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).maxWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxWidth on a nil value"); }
    }

    // RVA: 0x1EBCEE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).maxHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxHeight on a nil value"); }
    }

    // RVA: 0x1EBD0B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).preferredWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index preferredWidth on a nil value"); }
    }

    // RVA: 0x1EBD2CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).preferredHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index preferredHeight on a nil value"); }
    }

    // RVA: 0x1EBD4E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderedWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).renderedWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderedWidth on a nil value"); }
    }

    // RVA: 0x1EBD6F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderedHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TMP_Text)obj).renderedHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderedHeight on a nil value"); }
    }

    // RVA: 0x1EBD908
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layoutPriority(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((TMP_Text)obj).layoutPriority);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layoutPriority on a nil value"); }
    }

    // RVA: 0x1EBDACC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnFontAssetRequest(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(Func<int, string, TMP_FontAsset>)));
        return 1;
    }

    // RVA: 0x1EBDBA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnSpriteAssetRequest(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(Func<int, string, TMP_SpriteAsset>)));
        return 1;
    }

    // RVA: 0x1EBDC84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnPreRenderText(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(Action<TMP_TextInfo>)));
        return 1;
    }

    // RVA: 0x1EBDD60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_text(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).text = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index text on a nil value"); }
    }

    // RVA: 0x1EBDF48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_textPreprocessor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).textPreprocessor = (ITextPreprocessor)ToLua.CheckObject<ITextPreprocessor>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index textPreprocessor on a nil value"); }
    }

    // RVA: 0x1EBE12C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isRightToLeftText(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).isRightToLeftText = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isRightToLeftText on a nil value"); }
    }

    // RVA: 0x1EBE300
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_font(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).font = (TMP_FontAsset)ToLua.CheckObject<TMP_FontAsset>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index font on a nil value"); }
    }

    // RVA: 0x1EBE4FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontSharedMaterial(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).fontSharedMaterial = (Material)ToLua.CheckObject<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSharedMaterial on a nil value"); }
    }

    // RVA: 0x1EBE72C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontSharedMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).fontSharedMaterials = ToLua.CheckObjectArray<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSharedMaterials on a nil value"); }
    }

    // RVA: 0x1EBE91C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontMaterial(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).fontMaterial = (Material)ToLua.CheckObject<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontMaterial on a nil value"); }
    }

    // RVA: 0x1EBEB18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).fontMaterials = ToLua.CheckObjectArray<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontMaterials on a nil value"); }
    }

    // RVA: 0x1EBED08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_color(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).color = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index color on a nil value"); }
    }

    // RVA: 0x1EBEEE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_alpha(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).alpha = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index alpha on a nil value"); }
    }

    // RVA: 0x1EBF0BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableVertexGradient(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).enableVertexGradient = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableVertexGradient on a nil value"); }
    }

    // RVA: 0x1EBF290
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_colorGradient(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).colorGradient = StackTraits<VertexGradient>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index colorGradient on a nil value"); }
    }

    // RVA: 0x1EBF4A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_colorGradientPreset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).colorGradientPreset = (TMP_ColorGradient)ToLua.CheckObject<TMP_ColorGradient>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index colorGradientPreset on a nil value"); }
    }

    // RVA: 0x1EBF6A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_spriteAsset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).spriteAsset = (TMP_SpriteAsset)ToLua.CheckObject<TMP_SpriteAsset>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spriteAsset on a nil value"); }
    }

    // RVA: 0x1EBF8A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_tintAllSprites(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).tintAllSprites = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index tintAllSprites on a nil value"); }
    }

    // RVA: 0x1EBFA74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_styleSheet(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).styleSheet = (TMP_StyleSheet)ToLua.CheckObject<TMP_StyleSheet>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index styleSheet on a nil value"); }
    }

    // RVA: 0x1EBFC70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_textStyle(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).textStyle = (TMP_Style)ToLua.CheckObject<TMP_Style>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index textStyle on a nil value"); }
    }

    // RVA: 0x1EBFE6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_overrideColorTags(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).overrideColorTags = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index overrideColorTags on a nil value"); }
    }

    // RVA: 0x1EC0040
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_faceColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).faceColor = StackTraits<Color32>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index faceColor on a nil value"); }
    }

    // RVA: 0x1EC0234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_outlineColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).outlineColor = StackTraits<Color32>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index outlineColor on a nil value"); }
    }

    // RVA: 0x1EC0428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_outlineWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).outlineWidth = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index outlineWidth on a nil value"); }
    }

    // RVA: 0x1EC05FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontSize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).fontSize = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSize on a nil value"); }
    }

    // RVA: 0x1EC07D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontWeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).fontWeight = (FontWeight)ToLua.CheckObject(L, 2, typeof(FontWeight));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontWeight on a nil value"); }
    }

    // RVA: 0x1EC09F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableAutoSizing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).enableAutoSizing = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableAutoSizing on a nil value"); }
    }

    // RVA: 0x1EC0BC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontSizeMin(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).fontSizeMin = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSizeMin on a nil value"); }
    }

    // RVA: 0x1EC0D9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontSizeMax(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).fontSizeMax = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontSizeMax on a nil value"); }
    }

    // RVA: 0x1EC0F70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontStyle(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).fontStyle = (FontStyles)ToLua.CheckObject(L, 2, typeof(FontStyles));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fontStyle on a nil value"); }
    }

    // RVA: 0x1EC1194
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalAlignment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).horizontalAlignment = (HorizontalAlignmentOptions)ToLua.CheckObject(L, 2, typeof(HorizontalAlignmentOptions));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalAlignment on a nil value"); }
    }

    // RVA: 0x1EC13B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalAlignment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).verticalAlignment = (VerticalAlignmentOptions)ToLua.CheckObject(L, 2, typeof(VerticalAlignmentOptions));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalAlignment on a nil value"); }
    }

    // RVA: 0x1EC15DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_alignment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).alignment = (TextAlignmentOptions)ToLua.CheckObject(L, 2, typeof(TextAlignmentOptions));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index alignment on a nil value"); }
    }

    // RVA: 0x1EC1800
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_characterSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).characterSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index characterSpacing on a nil value"); }
    }

    // RVA: 0x1EC19D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wordSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).wordSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index wordSpacing on a nil value"); }
    }

    // RVA: 0x1EC1BA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lineSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).lineSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lineSpacing on a nil value"); }
    }

    // RVA: 0x1EC1D7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lineSpacingAdjustment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).lineSpacingAdjustment = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lineSpacingAdjustment on a nil value"); }
    }

    // RVA: 0x1EC1F50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_paragraphSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).paragraphSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index paragraphSpacing on a nil value"); }
    }

    // RVA: 0x1EC2124
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_characterWidthAdjustment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).characterWidthAdjustment = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index characterWidthAdjustment on a nil value"); }
    }

    // RVA: 0x1EC22F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableWordWrapping(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).enableWordWrapping = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableWordWrapping on a nil value"); }
    }

    // RVA: 0x1EC24CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wordWrappingRatios(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).wordWrappingRatios = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index wordWrappingRatios on a nil value"); }
    }

    // RVA: 0x1EC26A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_overflowMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).overflowMode = (TextOverflowModes)ToLua.CheckObject(L, 2, typeof(TextOverflowModes));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index overflowMode on a nil value"); }
    }

    // RVA: 0x1EC28C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_linkedTextComponent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).linkedTextComponent = (TMP_Text)ToLua.CheckObject<TMP_Text>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index linkedTextComponent on a nil value"); }
    }

    // RVA: 0x1EC2AB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableKerning(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).enableKerning = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableKerning on a nil value"); }
    }

    // RVA: 0x1EC2C88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_extraPadding(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).extraPadding = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index extraPadding on a nil value"); }
    }

    // RVA: 0x1EC2E5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_richText(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).richText = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index richText on a nil value"); }
    }

    // RVA: 0x1EC3030
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_parseCtrlCharacters(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).parseCtrlCharacters = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index parseCtrlCharacters on a nil value"); }
    }

    // RVA: 0x1EC3204
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isOverlay(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).isOverlay = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isOverlay on a nil value"); }
    }

    // RVA: 0x1EC33D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isOrthographic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).isOrthographic = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isOrthographic on a nil value"); }
    }

    // RVA: 0x1EC35AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableCulling(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).enableCulling = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableCulling on a nil value"); }
    }

    // RVA: 0x1EC3780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ignoreVisibility(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).ignoreVisibility = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ignoreVisibility on a nil value"); }
    }

    // RVA: 0x1EC3954
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalMapping(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).horizontalMapping = (TextureMappingOptions)ToLua.CheckObject(L, 2, typeof(TextureMappingOptions));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalMapping on a nil value"); }
    }

    // RVA: 0x1EC3B78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalMapping(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).verticalMapping = (TextureMappingOptions)ToLua.CheckObject(L, 2, typeof(TextureMappingOptions));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalMapping on a nil value"); }
    }

    // RVA: 0x1EC3D9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_mappingUvLineOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).mappingUvLineOffset = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mappingUvLineOffset on a nil value"); }
    }

    // RVA: 0x1EC3F70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).renderMode = (TextRenderFlags)ToLua.CheckObject(L, 2, typeof(TextRenderFlags));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderMode on a nil value"); }
    }

    // RVA: 0x1EC4194
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_geometrySortingOrder(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).geometrySortingOrder = (VertexSortingOrder)ToLua.CheckObject(L, 2, typeof(VertexSortingOrder));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index geometrySortingOrder on a nil value"); }
    }

    // RVA: 0x1EC43B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isTextObjectScaleStatic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).isTextObjectScaleStatic = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isTextObjectScaleStatic on a nil value"); }
    }

    // RVA: 0x1EC458C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_vertexBufferAutoSizeReduction(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).vertexBufferAutoSizeReduction = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index vertexBufferAutoSizeReduction on a nil value"); }
    }

    // RVA: 0x1EC4760
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_firstVisibleCharacter(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).firstVisibleCharacter = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index firstVisibleCharacter on a nil value"); }
    }

    // RVA: 0x1EC4934
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxVisibleCharacters(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).maxVisibleCharacters = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxVisibleCharacters on a nil value"); }
    }

    // RVA: 0x1EC4B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxVisibleWords(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).maxVisibleWords = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxVisibleWords on a nil value"); }
    }

    // RVA: 0x1EC4CDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxVisibleLines(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).maxVisibleLines = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxVisibleLines on a nil value"); }
    }

    // RVA: 0x1EC4EB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useMaxVisibleDescender(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).useMaxVisibleDescender = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useMaxVisibleDescender on a nil value"); }
    }

    // RVA: 0x1EC5084
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pageToDisplay(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).pageToDisplay = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pageToDisplay on a nil value"); }
    }

    // RVA: 0x1EC5258
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_margin(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).margin = ToLua.ToVector4(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index margin on a nil value"); }
    }

    // RVA: 0x1EC5438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_havePropertiesChanged(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).havePropertiesChanged = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index havePropertiesChanged on a nil value"); }
    }

    // RVA: 0x1EC560C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isUsingLegacyAnimationComponent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).isUsingLegacyAnimationComponent = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isUsingLegacyAnimationComponent on a nil value"); }
    }

    // RVA: 0x1EC57D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autoSizeTextContainer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).autoSizeTextContainer = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index autoSizeTextContainer on a nil value"); }
    }

    // RVA: 0x1EC59E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isVolumetricText(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TMP_Text)obj).isVolumetricText = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isVolumetricText on a nil value"); }
    }

    // RVA: 0x1EC5BB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnFontAssetRequest(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'TMPro.TMP_Text.OnFontAssetRequest' can only appear on the left hand side of += or -= when used outside of the type 'TMPro.TMP_Text'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                TMP_Text.OnFontAssetRequest += (Func<int, string, TMP_FontAsset>)ev.func;
            else if (ev.op == EventOp.Sub)
                TMP_Text.OnFontAssetRequest -= (Func<int, string, TMP_FontAsset>)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EC5E68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnSpriteAssetRequest(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'TMPro.TMP_Text.OnSpriteAssetRequest' can only appear on the left hand side of += or -= when used outside of the type 'TMPro.TMP_Text'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                TMP_Text.OnSpriteAssetRequest += (Func<int, string, TMP_SpriteAsset>)ev.func;
            else if (ev.op == EventOp.Sub)
                TMP_Text.OnSpriteAssetRequest -= (Func<int, string, TMP_SpriteAsset>)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EC611C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnPreRenderText(IntPtr L)
    {
        try
        {
            TMP_Text target = (TMP_Text)ToLua.CheckObject(L, 1, typeof(TMP_Text));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'TMPro.TMP_Text.OnPreRenderText' can only appear on the left hand side of += or -= when used outside of the type 'TMPro.TMP_Text'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnPreRenderText += (Action<TMP_TextInfo>)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnPreRenderText -= (Action<TMP_TextInfo>)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EC8B5C
    public TMPro_TMP_TextWrap() { }
}
