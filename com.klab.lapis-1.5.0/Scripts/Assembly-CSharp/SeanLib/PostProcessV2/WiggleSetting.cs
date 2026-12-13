// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
[Serializable]
[CreateAssetMenu]
public class WiggleSetting : PostEffectSetting<WiggleSetting>
{
	public enum Algorithm
	{
		Simple,
		Complex
	}
	[Tooltip("Animation type. Complex is slower but looks more natural.")]
	public Algorithm Mode;
	public InterpFloat Timer;
	[Tooltip("Wave animation speed.")]
	public InterpFloat Speed;
	[Tooltip("Wave frequency (higher means more waves).")]
	public InterpFloat Frequency;
	[Tooltip("Wave amplitude (higher means bigger waves).")]
	public InterpFloat Amplitude;
	[Tooltip("Automatically animate this effect at runtime.")]
	public InterpBool AutomaticTimer;
	public override string EffectName
	{
// RVA: 0x17C76F8
		get
		{
			return null;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x17C7A1C
		get
		{
			return default(int);
		}
	}
// RVA: 0x17C7740
	public override WiggleSetting Clone()
	{
		return null;
	}
// RVA: 0x17C788C
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
	}
// RVA: 0x17C7A24
	public WiggleSetting()
	{
	}
}

}
