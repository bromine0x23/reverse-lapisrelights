// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace SeanLib.PostProcessV2.Tools
{
public static class GraphicsHelper
{
	public static bool isLinearColorSpace
	{
// RVA: 0x17C6E78
		get
		{
			return QualitySettings.activeColorSpace == ColorSpace.Linear;
		}
	}
	public static bool supportsDX11
	{
// RVA: 0x17C6E98
		get
		{
			return SystemInfo.graphicsShaderLevel >= 50 && SystemInfo.supportsComputeShaders;
		}
	}
// RVA: 0x17C6EC8
	public static void Destroy(Object obj)
	{
		if (obj != null) Object.Destroy(obj);
	}
}

}
