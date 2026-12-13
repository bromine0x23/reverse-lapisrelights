// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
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
			get;
// RVA: 0x17C7268
			private set;
		}
// RVA: 0x17C3558
		internal RenderTextureReference(string name, string belong = "")
		{
			this.name = name;
			belongTo = belong;
		}
// RVA: 0x17C7128
		public void Release()
		{
			if (texture == null) return;
			RenderTexture.ReleaseTemporary(texture);
			texture = null;
		}
	}
	public Dictionary<string, RenderTextureReference> RenderTextureDic;
// RVA: 0x17C6F68
	public List<string> List()
	{
		var names = new List<string>();
		foreach (var key in RenderTextureDic.Keys) names.Add(key);
		return names;
	}
// RVA: 0x17C70B0
	public RenderTextureReference Find(string name)
	{
		RenderTextureDic.TryGetValue(name, out var rt);
		return rt;
	}
// RVA: 0x17C61AC
	public RenderTextureReference Get(string name, int width, int height, int depthBuffer = 0, RenderTextureFormat format = RenderTextureFormat.Default, RenderTextureReadWrite rw = RenderTextureReadWrite.Default, FilterMode filterMode = FilterMode.Bilinear, TextureWrapMode wrapMode = TextureWrapMode.Clamp, int AntiAliasing = 1)
	{
		if (RenderTextureDic.TryGetValue(name, out var rt)) return rt;
		var texture = RenderTexture.GetTemporary(width, height, depthBuffer, format, rw, AntiAliasing);
		texture.filterMode = filterMode;
		texture.wrapMode = wrapMode;
		texture.name = name;
		rt = new RenderTextureReference(name) { texture = texture, id = name };
		RenderTextureDic[name] = rt;
		return rt;
	}
// RVA: 0x17C63A4
	public void Release(RenderTextureReference rt, string leader)
	{
		if (rt == null || !RenderTextureDic.ContainsKey(rt.name) || rt.belongTo != leader) return;
		RenderTextureDic.Remove(rt.name);
		rt.Release();
	}
// RVA: 0x17C71B0
	public void ReleaseAll()
	{
		foreach (var entry in RenderTextureDic) entry.Value.Release();
		RenderTextureDic.Clear();
	}
// RVA: 0x17C4D2C
	public void Dispose()
	{
		ReleaseAll();
	}
// RVA: 0x17C3594
	public RenderTextureManager()
	{
		RenderTextureDic = new Dictionary<string, RenderTextureReference>();
	}
}

}
