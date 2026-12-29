// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24CAE28
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_VerticalLayoutGroupWrap
{
    // RVA: 0x24CABDC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(VerticalLayoutGroup), typeof(HorizontalOrVerticalLayoutGroup), null);
        L.RegFunction("CalculateLayoutInputHorizontal", CalculateLayoutInputHorizontal);
        L.RegFunction("CalculateLayoutInputVertical", CalculateLayoutInputVertical);
        L.RegFunction("SetLayoutHorizontal", SetLayoutHorizontal);
        L.RegFunction("SetLayoutVertical", SetLayoutVertical);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24CA2B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VerticalLayoutGroup obj = (VerticalLayoutGroup)ToLua.CheckObject<VerticalLayoutGroup>(L, 1);
            obj.CalculateLayoutInputHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CA470
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VerticalLayoutGroup obj = (VerticalLayoutGroup)ToLua.CheckObject<VerticalLayoutGroup>(L, 1);
            obj.CalculateLayoutInputVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CA628
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VerticalLayoutGroup obj = (VerticalLayoutGroup)ToLua.CheckObject<VerticalLayoutGroup>(L, 1);
            obj.SetLayoutHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CA7E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VerticalLayoutGroup obj = (VerticalLayoutGroup)ToLua.CheckObject<VerticalLayoutGroup>(L, 1);
            obj.SetLayoutVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CA998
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

}
