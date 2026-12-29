// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace SeanLib.Core
{
public static class ReflectionHelpers
{
// RVA: 0x1951CFC
	public static void CopyFields(object src, object dst, BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
	{
		if (src == null || dst == null) return;
		foreach (FieldInfo field in src.GetType().GetFields(bindingAttr))
			if (!field.IsStatic) field.SetValue(dst, field.GetValue(src));
	}
// RVA: 0x1951DF0
	public static IEnumerable<Type> GetTypesInAssembly(Assembly assembly, Predicate<Type> predicate)
	{
		if (assembly == null) return null;
		Type[] types = new Type[0];
		try { types = assembly.GetTypes(); }
		catch (Exception) { }
		return types.Where(type => type != null && predicate(type)).ToArray();
	}
// RVA: 0x1951F94
	public static Type GetTypeInAllDependentAssemblies(Type assemType, string typeName)
	{
		foreach (Type type in GetTypesInAllDependentAssemblies(assemType, t => t.Name == typeName))
			return type;
		return null;
	}
// RVA: 0x19522B0
	public static IEnumerable<Type> GetTypesInAllDependentAssemblies(Type t, Predicate<Type> predicate)
	{
		var result = new List<Type>(100);
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		string name = t.Assembly.GetName().Name;
		foreach (Assembly assembly in assemblies)
		{
			if (assembly.GlobalAssemblyCache) continue;
			try
			{
				if (assembly.GetName().Name == name || assembly.GetReferencedAssemblies().Any(a => a.Name == name))
					foreach (Type type in GetTypesInAssembly(assembly, predicate))
						result.Add(type);
			}
			catch (Exception) { }
		}
		return result;
	}
// RVA: 0x15457A4
	public static T AccessInternalField<T>(this Type type, object obj, string memberName)
	{
		if (string.IsNullOrEmpty(memberName) || type == null) return default(T);
		var flags = BindingFlags.NonPublic | (obj == null ? BindingFlags.Static : BindingFlags.Instance);
		FieldInfo field = type.GetField(memberName, flags);
		return field != null && field.FieldType == typeof(T) ? (T)field.GetValue(obj) : default(T);
	}
// RVA: 0x19527FC
	public static object GetParentObject(string path, object obj)
	{
		string[] parts = path.Split('.');
		if (parts.Length == 1) return obj;
		FieldInfo field = obj.GetType().GetField(parts[0], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		return GetParentObject(string.Join(".", parts, 1, parts.Length - 1), field.GetValue(obj));
	}
// RVA: 0x14634D4
	public static string GetFieldPath<TType, TValue>(Expression<Func<TType, TValue>> expr)
	{
		if (expr.Body.NodeType != ExpressionType.MemberAccess) throw new InvalidOperationException();
		var names = new List<string>();
		for (var member = expr.Body as MemberExpression; member != null; member = member.Expression as MemberExpression)
			names.Add(member.Member.Name);
		names.Reverse();
		return string.Join(".", names);
	}
}

}
