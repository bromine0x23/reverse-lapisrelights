using System;
using System.Globalization;
using System.Reflection;
using LuaInterface;

public class System_TypeWrap
{
    // RVA: 0x1E8D510
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Type), typeof(object), null);
        L.RegFunction("Equals", Equals);
        L.RegFunction("GetType", GetType);
        L.RegFunction("GetTypeArray", GetTypeArray);
        L.RegFunction("GetTypeCode", GetTypeCode);
        L.RegFunction("GetTypeFromHandle", GetTypeFromHandle);
        L.RegFunction("GetTypeHandle", GetTypeHandle);
        L.RegFunction("IsSubclassOf", IsSubclassOf);
        L.RegFunction("FindInterfaces", FindInterfaces);
        L.RegFunction("GetInterface", GetInterface);
        L.RegFunction("GetInterfaceMap", GetInterfaceMap);
        L.RegFunction("GetInterfaces", GetInterfaces);
        L.RegFunction("IsAssignableFrom", IsAssignableFrom);
        L.RegFunction("IsInstanceOfType", IsInstanceOfType);
        L.RegFunction("GetArrayRank", GetArrayRank);
        L.RegFunction("GetElementType", GetElementType);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("GetNestedType", GetNestedType);
        L.RegFunction("GetNestedTypes", GetNestedTypes);
        L.RegFunction("GetDefaultMembers", GetDefaultMembers);
        L.RegFunction("FindMembers", FindMembers);
        L.RegFunction("InvokeMember", InvokeMember);
        L.RegFunction("ToString", ToString);
        L.RegFunction("GetGenericArguments", GetGenericArguments);
        L.RegFunction("GetGenericTypeDefinition", GetGenericTypeDefinition);
        L.RegFunction("MakeGenericType", MakeGenericType);
        L.RegFunction("GetGenericParameterConstraints", GetGenericParameterConstraints);
        L.RegFunction("MakeArrayType", MakeArrayType);
        L.RegFunction("MakeByRefType", MakeByRefType);
        L.RegFunction("MakePointerType", MakePointerType);
        L.RegFunction("ReflectionOnlyGetType", ReflectionOnlyGetType);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Delimiter", get_Delimiter, null);
        L.RegVar("EmptyTypes", get_EmptyTypes, null);
        L.RegVar("FilterAttribute", get_FilterAttribute, null);
        L.RegVar("FilterName", get_FilterName, null);
        L.RegVar("FilterNameIgnoreCase", get_FilterNameIgnoreCase, null);
        L.RegVar("Missing", get_Missing, null);
        L.RegVar("Assembly", get_Assembly, null);
        L.RegVar("AssemblyQualifiedName", get_AssemblyQualifiedName, null);
        L.RegVar("Attributes", get_Attributes, null);
        L.RegVar("BaseType", get_BaseType, null);
        L.RegVar("DeclaringType", get_DeclaringType, null);
        L.RegVar("DefaultBinder", get_DefaultBinder, null);
        L.RegVar("FullName", get_FullName, null);
        L.RegVar("GUID", get_GUID, null);
        L.RegVar("HasElementType", get_HasElementType, null);
        L.RegVar("IsAbstract", get_IsAbstract, null);
        L.RegVar("IsAnsiClass", get_IsAnsiClass, null);
        L.RegVar("IsArray", get_IsArray, null);
        L.RegVar("IsAutoClass", get_IsAutoClass, null);
        L.RegVar("IsAutoLayout", get_IsAutoLayout, null);
        L.RegVar("IsByRef", get_IsByRef, null);
        L.RegVar("IsClass", get_IsClass, null);
        L.RegVar("IsCOMObject", get_IsCOMObject, null);
        L.RegVar("IsContextful", get_IsContextful, null);
        L.RegVar("IsEnum", get_IsEnum, null);
        L.RegVar("IsExplicitLayout", get_IsExplicitLayout, null);
        L.RegVar("IsImport", get_IsImport, null);
        L.RegVar("IsInterface", get_IsInterface, null);
        L.RegVar("IsLayoutSequential", get_IsLayoutSequential, null);
        L.RegVar("IsMarshalByRef", get_IsMarshalByRef, null);
        L.RegVar("IsNestedAssembly", get_IsNestedAssembly, null);
        L.RegVar("IsNestedFamANDAssem", get_IsNestedFamANDAssem, null);
        L.RegVar("IsNestedFamily", get_IsNestedFamily, null);
        L.RegVar("IsNestedFamORAssem", get_IsNestedFamORAssem, null);
        L.RegVar("IsNestedPrivate", get_IsNestedPrivate, null);
        L.RegVar("IsNestedPublic", get_IsNestedPublic, null);
        L.RegVar("IsNotPublic", get_IsNotPublic, null);
        L.RegVar("IsPointer", get_IsPointer, null);
        L.RegVar("IsPrimitive", get_IsPrimitive, null);
        L.RegVar("IsPublic", get_IsPublic, null);
        L.RegVar("IsSealed", get_IsSealed, null);
        L.RegVar("IsSerializable", get_IsSerializable, null);
        L.RegVar("IsSpecialName", get_IsSpecialName, null);
        L.RegVar("IsUnicodeClass", get_IsUnicodeClass, null);
        L.RegVar("IsValueType", get_IsValueType, null);
        L.RegVar("MemberType", get_MemberType, null);
        L.RegVar("Module", get_Module, null);
        L.RegVar("Namespace", get_Namespace, null);
        L.RegVar("ReflectedType", get_ReflectedType, null);
        L.RegVar("TypeHandle", get_TypeHandle, null);
        L.RegVar("TypeInitializer", get_TypeInitializer, null);
        L.RegVar("UnderlyingSystemType", get_UnderlyingSystemType, null);
        L.RegVar("ContainsGenericParameters", get_ContainsGenericParameters, null);
        L.RegVar("IsGenericTypeDefinition", get_IsGenericTypeDefinition, null);
        L.RegVar("IsGenericType", get_IsGenericType, null);
        L.RegVar("IsGenericParameter", get_IsGenericParameter, null);
        L.RegVar("IsNested", get_IsNested, null);
        L.RegVar("IsVisible", get_IsVisible, null);
        L.RegVar("GenericParameterPosition", get_GenericParameterPosition, null);
        L.RegVar("GenericParameterAttributes", get_GenericParameterAttributes, null);
        L.RegVar("DeclaringMethod", get_DeclaringMethod, null);
        L.RegVar("StructLayoutAttribute", get_StructLayoutAttribute, null);
        L.EndClass();
    }

    // RVA: 0x1E824A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<Type>(L, 2))
            {
                Type value = ToLua.CheckMonoType(L, 1);
                Type other = (Type)ToLua.ToObject(L, 2);
                LuaDLL.lua_pushboolean(L, value != null ? value.Equals(other) : other == null);
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                Type value = ToLua.CheckMonoType(L, 1);
                object other = ToLua.ToVarObject(L, 2);
                LuaDLL.lua_pushboolean(L, value != null ? value.Equals(other) : other == null);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Type.Equals");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E828DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetType(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.Push(L, Type.GetType(ToLua.CheckString(L, 1), LuaDLL.luaL_checkboolean(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                ToLua.Push(L, Type.GetType(ToLua.CheckString(L, 1), LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<Type>(L, 1))
            {
                ToLua.Push(L, ((Type)ToLua.ToObject(L, 1)).GetType());
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                ToLua.Push(L, Type.GetType(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Type.GetType");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E82DF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTypeArray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.Push(L, Type.GetTypeArray(ToLua.CheckObjectArray(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E82F78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTypeCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.Push(L, Type.GetTypeCode(ToLua.CheckMonoType(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E8310C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTypeFromHandle(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.Push(L, Type.GetTypeFromHandle(StackTraits<RuntimeTypeHandle>.Check(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E832CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTypeHandle(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.PushValue(L, Type.GetTypeHandle(ToLua.ToVarObject(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E83454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsSubclassOf(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Type value = ToLua.CheckMonoType(L, 1);
            LuaDLL.lua_pushboolean(L, value.IsSubclassOf(ToLua.CheckMonoType(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E83604
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindInterfaces(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.FindInterfaces((TypeFilter)ToLua.CheckDelegate<TypeFilter>(L, 2), ToLua.ToVarObject(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E837D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInterface(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.GetInterface(ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.GetInterface(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Type.GetInterface");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E83A8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInterfaceMap(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.PushValue(L, value.GetInterfaceMap(ToLua.CheckMonoType(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E83C2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInterfaces(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.GetInterfaces());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E83D94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsAssignableFrom(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Type value = ToLua.CheckMonoType(L, 1);
            LuaDLL.lua_pushboolean(L, value.IsAssignableFrom(ToLua.CheckMonoType(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E83F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsInstanceOfType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Type value = ToLua.CheckMonoType(L, 1);
            LuaDLL.lua_pushboolean(L, value.IsInstanceOfType(ToLua.ToVarObject(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E840F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetArrayRank(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            LuaDLL.lua_pushinteger(L, value.GetArrayRank());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E84280
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetElementType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.GetElementType());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E843E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            LuaDLL.lua_pushinteger(L, value.GetHashCode());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E84570
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNestedType(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.GetNestedType(ToLua.CheckString(L, 2), (BindingFlags)(int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.GetNestedType(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Type.GetNestedType");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E84824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNestedTypes(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.GetNestedTypes((BindingFlags)(int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.GetNestedTypes());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Type.GetNestedTypes");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E84AA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDefaultMembers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.GetDefaultMembers());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E84C08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindMembers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.FindMembers((MemberTypes)ToLua.CheckObject(L, 2, typeof(MemberTypes)), (BindingFlags)(int)LuaDLL.luaL_checknumber(L, 3), (MemberFilter)ToLua.CheckDelegate<MemberFilter>(L, 4), ToLua.ToVarObject(L, 5)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E84EBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InvokeMember(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 9)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.InvokeMember(ToLua.CheckString(L, 2), (BindingFlags)(int)LuaDLL.luaL_checknumber(L, 3), (Binder)ToLua.CheckObject<Binder>(L, 4), ToLua.ToVarObject(L, 5), ToLua.CheckObjectArray(L, 6), ToLua.CheckStructArray<ParameterModifier>(L, 7), (CultureInfo)ToLua.CheckObject<CultureInfo>(L, 8), ToLua.CheckStringArray(L, 9)));
                return 1;
            }
            if (count == 7)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.InvokeMember(ToLua.CheckString(L, 2), (BindingFlags)(int)LuaDLL.luaL_checknumber(L, 3), (Binder)ToLua.CheckObject<Binder>(L, 4), ToLua.ToVarObject(L, 5), ToLua.CheckObjectArray(L, 6), (CultureInfo)ToLua.CheckObject<CultureInfo>(L, 7)));
                return 1;
            }
            if (count == 6)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.InvokeMember(ToLua.CheckString(L, 2), (BindingFlags)(int)LuaDLL.luaL_checknumber(L, 3), (Binder)ToLua.CheckObject<Binder>(L, 4), ToLua.ToVarObject(L, 5), ToLua.CheckObjectArray(L, 6)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Type.InvokeMember");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E85588
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            LuaDLL.lua_pushstring(L, value.ToString());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E85710
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGenericArguments(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.GetGenericArguments());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E85878
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGenericTypeDefinition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.GetGenericTypeDefinition());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E859E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MakeGenericType(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.MakeGenericType(ToLua.CheckParamsObject<Type>(L, 2, count - 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E85B98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGenericParameterConstraints(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.GetGenericParameterConstraints());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E85D00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MakeArrayType(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.MakeArrayType((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Type value = ToLua.CheckMonoType(L, 1);
                ToLua.Push(L, value.MakeArrayType());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Type.MakeArrayType");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E85F84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MakeByRefType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.MakeByRefType());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E860EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MakePointerType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type value = ToLua.CheckMonoType(L, 1);
            ToLua.Push(L, value.MakePointerType());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E86254
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReflectionOnlyGetType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ToLua.Push(L, Type.ReflectionOnlyGetType(ToLua.CheckString(L, 1), LuaDLL.luaL_checkboolean(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E86434
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Delimiter(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, Type.Delimiter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E8658C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EmptyTypes(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Type.EmptyTypes);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E866E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FilterAttribute(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Type.FilterAttribute);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E8683C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FilterName(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Type.FilterName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E86994
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FilterNameIgnoreCase(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Type.FilterNameIgnoreCase);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E86AEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Missing(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Type.Missing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E86C44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Assembly(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Type)obj).Assembly);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Assembly on a nil value"); }
    }

    // RVA: 0x1E86E28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AssemblyQualifiedName(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Type)obj).AssemblyQualifiedName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index AssemblyQualifiedName on a nil value"); }
    }

    // RVA: 0x1E87030
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Attributes(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Type)obj).Attributes);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Attributes on a nil value"); }
    }

    // RVA: 0x1E871FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BaseType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Type)obj).BaseType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index BaseType on a nil value"); }
    }

    // RVA: 0x1E873E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DeclaringType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Type)obj).DeclaringType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index DeclaringType on a nil value"); }
    }

    // RVA: 0x1E875C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DefaultBinder(IntPtr L)
    {
        try
        {
            ToLua.PushObject(L, Type.DefaultBinder);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E87714
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FullName(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Type)obj).FullName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index FullName on a nil value"); }
    }

    // RVA: 0x1E8791C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GUID(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Type)obj).GUID);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index GUID on a nil value"); }
    }

    // RVA: 0x1E87B14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_HasElementType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).HasElementType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index HasElementType on a nil value"); }
    }

    // RVA: 0x1E87CE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsAbstract(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsAbstract);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsAbstract on a nil value"); }
    }

    // RVA: 0x1E87EBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsAnsiClass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsAnsiClass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsAnsiClass on a nil value"); }
    }

    // RVA: 0x1E88090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsArray(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsArray);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsArray on a nil value"); }
    }

    // RVA: 0x1E88264
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsAutoClass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsAutoClass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsAutoClass on a nil value"); }
    }

    // RVA: 0x1E88438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsAutoLayout(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsAutoLayout);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsAutoLayout on a nil value"); }
    }

    // RVA: 0x1E8860C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsByRef(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsByRef);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsByRef on a nil value"); }
    }

    // RVA: 0x1E887E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsClass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsClass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsClass on a nil value"); }
    }

    // RVA: 0x1E889B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsCOMObject(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsCOMObject);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsCOMObject on a nil value"); }
    }

    // RVA: 0x1E88B88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsContextful(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsContextful);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsContextful on a nil value"); }
    }

    // RVA: 0x1E88D5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsEnum(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsEnum);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsEnum on a nil value"); }
    }

    // RVA: 0x1E88F64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsExplicitLayout(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsExplicitLayout);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsExplicitLayout on a nil value"); }
    }

    // RVA: 0x1E89138
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsImport(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsImport);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsImport on a nil value"); }
    }

    // RVA: 0x1E8930C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsInterface(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsInterface);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsInterface on a nil value"); }
    }

    // RVA: 0x1E894E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsLayoutSequential(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsLayoutSequential);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsLayoutSequential on a nil value"); }
    }

    // RVA: 0x1E896B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsMarshalByRef(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsMarshalByRef);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsMarshalByRef on a nil value"); }
    }

    // RVA: 0x1E89888
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsNestedAssembly(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsNestedAssembly);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsNestedAssembly on a nil value"); }
    }

    // RVA: 0x1E89A5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsNestedFamANDAssem(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsNestedFamANDAssem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsNestedFamANDAssem on a nil value"); }
    }

    // RVA: 0x1E89C30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsNestedFamily(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsNestedFamily);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsNestedFamily on a nil value"); }
    }

    // RVA: 0x1E89E04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsNestedFamORAssem(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsNestedFamORAssem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsNestedFamORAssem on a nil value"); }
    }

    // RVA: 0x1E89FD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsNestedPrivate(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsNestedPrivate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsNestedPrivate on a nil value"); }
    }

    // RVA: 0x1E8A1AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsNestedPublic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsNestedPublic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsNestedPublic on a nil value"); }
    }

    // RVA: 0x1E8A380
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsNotPublic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsNotPublic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsNotPublic on a nil value"); }
    }

    // RVA: 0x1E8A554
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsPointer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsPointer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsPointer on a nil value"); }
    }

    // RVA: 0x1E8A728
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsPrimitive(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsPrimitive);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsPrimitive on a nil value"); }
    }

    // RVA: 0x1E8A8FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsPublic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsPublic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsPublic on a nil value"); }
    }

    // RVA: 0x1E8AAD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsSealed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsSealed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsSealed on a nil value"); }
    }

    // RVA: 0x1E8ACA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsSerializable(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsSerializable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsSerializable on a nil value"); }
    }

    // RVA: 0x1E8AEAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsSpecialName(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsSpecialName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsSpecialName on a nil value"); }
    }

    // RVA: 0x1E8B080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsUnicodeClass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsUnicodeClass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsUnicodeClass on a nil value"); }
    }

    // RVA: 0x1E8B254
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsValueType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsValueType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsValueType on a nil value"); }
    }

    // RVA: 0x1E8B428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MemberType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Type)obj).MemberType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index MemberType on a nil value"); }
    }

    // RVA: 0x1E8B624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Module(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Type)obj).Module);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Module on a nil value"); }
    }

    // RVA: 0x1E8B808
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Namespace(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Type)obj).Namespace);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Namespace on a nil value"); }
    }

    // RVA: 0x1E8BA10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ReflectedType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Type)obj).ReflectedType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ReflectedType on a nil value"); }
    }

    // RVA: 0x1E8BBF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TypeHandle(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Type)obj).TypeHandle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index TypeHandle on a nil value"); }
    }

    // RVA: 0x1E8BDDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TypeInitializer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Type)obj).TypeInitializer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index TypeInitializer on a nil value"); }
    }

    // RVA: 0x1E8BF8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UnderlyingSystemType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Type)obj).UnderlyingSystemType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index UnderlyingSystemType on a nil value"); }
    }

    // RVA: 0x1E8C170
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ContainsGenericParameters(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).ContainsGenericParameters);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ContainsGenericParameters on a nil value"); }
    }

    // RVA: 0x1E8C378
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsGenericTypeDefinition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsGenericTypeDefinition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsGenericTypeDefinition on a nil value"); }
    }

    // RVA: 0x1E8C580
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsGenericType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsGenericType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsGenericType on a nil value"); }
    }

    // RVA: 0x1E8C788
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsGenericParameter(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsGenericParameter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsGenericParameter on a nil value"); }
    }

    // RVA: 0x1E8C990
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsNested(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsNested);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsNested on a nil value"); }
    }

    // RVA: 0x1E8CB64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsVisible(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Type)obj).IsVisible);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsVisible on a nil value"); }
    }

    // RVA: 0x1E8CD38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GenericParameterPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Type)obj).GenericParameterPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index GenericParameterPosition on a nil value"); }
    }

    // RVA: 0x1E8CF40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GenericParameterAttributes(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Type)obj).GenericParameterAttributes);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index GenericParameterAttributes on a nil value"); }
    }

    // RVA: 0x1E8D140
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DeclaringMethod(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Type)obj).DeclaringMethod);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index DeclaringMethod on a nil value"); }
    }

    // RVA: 0x1E8D324
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_StructLayoutAttribute(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Type)obj).StructLayoutAttribute);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index StructLayoutAttribute on a nil value"); }
    }

    // RVA: 0x1E8EE14
    public System_TypeWrap() { }
}
