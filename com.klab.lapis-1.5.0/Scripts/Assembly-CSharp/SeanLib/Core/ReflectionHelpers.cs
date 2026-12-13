// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace SeanLib.Core
{
public static class ReflectionHelpers
{
// RVA: 0x1951CFC
	public static void CopyFields(object src, object dst, BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
	{
	}
// RVA: 0x1951DF0
	public static IEnumerable<Type> GetTypesInAssembly(Assembly assembly, Predicate<Type> predicate)
	{
		return null;
	}
// RVA: 0x1951F94
	public static Type GetTypeInAllDependentAssemblies(Type assemType, string typeName)
	{
		return null;
	}
// RVA: 0x19522B0
	public static IEnumerable<Type> GetTypesInAllDependentAssemblies(Type t, Predicate<Type> predicate)
	{
		return null;
	}
// RVA: 0x15457A4
	public static T AccessInternalField<T>(this Type type, object obj, string memberName)
	{
		return default(T);
	}
// RVA: 0x19527FC
	public static object GetParentObject(string path, object obj)
	{
		return null;
	}
// RVA: 0x14634D4
	public static string GetFieldPath<TType, TValue>(Expression<Func<TType, TValue>> expr)
	{
		return null;
	}
}

}
