// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1722DB0
using System;
using LuaInterface;
using UnityEngine;

public class UIHornWrap
{
    // RVA: 0x1722BE4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIHorn), typeof(MonoBehaviour), null);
        L.RegFunction("Init", Init);
        L.RegFunction("InitByRectWidth", InitByRectWidth);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x17225A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UIHorn obj = (UIHorn)ToLua.CheckObject<UIHorn>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.Init(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17227A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InitByRectWidth(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UIHorn obj = (UIHorn)ToLua.CheckObject<UIHorn>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.InitByRectWidth(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17229A0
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

    // RVA: 0x1722DB0
    public UIHornWrap()
    {
    }
}
