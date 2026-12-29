// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19D5964
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIDragBaseWrap
{
    // RVA: 0x19D5648
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIDragBase), typeof(MonoBehaviour), null);
        L.RegFunction("Start", Start);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onEndDrag", get_onEndDrag, set_onEndDrag);
        L.RegVar("onDrag", get_onDrag, set_onDrag);
        L.EndClass();
    }

    // RVA: 0x19D45C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Start(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIDragBase obj = (UIDragBase)ToLua.CheckObject<UIDragBase>(L, 1);
            obj.Start();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D4744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDragBase obj = (UIDragBase)ToLua.CheckObject<UIDragBase>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D493C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDragBase obj = (UIDragBase)ToLua.CheckObject<UIDragBase>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D4B34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDragBase obj = (UIDragBase)ToLua.CheckObject<UIDragBase>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnEndDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D4D2C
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

    // RVA: 0x19D4F70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onEndDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIDragBase)o).onEndDrag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onEndDrag on a nil value"); }
    }

    // RVA: 0x19D5110
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIDragBase)o).onDrag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onDrag on a nil value"); }
    }

    // RVA: 0x19D52B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onEndDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDragBase)o).onEndDrag = (Action)ToLua.CheckDelegate<Action>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onEndDrag on a nil value"); }
    }

    // RVA: 0x19D547C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDragBase)o).onDrag = (Action)ToLua.CheckDelegate<Action>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onDrag on a nil value"); }
    }

    // RVA: 0x19D5964
    public UIDragBaseWrap()
    {
    }
}
