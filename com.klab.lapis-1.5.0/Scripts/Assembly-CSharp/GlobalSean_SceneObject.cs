// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using SeanLib.Core;
using UnityEngine;

[Serializable]
public class SceneObject
{
	[InspectorPlus.ReadOnly]
	[Header("Hierarchy")]
	[InspectorPlus.Line(InspectorPlus.Line.LineType.Normal)]
	public string Name;
	[InspectorPlus.ReadOnly]
	public string ChildPath;
	[InspectorPlus.ReadOnly]
	public string Root;
	[InspectorPlus.ReadOnly]
	public int Depth;
	[InspectorPlus.ReadOnly]
	public SceneObjectState state;
	[InspectorPlus.ReadOnly]
	public string RefType;
	[Header("AssetData")]
	[InspectorPlus.Line(InspectorPlus.Line.LineType.Normal)]
	public string AssetPath;
	[InspectorPlus.GUID]
	public string GUID;
	[Header("Transform")]
	[InspectorPlus.Line(InspectorPlus.Line.LineType.Normal)]
	public Vector3 LocalPostion;
	public Quaternion LocalRotation;
	public Vector3 LocalScale;
	public Vector3 Postion;
	public Quaternion Rotation;
	public Vector3 Scale;
	public bool Active;
	[Header("Control")]
	[InspectorPlus.Line(InspectorPlus.Line.LineType.Normal)]
	public bool OverrideTransform;
	[Tooltip("è¿\u0090è¡\u008cæ\u0097¶ç»\u0091å®\u009aï¼\u009aè¿\u0099ä\u00b8ªå\u009cºæ\u0099\u00afå\u00af¹è±¡é\u009c\u0080è¦\u0081å\u009c\u00a8è¿\u0090è¡\u008cæ\u0097¶æ\u00a0¹æ\u008d®é\u0080»è¾\u0091å\u008a\u00a8æ\u0080\u0081ç»\u0091å®\u009a")]
	public bool RuntimeBind;
// RVA: 0x1948988
	public ReferenceObject BindInstance(GameObject go)
	{
		return null;
	}
// RVA: 0x1948A58
	public GameObject GetSceneInstance()
	{
		return null;
	}
// RVA: 0x1948B5C
	public Transform GetSceneParent()
	{
		return null;
	}
// RVA: 0x1948D2C
	public SceneObject()
	{
	}
}
