using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UISelectorObjectWrap
{
    // RVA: 0x1DF7278
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UISelectorObject), typeof(MonoBehaviour), null);
        L.RegFunction("SetAlpha", SetAlpha);
        L.RegFunction("SetScale", SetScale);
        L.RegFunction("SetAngleY", SetAngleY);
        L.RegFunction("Refresh", Refresh);
        L.RegFunction("Hide", Hide);
        L.RegFunction("DOFade", DOFade);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onRefresh", get_onRefresh, set_onRefresh);
        L.RegVar("Index", get_Index, set_Index);
        L.RegVar("cachedTransform", get_cachedTransform, null);
        L.RegVar("Alpha", get_Alpha, set_Alpha);
        L.RegVar("Scale", get_Scale, set_Scale);
        L.RegFunction("RefreshDelegate", UISelectorObject_RefreshDelegate);
        L.EndClass();
    }

    // RVA: 0x1DF5314
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAlpha(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UISelectorObject)ToLua.CheckObject<UISelectorObject>(L, 1);
            obj.SetAlpha((float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF54E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UISelectorObject)ToLua.CheckObject<UISelectorObject>(L, 1);
            obj.SetScale((float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF56B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAngleY(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UISelectorObject)ToLua.CheckObject<UISelectorObject>(L, 1);
            obj.SetAngleY((float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF5884
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Refresh(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelectorObject)ToLua.CheckObject<UISelectorObject>(L, 1);
            obj.Refresh();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF5A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Hide(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UISelectorObject)ToLua.CheckObject<UISelectorObject>(L, 1);
            obj.Hide(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF5BE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFade(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (UISelectorObject)ToLua.CheckObject<UISelectorObject>(L, 1);
            obj.DOFade((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF5DE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF6028
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onRefresh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISelectorObject)o).onRefresh);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onRefresh on a nil value"); }
    }

    // RVA: 0x1DF61C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UISelectorObject)o).Index);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Index on a nil value"); }
    }

    // RVA: 0x1DF638C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cachedTransform(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISelectorObject)o).cachedTransform);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cachedTransform on a nil value"); }
    }

    // RVA: 0x1DF6538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Alpha(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UISelectorObject)o).Alpha);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Alpha on a nil value"); }
    }

    // RVA: 0x1DF6708
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Scale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UISelectorObject)o).Scale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Scale on a nil value"); }
    }

    // RVA: 0x1DF68D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onRefresh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorObject)o).onRefresh = (UISelectorObject.RefreshDelegate)ToLua.CheckDelegate<UISelectorObject.RefreshDelegate>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onRefresh on a nil value"); }
    }

    // RVA: 0x1DF6AA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorObject)o).Index = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Index on a nil value"); }
    }

    // RVA: 0x1DF6C70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Alpha(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorObject)o).Alpha = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Alpha on a nil value"); }
    }

    // RVA: 0x1DF6E40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Scale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorObject)o).Scale = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Scale on a nil value"); }
    }

    // RVA: 0x1DF7010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UISelectorObject_RefreshDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UISelectorObject.RefreshDelegate>.Create(func)
                : DelegateTraits<UISelectorObject.RefreshDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF7768
    public UISelectorObjectWrap() { }
}
