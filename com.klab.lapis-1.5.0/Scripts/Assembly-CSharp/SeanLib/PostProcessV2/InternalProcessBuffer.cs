// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;
using UnityEngine.Rendering;

namespace SeanLib.PostProcessV2
{
internal class InternalProcessBuffer : EffectRenderer
{
	public ProcessBuffer Buffer;
	private CommandBuffer GetDepthTexture;
	private CommandBuffer Refraction;
	public override bool Enable
	{
// RVA: 0x1957330
		get
		{
			return GlobleEnable && Buffer.enabled;
		}
// RVA: 0x1957380
		set
		{
			Buffer.enabled = value;
		}
	}
// RVA: 0x19573A0
	public override void Prepare()
	{
		base.Prepare();
		if (Buffer.OpaqueDepth) RequireDepth();
		else ReleaseDepth();
		if (Buffer.ScreenCap) RequireScreenCap();
		if (Buffer.OpaqueCap) RequireOpaqueCap();
		else ReleaseOpaqueCap();
	}
// RVA: 0x1957CF0
	public override void Release()
	{
		base.Release();
		ReleaseDepth();
		ReleaseOpaqueCap();
	}
// RVA: 0x1957D20
	public override void RenderImage()
	{
	}
// RVA: 0x1957428
	private void RequireDepth()
	{
		if (Buffer.Layer.Context.pipline.setting.piplineType == PiplineType.Unity)
		{
			if (GetDepthTexture != null) Release();
			return;
		}
		if (GetDepthTexture != null) return;
		GetDepthTexture = new CommandBuffer { name = "PiplineDepthTexture" };
		var depth = Buffer.RTManager.Get(ProcessBuffer.RTs.ScreenDepth,
			Buffer.Layer.Context.width, Buffer.Layer.Context.height);
		GetDepthTexture.Blit(Buffer.RTManager.Find("_DepthTexture").texture,
			depth.texture, Buffer.Layer.Context.pipline.Operation, 2);
		GetDepthTexture.SetGlobalTexture(ProcessBuffer.RTs.ScreenDepth, depth.texture);
		Buffer.Camera.AddCommandBuffer(CameraEvent.BeforeForwardAlpha, GetDepthTexture);
	}
// RVA: 0x19576D8
	private void ReleaseDepth()
	{
		if (GetDepthTexture == null) return;
		Buffer.Camera.RemoveCommandBuffer(CameraEvent.BeforeForwardAlpha, GetDepthTexture);
		var depth = Buffer.RTManager.Find(ProcessBuffer.RTs.ScreenDepth);
		Buffer.RTManager.Release(depth, string.Empty);
		GetDepthTexture.Release();
		GetDepthTexture = null;
	}
// RVA: 0x19577C0
	private void RequireScreenCap()
	{
		var rt = Buffer.Layer.OutputRT();
		if (!rt) return;
		Shader.SetGlobalTexture(ProcessBuffer.RTs.ScreenCap, rt);
		Buffer.ScreenCapRatio.x = (float)Buffer.Layer.Context.width / Buffer.Layer.Context.height;
		Shader.SetGlobalVector("_SeanGlobleGrab_ST", Buffer.ScreenCapRatio);
		Buffer.ScreenCapSize.z = rt.width;
		Buffer.ScreenCapSize.w = rt.height;
		Buffer.ScreenCapSize.x = 1f / rt.width;
		Buffer.ScreenCapSize.y = 1f / rt.height;
		if (SystemInfo.graphicsUVStartsAtTop && QualitySettings.antiAliasing >= 1)
			Buffer.ScreenCapSize.y = -1f / rt.height;
		Shader.SetGlobalVector("_SeanGlobleGrab_TexelSize", Buffer.ScreenCapSize);
	}
// RVA: 0x1957A04
	private void ReleaseScreenCap()
	{
	}
// RVA: 0x1957A08
	private void RequireOpaqueCap()
	{
		if (Refraction != null) return;
		Refraction = new CommandBuffer { name = "Refraction" };
		var rt = Buffer.RTManager.Get(ProcessBuffer.RTs.OpaqueCap,
			Buffer.Layer.Context.width, Buffer.Layer.Context.height);
		Refraction.Blit(BuiltinRenderTextureType.CurrentActive, rt.texture);
		Refraction.SetGlobalTexture(ProcessBuffer.RTs.OpaqueCap, rt.texture);
		Buffer.Camera.AddCommandBuffer(CameraEvent.BeforeForwardAlpha, Refraction);
	}
// RVA: 0x1957C08
	private void ReleaseOpaqueCap()
	{
		if (Refraction == null) return;
		var rt = Buffer.RTManager.Find(ProcessBuffer.RTs.OpaqueCap);
		Buffer.RTManager.Release(rt, string.Empty);
		Buffer.Camera.RemoveCommandBuffer(CameraEvent.BeforeForwardAlpha, Refraction);
		Refraction.Release();
		Refraction = null;
	}
// RVA: 0x1957D24
	public void Update()
	{
		if (Buffer.ScreenCap) Buffer.Layer.forceRenderTexture = true;
	}
// RVA: 0x1957D5C
	public InternalProcessBuffer()
	{
	}
}

}
