using System;
using LuaInterface;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnityEngine_ObjectWrap
{
    // RVA: 0x2329808
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Object), typeof(object), null);
        L.RegFunction("FindObjectsOfType", FindObjectsOfType);
        L.RegFunction("DontDestroyOnLoad", DontDestroyOnLoad);
        L.RegFunction("ToString", ToString);
        L.RegFunction("GetInstanceID", GetInstanceID);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("Equals", Equals);
        L.RegFunction("FindObjectOfType", FindObjectOfType);
        L.RegFunction("Instantiate", Instantiate);
        L.RegFunction("DestroyImmediate", DestroyImmediate);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("New", _CreateUnityEngine_Object);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("name", get_name, set_name);
        L.RegVar("hideFlags", get_hideFlags, set_hideFlags);
        L.EndClass();
    }

    // RVA: 0x2326ABC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Object(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Object.New");
            ToLua.Push(L, new Object());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2326C74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindObjectsOfType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.Push(L, Object.FindObjectsOfType(ToLua.CheckMonoType(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2326DF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DontDestroyOnLoad(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Object.DontDestroyOnLoad((Object)ToLua.CheckObject<Object>(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2326FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Object target = (Object)ToLua.CheckObject<Object>(L, 1);
            LuaDLL.lua_pushstring(L, target.ToString());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232719C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInstanceID(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Object target = (Object)ToLua.CheckObject<Object>(L, 1);
            LuaDLL.lua_pushinteger(L, target.GetInstanceID());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2327360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Object target = (Object)ToLua.CheckObject<Object>(L, 1);
            LuaDLL.lua_pushinteger(L, target.GetHashCode());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2327550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Object target = (Object)ToLua.CheckObject<Object>(L, 1);
            object value = ToLua.ToVarObject(L, 2);
            LuaDLL.lua_pushboolean(L, target != null ? target.Equals(value) : value == null);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2327788
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindObjectOfType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.Push(L, Object.FindObjectOfType(ToLua.CheckMonoType(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2327908
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Object a = (Object)ToLua.ToObject(L, 1);
            Object b = (Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2327B4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Instantiate(IntPtr L)
    {
        try
        {
            IntPtr previous = LuaException.L;
            LuaException.InstantiateCount++;
            LuaException.L = L;
            try
            {
                int count = LuaDLL.lua_gettop(L);
                Object clone = null;
                if (count == 1)
                    clone = Object.Instantiate((Object)ToLua.CheckObject<Object>(L, 1));
                else if (count == 2)
                    clone = Object.Instantiate((Object)ToLua.CheckObject<Object>(L, 1), (Transform)ToLua.CheckObject<Transform>(L, 2));
                else if (count == 3 && TypeChecker.CheckTypes<Vector3, Quaternion>(L, 2))
                    clone = Object.Instantiate((Object)ToLua.CheckObject<Object>(L, 1), ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3));
                else if (count == 3 && TypeChecker.CheckTypes<Transform, bool>(L, 2))
                    clone = Object.Instantiate((Object)ToLua.CheckObject<Object>(L, 1), (Transform)ToLua.ToObject(L, 2), LuaDLL.lua_toboolean(L, 3));
                else if (count == 4)
                    clone = Object.Instantiate((Object)ToLua.CheckObject<Object>(L, 1), ToLua.CheckVector3(L, 2), ToLua.CheckQuaternion(L, 3),
                        (Transform)ToLua.CheckObject<Transform>(L, 4));
                else
                    count = 0;

                if (count != 0)
                {
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string message = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(message, LuaException.GetLastError());
                    }
                    ToLua.Push(L, clone);
                    return 1;
                }
            }
            finally
            {
                LuaException.L = previous;
                LuaException.InstantiateCount--;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Object.Instantiate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2328A68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DestroyImmediate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var target = (Object)ToLua.CheckObject<Object>(L, 1);
                bool allow = LuaDLL.luaL_checkboolean(L, 2);
                ToLua.Destroy(L);
                Object.DestroyImmediate(target, allow);
                return 0;
            }
            if (count == 1)
            {
                var target = (Object)ToLua.CheckObject<Object>(L, 1);
                ToLua.Destroy(L);
                Object.DestroyImmediate(target);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Object.DestroyImmediate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2328DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                float time = (float)LuaDLL.luaL_checknumber(L, 2);
                int id = LuaDLL.tolua_rawnetobj(L, 1);
                LuaState.GetTranslator(L).DelayDestroy(id, time);
                return 0;
            }
            if (count == 1)
            {
                var target = (Object)ToLua.CheckObject<Object>(L, 1);
                ToLua.Destroy(L);
                Object.Destroy(target);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Object.Destroy");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2329090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_name(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Object)o).name);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index name on a nil value"); }
    }

    // RVA: 0x2329264
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hideFlags(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Object)o).hideFlags);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hideFlags on a nil value"); }
    }

    // RVA: 0x2329430
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_name(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Object)o).name = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index name on a nil value"); }
    }

    // RVA: 0x23295E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hideFlags(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Object)o).hideFlags = (HideFlags)ToLua.CheckObject(L, 2, typeof(HideFlags));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hideFlags on a nil value"); }
    }

    // RVA: 0x2329CE4
    public UnityEngine_ObjectWrap() { }
}
