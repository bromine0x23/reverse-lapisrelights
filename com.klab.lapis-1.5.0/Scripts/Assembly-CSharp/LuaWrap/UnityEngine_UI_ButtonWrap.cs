// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1CF8590
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnityEngine_UI_ButtonWrap
{
    // RVA: 0x1CF835C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Button), typeof(Selectable), null);
        L.RegFunction("OnPointerClick", OnPointerClick);
        L.RegFunction("OnSubmit", OnSubmit);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onClick", get_onClick, set_onClick);
        L.EndClass();
    }

    // RVA: 0x1CF7930
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerClick(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Button obj = (Button)ToLua.CheckObject<Button>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerClick(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CF7B60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnSubmit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Button obj = (Button)ToLua.CheckObject<Button>(L, 1);
            BaseEventData arg0 = (BaseEventData)ToLua.CheckObject<BaseEventData>(L, 2);
            obj.OnSubmit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1CF7D90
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

    // RVA: 0x1CF7FD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onClick(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Button)o).onClick);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onClick on a nil value"); }
    }

    // RVA: 0x1CF8174
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onClick(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Button)o).onClick = (Button.ButtonClickedEvent)ToLua.CheckObject<Button.ButtonClickedEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onClick on a nil value"); }
    }
}
