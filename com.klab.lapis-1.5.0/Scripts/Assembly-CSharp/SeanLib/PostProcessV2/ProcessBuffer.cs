// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using SeanLib.Core;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
[InspectorPlus.HelpBox]
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class ProcessBuffer : MonoBehaviour
{
	public static class RTs
	{
		public const string ScreenDepth = "Screen_DepthTexture";
		public const string ScreenCap = "_SeanGlobleGrab";
		public const string OpaqueCap = "_ScreenCopyTexture";
	}
	[Tooltip("ä\u00b8\u008dé\u0080\u008fæ\u0098\u008eç\u0089©ä½\u0093æ·±åº¦:Screen_DepthTexture")]
	public bool OpaqueDepth;
	[Tooltip("ä\u00b8\u008dé\u0080\u008fæ\u0098\u008eç\u0089©ä½\u0093æ\u0088ªå±\u008f:_ScreenCopyTexture")]
	public bool OpaqueCap;
	[Tooltip("æ\u0088ªå±\u008f:_SeanGlobleGrab")]
	public bool ScreenCap;
	private SeanPostProcessLayer layer;
	private Camera _camera;
	private InternalProcessBuffer Process;
	[InspectorPlus.ReadOnly]
	public Vector4 ScreenCapRatio;
	[InspectorPlus.ReadOnly]
	public Vector4 ScreenCapSize;
	public RenderTexture ScreenCapRT
	{
// RVA: 0x17C21AC
		get
		{
			return Layer.OutputRT();
		}
	}
	public SeanPostProcessLayer Layer
	{
// RVA: 0x17C21DC
		get
		{
			if (!layer) layer = GetComponent<SeanPostProcessLayer>();
			return layer;
		}
	}
	public Camera Camera
	{
// RVA: 0x17C2288
		get
		{
			if (!_camera) _camera = GetComponent<Camera>();
			return _camera;
		}
	}
	public RenderTextureManager RTManager
	{
// RVA: 0x17C231C
		get
		{
			return Layer.Context.renderTextureFactory;
		}
	}
	public MaterialManager MatManager
	{
// RVA: 0x17C2344
		get
		{
			return Layer.Context.materialFactory;
		}
	}
// RVA: 0x17C236C
	private void OnEnable()
	{
	}
// RVA: 0x17C2370
	private void Update()
	{
		if (!Layer || !Layer.enabled) return;
		if (Layer.BuiltinFX.Contains(Process))
			Process.Update();
		else
		{
			Process.Buffer = this;
			Layer.BuiltinFX.Add(Process);
		}
	}
// RVA: 0x17C2488
	private void OnDisable()
	{
		Process.Release();
		if (Layer) Layer.BuiltinFX.Remove(Process);
	}
// RVA: 0x17C2554
	[InspectorPlus.Button]
	public void ShowRTs()
	{
		foreach (var entry in Layer.Context.renderTextureFactory.RenderTextureDic)
			_ = entry.Value.Buffer;
	}
// RVA: 0x17C2660
	[InspectorPlus.Button]
	public void ShowBuffers()
	{
		foreach (var entry in RTManager.RenderTextureDic)
			_ = entry.Value.Buffer;
	}
// RVA: 0x17C275C
	[InspectorPlus.Button]
	public void ShowMaterials()
	{
		foreach (var entry in MatManager.m_Materials) { }
	}
// RVA: 0x17C2848
	public ProcessBuffer()
	{
		Process = new InternalProcessBuffer();
		ScreenCapRatio = new Vector4(1f, 1f, 0f, 0f);
		ScreenCapSize = new Vector4(1f, 1f, 0f, 0f);
	}
}

}
