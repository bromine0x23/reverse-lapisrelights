// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16A17BC
using System;
using LuaInterface;

public class NoHeelWrap
{
    // RVA: 0x16A1608
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(NoHeel), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("noHeel", get_noHeel, set_noHeel);
        L.EndClass();
    }

    // RVA: 0x16A1030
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

    // RVA: 0x16A1274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_noHeel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((NoHeel)o).noHeel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index noHeel on a nil value"); }
    }

    // RVA: 0x16A143C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_noHeel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((NoHeel)o).noHeel = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index noHeel on a nil value"); }
    }
}
