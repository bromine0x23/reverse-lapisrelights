// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using SeanLib.PostProcessV2.Tools;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
public class SunShafts : PostEffectRender<SunShaftsSetting>
{
	private enum Passes
	{
		Finnal,
		radial,
		depth,
		nodepth,
		Add,
		FogOnly
	}
	private static class Keys
	{
		public const string _BlurRadius4 = "_BlurRadius4";
		public const string _SunPosition = "_SunPosition";
		public const string _SunThreshold = "_SunThreshold";
		public const string _SunColor = "_SunColor";
	}
	private int rtW;
	private int rtH;
	public RenderTextureManager.RenderTextureReference ShaftTex;
	public override string KeyWords
	{
// RVA: 0x17C5B74
		get
		{
			return null;
		}
	}
	public override bool Enable
	{
// RVA: 0x17C5BBC
		get
		{
			return default(bool);
		}
// RVA: 0x17C5BC4
		set
		{
		}
	}
	public override Material Operation
	{
// RVA: 0x17C5C24
		get
		{
			return null;
		}
	}
	public Material ClearOperation
	{
// RVA: 0x17C5C88
		get
		{
			return null;
		}
	}
	public Transform sunTransform
	{
// RVA: 0x17C5CEC
		get
		{
			return null;
		}
	}
// RVA: 0x17C5DDC
	public override void Prepare()
	{
	}
// RVA: 0x17C60A8
	public override void OnSettingChanged()
	{
	}
// RVA: 0x17C6334
	public override void Release()
	{
	}
// RVA: 0x17C6460
	public override void DebugRender()
	{
	}
// RVA: 0x17C652C
	protected void DrawBorder(RenderTexture dest, Material material)
	{
	}
// RVA: 0x17C68A8
	public SunShafts()
	{
	}
}

}
