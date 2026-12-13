// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections.Generic;
using System.Runtime.InteropServices;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace VLB
{
[HelpURL("http://saladgamer.com/vlb-doc/config/")]
public class Config : ScriptableObject
{
	public int geometryLayerID;
	[HighlightNull]
	[FormerlySerializedAs("BeamShader")]
	public Shader beamShader;
	public float globalNoiseScale;
	public Vector3 globalNoiseVelocity;
	[HighlightNull]
	public TextAsset noise3DData;
	public int noise3DSize;
	public Mesh SharedMeshConeZ;
	public Mesh SharedMeshCubeZ;
	public Dictionary<int, Material> mats;
	public Dictionary<int, Material> mats_Level1;
	public Dictionary<int, Material> mats_Level2;
	[HighlightNull]
	public ParticleSystem dustParticlesPrefab;
	public Texture2D L1_LightTexture;
	public Texture2D L1_LightNoise;
	public Shader L1_beamShader;
	private static AssetRef m_Config;
	public Vector4 globalNoiseParam
	{
// RVA: 0x24E1B60
		get
		{
			return default(Vector4);
		}
	}
	public static Config Instance
	{
// RVA: 0x24E07E4
		get
		{
			return null;
		}
	}
// RVA: 0x24E11D4
	public Material GetSharedMaterial(bool noise, bool depthBlend, bool ClippingPlane, bool front, int Level = 0, Texture2D OverrideTexture = default)
	{
		return null;
	}
// RVA: 0x24E1B98
	public Material GetMaterialLevel0(bool noise, bool depthBlend, bool ClippingPlane, bool front)
	{
		return null;
	}
// RVA: 0x24E1DB0
	public Material GetMaterialLevel1(bool noise, bool front, Texture2D LightTexture = default)
	{
		return null;
	}
// RVA: 0x24E2044
	public void Reset()
	{
	}
// RVA: 0x24E20D4
	public ParticleSystem NewVolumetricDustParticles()
	{
		return null;
	}
// RVA: 0x24E2230
	private static void SceneChanged(Scene arg0, Scene arg1)
	{
	}
// RVA: 0x24E2540
	public Config()
	{
	}
}

}
