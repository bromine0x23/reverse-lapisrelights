// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；方法体：ARM64 libil2cpp.so
// =============================================================================

using System;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
[Serializable]
[CreateAssetMenu]
[BindEffectRender(typeof(Wiggle))]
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
			return "Wiggle";
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x17C7A1C
		get
		{
			return 0;
		}
	}
// RVA: 0x17C7740
	public override WiggleSetting Clone()
	{
		var copy = base.Clone();
		copy.Timer = new InterpFloat(Timer.value);
		copy.Speed = new InterpFloat(Speed.value);
		copy.Frequency = new InterpFloat(Frequency.value);
		copy.Amplitude = new InterpFloat(Amplitude.value);
		copy.AutomaticTimer = new InterpBool(AutomaticTimer.value);
		return copy;
	}
// RVA: 0x17C788C
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
		base.Interp(from, to, t);
		var a = from as WiggleSetting;
		var b = to as WiggleSetting;
		Mode = b.Mode;
		Timer.Interp(a.Timer, b.Timer, t);
		Speed.Interp(a.Speed, b.Speed, t);
		Frequency.Interp(a.Frequency, b.Frequency, t);
		Amplitude.Interp(a.Amplitude, b.Amplitude, t);
		AutomaticTimer.Interp(a.AutomaticTimer, b.AutomaticTimer, t);
	}
// RVA: 0x17C7A24
	public WiggleSetting()
	{
		Mode = Algorithm.Complex;
		Timer = new InterpFloat(0f);
		Speed = new InterpFloat(1f);
		Frequency = new InterpFloat(12f);
		Amplitude = new InterpFloat(0.01f);
		AutomaticTimer = new InterpBool(true);
	}
}

}
