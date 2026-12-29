// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24AAF84
using System;
using LuaInterface;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_PointerInputModuleWrap
{
    // RVA: 0x24AAD48
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(PointerInputModule), typeof(BaseInputModule), null);
        L.RegFunction("IsPointerOverGameObject", IsPointerOverGameObject);
        L.RegFunction("ToString", ToString);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24AA6F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsPointerOverGameObject(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            PointerInputModule obj = (PointerInputModule)ToLua.CheckObject<PointerInputModule>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            bool ret = obj.IsPointerOverGameObject(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AA914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PointerInputModule obj = (PointerInputModule)ToLua.CheckObject<PointerInputModule>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AAB04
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
