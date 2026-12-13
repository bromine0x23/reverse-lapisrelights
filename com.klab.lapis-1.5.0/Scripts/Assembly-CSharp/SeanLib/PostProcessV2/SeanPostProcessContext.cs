// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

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
		get;
// RVA: 0x17C32C0
		private set;
	}
	public bool isGBufferAvailable
	{
// RVA: 0x17C3398
		get
		{
			return camera.actualRenderingPath == RenderingPath.DeferredShading;
		}
	}
	public Rect viewport
	{
// RVA: 0x17C33C4
		get
		{
			return camera.rect;
		}
	}
// RVA: 0x17C32CC
	public void Interrupt()
	{
		interrupted = true;
	}
// RVA: 0x17C32D8
	public void Reset()
	{
		if (command == null)
		{
			command = new CommandBuffer { name = "SeanPostProcessV2" };
			camera.AddCommandBuffer(CameraEvent.AfterImageEffects, command);
		}
		interrupted = false;
		Last = null;
		command.Clear();
	}
// RVA: 0x17C33E0
	public RenderTextureFormat GetHDRFormat()
	{
		if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf))
			return RenderTextureFormat.ARGBHalf;
		return SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB2101010)
			? RenderTextureFormat.ARGB2101010 : RenderTextureFormat.Default;
	}
// RVA: 0x17C3424
	public SeanPostProcessContext()
	{
		source = new RenderTextureManager.RenderTextureReference("source");
		destination = new RenderTextureManager.RenderTextureReference("destination");
		materialFactory = new MaterialManager();
		renderTextureFactory = new RenderTextureManager();
		width = Screen.width;
		height = Screen.height;
		widthUnScale = Screen.width;
		heightUnScale = Screen.height;
	}
}

}
