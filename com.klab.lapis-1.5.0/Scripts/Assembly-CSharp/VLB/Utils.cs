// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;

namespace VLB
{
public static class Utils
{
// RVA: 0x147F0EC
	public static T NewWithComponent<T>(string name) where T : Component
	{
		return new GameObject(name, typeof(T)).GetComponent<T>();
	}
// RVA: 0x147EFEC
	public static T GetOrAddComponent<T>(this GameObject self) where T : Component
	{
		T component = self.GetComponent<T>();
		return component == null ? self.AddComponent<T>() : component;
	}
// RVA: 0x147F0B4
	public static T GetOrAddComponent<T>(this MonoBehaviour self) where T : Component
	{
		return self.gameObject.GetOrAddComponent<T>();
	}
// RVA: 0x2C6B544
	public static bool HasFlag(this Enum mask, Enum flags)
	{
		return ((int)(object)mask & (int)(object)flags) == (int)(object)flags;
	}
// RVA: 0x2C6B628
	public static Vector2 xy(this Vector3 aVector)
	{
		return new Vector2(aVector.x, aVector.y);
	}
// RVA: 0x2C6B654
	public static Vector2 xz(this Vector3 aVector)
	{
		return new Vector2(aVector.x, aVector.z);
	}
// RVA: 0x2C6B684
	public static Vector2 yz(this Vector3 aVector)
	{
		return new Vector2(aVector.y, aVector.z);
	}
// RVA: 0x2C6B6B8
	public static Vector2 yx(this Vector3 aVector)
	{
		return new Vector2(aVector.y, aVector.x);
	}
// RVA: 0x2C6B6F0
	public static Vector2 zx(this Vector3 aVector)
	{
		return new Vector2(aVector.z, aVector.x);
	}
// RVA: 0x2C6B724
	public static Vector2 zy(this Vector3 aVector)
	{
		return new Vector2(aVector.z, aVector.y);
	}
// RVA: 0x2C6B754
	public static float GetVolumeCubic(this Bounds self)
	{
		return self.size.x * self.size.y * self.size.z;
	}
// RVA: 0x2C6A054
	public static float GetMaxArea2D(this Bounds self)
	{
		return Mathf.Max(Mathf.Max(self.size.x * self.size.y, self.size.y * self.size.z), self.size.x * self.size.z);
	}
// RVA: 0x2C6B7A8
	public static Color Opaque(this Color self)
	{
		return new Color(self.r, self.g, self.b, 1f);
	}
// RVA: 0x2C6B7DC
	public static void GizmosDrawPlane(Vector3 normal, Vector3 position, Color color, float size = 1f)
	{
		Vector3 axis = Mathf.Abs(Vector3.Dot(normal, Vector3.forward)) < 0.999f ? Vector3.forward : Vector3.up;
		Vector3 u = Vector3.Cross(normal, axis).normalized * size;
		Vector3 a = position + u, b = position - u;
		Vector3 v = Quaternion.AngleAxis(90f, normal) * u;
		Vector3 c = position + v, d = position - v;
		Gizmos.matrix = Matrix4x4.identity;
		Gizmos.color = color;
		Gizmos.DrawLine(a, b);
		Gizmos.DrawLine(c, d);
		Gizmos.DrawLine(a, c);
		Gizmos.DrawLine(c, b);
		Gizmos.DrawLine(b, d);
		Gizmos.DrawLine(d, a);
	}
// RVA: 0x2C6A390
	public static Plane TranslateCustom(this Plane plane, Vector3 translation)
	{
		plane.distance += Vector3.Dot(translation.normalized, plane.normal) * translation.magnitude;
		return plane;
	}
}

}
