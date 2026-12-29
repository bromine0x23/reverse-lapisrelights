// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x133B8CC
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class LipSyncWrap
{
    // RVA: 0x133B4B0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LipSync), typeof(object), null);
        L.RegFunction("SetBlendShapeList", SetBlendShapeList);
        L.RegFunction("OnStart", OnStart);
        L.RegFunction("OnEnd", OnEnd);
        L.RegFunction("OnUpdate", OnUpdate);
        L.RegFunction("SetLipSyncParameter", SetLipSyncParameter);
        L.RegFunction("OnLipMarker", OnLipMarker);
        L.RegFunction("SetData", SetData);
        L.RegFunction("New", _CreateLipSync);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("PositionToSecond", get_PositionToSecond, null);
        L.RegVar("LipSyncEnabled", get_LipSyncEnabled, null);
        L.RegVar("LipFullSize", get_LipFullSize, null);
        L.RegVar("LipHalfSize", get_LipHalfSize, null);
        L.EndClass();
    }

    // RVA: 0x1339CF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateLipSync(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 1)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: LipSync.New");
            SkinnedMeshRenderer arg0 = (SkinnedMeshRenderer)ToLua.CheckObject<SkinnedMeshRenderer>(L, 1);
            LipSync o = new LipSync(arg0);
            ToLua.PushObject(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1339F14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBlendShapeList(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            LipSync obj = (LipSync)ToLua.CheckObject<LipSync>(L, 1);
            BlendWeight[] arg0 = ToLua.CheckObjectArray<BlendWeight>(L, 2);
            BlendWeight[] arg1 = ToLua.CheckObjectArray<BlendWeight>(L, 3);
            BlendWeight[] arg2 = ToLua.CheckObjectArray<BlendWeight>(L, 4);
            obj.SetBlendShapeList(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133A10C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnStart(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LipSync obj = (LipSync)ToLua.CheckObject<LipSync>(L, 1);
            obj.OnStart();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133A294
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEnd(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LipSync obj = (LipSync)ToLua.CheckObject<LipSync>(L, 1);
            obj.OnEnd();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133A418
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LipSync obj = (LipSync)ToLua.CheckObject<LipSync>(L, 1);
            obj.OnUpdate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133A59C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLipSyncParameter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LipSync obj = (LipSync)ToLua.CheckObject<LipSync>(L, 1);
            obj.SetLipSyncParameter((float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133A76C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnLipMarker(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            LipSync obj = (LipSync)ToLua.CheckObject<LipSync>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.OnLipMarker(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133A958
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LipSync obj = (LipSync)ToLua.CheckObject<LipSync>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                obj.SetData(arg0);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<bool>(L, 3))
            {
                LipSync obj = (LipSync)ToLua.CheckObject<LipSync>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                bool arg1 = LuaDLL.lua_toboolean(L, 3);
                obj.SetData(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<List<LipSync.LipsyncData>>(L, 3))
            {
                LipSync obj = (LipSync)ToLua.CheckObject<LipSync>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                List<LipSync.LipsyncData> arg1 = (List<LipSync.LipsyncData>)ToLua.ToObject(L, 3);
                obj.SetData(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: LipSync.SetData");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133ADE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PositionToSecond(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, LipSync.PositionToSecond);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133AF48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LipSyncEnabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((LipSync)o).LipSyncEnabled);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LipSyncEnabled on a nil value"); }
    }

    // RVA: 0x133B110
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LipFullSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((LipSync)o).LipFullSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LipFullSize on a nil value"); }
    }

    // RVA: 0x133B2E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LipHalfSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((LipSync)o).LipHalfSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LipHalfSize on a nil value"); }
    }
}
