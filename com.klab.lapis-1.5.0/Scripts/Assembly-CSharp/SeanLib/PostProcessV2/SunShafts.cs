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
			return "SUNSHAFTS";
		}
	}
	public override bool Enable
	{
// RVA: 0x17C5BBC
		get
		{
			return false;
		}
// RVA: 0x17C5BC4
		set
		{
			Setting.enable = false;
		}
	}
	public override Material Operation
	{
// RVA: 0x17C5C24
		get
		{
			return Context.materialFactory.Get("Hidden/SunShafts");
		}
	}
	public Material ClearOperation
	{
// RVA: 0x17C5C88
		get
		{
			return Context.materialFactory.Get("Hidden/Sean/BuiltIn/SimpleClear");
		}
	}
	public Transform sunTransform
	{
// RVA: 0x17C5CEC
		get
		{
			if (RenderSettings.sun != null) return RenderSettings.sun.transform;
			return Setting.Sun.Resolve<Transform>();
		}
	}
// RVA: 0x17C5DDC
	public override void Prepare()
	{
		base.Prepare();
		var position = sunTransform ? Context.camera.WorldToViewportPoint(sunTransform.position)
			: new Vector3(0.5f, 0.5f, 0f);
		Operation.SetVector(Keys._BlurRadius4, new Vector4(1f, 1f, 0f, 0f) * Setting.sunShaftBlurRadius.value);
		Operation.SetVector(Keys._SunPosition, new Vector4(position.x, position.y, position.z, Setting.maxRadius.value));
		Operation.SetColor(Keys._SunThreshold, Setting.sunThreshold.value);
	}
// RVA: 0x17C60A8
	public override void OnSettingChanged()
	{
		base.OnSettingChanged();
		Release();
		rtW = Context.width / 4;
		rtH = Context.height / 4;
		ShaftTex = Context.renderTextureFactory.Get("SunShaftsTexture", rtW, rtH);
		ShaftTex.belongTo = KeyWords;
	}
// RVA: 0x17C6334
	public override void Release()
	{
		base.Release();
		if (ShaftTex == null) return;
		Context.renderTextureFactory.Release(ShaftTex, KeyWords);
		ShaftTex = null;
	}
// RVA: 0x17C6460
	public override void DebugRender()
	{
		base.DebugRender();
		if (Setting.debugShow == 1 && ShaftTex != null)
			Graphics.Blit(ShaftTex.texture, Context.destination.texture);
	}
// RVA: 0x17C652C
	protected void DrawBorder(RenderTexture dest, Material material)
	{
		RenderTexture.active = dest;
		GL.PushMatrix();
		GL.LoadOrtho();
		for (int pass = 0; pass < material.passCount; pass++)
		{
			material.SetPass(pass);
			float dx = 1f / dest.width;
			GL.Begin(7);
			for (int side = 0; side < 4; side++)
			{
				float x0 = side == 1 ? 1f - 1f / dest.width : 0f;
				float x1 = side == 0 ? dx : 1f;
				float y0 = side == 3 ? 1f - 1f / dest.height : 0f;
				float y1 = side == 2 ? 1f / dest.height : 1f;
				GL.TexCoord2(0f, 1f);
				GL.Vertex3(x0, y0, 0.1f);
				GL.TexCoord2(1f, 1f);
				GL.Vertex3(x1, y0, 0.1f);
				GL.TexCoord2(1f, 0f);
				GL.Vertex3(x1, y1, 0.1f);
				GL.TexCoord2(0f, 0f);
				GL.Vertex3(x0, y1, 0.1f);
			}
			GL.End();
		}
		GL.PopMatrix();
	}
// RVA: 0x17C68A8
	public SunShafts()
	{
	}
}

}
