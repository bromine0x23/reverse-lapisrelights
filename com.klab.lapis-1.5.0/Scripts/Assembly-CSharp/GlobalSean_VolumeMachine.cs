// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using System.Collections.Generic;
using SeanLib.Core;
using SeanLib.PostProcessV2;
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
			return null;
		}
	}
// RVA: 0x2C73BE0
	public bool SetStates(SeanPostProcessSetting from, SeanPostProcessSetting to)
	{
		return default(bool);
	}
// RVA: 0x2C7435C
	private void InterpEnd()
	{
	}
// RVA: 0x2C74364
	public bool SetStates(SeanPostProcessSetting to)
	{
		return default(bool);
	}
// RVA: 0x2C74470
	public void OnPreRender()
	{
	}
// RVA: 0x2C73F70
	public void RefreshPostFX(SeanPostProcessSetting stateFrom, SeanPostProcessSetting stateTo)
	{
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
	}
// RVA: 0x2C7467C
	public void OnValidate()
	{
	}
// RVA: 0x2C7471C
	public VolumeMachine()
	{
	}
}
