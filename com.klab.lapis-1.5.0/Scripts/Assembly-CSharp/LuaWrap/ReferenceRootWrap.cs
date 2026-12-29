// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B76D24
using System;
using System.Collections.Generic;
using LuaInterface;

public class ReferenceRootWrap
{
    // RVA: 0x1B7689C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ReferenceRoot), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("CollectRefrence", CollectRefrence);
        L.RegFunction("Put", Put);
        L.RegFunction("Get", Get);
        L.RegFunction("GetDynamic", GetDynamic);
        L.RegFunction("AddReference", AddReference);
        L.RegFunction("AddMissingReferenceGUID", AddMissingReferenceGUID);
        L.RegFunction("SetDynamicName", SetDynamicName);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Refrences", get_Refrences, set_Refrences);
        L.RegVar("dic", get_dic, set_dic);
        L.RegVar("DynamicNameDic", get_DynamicNameDic, set_DynamicNameDic);
        L.RegVar("Instance", get_Instance, null);
        L.EndClass();
    }

    // RVA: 0x1B73D4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CollectRefrence(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ReferenceRoot obj = (ReferenceRoot)ToLua.CheckObject<ReferenceRoot>(L, 1);
            obj.CollectRefrence();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B73ED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Put(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ReferenceRoot obj = (ReferenceRoot)ToLua.CheckObject<ReferenceRoot>(L, 1);
                ReferenceObject arg0 = (ReferenceObject)ToLua.CheckObject<ReferenceObject>(L, 2);
                LuaDLL.lua_pushboolean(L, obj.Put(arg0));
                return 1;
            }
            else if (count == 3)
            {
                ReferenceRoot obj = (ReferenceRoot)ToLua.CheckObject<ReferenceRoot>(L, 1);
                ReferenceObject arg0 = (ReferenceObject)ToLua.CheckObject<ReferenceObject>(L, 2);
                Action<ReferenceObject, ReferenceObject> arg1 =
                    (Action<ReferenceObject, ReferenceObject>)ToLua.CheckDelegate<Action<ReferenceObject, ReferenceObject>>(L, 3);
                LuaDLL.lua_pushboolean(L, obj.Put(arg0, arg1));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: ReferenceRoot.Put");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B742D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Get(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<SceneReference>(L, 2))
            {
                ReferenceRoot obj = (ReferenceRoot)ToLua.CheckObject<ReferenceRoot>(L, 1);
                SceneReference arg0 = (SceneReference)ToLua.ToObject(L, 2);
                ToLua.Push(L, obj.Get(arg0));
                return 1;
            }
            else if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                ReferenceRoot obj = (ReferenceRoot)ToLua.CheckObject<ReferenceRoot>(L, 1);
                string arg0 = ToLua.ToString(L, 2);
                ToLua.Push(L, obj.Get(arg0));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: ReferenceRoot.Get");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B74694
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDynamic(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ReferenceRoot obj = (ReferenceRoot)ToLua.CheckObject<ReferenceRoot>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            ToLua.Push(L, obj.GetDynamic(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B7485C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddReference(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                UnityEngine.GameObject arg0 =
                    (UnityEngine.GameObject)ToLua.CheckObject(L, 1, typeof(UnityEngine.GameObject));
                ReferenceObject o = ReferenceRoot.AddReference(arg0, null);
                ToLua.Push(L, o);
                return 1;
            }
            else if (count == 2 && TypeChecker.CheckTypes<Type>(L, 2))
            {
                UnityEngine.GameObject arg0 =
                    (UnityEngine.GameObject)ToLua.CheckObject(L, 1, typeof(UnityEngine.GameObject));
                Type arg1 = (Type)ToLua.ToObject(L, 2);
                ReferenceObject o = ReferenceRoot.AddReference(arg0, arg1, null);
                ToLua.Push(L, o);
                return 1;
            }
            else if (count == 2 && TypeChecker.CheckTypes<SceneReference>(L, 2))
            {
                UnityEngine.GameObject arg0 = (UnityEngine.GameObject)ToLua.ToObject(L, 1);
                SceneReference arg1 = (SceneReference)ToLua.ToObject(L, 2);
                ReferenceObject o = ReferenceRoot.AddReference(arg0, arg1);
                ToLua.Push(L, o);
                return 1;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Type, UnityEngine.GameObject, Type>(L, 1))
            {
                Type arg0 = (Type)ToLua.ToObject(L, 1);
                UnityEngine.GameObject arg1 = (UnityEngine.GameObject)ToLua.ToObject(L, 2);
                Type arg2 = (Type)ToLua.ToObject(L, 3);
                ReferenceObject o = ReferenceRoot.AddReference(arg0, arg1, arg2, null);
                ToLua.Push(L, o);
                return 1;
            }
            else if (count == 3 && TypeChecker.CheckTypes<UnityEngine.GameObject, Type, SceneReference>(L, 1))
            {
                UnityEngine.GameObject arg0 = (UnityEngine.GameObject)ToLua.ToObject(L, 1);
                Type arg1 = (Type)ToLua.ToObject(L, 2);
                SceneReference arg2 = (SceneReference)ToLua.ToObject(L, 3);
                ReferenceObject o = ReferenceRoot.AddReference(arg0, arg1, arg2);
                ToLua.Push(L, o);
                return 1;
            }
            else if (count == 4 && TypeChecker.CheckTypes<Type, UnityEngine.GameObject, Type, SceneReference>(L, 1))
            {
                Type arg0 = (Type)ToLua.ToObject(L, 1);
                UnityEngine.GameObject arg1 = (UnityEngine.GameObject)ToLua.ToObject(L, 2);
                Type arg2 = (Type)ToLua.ToObject(L, 3);
                SceneReference arg3 = (SceneReference)ToLua.ToObject(L, 4);
                ReferenceObject o = ReferenceRoot.AddReference(arg0, arg1, arg2, arg3);
                ToLua.Push(L, o);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: ReferenceRoot.AddReference");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B752A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddMissingReferenceGUID(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                UnityEngine.GameObject arg0 =
                    (UnityEngine.GameObject)ToLua.CheckObject(L, 1, typeof(UnityEngine.GameObject));
                LuaDLL.lua_pushstring(L, ReferenceRoot.AddMissingReferenceGUID(arg0, null));
                return 1;
            }
            else if (count == 2)
            {
                UnityEngine.GameObject arg0 =
                    (UnityEngine.GameObject)ToLua.CheckObject(L, 1, typeof(UnityEngine.GameObject));
                SceneReference arg1 = (SceneReference)ToLua.CheckObject<SceneReference>(L, 2);
                LuaDLL.lua_pushstring(L, ReferenceRoot.AddMissingReferenceGUID(arg0, arg1));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: ReferenceRoot.AddMissingReferenceGUID");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B75678
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDynamicName(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ReferenceRoot obj = (ReferenceRoot)ToLua.CheckObject<ReferenceRoot>(L, 1);
                DynamicRef arg0 = (DynamicRef)ToLua.CheckObject<DynamicRef>(L, 2);
                obj.SetDynamicName(arg0);
                return 0;
            }
            else if (count == 3)
            {
                ReferenceRoot obj = (ReferenceRoot)ToLua.CheckObject<ReferenceRoot>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                string arg1 = ToLua.CheckString(L, 3);
                obj.SetDynamicName(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: ReferenceRoot.SetDynamicName");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B759A4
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

    // RVA: 0x1B75BE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Refrences(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ReferenceRoot)o).Refrences);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Refrences on a nil value"); }
    }

    // RVA: 0x1B75D90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ReferenceRoot)o).dic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dic on a nil value"); }
    }

    // RVA: 0x1B75F38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DynamicNameDic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ReferenceRoot)o).DynamicNameDic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DynamicNameDic on a nil value"); }
    }

    // RVA: 0x1B760E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Instance(IntPtr L)
    {
        try
        {
            ToLua.Push(L, ReferenceRoot.Instance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B76230
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Refrences(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ReferenceRoot)o).Refrences = (List<ReferenceObject>)ToLua.CheckObject(L, 2, typeof(List<ReferenceObject>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Refrences on a nil value"); }
    }

    // RVA: 0x1B76454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_dic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ReferenceRoot)o).dic = (Dictionary<string, ReferenceObject>)ToLua.CheckObject(L, 2, typeof(Dictionary<string, ReferenceObject>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dic on a nil value"); }
    }

    // RVA: 0x1B76678
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DynamicNameDic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ReferenceRoot)o).DynamicNameDic = (Dictionary<string, string>)ToLua.CheckObject(L, 2, typeof(Dictionary<string, string>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DynamicNameDic on a nil value"); }
    }
}
