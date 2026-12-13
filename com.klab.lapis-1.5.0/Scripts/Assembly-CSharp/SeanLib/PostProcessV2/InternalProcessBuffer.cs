// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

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
			return default(bool);
		}
// RVA: 0x1957380
		set
		{
		}
	}
// RVA: 0x19573A0
	public override void Prepare()
	{
	}
// RVA: 0x1957CF0
	public override void Release()
	{
	}
// RVA: 0x1957D20
	public override void RenderImage()
	{
	}
// RVA: 0x1957428
	private void RequireDepth()
	{
	}
// RVA: 0x19576D8
	private void ReleaseDepth()
	{
	}
// RVA: 0x19577C0
	private void RequireScreenCap()
	{
	}
// RVA: 0x1957A04
	private void ReleaseScreenCap()
	{
	}
// RVA: 0x1957A08
	private void RequireOpaqueCap()
	{
	}
// RVA: 0x1957C08
	private void ReleaseOpaqueCap()
	{
	}
// RVA: 0x1957D24
	public void Update()
	{
	}
// RVA: 0x1957D5C
	public InternalProcessBuffer()
	{
	}
}

}
