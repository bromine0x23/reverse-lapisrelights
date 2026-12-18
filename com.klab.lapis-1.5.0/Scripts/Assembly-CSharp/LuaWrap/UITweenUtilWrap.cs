using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UITweenUtilWrap
{
    // RVA: 0x189A53C
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("UITweenUtil");
        L.RegFunction("DoLocalMoveX", DoLocalMoveX);
        L.RegFunction("DoLocalMoveY", DoLocalMoveY);
        L.RegFunction("DoListAnimation", DoListAnimation);
        L.RegFunction("DoListAnimationUp", DoListAnimationUp);
        L.RegFunction("DoPosAnimationUp", DoPosAnimationUp);
        L.RegFunction("DoNoUpdateAnimationUp", DoNoUpdateAnimationUp);
        L.RegFunction("BossRaidOverAnimation", BossRaidOverAnimation);
        L.RegFunction("FillAmountAnim", FillAmountAnim);
        L.RegFunction("CommonTweenRight", CommonTweenRight);
        L.RegFunction("VerticalLayoutGroupTween", VerticalLayoutGroupTween);
        L.RegFunction("SpecialCommonTweenRight", SpecialCommonTweenRight);
        L.RegFunction("SingleTween", SingleTween);
        L.RegFunction("PageTeamTween", PageTeamTween);
        L.RegFunction("AlphaTween", AlphaTween);
        L.RegFunction("GroupAlphaAnim", GroupAlphaAnim);
        L.RegFunction("OrderAlphaAnim", OrderAlphaAnim);
        L.RegFunction("SetGroupAlpha", SetGroupAlpha);
        L.RegFunction("RemoveTween", RemoveTween);
        L.RegFunction("RemoveAllTween", RemoveAllTween);
        L.EndStaticLibs();
    }

    // RVA: 0x189754C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoLocalMoveX(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushObject(L, UITweenUtil.DoLocalMoveX(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1897780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoLocalMoveY(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushObject(L, UITweenUtil.DoLocalMoveY(arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18979B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoListAnimation(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                LuaFunction arg4 = ToLua.CheckLuaFunction(L, 4);
                LuaTable arg5 = ToLua.CheckLuaTable(L, 5);
                UITweenUtil.DoListAnimation(arg1, arg2, arg3, arg4, arg5);
                return 0;
            }
            if (count == 4)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                LuaFunction arg4 = ToLua.CheckLuaFunction(L, 4);
                UITweenUtil.DoListAnimation(arg1, arg2, arg3, arg4);
                return 0;
            }
            if (count == 3)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                UITweenUtil.DoListAnimation(arg1, arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UITweenUtil.DoListAnimation");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1897EBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoListAnimationUp(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                LuaFunction arg4 = ToLua.CheckLuaFunction(L, 4);
                LuaTable arg5 = ToLua.CheckLuaTable(L, 5);
                UITweenUtil.DoListAnimationUp(arg1, arg2, arg3, arg4, arg5);
                return 0;
            }
            if (count == 4)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                LuaFunction arg4 = ToLua.CheckLuaFunction(L, 4);
                UITweenUtil.DoListAnimationUp(arg1, arg2, arg3, arg4);
                return 0;
            }
            if (count == 3)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                UITweenUtil.DoListAnimationUp(arg1, arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UITweenUtil.DoListAnimationUp");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18983C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoPosAnimationUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            UITweenUtil.DoPosAnimationUp(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1898608
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoNoUpdateAnimationUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UITweenUtil.DoNoUpdateAnimationUp(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1898824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BossRaidOverAnimation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UITweenUtil.BossRaidOverAnimation(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1898A40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FillAmountAnim(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Image arg1 = (Image)ToLua.CheckObject<Image>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            UITweenUtil.FillAmountAnim(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1898C84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CommonTweenRight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            UITweenUtil.CommonTweenRight(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1898EA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int VerticalLayoutGroupTween(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            RectTransform arg1 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            VerticalLayoutGroup arg4 = (VerticalLayoutGroup)ToLua.CheckObject<VerticalLayoutGroup>(L, 4);
            UITweenUtil.VerticalLayoutGroupTween(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1899140
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SpecialCommonTweenRight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            GridLayoutGroup arg4 = (GridLayoutGroup)ToLua.CheckObject<GridLayoutGroup>(L, 4);
            UITweenUtil.SpecialCommonTweenRight(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18993C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SingleTween(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                string arg2 = ToLua.CheckString(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
                bool arg5 = LuaDLL.luaL_checkboolean(L, 5);
                UITweenUtil.SingleTween(arg1, arg2, arg3, arg4, arg5);
                return 0;
            }
            if (count == 4)
            {
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                string arg2 = ToLua.CheckString(L, 2);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
                float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
                UITweenUtil.SingleTween(arg1, arg2, arg3, arg4);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UITweenUtil.SingleTween");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18997A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PageTeamTween(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            bool arg4 = LuaDLL.luaL_checkboolean(L, 4);
            UITweenUtil.PageTeamTween(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18999E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AlphaTween(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 4);
            float arg5 = (float)LuaDLL.luaL_checknumber(L, 5);
            UITweenUtil.AlphaTween(arg1, arg2, arg3, arg4, arg5);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1899C40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GroupAlphaAnim(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            UITweenUtil.GroupAlphaAnim(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1899E40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OrderAlphaAnim(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            UITweenUtil.OrderAlphaAnim(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x189A040
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGroupAlpha(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 2);
            UITweenUtil.SetGroupAlpha(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x189A240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveTween(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            UITweenUtil.RemoveTween(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x189A3F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAllTween(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            UITweenUtil.RemoveAllTween();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x189AA74
    public UITweenUtilWrap() { }
}
