// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x234E4BC
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using LuaInterface;

public class System_Collections_Generic_Dictionary_string_stringWrap
{
    // RVA: 0x234DF54
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Dictionary<string, string>), typeof(object), "Dictionary_string_string");
        L.RegFunction("get_Item", get_Item);
        L.RegFunction("set_Item", set_Item);
        L.RegFunction("Add", Add);
        L.RegFunction("Clear", Clear);
        L.RegFunction("ContainsKey", ContainsKey);
        L.RegFunction("ContainsValue", ContainsValue);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("GetObjectData", GetObjectData);
        L.RegFunction("OnDeserialization", OnDeserialization);
        L.RegFunction("Remove", Remove);
        L.RegFunction("TryGetValue", TryGetValue);
        L.RegFunction("New", _CreateSystem_Collections_Generic_Dictionary_string_string);
        L.RegVar("this", _this, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Comparer", get_Comparer, null);
        L.RegVar("Count", get_Count, null);
        L.RegVar("Keys", get_Keys, null);
        L.RegVar("Values", get_Values, null);
        L.EndClass();
    }

    // RVA: 0x234B350
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_Dictionary_string_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            Dictionary<string, string> obj;
            if (count == 0)
            {
                obj = new Dictionary<string, string>();
            }
            else if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                int capacity = (int)LuaDLL.lua_tonumber(L, 1);
                obj = new Dictionary<string, string>(capacity);
            }
            else if (count == 1 && TypeChecker.CheckTypes<IEqualityComparer<string>>(L, 1))
            {
                IEqualityComparer<string> comparer =
                    (IEqualityComparer<string>)ToLua.ToObject(L, 1);
                obj = new Dictionary<string, string>(comparer);
            }
            else if (count == 1 && TypeChecker.CheckTypes<IDictionary<string, string>>(L, 1))
            {
                IDictionary<string, string> dictionary =
                    (IDictionary<string, string>)ToLua.ToObject(L, 1);
                obj = new Dictionary<string, string>(dictionary);
            }
            else if (count == 2 && TypeChecker.CheckTypes<int, IEqualityComparer<string>>(L, 1))
            {
                int capacity = (int)LuaDLL.lua_tonumber(L, 1);
                IEqualityComparer<string> comparer =
                    (IEqualityComparer<string>)ToLua.ToObject(L, 2);
                obj = new Dictionary<string, string>(capacity, comparer);
            }
            else if (count == 2 &&
                TypeChecker.CheckTypes<IDictionary<string, string>, IEqualityComparer<string>>(L, 1))
            {
                IDictionary<string, string> dictionary =
                    (IDictionary<string, string>)ToLua.ToObject(L, 1);
                IEqualityComparer<string> comparer =
                    (IEqualityComparer<string>)ToLua.ToObject(L, 2);
                obj = new Dictionary<string, string>(dictionary, comparer);
            }
            else
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: System.Collections.Generic.Dictionary<string,string>.New");
            }
            ToLua.PushSealed(L, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234BA8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            string arg0 = ToLua.CheckString(L, 2);
            string ret = obj[arg0];
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234BCC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            string arg0 = ToLua.CheckString(L, 2);
            string arg1 = ToLua.CheckString(L, 3);
            obj[arg0] = arg1;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234BED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _this(IntPtr L)
    {
        LuaDLL.lua_pushvalue(L, 1);
        LuaDLL.tolua_bindthis(L, _get_this, _set_this);
        return 1;
    }

    // RVA: 0x234C058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            string arg0 = ToLua.CheckString(L, 2);
            string ret = obj[arg0];
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234C28C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            string arg0 = ToLua.CheckString(L, 2);
            string arg1 = ToLua.CheckString(L, 3);
            obj[arg0] = arg1;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234C49C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            string arg0 = ToLua.CheckString(L, 2);
            string arg1 = ToLua.CheckString(L, 3);
            obj.Add(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234C6AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234C878
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ContainsKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            string arg0 = ToLua.CheckString(L, 2);
            bool ret = obj.ContainsKey(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234CAAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ContainsValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            string arg0 = ToLua.CheckString(L, 2);
            bool ret = obj.ContainsValue(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234CCE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            IEnumerator iter = obj.GetEnumerator();
            ToLua.Push(L, iter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234CEF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetObjectData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            SerializationInfo info =
                (SerializationInfo)ToLua.CheckObject(L, 2, typeof(SerializationInfo));
            StreamingContext context = StackTraits<StreamingContext>.To(L, 3);
            ((ISerializable)obj).GetObjectData(info, context);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234D1B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDeserialization(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            object state = ToLua.ToVarObject(L, 2);
            ((IDeserializationCallback)obj).OnDeserialization(state);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234D3D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            string arg0 = ToLua.CheckString(L, 2);
            bool ret = obj.Remove(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234D60C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TryGetValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Dictionary<string, string> obj =
                (Dictionary<string, string>)ToLua.CheckObject(L, 1, typeof(Dictionary<string, string>));
            string arg0 = ToLua.CheckString(L, 2);
            string arg1;
            bool ret = obj.TryGetValue(arg0, out arg1);
            LuaDLL.lua_pushboolean(L, ret);
            LuaDLL.lua_pushstring(L, arg1);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234D858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Comparer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            IEqualityComparer<string> ret = ((Dictionary<string, string>)o).Comparer;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Comparer on a nil value"); }
    }

    // RVA: 0x234D9F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Dictionary<string, string>)o).Count;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Count on a nil value"); }
    }

    // RVA: 0x234DBD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Keys(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Dictionary<string, string>.KeyCollection ret = ((Dictionary<string, string>)o).Keys;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Keys on a nil value"); }
    }

    // RVA: 0x234DD94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Values(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Dictionary<string, string>.ValueCollection ret = ((Dictionary<string, string>)o).Values;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Values on a nil value"); }
    }

    // RVA: 0x234E4BC
    public System_Collections_Generic_Dictionary_string_stringWrap()
    {
    }
}
