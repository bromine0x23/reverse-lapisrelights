using System;
using LuaInterface;
using Oz.GameFramework.Runtime.Resource;
using Oz.Utility;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Video;

public class Oz_Utility_UIBehaviourUtilWrap
{
    // RVA: 0x19B53B8
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("UIBehaviourUtil");
        L.RegFunction("SetRectTransformOffsetMax", SetRectTransformOffsetMax);
        L.RegFunction("SetRectTransformOffsetMin", SetRectTransformOffsetMin);
        L.RegFunction("SetRectTransformOffsetType", SetRectTransformOffsetType);
        L.RegFunction("SetRectTransformPivot", SetRectTransformPivot);
        L.RegFunction("SetRectTransformSizeDelta", SetRectTransformSizeDelta);
        L.RegFunction("GetRectTransformSizeDeltaWidth", GetRectTransformSizeDeltaWidth);
        L.RegFunction("SetRectTransformAnchoredPosition", SetRectTransformAnchoredPosition);
        L.RegFunction("SetRectTransformAnchoredPosition3D", SetRectTransformAnchoredPosition3D);
        L.RegFunction("SetRectTransformAnchorMax", SetRectTransformAnchorMax);
        L.RegFunction("SetRectTransformAnchorMin", SetRectTransformAnchorMin);
        L.RegFunction("SetGraphicAlpha", SetGraphicAlpha);
        L.RegFunction("SetCanvasGroupAlpha", SetCanvasGroupAlpha);
        L.RegFunction("SetCanvasGroupRaycast", SetCanvasGroupRaycast);
        L.RegFunction("SetGraphicColorRGBA", SetGraphicColorRGBA);
        L.RegFunction("SetGraphicColorRGB", SetGraphicColorRGB);
        L.RegFunction("SetOutlineColorRGBA", SetOutlineColorRGBA);
        L.RegFunction("SetGraphicEnabled", SetGraphicEnabled);
        L.RegFunction("SetTextString", SetTextString);
        L.RegFunction("SetTextAlignment", SetTextAlignment);
        L.RegFunction("SetImageSprite", SetImageSprite);
        L.RegFunction("SetImageOverrideSprite", SetImageOverrideSprite);
        L.RegFunction("SetImageType", SetImageType);
        L.RegFunction("SetImageMaterial", SetImageMaterial);
        L.RegFunction("SetImageGray", SetImageGray);
        L.RegFunction("SetImageMaskGray", SetImageMaskGray);
        L.RegFunction("SetRawImageTexture", SetRawImageTexture);
        L.RegFunction("SetRawImageMaterial", SetRawImageMaterial);
        L.RegFunction("SetRawImageUVRect", SetRawImageUVRect);
        L.RegFunction("SetInteractable", SetInteractable);
        L.RegFunction("SetButtonOnClickedEvent", SetButtonOnClickedEvent);
        L.RegFunction("AddButtonOnClickListener", AddButtonOnClickListener);
        L.RegFunction("RemoveButtonOnClickListener", RemoveButtonOnClickListener);
        L.RegFunction("RemoveAllButtonOnClickListener", RemoveAllButtonOnClickListener);
        L.RegFunction("SetToggle", SetToggle);
        L.RegFunction("SetSlider", SetSlider);
        L.RegFunction("SetScrollbar", SetScrollbar);
        L.RegFunction("SetDropdown", SetDropdown);
        L.RegFunction("SetInputFieldText", SetInputFieldText);
        L.RegFunction("SetButtonBright", SetButtonBright);
        L.RegFunction("ScreenPointToLocalPoint", ScreenPointToLocalPoint);
        L.RegFunction("ScreenToWorldPoint", ScreenToWorldPoint);
        L.RegFunction("GetTipsPos", GetTipsPos);
        L.RegFunction("ForceRebuildLayoutImmediate", ForceRebuildLayoutImmediate);
        L.RegFunction("SetLongPressTime", SetLongPressTime);
        L.RegFunction("SetVideoPlayerClip", SetVideoPlayerClip);
        L.RegFunction("SetGradientImageMaterial", SetGradientImageMaterial);
        L.RegFunction("SetAnimatorController", SetAnimatorController);
        L.RegFunction("SetWorldToScreenPoint", SetWorldToScreenPoint);
        L.RegFunction("GetWorldToScreenPoint", GetWorldToScreenPoint);
        L.RegFunction("PlaySpineAni", PlaySpineAni);
        L.RegFunction("PlaySpineAniWithName", PlaySpineAniWithName);
        L.RegFunction("SetSpineSkeletonDataAsset", SetSpineSkeletonDataAsset);
        L.RegFunction("SetSpineAnimationState", SetSpineAnimationState);
        L.RegFunction("PrintDebugError", PrintDebugError);
        L.RegFunction("SetConstraintType", SetConstraintType);
        L.RegFunction("ReplaySpineAnimation", ReplaySpineAnimation);
        L.EndStaticLibs();
    }

    // RVA: 0x19AD4DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformOffsetMax(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UIBehaviourUtil.SetRectTransformOffsetMax(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AD6D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformOffsetMin(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UIBehaviourUtil.SetRectTransformOffsetMin(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AD8D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformOffsetType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            int arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            int arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
            UIBehaviourUtil.SetRectTransformOffsetType(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ADAE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformPivot(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UIBehaviourUtil.SetRectTransformPivot(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ADCE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformSizeDelta(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UIBehaviourUtil.SetRectTransformSizeDelta(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ADEE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRectTransformSizeDeltaWidth(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            LuaDLL.lua_pushinteger(L, UIBehaviourUtil.GetRectTransformSizeDeltaWidth(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AE0A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformAnchoredPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UIBehaviourUtil.SetRectTransformAnchoredPosition(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AE29C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformAnchoredPosition3D(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            UIBehaviourUtil.SetRectTransformAnchoredPosition3D(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AE4B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformAnchorMax(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UIBehaviourUtil.SetRectTransformAnchorMax(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AE6B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformAnchorMin(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UIBehaviourUtil.SetRectTransformAnchorMin(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AE8AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGraphicAlpha(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            UIBehaviourUtil.SetGraphicAlpha(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AEA7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCanvasGroupAlpha(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            CanvasGroup arg1 = (CanvasGroup)ToLua.CheckObject(L, 1, typeof(CanvasGroup));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            UIBehaviourUtil.SetCanvasGroupAlpha(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AEC6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCanvasGroupRaycast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            CanvasGroup arg1 = (CanvasGroup)ToLua.CheckObject(L, 1, typeof(CanvasGroup));
            bool arg2 = LuaDLL.luaL_checkboolean(L, 2);
            UIBehaviourUtil.SetCanvasGroupRaycast(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AEE5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGraphicColorRGBA(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            float arg5 = (float)LuaDLL.luaL_checknumber(L, 5);
            UIBehaviourUtil.SetGraphicColorRGBA(arg1, arg2, arg3, arg4, arg5);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AF09C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGraphicColorRGB(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            UIBehaviourUtil.SetGraphicColorRGB(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AF2B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetOutlineColorRGBA(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            float arg5 = (float)LuaDLL.luaL_checknumber(L, 5);
            UIBehaviourUtil.SetOutlineColorRGBA(arg1, arg2, arg3, arg4, arg5);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AF514
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGraphicEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Graphic arg1 = (Graphic)ToLua.CheckObject<Graphic>(L, 1);
            bool arg2 = LuaDLL.luaL_checkboolean(L, 2);
            UIBehaviourUtil.SetGraphicEnabled(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AF6E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTextString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Text arg1 = (Text)ToLua.CheckObject<Text>(L, 1);
            string arg2 = ToLua.CheckString(L, 2);
            UIBehaviourUtil.SetTextString(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AF894
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTextAlignment(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Text arg1 = (Text)ToLua.CheckObject<Text>(L, 1);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            UIBehaviourUtil.SetTextAlignment(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AFA64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetImageSprite(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<AssetRef, bool>(L, 2))
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                AssetRef arg2 = (AssetRef)ToLua.ToObject(L, 2);
                bool arg3 = LuaDLL.lua_toboolean(L, 3);
                UIBehaviourUtil.SetImageSprite(arg1, arg2, arg3);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<AssetRef>(L, 2))
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                AssetRef arg2 = (AssetRef)ToLua.ToObject(L, 2);
                UIBehaviourUtil.SetImageSprite(arg1, arg2);
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, bool>(L, 2))
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                string arg2 = ToLua.ToString(L, 2);
                bool arg3 = LuaDLL.lua_toboolean(L, 3);
                ToLua.PushObject(L, UIBehaviourUtil.SetImageSprite(arg1, arg2, arg3));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                string arg2 = ToLua.ToString(L, 2);
                ToLua.PushObject(L, UIBehaviourUtil.SetImageSprite(arg1, arg2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.UIBehaviourUtil.SetImageSprite");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B00AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetImageOverrideSprite(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<AssetRef, bool>(L, 2))
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                AssetRef arg2 = (AssetRef)ToLua.ToObject(L, 2);
                bool arg3 = LuaDLL.lua_toboolean(L, 3);
                UIBehaviourUtil.SetImageOverrideSprite(arg1, arg2, arg3);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<AssetRef>(L, 2))
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                AssetRef arg2 = (AssetRef)ToLua.ToObject(L, 2);
                UIBehaviourUtil.SetImageOverrideSprite(arg1, arg2);
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, bool>(L, 2))
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                string arg2 = ToLua.ToString(L, 2);
                bool arg3 = LuaDLL.lua_toboolean(L, 3);
                ToLua.PushObject(L, UIBehaviourUtil.SetImageOverrideSprite(arg1, arg2, arg3));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                string arg2 = ToLua.ToString(L, 2);
                ToLua.PushObject(L, UIBehaviourUtil.SetImageOverrideSprite(arg1, arg2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.UIBehaviourUtil.SetImageOverrideSprite");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B06F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetImageType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            UIBehaviourUtil.SetImageType(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B08C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetImageMaterial(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
            string arg2 = ToLua.CheckString(L, 2);
            ToLua.PushObject(L, UIBehaviourUtil.SetImageMaterial(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B0A88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetImageGray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, UIBehaviourUtil.SetImageGray(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B0C6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetImageMaskGray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, UIBehaviourUtil.SetImageMaskGray(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B0E50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRawImageTexture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<AssetRef, bool>(L, 2))
            {
                RawImage arg1 = (RawImage)ToLua.CheckObject<RawImage>(L, 1);
                AssetRef arg2 = (AssetRef)ToLua.ToObject(L, 2);
                bool arg3 = LuaDLL.lua_toboolean(L, 3);
                UIBehaviourUtil.SetRawImageTexture(arg1, arg2, arg3);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<AssetRef>(L, 2))
            {
                RawImage arg1 = (RawImage)ToLua.CheckObject<RawImage>(L, 1);
                AssetRef arg2 = (AssetRef)ToLua.ToObject(L, 2);
                UIBehaviourUtil.SetRawImageTexture(arg1, arg2);
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, bool>(L, 2))
            {
                RawImage arg1 = (RawImage)ToLua.CheckObject<RawImage>(L, 1);
                string arg2 = ToLua.ToString(L, 2);
                bool arg3 = LuaDLL.lua_toboolean(L, 3);
                ToLua.PushObject(L, UIBehaviourUtil.SetRawImageTexture(arg1, arg2, arg3));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                RawImage arg1 = (RawImage)ToLua.CheckObject<RawImage>(L, 1);
                string arg2 = ToLua.ToString(L, 2);
                ToLua.PushObject(L, UIBehaviourUtil.SetRawImageTexture(arg1, arg2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.UIBehaviourUtil.SetRawImageTexture");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B1498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRawImageMaterial(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                RawImage arg1 = (RawImage)ToLua.CheckObject<RawImage>(L, 1);
                string arg2 = ToLua.ToString(L, 2);
                ToLua.PushObject(L, UIBehaviourUtil.SetRawImageMaterial(arg1, arg2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<AssetRef>(L, 2))
            {
                RawImage arg1 = (RawImage)ToLua.CheckObject<RawImage>(L, 1);
                AssetRef arg2 = (AssetRef)ToLua.ToObject(L, 2);
                UIBehaviourUtil.SetRawImageMaterial(arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.UIBehaviourUtil.SetRawImageMaterial");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B183C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRawImageUVRect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            RawImage arg1 = (RawImage)ToLua.CheckObject<RawImage>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            float arg5 = (float)LuaDLL.luaL_checknumber(L, 5);
            UIBehaviourUtil.SetRawImageUVRect(arg1, arg2, arg3, arg4, arg5);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B1A7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInteractable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Selectable arg1 = (Selectable)ToLua.CheckObject<Selectable>(L, 1);
            bool arg2 = LuaDLL.luaL_checkboolean(L, 2);
            UIBehaviourUtil.SetInteractable(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B1C4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetButtonOnClickedEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Button arg1 = (Button)ToLua.CheckObject<Button>(L, 1);
            Button.ButtonClickedEvent arg2 = (Button.ButtonClickedEvent)ToLua.CheckObject<Button.ButtonClickedEvent>(L, 2);
            UIBehaviourUtil.SetButtonOnClickedEvent(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B1E44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddButtonOnClickListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Button arg1 = (Button)ToLua.CheckObject<Button>(L, 1);
            UnityAction arg2 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            UIBehaviourUtil.AddButtonOnClickListener(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B2020
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveButtonOnClickListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Button arg1 = (Button)ToLua.CheckObject<Button>(L, 1);
            UnityAction arg2 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            UIBehaviourUtil.RemoveButtonOnClickListener(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B21FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAllButtonOnClickListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Button arg1 = (Button)ToLua.CheckObject<Button>(L, 1);
            UIBehaviourUtil.RemoveAllButtonOnClickListener(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B2380
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetToggle(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Toggle arg1 = (Toggle)ToLua.CheckObject<Toggle>(L, 1);
            UIBehaviourUtil.SetToggle(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B2504
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSlider(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Slider arg1 = (Slider)ToLua.CheckObject<Slider>(L, 1);
            UIBehaviourUtil.SetSlider(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B2688
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScrollbar(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Scrollbar arg1 = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 1);
            UIBehaviourUtil.SetScrollbar(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B280C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDropdown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Dropdown arg1 = (Dropdown)ToLua.CheckObject<Dropdown>(L, 1);
            UIBehaviourUtil.SetDropdown(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B2990
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInputFieldText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            InputField arg1 = (InputField)ToLua.CheckObject<InputField>(L, 1);
            string arg2 = ToLua.CheckString(L, 2);
            UIBehaviourUtil.SetInputFieldText(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B2B40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetButtonBright(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            UIBehaviourUtil.SetButtonBright(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B2D30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScreenPointToLocalPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            Vector2 arg2 = ToLua.ToVector2(L, 2);
            ToLua.Push(L, UIBehaviourUtil.ScreenPointToLocalPoint(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B2F08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScreenToWorldPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            Vector3 arg2 = ToLua.ToVector3(L, 2);
            ToLua.Push(L, UIBehaviourUtil.ScreenToWorldPoint(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B30E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTipsPos(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                Vector2 arg2 = ToLua.ToVector2(L, 2);
                GameObject arg3 = (GameObject)ToLua.CheckObject(L, 3, typeof(GameObject));
                float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
                ToLua.Push(L, UIBehaviourUtil.GetTipsPos(arg1, arg2, arg3, arg4));
                return 1;
            }
            if (count == 3)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                Vector2 arg2 = ToLua.ToVector2(L, 2);
                GameObject arg3 = (GameObject)ToLua.CheckObject(L, 3, typeof(GameObject));
                ToLua.Push(L, UIBehaviourUtil.GetTipsPos(arg1, arg2, arg3));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.UIBehaviourUtil.GetTipsPos");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B3504
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForceRebuildLayoutImmediate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            UIBehaviourUtil.ForceRebuildLayoutImmediate(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B36A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLongPressTime(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            UIBehaviourUtil.SetLongPressTime(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B3898
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVideoPlayerClip(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                VideoPlayer arg1 = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
                string arg2 = ToLua.ToString(L, 2);
                ToLua.PushObject(L, UIBehaviourUtil.SetVideoPlayerClip(arg1, arg2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<AssetRef>(L, 2))
            {
                VideoPlayer arg1 = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
                AssetRef arg2 = (AssetRef)ToLua.ToObject(L, 2);
                UIBehaviourUtil.SetVideoPlayerClip(arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.UIBehaviourUtil.SetVideoPlayerClip");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B3C7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGradientImageMaterial(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
            string arg2 = ToLua.CheckString(L, 2);
            Color arg3 = ToLua.ToColor(L, 3);
            Color arg4 = ToLua.ToColor(L, 4);
            float arg5 = (float)LuaDLL.luaL_checknumber(L, 5);
            ToLua.PushObject(L, UIBehaviourUtil.SetGradientImageMaterial(arg1, arg2, arg3, arg4, arg5));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B3F24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAnimatorController(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg1 = ToLua.CheckString(L, 1);
            Animator arg2 = (Animator)ToLua.CheckObject<Animator>(L, 2);
            ToLua.PushObject(L, UIBehaviourUtil.SetAnimatorController(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B40E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetWorldToScreenPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            Vector3 arg3 = ToLua.ToVector3(L, 3);
            UIBehaviourUtil.SetWorldToScreenPoint(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B42FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetWorldToScreenPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            Vector3 arg3 = ToLua.ToVector3(L, 3);
            ToLua.Push(L, UIBehaviourUtil.GetWorldToScreenPoint(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B4520
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlaySpineAni(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            UIBehaviourUtil.PlaySpineAni(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B46C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlaySpineAniWithName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            UIBehaviourUtil.PlaySpineAniWithName(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B4894
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpineSkeletonDataAsset(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                string arg2 = ToLua.CheckString(L, 2);
                string arg3 = ToLua.CheckString(L, 3);
                UIBehaviourUtil.SetSpineSkeletonDataAsset(arg1, arg2, arg3, out AssetRef arg4, out AssetRef arg5);
                ToLua.PushObject(L, arg4);
                ToLua.PushObject(L, arg5);
                return 2;
            }
            if (count == 3)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                AssetRef arg2 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 2);
                AssetRef arg3 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 3);
                UIBehaviourUtil.SetSpineSkeletonDataAsset(arg1, arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.UIBehaviourUtil.SetSpineSkeletonDataAsset");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B4C94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpineAnimationState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            bool arg3 = LuaDLL.luaL_checkboolean(L, 3);
            bool arg4 = LuaDLL.luaL_checkboolean(L, 4);
            UIBehaviourUtil.SetSpineAnimationState(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B4EBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PrintDebugError(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg1 = ToLua.CheckString(L, 1);
            UIBehaviourUtil.PrintDebugError(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B4FFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetConstraintType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            int arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            UIBehaviourUtil.SetConstraintType(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B5214
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReplaySpineAnimation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            UIBehaviourUtil.ReplaySpineAnimation(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B6230
    public Oz_Utility_UIBehaviourUtilWrap() { }
}
