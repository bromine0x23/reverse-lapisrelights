// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x18069F4
using System;
using LuaInterface;
using UnityEngine;

public class HeadAttributeWrap
{
    // RVA: 0x1806828
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(HeadAttribute), typeof(MonoBehaviour), null);
        L.RegFunction("Init", Init);
        L.RegFunction("SetOffset", SetOffset);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1806170
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            HeadAttribute obj = (HeadAttribute)ToLua.CheckObject<HeadAttribute>(L, 1);
            Camera arg0 = (Camera)ToLua.CheckObject(L, 2, typeof(Camera));
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 3);
            obj.Init(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18063F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetOffset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            HeadAttribute obj = (HeadAttribute)ToLua.CheckObject<HeadAttribute>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.SetOffset(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x18065E4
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
