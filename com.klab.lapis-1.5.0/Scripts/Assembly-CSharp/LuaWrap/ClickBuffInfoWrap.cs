// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClickBuffInfoWrap
//  来源：dump_model.json + IDA ARM64
//        Register 0x20F8454 / SetFunction 0x20F7C80 / OnPointerEnter 0x20F7E3C
//        OnPointerExit 0x20F8028 / op_Equality 0x20F8210
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickBuffInfoWrap
{
    // RVA: 0x20F8454
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ClickBuffInfo), typeof(MonoBehaviour), null);
        L.RegFunction("SetFunction", SetFunction);
        L.RegFunction("OnPointerEnter", OnPointerEnter);
        L.RegFunction("OnPointerExit", OnPointerExit);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x20F7C80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFunction(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ClickBuffInfo obj = (ClickBuffInfo)ToLua.CheckObject(L, 1, typeof(ClickBuffInfo));
            LuaFunction arg0 = ToLua.CheckLuaFunction(L, 2);
            LuaTable arg1 = ToLua.CheckLuaTable(L, 3);
            obj.SetFunction(arg0, arg1);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20F7E3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerEnter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ClickBuffInfo obj = (ClickBuffInfo)ToLua.CheckObject(L, 1, typeof(ClickBuffInfo));
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject(L, 2, typeof(PointerEventData));
            obj.OnPointerEnter(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20F8028
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerExit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ClickBuffInfo obj = (ClickBuffInfo)ToLua.CheckObject(L, 1, typeof(ClickBuffInfo));
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject(L, 2, typeof(PointerEventData));
            obj.OnPointerExit(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20F8210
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

    // RVA: 0x20F8660
    public ClickBuffInfoWrap() { }
}
