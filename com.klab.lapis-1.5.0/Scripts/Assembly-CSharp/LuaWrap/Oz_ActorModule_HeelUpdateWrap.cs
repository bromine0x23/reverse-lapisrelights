// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20994A8
using System;
using LuaInterface;
using Oz.ActorModule;

public class Oz_ActorModule_HeelUpdateWrap
{
    // RVA: 0x209921C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(HeelUpdate), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("Init", Init);
        L.RegFunction("Apply", Apply);
        L.RegFunction("ApplyFootAngle", ApplyFootAngle);
        L.RegFunction("ApplyFootHeight", ApplyFootHeight);
        L.RegFunction("CustomLateUpdate", CustomLateUpdate);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x20986BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            HeelUpdate obj = (HeelUpdate)ToLua.CheckObject<HeelUpdate>(L, 1);
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 2);
            obj.Init(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20988B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Apply(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            HeelUpdate obj = (HeelUpdate)ToLua.CheckObject<HeelUpdate>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.Apply(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2098AB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyFootAngle(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            HeelUpdate obj = (HeelUpdate)ToLua.CheckObject<HeelUpdate>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.ApplyFootAngle(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2098C84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyFootHeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            HeelUpdate obj = (HeelUpdate)ToLua.CheckObject<HeelUpdate>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.ApplyFootHeight(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2098E50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CustomLateUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            HeelUpdate obj = (HeelUpdate)ToLua.CheckObject<HeelUpdate>(L, 1);
            obj.CustomLateUpdate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2098FD8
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
