// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25BF400
using System;
using LuaInterface;
using Oz.Framework.SceneModule;

public class Oz_Framework_SceneModule_SceneManagerWrap
{
    // RVA: 0x25BF210
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SceneManager), null, null);
        L.RegFunction("LoadSceneAsync", LoadSceneAsync);
        L.RegFunction("UnloadSceneAsync", UnloadSceneAsync);
        L.RegFunction("SetActiveScene", SetActiveScene);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x25BEB88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadSceneAsync(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            SceneManager.LoadSceneAsync(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BED10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnloadSceneAsync(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            SceneManager.UnloadSceneAsync(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BEE50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetActiveScene(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            bool ret = SceneManager.SetActiveScene(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BEFCC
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
