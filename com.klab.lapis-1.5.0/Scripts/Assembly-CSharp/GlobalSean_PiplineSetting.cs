// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class PiplineSetting : EffectSetting<PiplineSetting>
{
	[NonSerialized]
	[HideInInspector]
	public float ratio;
	public InterpFloat resolutionScale;
	[SerializeField]
	private PiplineType _piplineType;
	public InterpVector2 CameraClipping;
	public InterpBool AllowHDR;
	public InterpBool AllowMSAA;
	private AntiAilasing _AntiAilas;
	public DepthTextureMode depthTextureMode;
	public MRTDataTexture MRTTexture;
	public PiplineType piplineType
	{
// RVA: 0x1531CE0
		get
		{
			return _piplineType;
		}
// RVA: 0x1531CE8
		set
		{
			_piplineType = value;
		}
	}
	public AntiAilasing AntiAilas
	{
// RVA: 0x1531CF0
		get
		{
			return _AntiAilas;
		}
// RVA: 0x1531CF8
		set
		{
			_AntiAilas = value;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x1531D00
		get
		{
			if (_piplineType == (PiplineType)2) return (int)_piplineType;
			if (_piplineType == (PiplineType)1) return 4;
			return base.DebugStepCount;
		}
	}
	public override string EffectName
	{
// RVA: 0x1531D2C
		get
		{
			return "DataSource";
		}
	}
// RVA: 0x1531D74
	public override PiplineSetting Clone()
	{
		PiplineSetting copy = base.Clone();
		// 0x1531DFC/0x1531E30 写回 0x38/0x40（this 而非 copy），保留原始赋值目标。
		if (AllowHDR != null) AllowHDR = AllowHDR.Clone<InterpBool>();
		if (AllowMSAA != null) AllowMSAA = AllowMSAA.Clone<InterpBool>();
		return copy;
	}
// RVA: 0x1531E4C
	internal override void Interp(PiplineSetting from, PiplineSetting to, float t)
	{
		base.Interp(from, to, t);
		if (from == null || to == null) return;
		if (resolutionScale == null) return;
		if (resolutionScale.Interp(from.resolutionScale, to.resolutionScale, t)) Changed = true;
		if (_piplineType != to._piplineType)
		{
			_piplineType = to._piplineType;
			Changed = true;
		}
		if (CameraClipping == null) return;
		CameraClipping.Interp(from.CameraClipping, to.CameraClipping, t);
		if (AllowHDR == null) return;
		if (AllowHDR.Interp(from.AllowHDR, to.AllowHDR, t))
		{
			Changed = true;
			// [推断] 0x1531F00 处对同一组参数再次调用 Interp，按原样保留第二次调用。
			AllowHDR.Interp(from.AllowHDR, to.AllowHDR, t);
		}
		if (AllowMSAA == null) return;
		AllowMSAA.Interp(from.AllowMSAA, to.AllowMSAA, t);
		_AntiAilas = to._AntiAilas;
		depthTextureMode = to.depthTextureMode;
		debugShow = to.debugShow;
	}
// RVA: 0x1531FC0
	public PiplineSetting()
	{
		resolutionScale = new InterpFloat(0.5f);
		_piplineType = PiplineType.Unity;
		CameraClipping = new InterpVector2(new Vector2(0.1f, 300f));
		AllowHDR = new InterpBool();
		AllowMSAA = new InterpBool();
		_AntiAilas = (AntiAilasing)1;
	}
}
