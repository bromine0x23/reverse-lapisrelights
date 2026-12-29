// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x192E1C8
using System;
using LuaInterface;
using SuperScrollView;
using UnityEngine;

public class GeneralLoopList_ToLuaWrap
{
    // RVA: 0x192DF6C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(GeneralLoopList_ToLua), typeof(MonoBehaviour), null);
        L.RegFunction("RefreshView", RefreshView);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("scrollView", get_scrollView, set_scrollView);
        L.RegVar("ItemPrefabName", get_ItemPrefabName, set_ItemPrefabName);
        L.EndClass();
    }

    // RVA: 0x192D33C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RefreshView(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                GeneralLoopList_ToLua obj = (GeneralLoopList_ToLua)ToLua.CheckObject<GeneralLoopList_ToLua>(L, 1);
                obj.RefreshView();
                return 0;
            }
            if (count == 4)
            {
                GeneralLoopList_ToLua obj = (GeneralLoopList_ToLua)ToLua.CheckObject<GeneralLoopList_ToLua>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                LuaTable arg1 = ToLua.CheckLuaTable(L, 3);
                LuaFunction arg2 = ToLua.CheckLuaFunction(L, 4);
                obj.RefreshView(arg0, arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: GeneralLoopList_ToLua.RefreshView");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x192D638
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

    // RVA: 0x192D87C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scrollView(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((GeneralLoopList_ToLua)o).scrollView);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollView on a nil value"); }
    }

    // RVA: 0x192DA1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ItemPrefabName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((GeneralLoopList_ToLua)o).ItemPrefabName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ItemPrefabName on a nil value"); }
    }

    // RVA: 0x192DBE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scrollView(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GeneralLoopList_ToLua)o).scrollView = (LoopListView2)ToLua.CheckObject<LoopListView2>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollView on a nil value"); }
    }

    // RVA: 0x192DDC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ItemPrefabName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GeneralLoopList_ToLua)o).ItemPrefabName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ItemPrefabName on a nil value"); }
    }

    // RVA: 0x192E1C8
    public GeneralLoopList_ToLuaWrap()
    {
    }
}
