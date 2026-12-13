// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using SeanLib.Core;
using UnityEngine;

[Serializable]
public class SceneReference
{
	[InspectorPlus.ReadOnly]
	[SerializeField]
	public string GUID;
	public string DyamicName;
	public bool Dynamic;
	[InspectorPlus.ReadOnly]
	public string TypeName;

	[NonSerialized]
	[HideInInspector]
	public ReferenceObject RefObj;

	[NonSerialized]
	[HideInInspector]
	public UnityEngine.Object ResolvedObj;
	public string Identity
	{
// RVA: 0x1949024
		get
		{
			return null;
		}
// RVA: 0x194902C
		set
		{
		}
	}
	public string Type
	{
// RVA: 0x1949074
		get
		{
			return null;
		}
// RVA: 0x194907C
		set
		{
		}
	}
// RVA: 0x194906C
	public void ClearCache()
	{
	}
// RVA: 0x19490BC
	public void ClearTypeCache()
	{
	}
// RVA: 0x1544F4C
	public virtual T Resolve<T>() where T : Component
	{
		return null;
	}
// RVA: 0x19490C4
	public virtual UnityEngine.Object Resolve()
	{
		return null;
	}
// RVA: 0x1949268
	public virtual SceneReference Clone()
	{
		return null;
	}
// RVA: 0x19492F4
	public SceneReference()
	{
	}
}
