// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
public static class GlobleSetting
{
	public static Dictionary<string, bool> SettingEnable;
	public static bool HDR;
	public static Resolution Resolution;
	public static int ResolutionPercent;
	public static Resolution OriginResolution;
// RVA: 0x1955FCC
	static GlobleSetting()
	{
		SettingEnable = new Dictionary<string, bool>();
		HDR = true;
		OriginResolution = Screen.currentResolution;
	}
// RVA: 0x1956068
	public static void SetResolution(int percent)
	{
		ResolutionPercent = percent;
		float scale = percent / 100f;
		SetResolution(new Resolution
		{
			width = (int)(scale * OriginResolution.width),
			height = (int)(scale * OriginResolution.height),
			refreshRate = OriginResolution.refreshRate
		});
	}
// RVA: 0x1956188
	public static void SetResolution(Resolution resolution)
	{
		Resolution = resolution;
		Screen.SetResolution(resolution.width, resolution.height, true);
	}
// RVA: 0x1956244
	public static void Enable(string Key)
	{
		SettingEnable[Key] = true;
	}
// RVA: 0x19562CC
	public static void Disable(string Key)
	{
		SettingEnable[Key] = false;
	}
// RVA: 0x1956354
	public static bool Get(string Key)
	{
		return !SettingEnable.TryGetValue(Key, out bool enabled) || enabled;
	}
}

}
