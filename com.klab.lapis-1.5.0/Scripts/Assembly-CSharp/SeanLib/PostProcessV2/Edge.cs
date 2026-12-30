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
		// RVA: 0x1955A4C
		static Keys()
		{
			vert_Offset = Shader.PropertyToID("vert_Offset");
			_Sensitivity = Shader.PropertyToID("_Sensitivity");
			_ErrorPeriod = Shader.PropertyToID("_ErrorPeriod");
			_ErrorRange = Shader.PropertyToID("_ErrorRange");
			_EdgeTex = Shader.PropertyToID("_EdgeTex");
		}
	}
	public RenderTextureManager.RenderTextureReference EdgeDetect;
	public RenderTextureManager.RenderTextureReference Stylize;
	public override bool Enable
	{
// RVA: 0x1954F38
		get
		{
			return GlobleEnable && Setting.enable;
		}
// RVA: 0x1954FC0
		set
		{
			Setting.enable = value;
		}
	}
	public override Material Operation
	{
// RVA: 0x1955030
		get
		{
			return Context.materialFactory.Get("Hidden/Edge");
		}
	}
// RVA: 0x1955094
	public override void OnSettingChanged()
	{
		base.OnSettingChanged();
		Release();
		EdgeDetect = Context.renderTextureFactory.Get(Keys.Edge_Tex, Context.width, Context.height);
		EdgeDetect.belongTo = KeyWords;
		if (Setting.Stylize.value)
			Stylize = Context.renderTextureFactory.Get(Keys.EdgeStylize_Tex, Context.width / 2, Context.height / 2);
	}
// RVA: 0x19551F8
	public override void Prepare()
	{
		base.Prepare();
	}
// RVA: 0x1955248
	public override void Release()
	{
		base.Release();
		if (EdgeDetect != null)
		{
			Context.renderTextureFactory.Release(EdgeDetect, KeyWords);
			EdgeDetect = null;
		}
		if (Stylize != null)
		{
			Context.renderTextureFactory.Release(Stylize, KeyWords);
			Stylize = null;
		}
	}
// RVA: 0x1955300
	public override void RenderImage()
	{
		switch (Setting.method)
		{
			case EdgeMethod.sobel:
				Operation.SetFloat(Keys.vert_Offset, Setting.Size.value);
				Operation.SetVector(Keys._Sensitivity, Vector4.zero);
				Context.command.Blit(Source.texture, EdgeDetect.texture, Operation, (int)Passes.Sobel);
				break;
			case EdgeMethod.normalDepth:
				Operation.SetFloat(Keys.vert_Offset, Setting.Size.value);
				Operation.SetVector(Keys._Sensitivity, new Vector4(Setting.SensitivityNormal.value,
					Setting.SensitivityDepth.value, 0f, 0f));
				Context.command.Blit(Source.texture, EdgeDetect.texture, Operation, (int)Passes.normalDepth);
				break;
		}
		if (Setting.Stylize.value)
		{
			Operation.SetFloat(Keys._ErrorPeriod, Setting.ErrorPeriod.value);
			Operation.SetFloat(Keys._ErrorRange, Setting.ErrorRange.value);
			Context.command.Blit(EdgeDetect.texture, Stylize.texture, Operation, (int)Passes.Stylize);
			Operation.SetTexture(Keys._EdgeTex, Stylize.texture);
		}
		else Operation.SetTexture(Keys._EdgeTex, EdgeDetect.texture);
		Context.command.Blit(Source.texture, Destination.texture, Operation, (int)Passes.Compose);
		base.RenderImage();
	}
// RVA: 0x19558CC
	public override void DebugRender()
	{
		base.DebugRender();
		if (Setting.debugShow == 1)
			Context.command.Blit(EdgeDetect.texture, Context.destination.texture);
		else if (Setting.debugShow == 2 && Stylize != null)
			Context.command.Blit(Stylize.texture, Context.destination.texture);
	}
// RVA: 0x19559FC
	public Edge()
	{
	}
}

}
