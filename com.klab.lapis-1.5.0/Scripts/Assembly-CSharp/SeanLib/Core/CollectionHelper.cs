// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;

namespace SeanLib.Core
{
public static class CollectionHelper
{
// RVA: 0x25F0708
	public static T[] FindAll<T>(this T[] array, Func<T, bool> meet)
	{
		return null;
	}
// RVA: 0x1A0008C
	public static List<T> WhereValue<T>(this List<T> listsrc, Func<T, bool> meet)
	{
		return null;
	}
// RVA: 0x1545170
	public static T FirstOrDefaultValue<T>(this IEnumerable<T> listsrc, Func<T, bool> meet)
	{
		return default(T);
	}
// RVA: 0x26B3204
	public static bool AnyValue<T>(this IEnumerable<T> listsrc, T value)
	{
		return default(bool);
	}
// RVA: 0x26B2C44
	public static bool AllValue<T>(this IEnumerable<T> listsrc, T value)
	{
		return default(bool);
	}
// RVA: 0x26B2F08
	public static bool AnyValue<T>(this IEnumerable<T> listsrc, Func<T, bool> meet)
	{
		return default(bool);
	}
// RVA: 0x26B2968
	public static bool AllValue<T>(this IEnumerable<T> listsrc, Func<T, bool> meet)
	{
		return default(bool);
	}
// RVA: 0x26B34E8
	public static bool ContainsValue<T>(this IEnumerable<T> listsrc, Func<T, bool> meet)
	{
		return default(bool);
	}
// RVA: 0x26B37E4
	public static bool ContainsValue<T>(this IEnumerable<T> listsrc, T value)
	{
		return default(bool);
	}
// RVA: 0x26B3AC8
	public static bool ContainsValue<T>(this T[] listsrc, T value)
	{
		return default(bool);
	}
// RVA: 0x19FFFB0
	public static List<T> CopyList<T>(this List<T> listsrc)
	{
		return null;
	}
// RVA: 0x19FFCE0
	public static List<T> CopyIEnumerableToList<T>(this IEnumerable<T> listsrc)
	{
		return null;
	}
// RVA: 0x1369464
	public static void RemoveAts<T>(this List<T> src, List<int> indexs)
	{
	}
// RVA: 0x25F05F0
	public static T[] Add<T>(this T[] src, T[] src2)
	{
		return null;
	}
// RVA: 0x194E07C
	public static void Append(this IDictionary target, IDictionary src)
	{
	}
// RVA: 0x1A0134C
	public static List<TKey> Subtract<TKey, TValue, TValueB>(this Dictionary<TKey, TValue> target, Dictionary<TKey, TValueB> subtrahend)
	{
		return null;
	}
// RVA: 0x1A01124
	public static List<TKey> Intersection<TKey, TValue, TValueB>(this Dictionary<TKey, TValue> target, Dictionary<TKey, TValueB> other)
	{
		return null;
	}
// RVA: 0x1A00E90
	public static List<TKey> DifferentThan<TKey, TValue, TValueB>(this Dictionary<TKey, TValue> target, Dictionary<TKey, TValueB> contrast)
	{
		return null;
	}
// RVA: 0x1368E4C
	public static void GetChangeList<T>(List<T> oldList, List<T> newList, out List<T> addList, out List<T> deleteList, out List<T> holdList, Func<T, T, bool> isEqual)
	{
		addList = new List<T>();
		deleteList = new List<T>();
		holdList = new List<T>();
	}
// RVA: 0x1545460
	public static T GetFirstKey<T, V>(this IDictionary<T, V> dic)
	{
		return default(T);
	}
// RVA: 0x25FC2C4
	public static V GetFirstValue<V, T>(this IDictionary<T, V> dic)
	{
		return default(V);
	}
}

}
