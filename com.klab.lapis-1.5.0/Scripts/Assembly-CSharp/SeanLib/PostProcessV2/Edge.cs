// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using SeanLib.PostProcessV2.Tools;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
public class Edge : PostEffectRender<EdgeSetting>
{
	private enum Passes
	{
		Sobel,
		normalDepth,
		Stylize,
		Compose
	}
	private static class Keys
	{
		public static readonly int vert_Offset;
		public static readonly int _Sensitivity;
		public static readonly int _ErrorPeriod;
		public static readonly int _ErrorRange;
		public static readonly int _EdgeTex;
		public const string Edge_Tex = "EdgeDetect";
		public const string EdgeStylize_Tex = "EdgeStylize";
	}
	public RenderTextureManager.RenderTextureReference EdgeDetect;
	public RenderTextureManager.RenderTextureReference Stylize;
	public override bool Enable
	{
// RVA: 0x1954F38
		get
		{
			return default(bool);
		}
// RVA: 0x1954FC0
		set
		{
		}
	}
	public override Material Operation
	{
// RVA: 0x1955030
		get
		{
			return null;
		}
	}
// RVA: 0x1955094
	public override void OnSettingChanged()
	{
	}
// RVA: 0x19551F8
	public override void Prepare()
	{
	}
// RVA: 0x1955248
	public override void Release()
	{
	}
// RVA: 0x1955300
	public override void RenderImage()
	{
	}
// RVA: 0x19558CC
	public override void DebugRender()
	{
	}
// RVA: 0x19559FC
	public Edge()
	{
	}
}

}
