// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using SeanLib.Core;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;
using UnityEngine.Rendering;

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
		return output?.texture;
	}
// RVA: 0x17C3604
	public void SetRuntimeSetting(SeanPostProcessSetting setting)
	{
		RuntimeSetting = setting.Clone();
		RuntimeSetting.MarkAllSettingChanged = true;
	}
// RVA: 0x17C3BA0
	private void OnEnable()
	{
		volumeMachine.Layer = this;
		volumeMachine.OnEnable();
		if (BuiltinFX.Count == 0)
		{
			camera = GetComponent<Camera>();
			Context.camera = camera;
			Context.process = this;
			Context.DataSource = new DataSourcePipline(Context);
			Context.FinnalCompose = new FinalCompose(Context);
			var blur = new Blur(Context);
			var color = new ColorAdjust(Context);
			var vignette = new Vignette(Context);
			var bloom = new Bloom(Context);
			var glow = new Glow(Context);
			var tone = new ToneMapping(Context);
			BuiltinFX.Add(Context.DataSource);
			BuiltinFX.Add(glow);
			BuiltinFX.Add(bloom);
			BuiltinFX.Add(blur);
			BuiltinFX.Add(tone);
			BuiltinFX.Add(color);
			BuiltinFX.Add(vignette);
			BuiltinFX.Add(Context.FinnalCompose);
		}
		Context.setting = RuntimeSetting;
		foreach (var effect in BuiltinFX)
		{
			var setting = effect.GetSetting<EffectSetting>();
			if (setting != null) setting.Changed = true;
		}
		foreach (var effect in PostFX)
			if (effect._setting != null) effect._setting.Changed = true;
		if (Application.isPlaying) OnPreRender();
	}
// RVA: 0x17C407C
	public void OnPreRender()
	{
		Context.Reset();
		volumeMachine.OnPreRender();
		Context.setting = RuntimeSetting;
		foreach (var effect in BuiltinFX)
		{
			bool active = effect.Enable;
			Context.FinnalCompose.ActiveBuiltinFX(effect.KeyWords, active);
			if (active) effect.Prepare();
		}
		if (Context.DataSource.Setting.piplineType != PiplineType.Unity)
		{
			Context.source.id = (Context.pipline as ZBufferPipline).Color.id;
			Context.destination.id = BuiltinRenderTextureType.None;
			Context.destination.texture = null;
		}
		Context.Last = Context.source;
		foreach (var effect in BuiltinFX)
		{
			if (effect.Enable) effect.RenderImage();
			if (Context.interrupted) return;
		}

		var source = Context.FinnalCompose.ComposeFinnal;
		enabledFX.Clear();
		foreach (var effect in PostFX)
			if (effect.Enable) enabledFX.Add(effect);
		for (int i = 0; i < enabledFX.Count; i++)
		{
			var effect = enabledFX[i];
			effect.Source = source;
			effect.Context = Context;
			if (!forceRenderTexture && i == enabledFX.Count - 1)
				effect.Destination = Context.destination;
			else
				effect.Destination = source == rt0 ? Context.FinnalCompose.ComposeFinnal : rt0;
			if (effect.Destination == rt0 && rt0.texture == null)
			{
				rt0.texture = RenderTexture.GetTemporary(Context.width, Context.height);
				rt0.texture.name = "Post RT0";
			}
			effect.Prepare();
			effect.RenderImage();
			source = effect.Destination;
			if (Context.interrupted) break;
		}
		output = source;
		if (output != null && output.texture != null)
			Context.command.Blit(output.texture, Context.destination.texture);
	}
// RVA: 0x17C4794
	[InspectorPlus.Button]
	public void ShowPostFXSequncen()
	{
		foreach (var effect in PostFX) _ = effect.Enable;
	}
// RVA: 0x17C4894
	private void OnPostRender()
	{
		foreach (var effect in BuiltinFX)
			if (effect.Enable) effect.PostRender();
		foreach (var effect in PostFX) effect.PostRender();
		onPostRender?.Invoke(this);
	}
// RVA: 0x17C4A90
	private void OnDestroy()
	{
	}
// RVA: 0x17C4A94
	private void OnDisable()
	{
		foreach (var effect in BuiltinFX) effect.Release();
		foreach (var effect in PostFX) effect.Release();
		if (rt0.texture != null)
		{
			rt0.texture.Release();
			rt0.texture = null;
		}
		RuntimeSetting.MarkAllSettingChanged = true;
		Context.materialFactory.Dispose();
		Context.renderTextureFactory.ReleaseAll();
		if (Context.command != null)
		{
			camera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, Context.command);
			Context.command = null;
		}
	}
// RVA: 0x17C4D30
	private void OnTriggerEnter(Collider other)
	{
		var volume = other.gameObject.GetComponent<SeanPostProcessVolume>();
		if (volume) volumeMachine.OnEnterVolume(volume);
	}
// RVA: 0x17C4DFC
	private void OnTriggerExit(Collider other)
	{
		var volume = other.gameObject.GetComponent<SeanPostProcessVolume>();
		if (volume) volumeMachine.OnExitVolume(volume);
	}
// RVA: 0x17C4EC8
	private void OnValidate()
	{
		volumeMachine.OnValidate();
	}
// RVA: 0x17C4EE4
	public SeanPostProcessLayer()
	{
		volumeMachine = new VolumeMachine();
		RuntimeSetting = new SeanPostProcessSetting();
		Context = new SeanPostProcessContext();
		BuiltinFX = new List<EffectRenderer>();
		PostFX = new List<PostEffectRender>();
		rt0 = new RenderTextureManager.RenderTextureReference("Addtion0");
		enabledFX = new List<PostEffectRender>();
	}
}

}
