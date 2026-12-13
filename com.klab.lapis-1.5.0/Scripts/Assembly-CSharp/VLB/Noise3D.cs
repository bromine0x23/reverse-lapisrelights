// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

// RVA: 0x2C6B540  .cctor
namespace VLB
{
public static class Noise3D
{
	private static bool ms_IsSupportedChecked;
	private static bool ms_IsSupported;
	private static Texture3D ms_NoiseTexture;
	private const HideFlags kHideFlags = HideFlags.HideAndDontSave;
	private const int kMinShaderLevel = 35;
	public static bool isSupported
	{
// RVA: 0x2C6AF4C
		get
		{
			return default(bool);
		}
	}
	public static bool isProperlyLoaded
	{
// RVA: 0x2C6B028
		get
		{
			return default(bool);
		}
	}
	public static string isNotSupportedString
	{
// RVA: 0x2C6B0C0
		get
		{
			return null;
		}
	}
// RVA: 0x2C6B160
	public static void LoadIfNeeded()
	{
	}
// RVA: 0x2C6B350
	private static Texture3D LoadTexture3D(TextAsset textData, int size)
	{
		return null;
	}
}

}
