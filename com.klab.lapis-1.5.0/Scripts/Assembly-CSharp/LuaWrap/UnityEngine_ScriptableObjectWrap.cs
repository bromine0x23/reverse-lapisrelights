// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2416198
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_ScriptableObjectWrap
{
    // RVA: 0x2415FCC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScriptableObject), typeof(UnityEngine.Object), null);
        L.RegFunction("CreateInstance", CreateInstance);
        L.RegFunction("New", _CreateUnityEngine_ScriptableObject);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24158F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_ScriptableObject(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.ScriptableObject.New");
            ToLua.Push(L, new ScriptableObject());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2415AB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreateInstance(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                string arg0 = ToLua.ToString(L, 1);
                ScriptableObject ret = ScriptableObject.CreateInstance(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            else if (count == 1 && TypeChecker.CheckTypes<Type>(L, 1))
            {
                Type arg0 = (Type)ToLua.ToObject(L, 1);
                ScriptableObject ret = ScriptableObject.CreateInstance(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ScriptableObject.CreateInstance");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2415D88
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
