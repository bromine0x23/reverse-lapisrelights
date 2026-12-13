// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;

namespace Google.Developers
{
public class JavaObjWrapper
{
	private IntPtr raw;
	private IntPtr cachedRawClass;
	public IntPtr RawObject
	{
// RVA: 0x1932540
		get
		{
			return default(IntPtr);
		}
	}
	public virtual IntPtr RawClass
	{
// RVA: 0x1932548
		get
		{
			return default(IntPtr);
		}
	}
// RVA: 0x1932420
	protected JavaObjWrapper()
	{
	}
// RVA: 0x193246C
	public JavaObjWrapper(string clazzName)
	{
	}
// RVA: 0x19324E0
	public JavaObjWrapper(IntPtr rawObject)
	{
	}
// RVA: 0x19325C4
	public void CreateInstance(string clazzName, params object[] args)
	{
	}
// RVA: 0x1932708
	protected static jvalue[] ConstructArgArray(object[] theArgs)
	{
		return null;
	}
// RVA: 0x13D08E0
	public static T StaticInvokeObjectCall<T>(string type, string name, string sig, params object[] args)
	{
		return default(T);
	}
// RVA: 0x1932AF0
	public static void StaticInvokeCallVoid(string type, string name, string sig, params object[] args)
	{
	}
// RVA: 0x13CB134
	public static T GetStaticObjectField<T>(string clsName, string name, string sig)
	{
		return default(T);
	}
// RVA: 0x1932BB0
	public static int GetStaticIntField(string clsName, string name)
	{
		return default(int);
	}
// RVA: 0x1932C30
	public static string GetStaticStringField(string clsName, string name)
	{
		return null;
	}
// RVA: 0x1932CB0
	public static float GetStaticFloatField(string clsName, string name)
	{
		return default(float);
	}
// RVA: 0x1932D30
	public void InvokeCallVoid(string name, string sig, params object[] args)
	{
	}
// RVA: 0x13CD07C
	public T InvokeCall<T>(string name, string sig, params object[] args)
	{
		return default(T);
	}
// RVA: 0x13D0098
	public static T StaticInvokeCall<T>(string type, string name, string sig, params object[] args)
	{
		return default(T);
	}
// RVA: 0x13CE2F8
	public T InvokeObjectCall<T>(string name, string sig, params object[] theArgs)
	{
		return default(T);
	}
}

}
