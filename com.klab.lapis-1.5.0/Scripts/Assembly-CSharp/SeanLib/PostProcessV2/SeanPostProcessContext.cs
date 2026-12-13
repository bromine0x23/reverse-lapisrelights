// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Runtime.CompilerServices;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;
using UnityEngine.Rendering;

namespace SeanLib.PostProcessV2
{
public sealed class SeanPostProcessContext
{
	public Camera camera;
	public RenderTextureManager.RenderTextureReference source;
	public RenderTextureManager.RenderTextureReference destination;
	public RenderTextureManager.RenderTextureReference Last;
	public SeanPostProcessSetting setting;
	public SeanPostProcessLayer process;
	public MaterialManager materialFactory;
	public RenderTextureManager renderTextureFactory;
	public DataSourcePipline DataSource;
	public FinalCompose FinnalCompose;
	public Pipline pipline;
	public CommandBuffer command;
	public int width;
	public int height;
	public int widthUnScale;
	public int heightUnScale;
	public bool interrupted
	{
// RVA: 0x17C32B8
		[CompilerGenerated]
		get
		{
			return default(bool);
		}
// RVA: 0x17C32C0
		[CompilerGenerated]
		private set
		{
		}
	}
	public bool isGBufferAvailable
	{
// RVA: 0x17C3398
		get
		{
			return default(bool);
		}
	}
	public Rect viewport
	{
// RVA: 0x17C33C4
		get
		{
			return default(Rect);
		}
	}
// RVA: 0x17C32CC
	public void Interrupt()
	{
	}
// RVA: 0x17C32D8
	public void Reset()
	{
	}
// RVA: 0x17C33E0
	public RenderTextureFormat GetHDRFormat()
	{
		return default(RenderTextureFormat);
	}
// RVA: 0x17C3424
	public SeanPostProcessContext()
	{
	}
}

}
