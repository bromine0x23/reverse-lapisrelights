// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using SeanLib.Core;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class SeanPostProcessLayer : MonoBehaviour
{
	public VolumeMachine volumeMachine;
	private Camera camera;
	[InspectorPlus.ReadOnly]
	[Tooltip("Always get renderData from this object")]
	public SeanPostProcessSetting RuntimeSetting;
	public SeanPostProcessContext Context;
	public List<EffectRenderer> BuiltinFX;
	public List<PostEffectRender> PostFX;
	public bool forceRenderTexture;
	private RenderTextureManager.RenderTextureReference output;
	public Action<SeanPostProcessLayer> onPostRender;
	private RenderTextureManager.RenderTextureReference rt0;
	private readonly List<PostEffectRender> enabledFX;
// RVA: 0x17C2270
	public RenderTexture OutputRT()
	{
		return null;
	}
// RVA: 0x17C3604
	public void SetRuntimeSetting(SeanPostProcessSetting setting)
	{
	}
// RVA: 0x17C3BA0
	private void OnEnable()
	{
	}
// RVA: 0x17C407C
	public void OnPreRender()
	{
	}
// RVA: 0x17C4794
	[InspectorPlus.Button]
	public void ShowPostFXSequncen()
	{
	}
// RVA: 0x17C4894
	private void OnPostRender()
	{
	}
// RVA: 0x17C4A90
	private void OnDestroy()
	{
	}
// RVA: 0x17C4A94
	private void OnDisable()
	{
	}
// RVA: 0x17C4D30
	private void OnTriggerEnter(Collider other)
	{
	}
// RVA: 0x17C4DFC
	private void OnTriggerExit(Collider other)
	{
	}
// RVA: 0x17C4EC8
	private void OnValidate()
	{
	}
// RVA: 0x17C4EE4
	public SeanPostProcessLayer()
	{
	}
}

}
