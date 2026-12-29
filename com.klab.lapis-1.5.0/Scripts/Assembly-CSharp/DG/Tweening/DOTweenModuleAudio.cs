// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；方法体与闭包：ARM64 libil2cpp.so
// =============================================================================

using UnityEngine;
using UnityEngine.Audio;

namespace DG.Tweening
{
public static class DOTweenModuleAudio
{
	// RVA: 0x21E4538
	public static Tweener DOFade(this AudioSource target, float endValue, float duration)
	{
		if (endValue < 0f) endValue = 0f;
		else if (endValue > 1f) endValue = 1f;
		return DOTween.To(() => target.volume, v => target.volume = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E4698
	public static Tweener DOPitch(this AudioSource target, float endValue, float duration)
	{
		return DOTween.To(() => target.pitch, v => target.pitch = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E47D0
	public static Tweener DOSetFloat(this AudioMixer target, string floatName, float endValue, float duration)
	{
		return DOTween.To(() =>
		{
		    target.GetFloat(floatName, out float value);
		    return value;
		}, value => target.SetFloat(floatName, value), endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E490C
	public static int DOComplete(this AudioMixer target, bool withCallbacks = false)
	{
		return DOTween.Complete(target, withCallbacks);
	}
	// RVA: 0x21E4984
	public static int DOKill(this AudioMixer target, bool complete = false)
	{
		return DOTween.Kill(target, complete);
	}
	// RVA: 0x21E49FC
	public static int DOFlip(this AudioMixer target)
	{
		return DOTween.Flip(target);
	}
	// RVA: 0x21E4A64
	public static int DOGoto(this AudioMixer target, float to, bool andPlay = false)
	{
		return DOTween.Goto(target, to, andPlay);
	}
	// RVA: 0x21E4AEC
	public static int DOPause(this AudioMixer target)
	{
		return DOTween.Pause(target);
	}
	// RVA: 0x21E4B54
	public static int DOPlay(this AudioMixer target)
	{
		return DOTween.Play(target);
	}
	// RVA: 0x21E4BBC
	public static int DOPlayBackwards(this AudioMixer target)
	{
		return DOTween.PlayBackwards(target);
	}
	// RVA: 0x21E4C24
	public static int DOPlayForward(this AudioMixer target)
	{
		return DOTween.PlayForward(target);
	}
	// RVA: 0x21E4C8C
	public static int DORestart(this AudioMixer target)
	{
		return DOTween.Restart(target);
	}
	// RVA: 0x21E4CFC
	public static int DORewind(this AudioMixer target)
	{
		return DOTween.Rewind(target);
	}
	// RVA: 0x21E4D68
	public static int DOSmoothRewind(this AudioMixer target)
	{
		return DOTween.SmoothRewind(target);
	}
	// RVA: 0x21E4DD0
	public static int DOTogglePause(this AudioMixer target)
	{
		return DOTween.TogglePause(target);
	}
}

}
