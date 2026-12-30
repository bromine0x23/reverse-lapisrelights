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
	// RVA: 0x2C6B540
	static Noise3D() { }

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
			if (!ms_IsSupportedChecked)
			{
				ms_IsSupported = SystemInfo.graphicsShaderLevel >= kMinShaderLevel;
				ms_IsSupportedChecked = true;
			}
			return ms_IsSupported;
		}
	}
	public static bool isProperlyLoaded
	{
// RVA: 0x2C6B028
		get
		{
			return ms_NoiseTexture != null;
		}
	}
	public static string isNotSupportedString
	{
// RVA: 0x2C6B0C0
		get
		{
			return string.Format("3D Noise requires higher shader capabilities (Shader Model 3.5 / OpenGL ES 3.0), which are not available on the current platform: graphicsShaderLevel (current/required) = {0} / {1}", SystemInfo.graphicsShaderLevel, kMinShaderLevel);
		}
	}
// RVA: 0x2C6B160
	public static void LoadIfNeeded()
	{
		if (!isSupported) return;
		if (ms_NoiseTexture == null)
		{
			ms_NoiseTexture = LoadTexture3D(Config.Instance.noise3DData, Config.Instance.noise3DSize);
			if (ms_NoiseTexture) ms_NoiseTexture.hideFlags = kHideFlags;
		}
		Shader.SetGlobalTexture("_VLB_NoiseTex3D", ms_NoiseTexture);
		Shader.SetGlobalVector("_VLB_NoiseGlobal", Config.Instance.globalNoiseParam);
	}
// RVA: 0x2C6B350
	private static Texture3D LoadTexture3D(TextAsset textData, int size)
	{
		if (textData == null) return null;
		byte[] data = textData.bytes;
		int count = Mathf.Max(0, size * size * size);
		if (data.Length != count) return null;
		var texture = new Texture3D(size, size, size, TextureFormat.Alpha8, false);
		var colors = new Color[count];
		for (int i = 0; i < count; i++) colors[i] = new Color32(0, 0, 0, data[i]);
		texture.SetPixels(colors);
		texture.Apply();
		return texture;
	}
}

}
