// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23B33CC
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_RectTransformUtilityWrap
{
    // RVA: 0x23B3040
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RectTransformUtility), typeof(object), null);
        L.RegFunction("PixelAdjustPoint", PixelAdjustPoint);
        L.RegFunction("PixelAdjustRect", PixelAdjustRect);
        L.RegFunction("RectangleContainsScreenPoint", RectangleContainsScreenPoint);
        L.RegFunction("ScreenPointToWorldPointInRectangle", ScreenPointToWorldPointInRectangle);
        L.RegFunction("ScreenPointToLocalPointInRectangle", ScreenPointToLocalPointInRectangle);
        L.RegFunction("ScreenPointToRay", ScreenPointToRay);
        L.RegFunction("WorldToScreenPoint", WorldToScreenPoint);
        L.RegFunction("CalculateRelativeRectTransformBounds", CalculateRelativeRectTransformBounds);
        L.RegFunction("FlipLayoutOnAxis", FlipLayoutOnAxis);
        L.RegFunction("FlipLayoutAxes", FlipLayoutAxes);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x23B1390
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PixelAdjustPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Vector2 arg0 = ToLua.ToVector2(L, 1);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 2);
            Canvas arg2 = (Canvas)ToLua.CheckObject(L, 3, typeof(Canvas));
            Vector2 ret = RectTransformUtility.PixelAdjustPoint(arg0, arg1, arg2);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B160C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PixelAdjustRect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            Canvas arg1 = (Canvas)ToLua.CheckObject(L, 2, typeof(Canvas));
            Rect ret = RectTransformUtility.PixelAdjustRect(arg0, arg1);
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B1858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RectangleContainsScreenPoint(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
                Vector2 arg1 = ToLua.ToVector2(L, 2);
                bool ret = RectTransformUtility.RectangleContainsScreenPoint(arg0, arg1);
                LuaDLL.lua_pushboolean(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 3)
            {
                RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
                Vector2 arg1 = ToLua.ToVector2(L, 2);
                Camera arg2 = (Camera)ToLua.CheckObject(L, 3, typeof(Camera));
                bool ret = RectTransformUtility.RectangleContainsScreenPoint(arg0, arg1, arg2);
                LuaDLL.lua_pushboolean(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 4)
            {
                RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
                Vector2 arg1 = ToLua.ToVector2(L, 2);
                Camera arg2 = (Camera)ToLua.CheckObject(L, 3, typeof(Camera));
                Vector4 arg3 = ToLua.ToVector4(L, 4);
                bool ret = RectTransformUtility.RectangleContainsScreenPoint(arg0, arg1, arg2, arg3);
                LuaDLL.lua_pushboolean(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.RectTransformUtility.RectangleContainsScreenPoint");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B1E64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScreenPointToWorldPointInRectangle(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            Vector2 arg1 = ToLua.ToVector2(L, 2);
            Camera arg2 = (Camera)ToLua.CheckObject(L, 3, typeof(Camera));
            Vector3 arg3;
            bool ret = RectTransformUtility.ScreenPointToWorldPointInRectangle(arg0, arg1, arg2, out arg3);
            LuaDLL.lua_pushboolean(L, ret);
            ToLua.Push(L, arg3);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B2120
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScreenPointToLocalPointInRectangle(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            Vector2 arg1 = ToLua.ToVector2(L, 2);
            Camera arg2 = (Camera)ToLua.CheckObject(L, 3, typeof(Camera));
            Vector2 arg3;
            bool ret = RectTransformUtility.ScreenPointToLocalPointInRectangle(arg0, arg1, arg2, out arg3);
            LuaDLL.lua_pushboolean(L, ret);
            ToLua.Push(L, arg3);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B23CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScreenPointToRay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera arg0 = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            Vector2 arg1 = ToLua.ToVector2(L, 2);
            Ray ret = RectTransformUtility.ScreenPointToRay(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B25F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WorldToScreenPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera arg0 = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            Vector3 arg1 = ToLua.ToVector3(L, 2);
            Vector2 ret = RectTransformUtility.WorldToScreenPoint(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B2824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateRelativeRectTransformBounds(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 1)
            {
                Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                Bounds ret = RectTransformUtility.CalculateRelativeRectTransformBounds(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 1);
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                Bounds ret = RectTransformUtility.CalculateRelativeRectTransformBounds(arg0, arg1);
                ToLua.Push(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.RectTransformUtility.CalculateRelativeRectTransformBounds");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B2BB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FlipLayoutOnAxis(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            bool arg2 = LuaDLL.luaL_checkboolean(L, 3);
            bool arg3 = LuaDLL.luaL_checkboolean(L, 4);
            RectTransformUtility.FlipLayoutOnAxis(arg0, arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B2E10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FlipLayoutAxes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            bool arg1 = LuaDLL.luaL_checkboolean(L, 2);
            bool arg2 = LuaDLL.luaL_checkboolean(L, 3);
            RectTransformUtility.FlipLayoutAxes(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
