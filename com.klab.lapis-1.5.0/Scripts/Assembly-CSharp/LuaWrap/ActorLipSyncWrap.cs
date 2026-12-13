// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x163A888
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class ActorLipSyncWrap
{
    // RVA: 0x163A504
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ActorLipSync), typeof(Module), null);
        L.RegFunction("Get", Get);
        L.RegFunction("Init", Init);
        L.RegFunction("AddByPath", AddByPath);
        L.RegFunction("Play", Play);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("LipJson", get_LipJson, set_LipJson);
        L.RegVar("LipJsons", get_LipJsons, set_LipJsons);
        L.RegVar("datas", get_datas, set_datas);
        L.EndClass();
    }

    // RVA: 0x1638ECC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Get(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (ActorLipSync)ToLua.CheckObject<ActorLipSync>(L, 1);
            ToLua.PushSealed(L, obj.Get(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x163909C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                var obj = (ActorLipSync)ToLua.CheckObject<ActorLipSync>(L, 1);
                obj.Init(ToLua.ToString(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<TextAsset>(L, 2))
            {
                var obj = (ActorLipSync)ToLua.CheckObject<ActorLipSync>(L, 1);
                obj.Init((TextAsset)ToLua.ToObject(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: ActorLipSync.Init");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1639424
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddByPath(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (ActorLipSync)ToLua.CheckObject<ActorLipSync>(L, 1);
            obj.AddByPath(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16395D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (ActorLipSync)ToLua.CheckObject<ActorLipSync>(L, 1);
            var actor = (Actor)ToLua.CheckObject<Actor>(L, 2);
            obj.Play(actor, ToLua.CheckString(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16397E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object left = ToLua.ToObject(L, 1);
            object right = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)left == (UnityEngine.Object)right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1639A28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LipJson(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ActorLipSync)o).LipJson);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LipJson on a nil value"); }
    }

    // RVA: 0x1639BC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LipJsons(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ActorLipSync)o).LipJsons);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LipJsons on a nil value"); }
    }

    // RVA: 0x1639D70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_datas(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ActorLipSync)o).datas);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index datas on a nil value"); }
    }

    // RVA: 0x1639F10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LipJson(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (TextAsset)ToLua.CheckObject<TextAsset>(L, 2);
            ((ActorLipSync)o).LipJson = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LipJson on a nil value"); }
    }

    // RVA: 0x163A0F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LipJsons(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (List<TextAsset>)ToLua.CheckObject(L, 2, typeof(List<TextAsset>));
            ((ActorLipSync)o).LipJsons = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LipJsons on a nil value"); }
    }

    // RVA: 0x163A31C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_datas(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (StoryLipSyncData)ToLua.CheckObject<StoryLipSyncData>(L, 2);
            ((ActorLipSync)o).datas = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index datas on a nil value"); }
    }
}
