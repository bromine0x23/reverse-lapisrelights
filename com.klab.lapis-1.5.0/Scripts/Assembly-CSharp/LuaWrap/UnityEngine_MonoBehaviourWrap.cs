// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2326AB4
using System;
using System.Collections;
using LuaInterface;
using UnityEngine;

public class UnityEngine_MonoBehaviourWrap
{
    // RVA: 0x2326700
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MonoBehaviour), typeof(Behaviour), null);
        L.RegFunction("IsInvoking", IsInvoking);
        L.RegFunction("CancelInvoke", CancelInvoke);
        L.RegFunction("Invoke", Invoke);
        L.RegFunction("InvokeRepeating", InvokeRepeating);
        L.RegFunction("StartCoroutine", StartCoroutine);
        L.RegFunction("StopCoroutine", StopCoroutine);
        L.RegFunction("StopAllCoroutines", StopAllCoroutines);
        L.RegFunction("print", print);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("useGUILayout", get_useGUILayout, set_useGUILayout);
        L.EndClass();
    }

    // RVA: 0x2324B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsInvoking(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                bool ret = obj.IsInvoking(arg0);
                LuaDLL.lua_pushboolean(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                bool ret = obj.IsInvoking();
                LuaDLL.lua_pushboolean(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.MonoBehaviour.IsInvoking");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2324E20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CancelInvoke(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                obj.CancelInvoke(arg0);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                obj.CancelInvoke();
                return 0;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.MonoBehaviour.CancelInvoke");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23250D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Invoke(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.Invoke(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23252C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InvokeRepeating(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
            obj.InvokeRepeating(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23254DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StartCoroutine(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 3)
            {
                MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                object arg1 = ToLua.ToVarObject(L, 3);
                Coroutine ret = obj.StartCoroutine(arg0, arg1);
                ToLua.PushSealed(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                if (TypeChecker.CheckTypes<IEnumerator>(L, 2))
                {
                    MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                    IEnumerator arg0 = (IEnumerator)ToLua.ToObject(L, 2);
                    Coroutine ret = obj.StartCoroutine(arg0);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
                else
                {
                    MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                    string arg0 = ToLua.CheckString(L, 2);
                    Coroutine ret = obj.StartCoroutine(arg0);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.MonoBehaviour.StartCoroutine");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23259A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopCoroutine(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                if (TypeChecker.CheckTypes<IEnumerator>(L, 2))
                {
                    MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                    IEnumerator arg0 = (IEnumerator)ToLua.ToObject(L, 2);
                    obj.StopCoroutine(arg0);
                    return 0;
                }
                else if (TypeChecker.CheckTypes<Coroutine>(L, 2))
                {
                    MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                    Coroutine arg0 = (Coroutine)ToLua.ToObject(L, 2);
                    obj.StopCoroutine(arg0);
                    return 0;
                }
                else
                {
                    MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
                    string arg0 = ToLua.CheckString(L, 2);
                    obj.StopCoroutine(arg0);
                    return 0;
                }
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.MonoBehaviour.StopCoroutine");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2325E4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopAllCoroutines(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
            obj.StopAllCoroutines();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2325FD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int print(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object arg0 = ToLua.ToVarObject(L, 1);
            MonoBehaviour.print(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2326114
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

    // RVA: 0x2326358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useGUILayout(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((MonoBehaviour)o).useGUILayout;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index useGUILayout on a nil value"); }
    }

    // RVA: 0x232652C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useGUILayout(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MonoBehaviour)o).useGUILayout = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index useGUILayout on a nil value"); }
    }

}
