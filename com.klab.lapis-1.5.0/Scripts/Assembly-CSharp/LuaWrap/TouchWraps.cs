// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TouchButtonWrap / TouchInputFieldWrap / TouchToggleWrap
//  来源：dump_model.json + IDA ARM64（0x145475C 等）
// =============================================================================

using System;
using LuaInterface;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TouchButtonWrap
{
    // RVA: 0x145475C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TouchButton), typeof(Button), null);
        L.RegFunction("OnPointerClick", OnPointerClick);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x14542E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerClick(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TouchButton obj = (TouchButton)ToLua.CheckObject(L, 1, typeof(TouchButton));
            PointerEventData arg0 = (PointerEventData)ToLua.ToObject(L, 2);
            obj.OnPointerClick(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1454518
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x14548E8
    public TouchButtonWrap() { }
}

public class TouchInputFieldWrap
{
    // RVA: 0x1454DF0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TouchInputField), typeof(InputField), null);
        L.RegFunction("OnPointerClick", OnPointerClick);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x145497C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerClick(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TouchInputField obj = (TouchInputField)ToLua.CheckObject(L, 1, typeof(TouchInputField));
            PointerEventData arg0 = (PointerEventData)ToLua.ToObject(L, 2);
            obj.OnPointerClick(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1454BAC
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1454F7C
    public TouchInputFieldWrap() { }
}

public class TouchToggleWrap
{
    // RVA: 0x1455424
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TouchToggle), typeof(Toggle), null);
        L.RegFunction("OnPointerClick", OnPointerClick);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1454FB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerClick(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TouchToggle obj = (TouchToggle)ToLua.CheckObject(L, 1, typeof(TouchToggle));
            PointerEventData arg0 = (PointerEventData)ToLua.ToObject(L, 2);
            obj.OnPointerClick(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x14551E0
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x14555B0
    public TouchToggleWrap() { }
}
