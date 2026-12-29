// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2397F14
using System;
using LuaInterface;
using Oz.Framework.EffectModule;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;

public class Oz_Framework_EffectModule_EffectManagerWrap
{
    // RVA: 0x2397BA4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EffectManager), null, null);
        L.RegFunction("Prewarm", Prewarm);
        L.RegFunction("PrewarmInternal", PrewarmInternal);
        L.RegFunction("Clear", Clear);
        L.RegFunction("ClearInternal", ClearInternal);
        L.RegFunction("Alloc", Alloc);
        L.RegFunction("Attach", Attach);
        L.RegFunction("Free", Free);
        L.RegFunction("FreeInternal", FreeInternal);
        L.RegFunction("DelayFree", DelayFree);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x2395B64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Prewarm(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AssetRef arg0 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            EffectManager.Prewarm(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2395D34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PrewarmInternal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            EffectManager obj = (EffectManager)ToLua.CheckObject<EffectManager>(L, 1);
            AssetRef arg1 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 2);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.PrewarmInternal(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2395F6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 0)
            {
                EffectManager.Clear();
                return 0;
            }
            else if (count == 1 && TypeChecker.CheckTypes<AssetRef>(L, 1))
            {
                AssetRef arg0 = (AssetRef)ToLua.ToObject(L, 1);
                EffectManager.Clear(arg0);
                return 0;
            }
            else if (count == 1 && TypeChecker.CheckTypes<GameObject>(L, 1))
            {
                GameObject arg0 = (GameObject)ToLua.ToObject(L, 1);
                EffectManager.Clear(arg0);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.EffectModule.EffectManager.Clear");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2396248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearInternal(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                EffectManager obj = (EffectManager)ToLua.CheckObject<EffectManager>(L, 1);
                obj.ClearInternal();
                return 0;
            }
            else if (count == 2)
            {
                EffectManager obj = (EffectManager)ToLua.CheckObject<EffectManager>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                obj.ClearInternal(arg0);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.EffectModule.EffectManager.ClearInternal");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2396510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Alloc(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                AssetRef arg0 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
                int ret = EffectManager.Alloc(arg0, arg1);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Transform, float>(L, 2))
            {
                AssetRef arg0 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
                Transform arg1 = (Transform)ToLua.ToObject(L, 2);
                float arg2 = (float)LuaDLL.lua_tonumber(L, 3);
                int ret = EffectManager.Alloc(arg0, arg1, arg2);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Vector3, float>(L, 2))
            {
                AssetRef arg0 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
                Vector3 arg1 = ToLua.ToVector3(L, 2);
                float arg2 = (float)LuaDLL.lua_tonumber(L, 3);
                int ret = EffectManager.Alloc(arg0, arg1, arg2);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            else if (count == 4 && TypeChecker.CheckTypes<Vector3, float, float>(L, 2))
            {
                AssetRef arg0 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
                Vector3 arg1 = ToLua.ToVector3(L, 2);
                float arg2 = (float)LuaDLL.lua_tonumber(L, 3);
                float arg3 = (float)LuaDLL.lua_tonumber(L, 4);
                int ret = EffectManager.Alloc(arg0, arg1, arg2, arg3);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            else if (count == 4 && TypeChecker.CheckTypes<Vector3, Quaternion, float>(L, 2))
            {
                AssetRef arg0 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
                Vector3 arg1 = ToLua.ToVector3(L, 2);
                Quaternion arg2 = ToLua.ToQuaternion(L, 3);
                float arg3 = (float)LuaDLL.lua_tonumber(L, 4);
                int ret = EffectManager.Alloc(arg0, arg1, arg2, arg3);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            else if (count == 4 && TypeChecker.CheckTypes<Transform, Vector3, float>(L, 2))
            {
                AssetRef arg0 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
                Transform arg1 = (Transform)ToLua.ToObject(L, 2);
                Vector3 arg2 = ToLua.ToVector3(L, 3);
                float arg3 = (float)LuaDLL.lua_tonumber(L, 4);
                int ret = EffectManager.Alloc(arg0, arg1, arg2, arg3);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            else if (count == 5)
            {
                AssetRef arg0 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
                Vector3 arg1 = ToLua.ToVector3(L, 2);
                Quaternion arg2 = ToLua.ToQuaternion(L, 3);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 4);
                float arg4 = (float)LuaDLL.luaL_checknumber(L, 5);
                int ret = EffectManager.Alloc(arg0, arg1, arg2, arg3, arg4);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.EffectModule.EffectManager.Alloc");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2397054
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Attach(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                EffectManager.Attach(arg0, arg1);
                return 0;
            }
            else if (count == 5)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                Vector3 arg2 = ToLua.ToVector3(L, 3);
                Quaternion arg3 = ToLua.ToQuaternion(L, 4);
                float arg4 = (float)LuaDLL.luaL_checknumber(L, 5);
                EffectManager.Attach(arg0, arg1, arg2, arg3, arg4);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.EffectModule.EffectManager.Attach");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2397408
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Free(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            EffectManager.Free(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2397570
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FreeInternal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EffectManager obj = (EffectManager)ToLua.CheckObject<EffectManager>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.FreeInternal(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2397744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DelayFree(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                EffectManager.DelayFree(arg0);
                return 0;
            }
            else if (count == 2)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
                EffectManager.DelayFree(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.EffectModule.EffectManager.DelayFree");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2397960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var left = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var right = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, left == right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
