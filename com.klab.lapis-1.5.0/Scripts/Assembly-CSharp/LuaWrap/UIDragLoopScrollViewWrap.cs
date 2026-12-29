// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDragLoopScrollViewWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIDragLoopScrollViewWrap
{
    // RVA: 0x19D8944
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIDragLoopScrollView), typeof(EventTrigger), null);
        L.RegFunction("SetScrollView", SetScrollView);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x19D7E88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScrollView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDragLoopScrollView obj =
                (UIDragLoopScrollView)ToLua.CheckObject<UIDragLoopScrollView>(L, 1);
            UILoopScrollView scrollView =
                (UILoopScrollView)ToLua.CheckObject<UILoopScrollView>(L, 2);
            obj.SetScrollView(scrollView);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D8070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDragLoopScrollView obj =
                (UIDragLoopScrollView)ToLua.CheckObject<UIDragLoopScrollView>(L, 1);
            PointerEventData eventData =
                (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(eventData);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D82A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDragLoopScrollView obj =
                (UIDragLoopScrollView)ToLua.CheckObject<UIDragLoopScrollView>(L, 1);
            PointerEventData eventData =
                (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(eventData);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D84D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDragLoopScrollView obj =
                (UIDragLoopScrollView)ToLua.CheckObject<UIDragLoopScrollView>(L, 1);
            PointerEventData eventData =
                (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnEndDrag(eventData);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D8700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object o1 = ToLua.ToObject(L, 1);
            object o2 = ToLua.ToObject(L, 2);
            bool ret = (UnityEngine.Object)o1 == (UnityEngine.Object)o2;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D8B90
    public UIDragLoopScrollViewWrap()
    {
    }
}
