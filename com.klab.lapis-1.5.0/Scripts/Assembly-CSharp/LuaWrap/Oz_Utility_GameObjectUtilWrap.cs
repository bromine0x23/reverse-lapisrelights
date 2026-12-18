using System;
using LuaInterface;
using Oz.GameFramework.Runtime.Resource;
using Oz.Utility;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DG.Tweening;

public class Oz_Utility_GameObjectUtilWrap
{
    // RVA: 0x20C0B6C
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("GameObjectUtil");
        L.RegFunction("CopyToClipBoard", CopyToClipBoard);
        L.RegFunction("GetComponent", GetComponent);
        L.RegFunction("GetComponentInChildren", GetComponentInChildren);
        L.RegFunction("AddComponent", AddComponent);
        L.RegFunction("AddMissingComponent", AddMissingComponent);
        L.RegFunction("Instantiate", Instantiate);
        L.RegFunction("InstantiatePrefab", InstantiatePrefab);
        L.RegFunction("InstantiatePrefabByCenter", InstantiatePrefabByCenter);
        L.RegFunction("InstantiateUIPrefab", InstantiateUIPrefab);
        L.RegFunction("InstantiateUI", InstantiateUI);
        L.RegFunction("ResetTransform", ResetTransform);
        L.RegFunction("AttachUIGameObject", AttachUIGameObject);
        L.RegFunction("AttachGameObject", AttachGameObject);
        L.RegFunction("AttachGameObjectByCenter", AttachGameObjectByCenter);
        L.RegFunction("NewGameObject", NewGameObject);
        L.RegFunction("NewGameObjectUI", NewGameObjectUI);
        L.RegFunction("SetActive", SetActive);
        L.RegFunction("SetGameObjectsActive", SetGameObjectsActive);
        L.RegFunction("SetComponenttsActive", SetComponenttsActive);
        L.RegFunction("SetComponentEnabled", SetComponentEnabled);
        L.RegFunction("SetCanvasGroupAlpha", SetCanvasGroupAlpha);
        L.RegFunction("IsActiveSelf", IsActiveSelf);
        L.RegFunction("IsActiveInHierarchy", IsActiveInHierarchy);
        L.RegFunction("GetGameObjectHashCode", GetGameObjectHashCode);
        L.RegFunction("GetGameObjectPath", GetGameObjectPath);
        L.RegFunction("FindChildComponent", FindChildComponent);
        L.RegFunction("FindChildGameObject", FindChildGameObject);
        L.RegFunction("FindGameObjectByName", FindGameObjectByName);
        L.RegFunction("DestroyAllChildren", DestroyAllChildren);
        L.RegFunction("SetGameObjectLayer", SetGameObjectLayer);
        L.RegFunction("SetAssetRefGameObjectLayer", SetAssetRefGameObjectLayer);
        L.RegFunction("SetTransformPosition", SetTransformPosition);
        L.RegFunction("GetTransformPosition", GetTransformPosition);
        L.RegFunction("SetTransformLocalPosition", SetTransformLocalPosition);
        L.RegFunction("SetSpringPause", SetSpringPause);
        L.RegFunction("GetUIPosForCameraMode", GetUIPosForCameraMode);
        L.RegFunction("GetScreenPosX", GetScreenPosX);
        L.RegFunction("GetScreenPosY", GetScreenPosY);
        L.RegFunction("GetTransformLocalPosition", GetTransformLocalPosition);
        L.RegFunction("SetTransformRotation", SetTransformRotation);
        L.RegFunction("GetTransformRotation", GetTransformRotation);
        L.RegFunction("DORotate", DORotate);
        L.RegFunction("DOScale", DOScale);
        L.RegFunction("DOScaleAll", DOScaleAll);
        L.RegFunction("DoMoveX", DoMoveX);
        L.RegFunction("DoMoveY", DoMoveY);
        L.RegFunction("DoMoveZ", DoMoveZ);
        L.RegFunction("DoFloat", DoFloat);
        L.RegFunction("DoText", DoText);
        L.RegFunction("DOFillAmount", DOFillAmount);
        L.RegFunction("DOFade", DOFade);
        L.RegFunction("DoComplete", DoComplete);
        L.RegFunction("SetTweenerCallback", SetTweenerCallback);
        L.RegFunction("SetTransformLocalRotation", SetTransformLocalRotation);
        L.RegFunction("GetTransformLocalRotation", GetTransformLocalRotation);
        L.RegFunction("SetTransformLocalScale", SetTransformLocalScale);
        L.RegFunction("GetTransformLossyScale", GetTransformLossyScale);
        L.RegFunction("GetTransformLocalScale", GetTransformLocalScale);
        L.RegFunction("SetRectTransformOffsetMax", SetRectTransformOffsetMax);
        L.RegFunction("SetRectTransformOffsetMin", SetRectTransformOffsetMin);
        L.RegFunction("SetRectTransformPivot", SetRectTransformPivot);
        L.RegFunction("SetRectTransformOffsetType", SetRectTransformOffsetType);
        L.RegFunction("SetRectTransformSizeDelta", SetRectTransformSizeDelta);
        L.RegFunction("SetRectTransformSizeDeltaWidth", SetRectTransformSizeDeltaWidth);
        L.RegFunction("SetRectTransformSizeDeltaHeight", SetRectTransformSizeDeltaHeight);
        L.RegFunction("GetRectTransformSizeDeltaWidth", GetRectTransformSizeDeltaWidth);
        L.RegFunction("GetRectTransformSizeDeltaHeight", GetRectTransformSizeDeltaHeight);
        L.RegFunction("GetRectTransformWidth", GetRectTransformWidth);
        L.RegFunction("GetRectTransformHeight", GetRectTransformHeight);
        L.RegFunction("SetRectTransformAnchoredPosition", SetRectTransformAnchoredPosition);
        L.RegFunction("SetRectTransformAnchoredPosition3D", SetRectTransformAnchoredPosition3D);
        L.RegFunction("SetRectTransformAnchorMax", SetRectTransformAnchorMax);
        L.RegFunction("SetRectTransformAnchorMin", SetRectTransformAnchorMin);
        L.RegFunction("SetRectTransformRectHeight", SetRectTransformRectHeight);
        L.RegFunction("SetScrollPosInt", SetScrollPosInt);
        L.RegFunction("SetSpriteRendererSprite", SetSpriteRendererSprite);
        L.RegFunction("SetImageOverrideSprite", SetImageOverrideSprite);
        L.RegFunction("SetLightColor", SetLightColor);
        L.RegFunction("SetLightIntensity", SetLightIntensity);
        L.RegFunction("UpdateSpineSkeleton", UpdateSpineSkeleton);
        L.RegFunction("SetSpineAnimation", SetSpineAnimation);
        L.RegFunction("GetVelocity", GetVelocity);
        L.RegFunction("SetImageColor", SetImageColor);
        L.RegFunction("SetImageAlpha", SetImageAlpha);
        L.RegFunction("SetTextColor", SetTextColor);
        L.RegFunction("SetOutLineColor", SetOutLineColor);
        L.RegFunction("SetFont", SetFont);
        L.EndStaticLibs();
    }

    // RVA: 0x20B3F08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyToClipBoard(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg1 = ToLua.CheckString(L, 1);
            GameObjectUtil.CopyToClipBoard(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B4070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            ToLua.Push(L, GameObjectUtil.GetComponent(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B4278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponentInChildren(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            ToLua.Push(L, GameObjectUtil.GetComponentInChildren(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B4480
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddComponent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            ToLua.Push(L, GameObjectUtil.AddComponent(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B4688
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddMissingComponent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            ToLua.Push(L, GameObjectUtil.AddMissingComponent(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B4890
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Instantiate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ToLua.PushSealed(L, GameObjectUtil.Instantiate(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B4AE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InstantiatePrefab(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                AssetRef arg1 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
                GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
                ToLua.PushSealed(L, GameObjectUtil.InstantiatePrefab(arg1, arg2));
                return 1;
            }
            if (count == 1)
            {
                AssetRef arg1 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
                ToLua.PushSealed(L, GameObjectUtil.InstantiatePrefab(arg1));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.InstantiatePrefab");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B4E74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InstantiatePrefabByCenter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AssetRef arg1 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ToLua.PushSealed(L, GameObjectUtil.InstantiatePrefabByCenter(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B50CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InstantiateUIPrefab(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AssetRef arg1 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ToLua.PushSealed(L, GameObjectUtil.InstantiateUIPrefab(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B5324
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InstantiateUI(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ToLua.PushSealed(L, GameObjectUtil.InstantiateUI(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B5574
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetTransform(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                bool arg2 = LuaDLL.luaL_checkboolean(L, 2);
                GameObjectUtil.ResetTransform(arg1, arg2);
                return 0;
            }
            if (count == 1)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                GameObjectUtil.ResetTransform(arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.ResetTransform");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B58C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AttachUIGameObject(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            GameObjectUtil.AttachUIGameObject(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B5AF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AttachGameObject(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
                bool arg3 = LuaDLL.luaL_checkboolean(L, 3);
                GameObjectUtil.AttachGameObject(arg1, arg2, arg3);
                return 0;
            }
            if (count == 2)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
                GameObjectUtil.AttachGameObject(arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.AttachGameObject");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B5EFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AttachGameObjectByCenter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            GameObjectUtil.AttachGameObjectByCenter(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B612C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int NewGameObject(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg1 = ToLua.CheckString(L, 1);
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ToLua.PushSealed(L, GameObjectUtil.NewGameObject(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B633C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int NewGameObjectUI(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg1 = ToLua.CheckString(L, 1);
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ToLua.PushSealed(L, GameObjectUtil.NewGameObjectUI(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B654C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetActive(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<GameObject, bool>(L, 1))
            {
                GameObject arg1 = (GameObject)ToLua.ToObject(L, 1);
                bool arg2 = LuaDLL.lua_toboolean(L, 2);
                GameObjectUtil.SetActive(arg1, arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Component, bool>(L, 1))
            {
                Component arg1 = (Component)ToLua.ToObject(L, 1);
                bool arg2 = LuaDLL.lua_toboolean(L, 2);
                GameObjectUtil.SetActive(arg1, arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<GameObject, int>(L, 1))
            {
                GameObject arg1 = (GameObject)ToLua.ToObject(L, 1);
                int arg2 = (int)LuaDLL.lua_tonumber(L, 2);
                GameObjectUtil.SetActive(arg1, arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Component, int>(L, 1))
            {
                Component arg1 = (Component)ToLua.ToObject(L, 1);
                int arg2 = (int)LuaDLL.lua_tonumber(L, 2);
                GameObjectUtil.SetActive(arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.SetActive");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B6B14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGameObjectsActive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject[] arg1 = ToLua.CheckObjectArray<GameObject>(L, 1);
            int[] arg2 = ToLua.CheckNumberArray<int>(L, 2);
            GameObjectUtil.SetGameObjectsActive(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B6CAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetComponenttsActive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Component[] arg1 = ToLua.CheckObjectArray<Component>(L, 1);
            int[] arg2 = ToLua.CheckNumberArray<int>(L, 2);
            GameObjectUtil.SetComponenttsActive(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B6E44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetComponentEnabled(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<bool>(L, 2))
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                bool arg2 = LuaDLL.lua_toboolean(L, 2);
                GameObjectUtil.SetComponentEnabled(arg1, arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                int arg2 = (int)LuaDLL.lua_tonumber(L, 2);
                GameObjectUtil.SetComponentEnabled(arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.SetComponentEnabled");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B724C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCanvasGroupAlpha(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            CanvasGroup arg1 = (CanvasGroup)ToLua.CheckObject(L, 1, typeof(CanvasGroup));
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            GameObjectUtil.SetCanvasGroupAlpha(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B746C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsActiveSelf(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaDLL.lua_pushboolean(L, GameObjectUtil.IsActiveSelf(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B7678
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsActiveInHierarchy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaDLL.lua_pushboolean(L, GameObjectUtil.IsActiveInHierarchy(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B7884
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGameObjectHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaDLL.lua_pushstring(L, GameObjectUtil.GetGameObjectHashCode(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B7A90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGameObjectPath(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaDLL.lua_pushstring(L, GameObjectUtil.GetGameObjectPath(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B7C9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindChildComponent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            string arg3 = ToLua.CheckString(L, 3);
            ToLua.Push(L, GameObjectUtil.FindChildComponent(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B7EC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindChildGameObject(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            ToLua.PushSealed(L, GameObjectUtil.FindChildGameObject(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B80D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindGameObjectByName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg1 = ToLua.CheckString(L, 1);
            GameObject arg2 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ToLua.PushSealed(L, GameObjectUtil.FindGameObjectByName(arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B82E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DestroyAllChildren(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObjectUtil.DestroyAllChildren(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B84B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGameObjectLayer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            GameObjectUtil.SetGameObjectLayer(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B86D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAssetRefGameObjectLayer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AssetRef arg1 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            GameObjectUtil.SetAssetRefGameObjectLayer(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B88D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTransformPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            GameObjectUtil.SetTransformPosition(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B8B34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTransformPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObjectUtil.GetTransformPosition(arg1, out float arg2, out float arg3, out float arg4);
            LuaDLL.lua_pushnumber(L, arg2);
            LuaDLL.lua_pushnumber(L, arg3);
            LuaDLL.lua_pushnumber(L, arg4);
            return 3;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B8D88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTransformLocalPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            GameObjectUtil.SetTransformLocalPosition(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B8FEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpringPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            bool arg2 = LuaDLL.luaL_checkboolean(L, 2);
            GameObjectUtil.SetSpringPause(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B9200
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetUIPosForCameraMode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera arg1 = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            Canvas arg2 = (Canvas)ToLua.CheckObject(L, 2, typeof(Canvas));
            Vector3 arg3 = ToLua.ToVector3(L, 3);
            ToLua.Push(L, GameObjectUtil.GetUIPosForCameraMode(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B9488
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetScreenPosX(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaDLL.lua_pushinteger(L, GameObjectUtil.GetScreenPosX(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B9694
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetScreenPosY(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaDLL.lua_pushinteger(L, GameObjectUtil.GetScreenPosY(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B98A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTransformLocalPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObjectUtil.GetTransformLocalPosition(arg1, out float arg2, out float arg3, out float arg4);
            LuaDLL.lua_pushnumber(L, arg2);
            LuaDLL.lua_pushnumber(L, arg3);
            LuaDLL.lua_pushnumber(L, arg4);
            return 3;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B9AF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTransformRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            GameObjectUtil.SetTransformRotation(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B9D58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTransformRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObjectUtil.GetTransformRotation(arg1, out float arg2, out float arg3, out float arg4);
            LuaDLL.lua_pushnumber(L, arg2);
            LuaDLL.lua_pushnumber(L, arg3);
            LuaDLL.lua_pushnumber(L, arg4);
            return 3;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B9FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORotate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                ToLua.PushObject(L, GameObjectUtil.DORotate(arg1, arg2, arg3));
                return 1;
            }
            if (count == 2)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                ToLua.PushObject(L, GameObjectUtil.DORotate(arg1, arg2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.DORotate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BA350
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushObject(L, GameObjectUtil.DOScale(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BA584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOScaleAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushObject(L, GameObjectUtil.DOScaleAll(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BA7B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoMoveX(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushObject(L, GameObjectUtil.DoMoveX(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BA9EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoMoveY(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushObject(L, GameObjectUtil.DoMoveY(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BAC20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoMoveZ(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushObject(L, GameObjectUtil.DoMoveZ(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BAE54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoFloat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Text arg1 = (Text)ToLua.CheckObject<Text>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GameObjectUtil.DoFloat(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BB070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Text arg1 = (Text)ToLua.CheckObject<Text>(L, 1);
            string arg2 = ToLua.CheckString(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushObject(L, GameObjectUtil.DoText(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BB2A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFillAmount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushObject(L, GameObjectUtil.DOFillAmount(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BB4D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFade(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                Ease arg4 = (Ease)ToLua.CheckObject(L, 4, typeof(Ease));
                GameObjectUtil.DOFade(arg1, arg2, arg3, arg4);
                return 0;
            }
            if (count == 3)
            {
                Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                GameObjectUtil.DOFade(arg1, arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.DOFade");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BB8F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Tweener arg1 = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            GameObjectUtil.DoComplete(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BBAA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTweenerCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Tweener arg1 = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            TweenCallback arg2 = (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2);
            GameObjectUtil.SetTweenerCallback(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BBCA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTransformLocalRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            GameObjectUtil.SetTransformLocalRotation(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BBF08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTransformLocalRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObjectUtil.GetTransformLocalRotation(arg1, out float arg2, out float arg3, out float arg4);
            LuaDLL.lua_pushnumber(L, arg2);
            LuaDLL.lua_pushnumber(L, arg3);
            LuaDLL.lua_pushnumber(L, arg4);
            return 3;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BC15C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTransformLocalScale(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
                GameObjectUtil.SetTransformLocalScale(arg1, arg2, arg3, arg4);
                return 0;
            }
            if (count == 2)
            {
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                GameObjectUtil.SetTransformLocalScale(arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.SetTransformLocalScale");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BC538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTransformLossyScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObjectUtil.GetTransformLossyScale(arg1, out float arg2, out float arg3, out float arg4);
            LuaDLL.lua_pushnumber(L, arg2);
            LuaDLL.lua_pushnumber(L, arg3);
            LuaDLL.lua_pushnumber(L, arg4);
            return 3;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BC78C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTransformLocalScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObjectUtil.GetTransformLocalScale(arg1, out float arg2, out float arg3, out float arg4);
            LuaDLL.lua_pushnumber(L, arg2);
            LuaDLL.lua_pushnumber(L, arg3);
            LuaDLL.lua_pushnumber(L, arg4);
            return 3;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BC9E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformOffsetMax(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GameObjectUtil.SetRectTransformOffsetMax(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BCC1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformOffsetMin(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GameObjectUtil.SetRectTransformOffsetMin(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BCE58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformPivot(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GameObjectUtil.SetRectTransformPivot(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BD094
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformOffsetType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            int arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            int arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
            GameObjectUtil.SetRectTransformOffsetType(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BD2F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformSizeDelta(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GameObjectUtil.SetRectTransformSizeDelta(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BD534
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformSizeDeltaWidth(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            GameObjectUtil.SetRectTransformSizeDeltaWidth(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BD754
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformSizeDeltaHeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            GameObjectUtil.SetRectTransformSizeDeltaHeight(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BD974
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRectTransformSizeDeltaWidth(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<GameObject>(L, 1))
            {
                GameObject arg1 = (GameObject)ToLua.ToObject(L, 1);
                LuaDLL.lua_pushinteger(L, GameObjectUtil.GetRectTransformSizeDeltaWidth(arg1));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<AssetRef>(L, 1))
            {
                AssetRef arg1 = (AssetRef)ToLua.ToObject(L, 1);
                LuaDLL.lua_pushinteger(L, GameObjectUtil.GetRectTransformSizeDeltaWidth(arg1));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.GetRectTransformSizeDeltaWidth");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BDCFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRectTransformSizeDeltaHeight(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<GameObject>(L, 1))
            {
                GameObject arg1 = (GameObject)ToLua.ToObject(L, 1);
                LuaDLL.lua_pushinteger(L, GameObjectUtil.GetRectTransformSizeDeltaHeight(arg1));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<AssetRef>(L, 1))
            {
                AssetRef arg1 = (AssetRef)ToLua.ToObject(L, 1);
                LuaDLL.lua_pushinteger(L, GameObjectUtil.GetRectTransformSizeDeltaHeight(arg1));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.GameObjectUtil.GetRectTransformSizeDeltaHeight");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BE084
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRectTransformWidth(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaDLL.lua_pushinteger(L, GameObjectUtil.GetRectTransformWidth(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BE290
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRectTransformHeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaDLL.lua_pushinteger(L, GameObjectUtil.GetRectTransformHeight(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BE49C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformAnchoredPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GameObjectUtil.SetRectTransformAnchoredPosition(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BE6D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformAnchoredPosition3D(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            GameObjectUtil.SetRectTransformAnchoredPosition3D(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BE93C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformAnchorMax(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GameObjectUtil.SetRectTransformAnchorMax(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BEB78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformAnchorMin(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GameObjectUtil.SetRectTransformAnchorMin(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BEDB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRectTransformRectHeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            GameObjectUtil.SetRectTransformRectHeight(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BEFD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScrollPosInt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObjectUtil.SetScrollPosInt(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BF1A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpriteRendererSprite(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            Sprite arg2 = (Sprite)ToLua.CheckObject(L, 2, typeof(Sprite));
            GameObjectUtil.SetSpriteRendererSprite(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BF3D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetImageOverrideSprite(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
            Sprite arg2 = (Sprite)ToLua.CheckObject(L, 2, typeof(Sprite));
            GameObjectUtil.SetImageOverrideSprite(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BF60C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLightColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            GameObjectUtil.SetLightColor(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BF870
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLightIntensity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            GameObjectUtil.SetLightIntensity(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BFA90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateSpineSkeleton(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObjectUtil.UpdateSpineSkeleton(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BFC60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpineAnimation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            bool arg3 = LuaDLL.luaL_checkboolean(L, 3);
            GameObjectUtil.SetSpineAnimation(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20BFE90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetVelocity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            ToLua.Push(L, GameObjectUtil.GetVelocity(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20C0078
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetImageColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            GameObjectUtil.SetImageColor(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20C02DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetImageAlpha(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            GameObjectUtil.SetImageAlpha(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20C04FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTextColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            GameObjectUtil.SetTextColor(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20C0760
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetOutLineColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GameObjectUtil.SetOutLineColor(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20C099C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFont(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Text arg1 = (Text)ToLua.CheckObject<Text>(L, 1);
            string arg2 = ToLua.CheckString(L, 2);
            GameObjectUtil.SetFont(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20C21A4
    public Oz_Utility_GameObjectUtilWrap() { }
}
