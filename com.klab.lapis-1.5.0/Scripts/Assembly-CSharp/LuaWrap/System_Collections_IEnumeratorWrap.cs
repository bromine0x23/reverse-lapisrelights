// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  System_Collections_IEnumeratorWrap
//  来源：dump_model.json + IDA ARM64（0x1E6BAA8 / 0x1E6B4F8 / 0x1E6B6E0 / 0x1E6B890）
// =============================================================================

using System;
using System.Collections;
using LuaInterface;

public class System_Collections_IEnumeratorWrap
{
    // RVA: 0x1E6BAA8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(IEnumerator), null, null);
        L.RegFunction("MoveNext", MoveNext);
        L.RegFunction("Reset", Reset);
        L.RegVar("Current", get_Current, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1E6B4F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MoveNext(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            IEnumerator iter = ToLua.CheckIter(L, 1);
            LuaDLL.lua_pushboolean(L, iter.MoveNext());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6B6E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            IEnumerator iter = ToLua.CheckIter(L, 1);
            iter.Reset();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6B890
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Current(IntPtr L)
    {
        try
        {
            object obj = ToLua.ToObject(L, 1);
            IEnumerator iter = obj as IEnumerator;
            ToLua.Push(L, iter.Current);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6BC1C
    public System_Collections_IEnumeratorWrap() { }
}
