using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using DG.Tweening;

public class UnityEngine_ComponentWrap
{
    // RVA: 0x23DEAF4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Component), typeof(UnityEngine.Object), null);
        L.RegFunction("GetComponent", GetComponent);
        L.RegFunction("TryGetComponent", TryGetComponent);
        L.RegFunction("GetComponentInChildren", GetComponentInChildren);
        L.RegFunction("GetComponentsInChildren", GetComponentsInChildren);
        L.RegFunction("GetComponentInParent", GetComponentInParent);
        L.RegFunction("GetComponentsInParent", GetComponentsInParent);
        L.RegFunction("GetComponents", GetComponents);
        L.RegFunction("CompareTag", CompareTag);
        L.RegFunction("SendMessageUpwards", SendMessageUpwards);
        L.RegFunction("SendMessage", SendMessage);
        L.RegFunction("BroadcastMessage", BroadcastMessage);
        L.RegFunction("DOTogglePause", DOTogglePause);
        L.RegFunction("DOSmoothRewind", DOSmoothRewind);
        L.RegFunction("DORewind", DORewind);
        L.RegFunction("DORestart", DORestart);
        L.RegFunction("DOPlayForward", DOPlayForward);
        L.RegFunction("DOPlayBackwards", DOPlayBackwards);
        L.RegFunction("DOPlay", DOPlay);
        L.RegFunction("DOPause", DOPause);
        L.RegFunction("DOGoto", DOGoto);
        L.RegFunction("DOFlip", DOFlip);
        L.RegFunction("DOKill", DOKill);
        L.RegFunction("DOComplete", DOComplete);
        L.RegFunction("New", _CreateUnityEngine_Component);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("transform", get_transform, null);
        L.RegVar("gameObject", get_gameObject, null);
        L.RegVar("tag", get_tag, set_tag);
        L.EndClass();
    }

    // RVA: 0x23D9BD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Component(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Component.New");
            ToLua.Push(L, new Component());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D9D90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<Type>(L, 2))
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                ToLua.Push(L, obj.GetComponent((Type)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                ToLua.Push(L, obj.GetComponent(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.GetComponent");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DA154
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TryGetComponent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            Component result;
            bool found = obj.TryGetComponent(ToLua.CheckMonoType(L, 2), out result);
            LuaDLL.lua_pushboolean(L, found);
            ToLua.Push(L, result);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DA35C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponentInChildren(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                ToLua.Push(L, obj.GetComponentInChildren(ToLua.CheckMonoType(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                ToLua.Push(L, obj.GetComponentInChildren(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.GetComponentInChildren");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DA694
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponentsInChildren(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                ToLua.Push(L, obj.GetComponentsInChildren(ToLua.CheckMonoType(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                ToLua.Push(L, obj.GetComponentsInChildren(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.GetComponentsInChildren");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DA9CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponentInParent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            ToLua.Push(L, obj.GetComponentInParent(ToLua.CheckMonoType(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DAB98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponentsInParent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                ToLua.Push(L, obj.GetComponentsInParent(ToLua.CheckMonoType(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                ToLua.Push(L, obj.GetComponentsInParent(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.GetComponentsInParent");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DAED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponents(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.GetComponents(ToLua.CheckMonoType(L, 2), (List<Component>)ToLua.CheckObject(L, 3, typeof(List<Component>)));
                return 0;
            }
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                ToLua.Push(L, obj.GetComponents(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.GetComponents");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DB268
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompareTag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            LuaDLL.lua_pushboolean(L, obj.CompareTag(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DB458
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SendMessageUpwards(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.SendMessageUpwards(ToLua.CheckString(L, 2), ToLua.ToVarObject(L, 3), (SendMessageOptions)ToLua.CheckObject(L, 4, typeof(SendMessageOptions)));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<SendMessageOptions>(L, 3))
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.SendMessageUpwards(ToLua.CheckString(L, 2), (SendMessageOptions)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.SendMessageUpwards(ToLua.CheckString(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<object>(L, 3))
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.SendMessageUpwards(ToLua.CheckString(L, 2), ToLua.ToVarObject(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.SendMessageUpwards");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DBA38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SendMessage(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.SendMessage(ToLua.CheckString(L, 2), ToLua.ToVarObject(L, 3), (SendMessageOptions)ToLua.CheckObject(L, 4, typeof(SendMessageOptions)));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<SendMessageOptions>(L, 3))
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.SendMessage(ToLua.CheckString(L, 2), (SendMessageOptions)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.SendMessage(ToLua.CheckString(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<object>(L, 3))
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.SendMessage(ToLua.CheckString(L, 2), ToLua.ToVarObject(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.SendMessage");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DC018
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BroadcastMessage(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.BroadcastMessage(ToLua.CheckString(L, 2), ToLua.ToVarObject(L, 3), (SendMessageOptions)ToLua.CheckObject(L, 4, typeof(SendMessageOptions)));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<SendMessageOptions>(L, 3))
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.BroadcastMessage(ToLua.CheckString(L, 2), (SendMessageOptions)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.BroadcastMessage(ToLua.CheckString(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<object>(L, 3))
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                obj.BroadcastMessage(ToLua.CheckString(L, 2), ToLua.ToVarObject(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.BroadcastMessage");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DC5F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOTogglePause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            LuaDLL.lua_pushinteger(L, obj.DOTogglePause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DC7B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOSmoothRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            LuaDLL.lua_pushinteger(L, obj.DOSmoothRewind());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DC978
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DORewind(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DORewind(true));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.DORewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DCC84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORestart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DORestart(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DORestart(true));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.DORestart");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DCF90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            LuaDLL.lua_pushinteger(L, obj.DOPlayForward());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DD150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            LuaDLL.lua_pushinteger(L, obj.DOPlayBackwards());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DD310
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            LuaDLL.lua_pushinteger(L, obj.DOPlay());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DD4D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            LuaDLL.lua_pushinteger(L, obj.DOPause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DD690
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOGoto(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DOGoto((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DOGoto((float)LuaDLL.luaL_checknumber(L, 2), false));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.DOGoto");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DD9E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFlip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (Component)ToLua.CheckObject<Component>(L, 1);
            LuaDLL.lua_pushinteger(L, obj.DOFlip());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DDBA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOKill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DOKill(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DOKill(false));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.DOKill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DDEB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOComplete(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DOComplete(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var obj = (Component)ToLua.CheckObject<Component>(L, 1);
                LuaDLL.lua_pushinteger(L, obj.DOComplete(false));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Component.DOComplete");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23DE1C0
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

    // RVA: 0x23DE404
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_transform(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Component)o).transform);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index transform on a nil value"); }
    }

    // RVA: 0x23DE5B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_gameObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Component)o).gameObject);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index gameObject on a nil value"); }
    }

    // RVA: 0x23DE76C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_tag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Component)o).tag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index tag on a nil value"); }
    }

    // RVA: 0x23DE940
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_tag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Component)o).tag = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index tag on a nil value"); }
    }

    // RVA: 0x23DF330
    public UnityEngine_ComponentWrap() { }
}
