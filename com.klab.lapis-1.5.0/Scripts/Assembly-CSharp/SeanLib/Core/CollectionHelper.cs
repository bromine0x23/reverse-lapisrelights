// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ARM64 泛型共享实例、il2cpp.h RGCTX 与 DummyDll 签名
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
		var result = new List<T>();
		foreach (T item in array)
			if (meet(item)) result.Add(item);
		return result.ToArray();
	}
// RVA: 0x1A0008C
	public static List<T> WhereValue<T>(this List<T> listsrc, Func<T, bool> meet)
	{
		var result = new List<T>();
		foreach (T item in listsrc)
			if (meet(item)) result.Add(item);
		return result;
	}
// RVA: 0x1545170
	public static T FirstOrDefaultValue<T>(this IEnumerable<T> listsrc, Func<T, bool> meet)
	{
		foreach (T item in listsrc)
			if (meet(item)) return item;
		return default(T);
	}
// RVA: 0x26B3204
	public static bool AnyValue<T>(this IEnumerable<T> listsrc, T value)
	{
		foreach (T item in listsrc)
			if (object.Equals(item, value)) return true;
		return false;
	}
// RVA: 0x26B2C44
	public static bool AllValue<T>(this IEnumerable<T> listsrc, T value)
	{
		foreach (T item in listsrc)
			if (!object.Equals(item, value)) return false;
		return true;
	}
// RVA: 0x26B2F08
	public static bool AnyValue<T>(this IEnumerable<T> listsrc, Func<T, bool> meet)
	{
		foreach (T item in listsrc)
			if (meet(item)) return true;
		return false;
	}
// RVA: 0x26B2968
	public static bool AllValue<T>(this IEnumerable<T> listsrc, Func<T, bool> meet)
	{
		foreach (T item in listsrc)
			if (!meet(item)) return false;
		return true;
	}
// RVA: 0x26B34E8
	public static bool ContainsValue<T>(this IEnumerable<T> listsrc, Func<T, bool> meet)
	{
		foreach (T item in listsrc)
			if (meet(item)) return true;
		return false;
	}
// RVA: 0x26B37E4
	public static bool ContainsValue<T>(this IEnumerable<T> listsrc, T value)
	{
		foreach (T item in listsrc)
			if (object.Equals(item, value)) return true;
		return false;
	}
// RVA: 0x26B3AC8
	public static bool ContainsValue<T>(this T[] listsrc, T value)
	{
		foreach (T item in listsrc)
			if (object.Equals(item, value)) return true;
		return false;
	}
// RVA: 0x19FFFB0
	public static List<T> CopyList<T>(this List<T> listsrc)
	{
		var copy = new List<T>();
		for (int i = 0; i < listsrc.Count; i++) copy.Add(listsrc[i]);
		return copy;
	}
// RVA: 0x19FFCE0
	public static List<T> CopyIEnumerableToList<T>(this IEnumerable<T> listsrc)
	{
		var copy = new List<T>();
		foreach (T item in listsrc) copy.Add(item);
		return copy;
	}
// RVA: 0x1369464
	public static void RemoveAts<T>(this List<T> src, List<int> indexs)
	{
		indexs.Sort();
		for (int i = 0; i < indexs.Count; i++) indexs[i] -= i;
		for (int i = 0; i < indexs.Count; i++) src.RemoveAt(indexs[i]);
	}
// RVA: 0x25F05F0
	public static T[] Add<T>(this T[] src, T[] src2)
	{
		var result = new T[src.Length + src2.Length];
		int pos = 0;
		foreach (T item in src) result[pos++] = item;
		foreach (T item in src2) result[pos++] = item;
		return result;
	}
// RVA: 0x194E07C
	public static void Append(this IDictionary target, IDictionary src)
	{
		foreach (object key in src.Keys)
		{
			try { target.Add(key, src[key]); }
			catch (Exception) { }
		}
	}
// RVA: 0x1A0134C
	public static List<TKey> Subtract<TKey, TValue, TValueB>(this Dictionary<TKey, TValue> target, Dictionary<TKey, TValueB> subtrahend)
	{
		var result = new List<TKey>();
		foreach (TKey key in target.Keys)
			if (!subtrahend.ContainsKey(key)) result.Add(key);
		return result;
	}
// RVA: 0x1A01124
	public static List<TKey> Intersection<TKey, TValue, TValueB>(this Dictionary<TKey, TValue> target, Dictionary<TKey, TValueB> other)
	{
		var result = new List<TKey>();
		foreach (TKey key in target.Keys)
			if (other.ContainsKey(key)) result.Add(key);
		return result;
	}
// RVA: 0x1A00E90
	public static List<TKey> DifferentThan<TKey, TValue, TValueB>(this Dictionary<TKey, TValue> target, Dictionary<TKey, TValueB> contrast)
	{
		var result = new List<TKey>();
		foreach (TKey key in target.Keys)
		{
			// 0x1A00FD8：Equals 返回 false 时跳到下一项。
			if (contrast.ContainsKey(key) && contrast[key].Equals(target[key])) result.Add(key);
		}
		return result;
	}
// RVA: 0x1368E4C
	public static void GetChangeList<T>(List<T> oldList, List<T> newList, out List<T> addList, out List<T> deleteList, out List<T> holdList, Func<T, T, bool> isEqual)
	{
		addList = new List<T>();
		deleteList = new List<T>();
		holdList = new List<T>();
		foreach (T oldElm in oldList)
		{
			if (newList.Count != 0 && newList.AnyValue(newElm => isEqual(oldElm, newElm)))
				holdList.Add(oldElm);
			else
				deleteList.Add(oldElm);
		}
		foreach (T newElm in newList)
		{
			if (oldList.Count == 0 || !oldList.AnyValue(oldElm => isEqual(oldElm, newElm)))
				addList.Add(newElm);
		}
	}
// RVA: 0x1545460
	public static T GetFirstKey<T, V>(this IDictionary<T, V> dic)
	{
		foreach (T key in dic.Keys) return key;
		return default(T);
	}
// RVA: 0x25FC2C4
	public static V GetFirstValue<T, V>(this IDictionary<T, V> dic)
	{
		foreach (V value in dic.Values) return value;
		return default(V);
	}
}

}
