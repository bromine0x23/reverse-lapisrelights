using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;

public class UnityEngine_GameObjectWrap
{
    // RVA: 0x24BF6C4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(GameObject), typeof(UnityEngine.Object), null);
        L.RegFunction("CreatePrimitive", CreatePrimitive);
        L.RegFunction("GetComponent", GetComponent);
        L.RegFunction("GetComponentInChildren", GetComponentInChildren);
        L.RegFunction("GetComponentInParent", GetComponentInParent);
        L.RegFunction("GetComponents", GetComponents);
        L.RegFunction("GetComponentsInChildren", GetComponentsInChildren);
        L.RegFunction("GetComponentsInParent", GetComponentsInParent);
        L.RegFunction("TryGetComponent", TryGetComponent);
        L.RegFunction("FindWithTag", FindWithTag);
        L.RegFunction("SetActive", SetActive);
        L.RegFunction("CompareTag", CompareTag);
        L.RegFunction("FindGameObjectWithTag", FindGameObjectWithTag);
        L.RegFunction("FindGameObjectsWithTag", FindGameObjectsWithTag);
        L.RegFunction("Find", Find);
        L.RegFunction("AddComponent", AddComponent);
        L.RegFunction("BroadcastMessage", BroadcastMessage);
        L.RegFunction("SendMessageUpwards", SendMessageUpwards);
        L.RegFunction("SendMessage", SendMessage);
        L.RegFunction("New", _CreateUnityEngine_GameObject);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("transform", get_transform, null);
        L.RegVar("layer", get_layer, set_layer);
        L.RegVar("activeSelf", get_activeSelf, null);
        L.RegVar("activeInHierarchy", get_activeInHierarchy, null);
        L.RegVar("isStatic", get_isStatic, set_isStatic);
        L.RegVar("tag", get_tag, set_tag);
        L.RegVar("scene", get_scene, null);
        L.RegVar("sceneCullingMask", get_sceneCullingMask, null);
        L.RegVar("gameObject", get_gameObject, null);
        L.EndClass();
    }

    // RVA: 0x24B9388
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_GameObject(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            GameObject obj;
            if (count == 0)
                obj = new GameObject();
            else if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
                obj = new GameObject(ToLua.ToString(L, 1));
            else if (TypeChecker.CheckTypes<string>(L, 1) && TypeChecker.CheckParamsType<Type>(L, 2, count - 1))
                obj = new GameObject(ToLua.ToString(L, 1), ToLua.ToParamsObject<Type>(L, 2, count - 1));
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.GameObject.New");
            ToLua.PushSealed(L, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B9744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreatePrimitive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.PushSealed(L, GameObject.CreatePrimitive((PrimitiveType)ToLua.CheckObject(L, 1, typeof(PrimitiveType))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B991C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<Type>(L, 2))
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                ToLua.Push(L, obj.GetComponent((Type)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                ToLua.Push(L, obj.GetComponent(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.GameObject.GetComponent");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B9D18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponentInChildren(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                ToLua.Push(L, obj.GetComponentInChildren(ToLua.CheckMonoType(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                ToLua.Push(L, obj.GetComponentInChildren(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.GameObject.GetComponentInChildren");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BA090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponentInParent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            ToLua.Push(L, obj.GetComponentInParent(ToLua.CheckMonoType(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BA27C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponents(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                obj.GetComponents(ToLua.CheckMonoType(L, 2), (List<Component>)ToLua.CheckObject(L, 3, typeof(List<Component>)));
                return 0;
            }
            if (count == 2)
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                ToLua.Push(L, obj.GetComponents(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.GameObject.GetComponents");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BA620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponentsInChildren(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                ToLua.Push(L, obj.GetComponentsInChildren(ToLua.CheckMonoType(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                ToLua.Push(L, obj.GetComponentsInChildren(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.GameObject.GetComponentsInChildren");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BA998
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponentsInParent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                ToLua.Push(L, obj.GetComponentsInParent(ToLua.CheckMonoType(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                ToLua.Push(L, obj.GetComponentsInParent(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.GameObject.GetComponentsInParent");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BAD10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TryGetComponent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            Component result;
            bool found = obj.TryGetComponent(ToLua.CheckMonoType(L, 2), out result);
            LuaDLL.lua_pushboolean(L, found);
            ToLua.Push(L, result);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BAF38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindWithTag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.PushSealed(L, GameObject.FindWithTag(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BB098
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetActive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            obj.SetActive(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BB28C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompareTag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            LuaDLL.lua_pushboolean(L, obj.CompareTag(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BB49C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindGameObjectWithTag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.PushSealed(L, GameObject.FindGameObjectWithTag(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BB5FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindGameObjectsWithTag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.Push(L, GameObject.FindGameObjectsWithTag(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BB754
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.PushSealed(L, GameObject.Find(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BB8B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddComponent(IntPtr L)
    {
        try
        {
            IntPtr previous = LuaException.L;
            LuaException.InstantiateCount++;
            LuaException.L = L;
            try
            {
                ToLua.CheckArgsCount(L, 2);
                var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                Component result = obj.AddComponent(ToLua.CheckMonoType(L, 2));
                if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                {
                    string error = LuaDLL.lua_tostring(L, -1);
                    LuaDLL.lua_pop(L, 1);
                    throw new LuaException(error, LuaException.GetLastError());
                }
                ToLua.Push(L, result);
                return 1;
            }
            finally
            {
                LuaException.L = previous;
                LuaException.InstantiateCount--;
            }
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BBCBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BroadcastMessage(IntPtr L)
    {
        try
        {
            IntPtr previous = LuaException.L;
            LuaException.SendMsgCount++;
            LuaException.L = L;
            try
            {
                int count = LuaDLL.lua_gettop(L);
                if (count == 4 && TypeChecker.CheckTypes<string, object, SendMessageOptions>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.BroadcastMessage(ToLua.ToString(L, 2), ToLua.ToVarObject(L, 3), (SendMessageOptions)ToLua.ToObject(L, 4));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
                if (count == 3 && TypeChecker.CheckTypes<string, SendMessageOptions>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.BroadcastMessage(ToLua.ToString(L, 2), (SendMessageOptions)ToLua.ToObject(L, 3));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
                if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.BroadcastMessage(ToLua.ToString(L, 2));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
                if (count == 3 && TypeChecker.CheckTypes<string, object>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.BroadcastMessage(ToLua.ToString(L, 2), ToLua.ToVarObject(L, 3));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
            }
            finally
            {
                LuaException.SendMsgCount--;
                LuaException.L = previous;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.GameObject.BroadcastMessage");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BC89C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SendMessageUpwards(IntPtr L)
    {
        try
        {
            IntPtr previous = LuaException.L;
            LuaException.SendMsgCount++;
            LuaException.L = L;
            try
            {
                int count = LuaDLL.lua_gettop(L);
                if (count == 4 && TypeChecker.CheckTypes<string, object, SendMessageOptions>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.SendMessageUpwards(ToLua.ToString(L, 2), ToLua.ToVarObject(L, 3), (SendMessageOptions)ToLua.ToObject(L, 4));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
                if (count == 3 && TypeChecker.CheckTypes<string, SendMessageOptions>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.SendMessageUpwards(ToLua.ToString(L, 2), (SendMessageOptions)ToLua.ToObject(L, 3));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
                if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.SendMessageUpwards(ToLua.ToString(L, 2));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
                if (count == 3 && TypeChecker.CheckTypes<string, object>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.SendMessageUpwards(ToLua.ToString(L, 2), ToLua.ToVarObject(L, 3));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
            }
            finally
            {
                LuaException.SendMsgCount--;
                LuaException.L = previous;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.GameObject.SendMessageUpwards");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BD47C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SendMessage(IntPtr L)
    {
        try
        {
            IntPtr previous = LuaException.L;
            LuaException.SendMsgCount++;
            LuaException.L = L;
            try
            {
                int count = LuaDLL.lua_gettop(L);
                if (count == 4 && TypeChecker.CheckTypes<string, object, SendMessageOptions>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.SendMessage(ToLua.ToString(L, 2), ToLua.ToVarObject(L, 3), (SendMessageOptions)ToLua.ToObject(L, 4));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
                if (count == 3 && TypeChecker.CheckTypes<string, SendMessageOptions>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.SendMessage(ToLua.ToString(L, 2), (SendMessageOptions)ToLua.ToObject(L, 3));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
                if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.SendMessage(ToLua.ToString(L, 2));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
                if (count == 3 && TypeChecker.CheckTypes<string, object>(L, 2))
                {
                    var obj = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                    obj.SendMessage(ToLua.ToString(L, 2), ToLua.ToVarObject(L, 3));
                    if (LuaDLL.lua_toboolean(L, LuaDLL.lua_upvalueindex(1)))
                    {
                        string error = LuaDLL.lua_tostring(L, -1);
                        LuaDLL.lua_pop(L, 1);
                        throw new LuaException(error, LuaException.GetLastError());
                    }
                    return 0;
                }
            }
            finally
            {
                LuaException.SendMsgCount--;
                LuaException.L = previous;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.GameObject.SendMessage");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BE05C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24BE2A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_transform(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((GameObject)o).transform);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index transform on a nil value"); }
    }

    // RVA: 0x24BE434
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((GameObject)o).layer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index layer on a nil value"); }
    }

    // RVA: 0x24BE5EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_activeSelf(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((GameObject)o).activeSelf);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index activeSelf on a nil value"); }
    }

    // RVA: 0x24BE7A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_activeInHierarchy(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((GameObject)o).activeInHierarchy);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index activeInHierarchy on a nil value"); }
    }

    // RVA: 0x24BE95C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isStatic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((GameObject)o).isStatic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isStatic on a nil value"); }
    }

    // RVA: 0x24BEB14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_tag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((GameObject)o).tag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index tag on a nil value"); }
    }

    // RVA: 0x24BECCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scene(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((GameObject)o).scene);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scene on a nil value"); }
    }

    // RVA: 0x24BEE68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sceneCullingMask(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.tolua_pushuint64(L, ((GameObject)o).sceneCullingMask);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sceneCullingMask on a nil value"); }
    }

    // RVA: 0x24BF020
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_gameObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((GameObject)o).gameObject);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index gameObject on a nil value"); }
    }

    // RVA: 0x24BF1BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_layer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GameObject)o).layer = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index layer on a nil value"); }
    }

    // RVA: 0x24BF374
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isStatic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GameObject)o).isStatic = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isStatic on a nil value"); }
    }

    // RVA: 0x24BF52C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_tag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GameObject)o).tag = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index tag on a nil value"); }
    }

    // RVA: 0x24BFFA0
    public UnityEngine_GameObjectWrap() { }
}
