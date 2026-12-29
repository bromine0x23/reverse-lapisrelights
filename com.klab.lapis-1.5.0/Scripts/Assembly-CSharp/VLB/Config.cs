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
			return new Vector4(globalNoiseVelocity.x, globalNoiseVelocity.y, globalNoiseVelocity.z, globalNoiseScale);
		}
	}
	public static Config Instance
	{
// RVA: 0x24E07E4
		get
		{
			if (m_Config == null || !m_Config.IsVaild)
			{
				m_Config = ResourceManager.LoadSync("VolumetricLight/Config", typeof(Config));
				SceneManager.activeSceneChanged -= SceneChanged;
				SceneManager.activeSceneChanged += SceneChanged;
			}
			return m_Config.Asset as Config;
		}
	}
// RVA: 0x24E11D4
	public Material GetSharedMaterial(bool noise, bool depthBlend, bool ClippingPlane, bool front, int Level = 0, Texture2D OverrideTexture = default)
	{
		if (Level == 0) return GetMaterialLevel0(noise, depthBlend, ClippingPlane, front);
		if (Level == 1) return GetMaterialLevel1(noise, front, OverrideTexture);
		return null;
	}
// RVA: 0x24E1B98
	public Material GetMaterialLevel0(bool noise, bool depthBlend, bool ClippingPlane, bool front)
	{
		int key = (noise ? 1 : 0) | (depthBlend ? 2 : 0) | (ClippingPlane ? 4 : 0) | (front ? 8 : 0);
		if (!mats.TryGetValue(key, out Material mat))
		{
			mat = new Material(beamShader) { enableInstancing = true, name = key.ToString() };
			mat.renderQueue += mats.Count;
			mat.SetInt("_Cull", front ? 1 : 2);
			if (noise) mat.EnableKeyword("VLB_NOISE_3D");
			if (depthBlend) mat.EnableKeyword("VLB_DEPTH_BLEND");
			if (ClippingPlane) mat.EnableKeyword("VLB_CLIPPING_PLANE");
			mats[key] = mat;
		}
		return mat;
	}
// RVA: 0x24E1DB0
	public Material GetMaterialLevel1(bool noise, bool front, Texture2D LightTexture = default)
	{
		int key = (noise ? 1 : 0) | (front ? 2 : 0);
		if (LightTexture) key += LightTexture.GetInstanceID();
		if (!mats_Level1.TryGetValue(key, out Material mat))
		{
			mat = new Material(L1_beamShader) { name = "LOD1" + key.ToString() };
			mat.renderQueue += mats_Level1.Count + 100;
			mat.SetInt("_Cull", front ? 1 : 2);
			mat.enableInstancing = true;
			if (noise)
			{
				if (!LightTexture) LightTexture = L1_LightNoise;
				mat.EnableKeyword("VLB_NOISE_3D");
			}
			else if (!LightTexture) LightTexture = L1_LightTexture;
			mat.SetTexture("_MainTex", LightTexture);
			mats_Level1[key] = mat;
		}
		return mat;
	}
// RVA: 0x24E2044
	public void Reset()
	{
		geometryLayerID = 1;
		globalNoiseScale = Consts.NoiseScaleDefault;
		globalNoiseVelocity = Consts.NoiseVelocityDefault;
		noise3DSize = 64;
	}
// RVA: 0x24E20D4
	public ParticleSystem NewVolumetricDustParticles()
	{
		if (!dustParticlesPrefab)
		{
			_ = Application.isPlaying;
			return null;
		}
		var particles = Instantiate(dustParticlesPrefab);
		particles.useAutoRandomSeed = false;
		particles.name = "Dust Particles";
		particles.gameObject.hideFlags = Consts.ProceduralObjectsHideFlags;
		particles.gameObject.SetActive(true);
		return particles;
	}
// RVA: 0x24E2230
	private static void SceneChanged(Scene arg0, Scene arg1)
	{
		if (m_Config == null || !m_Config.IsVaild) return;
		foreach (var entry in Instance.mats) DestroyImmediate(entry.Value);
		foreach (var entry in Instance.mats_Level1) DestroyImmediate(entry.Value);
		foreach (var entry in Instance.mats_Level2) DestroyImmediate(entry.Value);
		Instance.mats.Clear();
		Instance.mats_Level1.Clear();
		Instance.mats_Level2.Clear();
	}
// RVA: 0x24E2540
	public Config()
	{
		geometryLayerID = 1;
		globalNoiseScale = Consts.NoiseScaleDefault;
		globalNoiseVelocity = Consts.NoiseVelocityDefault;
		noise3DSize = 64;
		mats = new Dictionary<int, Material>();
		mats_Level1 = new Dictionary<int, Material>();
		mats_Level2 = new Dictionary<int, Material>();
	}
}

}
