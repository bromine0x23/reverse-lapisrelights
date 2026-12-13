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
			return default(PiplineType);
		}
// RVA: 0x1531CE8
		set
		{
		}
	}
	public AntiAilasing AntiAilas
	{
// RVA: 0x1531CF0
		get
		{
			return default(AntiAilasing);
		}
// RVA: 0x1531CF8
		set
		{
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x1531D00
		get
		{
			return default(int);
		}
	}
	public override string EffectName
	{
// RVA: 0x1531D2C
		get
		{
			return null;
		}
	}
// RVA: 0x1531D74
	public override PiplineSetting Clone()
	{
		return null;
	}
// RVA: 0x1531E4C
	internal override void Interp(PiplineSetting from, PiplineSetting to, float t)
	{
	}
// RVA: 0x1531FC0
	public PiplineSetting()
	{
	}
}
