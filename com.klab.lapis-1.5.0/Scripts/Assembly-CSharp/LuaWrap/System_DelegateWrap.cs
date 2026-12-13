// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  System_DelegateWrap
//  来源：dump_model.json + IDA ARM64（0x1E6FEFC / 0x1E6CF68 等）
// =============================================================================

using System;
using System.Reflection;
using System.Runtime.Serialization;
using LuaInterface;

public class System_DelegateWrap
{
    // RVA: 0x1E6FEFC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Delegate), typeof(object), null);
        L.RegFunction("CreateDelegate", CreateDelegate);
        L.RegFunction("DynamicInvoke", DynamicInvoke);
        L.RegFunction("Clone", Clone);
        L.RegFunction("GetObjectData", GetObjectData);
        L.RegFunction("GetInvocationList", GetInvocationList);
        L.RegFunction("Combine", Combine);
        L.RegFunction("Remove", Remove);
        L.RegFunction("RemoveAll", RemoveAll);
        L.RegFunction("op_Subtraction", op_Subtraction);
        L.RegFunction("op_Addition", op_Addition);
        L.RegFunction("op_Equality", op_Equality);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("Equals", Equals);
        L.RegVar("Method", get_Method, null);
        L.RegVar("Target", get_Target, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1E6CF68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreateDelegate(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 2:
                    ToLua.PushObject(L, Delegate.CreateDelegate(
                        ToLua.CheckMonoType(L, 1),
                        (MethodInfo)ToLua.CheckObject(L, 2, typeof(MethodInfo))));
                    return 1;
                case 3:
                    ToLua.PushObject(L, Delegate.CreateDelegate(
                        ToLua.CheckMonoType(L, 1),
                        (MethodInfo)ToLua.ToObject(L, 2),
                        LuaDLL.lua_toboolean(L, 3)));
                    return 1;
                case 4:
                    ToLua.PushObject(L, Delegate.CreateDelegate(
                        ToLua.CheckMonoType(L, 1),
                        ToLua.ToVarObject(L, 2),
                        ToLua.ToString(L, 3),
                        LuaDLL.lua_toboolean(L, 4)));
                    return 1;
                case 5:
                    ToLua.PushObject(L, Delegate.CreateDelegate(
                        ToLua.CheckMonoType(L, 1),
                        ToLua.ToVarObject(L, 2),
                        ToLua.ToString(L, 3),
                        LuaDLL.lua_toboolean(L, 4),
                        LuaDLL.lua_toboolean(L, 5)));
                    return 1;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: Delegate.CreateDelegate");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6DC28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DynamicInvoke(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Delegate obj = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            object[] args = ToLua.CheckObjectArray<object>(L, 2);
            ToLua.Push(L, obj.DynamicInvoke(args));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6DE18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Delegate obj = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            ToLua.PushObject(L, obj.Clone());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6DFE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetObjectData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Delegate obj = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            SerializationInfo info = (SerializationInfo)ToLua.ToObject(L, 2);
            StreamingContext context = (StreamingContext)ToLua.ToObject(L, 3);
            obj.GetObjectData(info, context);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6E28C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInvocationList(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Delegate obj = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            ToLua.Push(L, obj.GetInvocationList());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6E458
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Combine(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Delegate a = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            Delegate b = (Delegate)ToLua.CheckObject(L, 2, typeof(Delegate));
            ToLua.PushObject(L, Delegate.Combine(a, b));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6E7A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Delegate a = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            Delegate b = (Delegate)ToLua.CheckObject(L, 2, typeof(Delegate));
            ToLua.PushObject(L, Delegate.Remove(a, b));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6E9A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Delegate a = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            Delegate b = (Delegate)ToLua.CheckObject(L, 2, typeof(Delegate));
            ToLua.PushObject(L, Delegate.RemoveAll(a, b));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6EB98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Subtraction(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Delegate a = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            Delegate b = (Delegate)ToLua.CheckObject(L, 2, typeof(Delegate));
            ToLua.PushObject(L, Delegate.Remove(a, b));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6F080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Addition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Delegate a = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            Delegate b = (Delegate)ToLua.CheckObject(L, 2, typeof(Delegate));
            ToLua.PushObject(L, Delegate.Combine(a, b));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6F408
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Delegate a = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            Delegate b = (Delegate)ToLua.CheckObject(L, 2, typeof(Delegate));
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6F61C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Delegate obj = (Delegate)ToLua.CheckObject(L, 1, typeof(Delegate));
            Delegate[] list = obj.GetInvocationList();

            for (int i = 0; i < list.Length; i++)
            {
                LuaDelegate luaDelegate = list[i].Target as LuaDelegate;
                if (luaDelegate != null)
                {
                    luaDelegate.Dispose();
                }
            }

            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6F7C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Delegate obj = (Delegate)ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, obj.GetHashCode());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6F9B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Delegate a = ToLua.ToObject(L, 1) as Delegate;
            Delegate b = ToLua.ToObject(L, 2) as Delegate;
            LuaDLL.lua_pushboolean(L, Delegate.Equals(a, b));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6FBAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Method(IntPtr L)
    {
        try
        {
            Delegate obj = (Delegate)ToLua.ToObject(L, 1);
            ToLua.PushObject(L, obj.Method);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E6FD5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Target(IntPtr L)
    {
        try
        {
            Delegate obj = (Delegate)ToLua.ToObject(L, 1);
            ToLua.PushObject(L, obj.Target);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E70410
    public System_DelegateWrap() { }
}
