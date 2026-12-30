// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using System.Collections.Generic;
using SeanLib.Core;
using SeanLib.PostProcessV2;
using ServiceTools.Reflect;
using UnityEngine;

[Serializable]
public class VolumeMachine
{
	public enum InterpType
	{
		direct,
		timeline,
		volume,
		auto
	}
	public enum VolumeState
	{
		Stable,
		Interp
	}
	private DirectInterp directInterp;
	private TimeLineInterp timelineInterp;
	[HideInInspector]
	public SeanPostProcessLayer Layer;
	public SettingsProfile Default;
	private Dictionary<Type, PostEffectRender> postRenderPool;
	[InspectorPlus.ReadOnly]
	public InterpType interpType;
	[InspectorPlus.ReadOnly]
	public VolumeState State;
	public ISettingInterp ActiveInterp
	{
// RVA: 0x2C73B4C
		get
		{
			switch (interpType)
			{
				case InterpType.timeline: return timelineInterp;
				case InterpType.volume: throw new NotImplementedException();
				default: return directInterp;
			}
		}
	}
// RVA: 0x2C73BE0
	public bool SetStates(SeanPostProcessSetting from, SeanPostProcessSetting to)
	{
		if (ActiveInterp.To == to) return false;
		ActiveInterp.output = Layer.RuntimeSetting;
		ActiveInterp.From = from;
		ActiveInterp.To = to;
		ActiveInterp.OnEnd = InterpEnd;
		State = VolumeState.Interp;
		RefreshPostFX(null, to);
		ActiveInterp.Start();
		return true;
	}
// RVA: 0x2C7435C
	private void InterpEnd()
	{
		State = VolumeState.Stable;
	}
// RVA: 0x2C74364
	public bool SetStates(SeanPostProcessSetting to)
	{
		if (ActiveInterp.To == to) return false;
		return SetStates(Layer.RuntimeSetting.Clone(), to);
	}
// RVA: 0x2C74470
	public void OnPreRender()
	{
		ActiveInterp.output = Layer.RuntimeSetting;
		if (State == VolumeState.Interp) ActiveInterp.UpdateSettingInterp();
	}
// RVA: 0x2C73F70
	public void RefreshPostFX(SeanPostProcessSetting stateFrom, SeanPostProcessSetting stateTo)
	{
		Layer.PostFX.Clear();
		Layer.RuntimeSetting.PostEffectSettings.Clear();
		foreach (var setting in stateTo.PostEffectSettings)
			if (setting != null)
				Layer.RuntimeSetting.PostEffectSettings.Add(UnityEngine.Object.Instantiate(setting));
		foreach (var setting in Layer.RuntimeSetting.PostEffectSettings)
		{
			Type type = ReflecTool.GetAttribute<BindEffectRender>(setting.GetType()).renderType;
			if (!postRenderPool.TryGetValue(type, out var render))
			{
				render = ReflecTool.Instantiate(type) as PostEffectRender;
				postRenderPool[type] = render;
			}
			render._setting = setting;
			Layer.PostFX.Add(render);
		}
	}
// RVA: 0x2C745D4
	public void OnEnterVolume(SeanPostProcessVolume volume)
	{
	}
// RVA: 0x2C745D8
	public void OnExitVolume(SeanPostProcessVolume volume)
	{
	}
// RVA: 0x2C745DC
	public void OnEnable()
	{
		if (Default != null) Layer.SetRuntimeSetting(Default.setting);
	}
// RVA: 0x2C7467C
	public void OnValidate()
	{
		if (Default != null) Layer.SetRuntimeSetting(Default.setting);
	}
// RVA: 0x2C7471C
	public VolumeMachine()
	{
		directInterp = new DirectInterp();
		timelineInterp = new TimeLineInterp();
		postRenderPool = new Dictionary<Type, PostEffectRender>();
	}
}
