// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;

namespace SeanLib.Core
{
public class TypeHelper
{
// RVA: 0x1952A50
	public static object DefaultValue(Type type)
	{
		if (type == null) return null;
		if (type.IsValueType)
		{
			if (type.Equals(typeof(int))) return 0;
			if (type.Equals(typeof(bool))) return false;
			if (type.Equals(typeof(float))) return 0f;
			if (type.Equals(typeof(double))) return 0d;
			if (type.Equals(typeof(long))) return 0L;
			if (type.Equals(typeof(Color))) return Color.white;
			if (type.Equals(typeof(Vector2))) return Vector2.zero;
			if (type.Equals(typeof(Vector3))) return Vector3.zero;
			if (type.Equals(typeof(Vector4))) return Vector4.zero;
			if (type.Equals(typeof(Quaternion))) return Quaternion.identity;
			if (type.Equals(typeof(Rect))) return Rect.zero;
			return Activator.CreateInstance(type);
		}
		if (type.Equals(typeof(string))) return string.Empty;
		if (type.IsSubclassOf(typeof(UnityEngine.Object))) return null;
		if (type.IsArray) return Array.CreateInstance(type.GetElementType(), 0);
		return type.GetConstructor(Type.EmptyTypes) != null ? Activator.CreateInstance(type, true) : null;
	}
// RVA: 0x1953128
	public TypeHelper()
	{
	}
}

}
