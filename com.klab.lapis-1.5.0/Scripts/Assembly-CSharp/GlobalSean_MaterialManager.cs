// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using System.Collections.Generic;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;
public class MaterialManager : IDisposable
{
	public Dictionary<string, Material> m_Materials;
	public Func<string, Shader> GetShader;
// RVA: 0x1F880FC
	public MaterialManager()
	{
		m_Materials = new Dictionary<string, Material>();
	}
// RVA: 0x1F88170
	public List<string> List()
	{
		var names = new List<string>();
		foreach (var entry in m_Materials) names.Add(entry.Key);
		return names;
	}
// RVA: 0x1F84B10
	public Material Get(string shaderName)
	{
		if (m_Materials.TryGetValue(shaderName, out Material material)) return material;
		Shader shader = GetShader != null ? GetShader(shaderName) : Shader.Find(shaderName);
		if (shader == null)
			throw new ArgumentException(string.Format("Shader not found ({0})", shaderName));
		material = new Material(shader);
		material.name = string.Format("PostFX - {0}", shaderName.Substring(shaderName.LastIndexOf("/") + 1));
		material.hideFlags = HideFlags.DontSave;
		m_Materials.Add(shaderName, material);
		return material;
	}
// RVA: 0x1F882AC
	public void Dispose()
	{
		foreach (var entry in m_Materials) GraphicsHelper.Destroy(entry.Value);
		m_Materials.Clear();
	}
}
