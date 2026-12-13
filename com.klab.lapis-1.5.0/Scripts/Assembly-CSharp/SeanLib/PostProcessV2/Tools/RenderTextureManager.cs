// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace SeanLib.PostProcessV2.Tools
{
public class RenderTextureManager : IDisposable
{
	public class RenderTextureReference
	{
		public int ShaderID;
		public string belongTo;
		public RenderTargetIdentifier id;
		public bool Buffer;
		public RenderTexture texture;
		public string name
		{
// RVA: 0x17C7270
			[CompilerGenerated]
			get
			{
				return null;
			}
// RVA: 0x17C7268
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x17C3558
		internal RenderTextureReference(string name, string belong = "")
		{
		}
// RVA: 0x17C7128
		public void Release()
		{
		}
	}
	public Dictionary<string, RenderTextureReference> RenderTextureDic;
// RVA: 0x17C6F68
	public List<string> List()
	{
		return null;
	}
// RVA: 0x17C70B0
	public RenderTextureReference Find(string name)
	{
		return null;
	}
// RVA: 0x17C61AC
	public RenderTextureReference Get(string name, int width, int height, int depthBuffer = 0, RenderTextureFormat format = RenderTextureFormat.Default, RenderTextureReadWrite rw = RenderTextureReadWrite.Default, FilterMode filterMode = FilterMode.Bilinear, TextureWrapMode wrapMode = TextureWrapMode.Clamp, int AntiAliasing = 1)
	{
		return null;
	}
// RVA: 0x17C63A4
	public void Release(RenderTextureReference rt, string leader)
	{
	}
// RVA: 0x17C71B0
	public void ReleaseAll()
	{
	}
// RVA: 0x17C4D2C
	public void Dispose()
	{
	}
// RVA: 0x17C3594
	public RenderTextureManager()
	{
	}
}

}
