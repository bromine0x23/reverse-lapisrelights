// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;
using UnityEngine.Rendering;

namespace VLB
{
[ExecuteInEditMode]
[AddComponentMenu("")]
[HelpURL("http://saladgamer.com/vlb-doc/comp-lightbeam/")]
public class BeamGeometry : MonoBehaviour
{
	public bool front;
	public VolumetricLightBeam.LOD Lod;
	public Texture2D overrideTexture;
	private const int kNbSegments = 0;
	public VolumetricLightBeam m_Master;
	public MeshRenderer meshRenderer
	{
// RVA: 0x24E01D4
		get;
// RVA: 0x24E01DC
		private set;
	}
	public MeshFilter meshFilter
	{
// RVA: 0x24E01E4
		get;
// RVA: 0x24E01EC
		private set;
	}
	public Material material
	{
// RVA: 0x24E01F4
		get;
// RVA: 0x24E01FC
		private set;
	}
	public Mesh coneMesh
	{
// RVA: 0x24E0204
		get;
// RVA: 0x24E020C
		private set;
	}
	public bool visible
	{
// RVA: 0x24E0214
		get
		{
			// 原生入口先检查托管空引用，再调用 UnityEngine.Object.op_Implicit。
			if (ReferenceEquals(meshRenderer, null)) throw new System.NullReferenceException();
			return meshRenderer;
		}
// RVA: 0x24E0288
		set
		{
			if (meshRenderer) meshRenderer.enabled = value;
		}
	}
// RVA: 0x24E032C
	private void Start()
	{
		if (!m_Master) DestroyImmediate(gameObject);
	}
// RVA: 0x24E03EC
	private void OnDestroy()
	{
		if (material) material = null;
	}
// RVA: 0x24E0464
	public void Initialize(VolumetricLightBeam master)
	{
		HideFlags flags = Consts.ProceduralObjectsHideFlags;
		m_Master = master;
		Lod = master.lod;
		bool noise = master.NoiseEnabled && m_Master.noiseIntensity > 0f && Noise3D.isSupported;
		bool depth = m_Master.depthBlendDistance > 0f;
		transform.SetParent(master.transform, false);
		meshRenderer = gameObject.GetOrAddComponent<MeshRenderer>();
		ChangeMat(noise, depth, false);
		meshRenderer.hideFlags = flags;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		meshRenderer.lightProbeUsage = LightProbeUsage.Off;
		meshFilter = gameObject.GetOrAddComponent<MeshFilter>();
		meshRenderer.material = material;
		material.hideFlags = flags;
		gameObject.hideFlags = flags;
		gameObject.layer = Config.Instance.geometryLayerID;
		coneMesh = MeshGenerator.GetSharedConeZ_Mesh(m_Master.geomSides);
		meshFilter.mesh = coneMesh;
		UpdateMaterialAndBounds();
	}
// RVA: 0x24E0FB0
	public void ComputeBounds()
	{
		if (!coneMesh || (Time.frameCount & 15) != 0) return;
		float radius = Mathf.Max(m_Master.coneRadiusStart, m_Master.coneRadiusEnd);
		radius = Mathf.Max(coneMesh.bounds.size.x * 0.5f, radius);
		float length = Mathf.Max(coneMesh.bounds.size.z, m_Master.fadeEnd);
		coneMesh.bounds = new Bounds(new Vector3(0f, 0f, length * 0.5f), new Vector3(radius * 2f, radius * 2f, length));
	}
// RVA: 0x24E06EC
	public void ChangeMat(bool noise, bool depthBlend, bool ClippingPlane)
	{
		Lod = m_Master.lod;
		overrideTexture = m_Master.OverrideTexture;
		material = Config.Instance.GetSharedMaterial(noise, depthBlend, ClippingPlane, front, (int)Lod, overrideTexture);
		if (meshRenderer) meshRenderer.material = material;
	}
// RVA: 0x24E120C
	public void UpdateMaterialFast()
	{
		float angle = m_Master.coneAngle * 0.0174532924f * 0.5f;
		Vector2 radius = new Vector2(m_Master.coneRadiusStart, m_Master.coneRadiusEnd);
		var block = MaterialPropertyBlockHelper.GetPropertyBlock(meshRenderer);
		block.SetVector("_ConeSlopeCosSin", new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
		block.SetVector("_ConeRadius", radius);
		block.SetFloat("_ConeApexOffsetZ", m_Master.coneApexOffsetZ);
		block.SetFloat("_Intensity", m_Master.Intensity);
		block.SetColor("_Color", m_Master.color);
		block.SetFloat("_AlphaInside", m_Master.alphaInside);
		block.SetFloat("_AlphaOutside", m_Master.alphaOutside);
		block.SetFloat("_AttenuationLerpLinearQuad", m_Master.attenuationLerpLinearQuad);
		block.SetFloat("_DistanceFadeStart", m_Master.fadeStart);
		block.SetFloat("_DistanceFadeEnd", m_Master.fadeEnd);
		block.SetFloat("_DistanceCamClipping", m_Master.cameraClippingDistance);
		block.SetFloat("_FresnelPow", m_Master.fresnelPow);
		block.SetFloat("_GlareBehind", m_Master.glareBehind);
		block.SetFloat("_GlareFrontal", m_Master.glareFrontal);
		meshRenderer.SetPropertyBlock(block);
		ComputeBounds();
	}
// RVA: 0x24E09AC
	public void UpdateMaterialAndBounds()
	{
		bool oldNoise = material.IsKeywordEnabled("VLB_NOISE_3D");
		bool oldDepth = material.IsKeywordEnabled("VLB_DEPTH_BLEND");
		bool clipping = material.IsKeywordEnabled("VLB_CLIPPING_PLANE");
		bool lodChanged = m_Master.lod != Lod;
		bool textureChanged = m_Master.OverrideTexture != overrideTexture;
		float angle = m_Master.coneAngle * 0.0174532924f * 0.5f;
		Vector2 radius = new Vector2(m_Master.coneRadiusStart, m_Master.coneRadiusEnd);
		var block = MaterialPropertyBlockHelper.GetPropertyBlock(meshRenderer);
		block.SetVector("_ConeSlopeCosSin", new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
		block.SetVector("_ConeRadius", radius);
		block.SetFloat("_ConeApexOffsetZ", m_Master.coneApexOffsetZ);
		block.SetFloat("_Intensity", m_Master.Intensity);
		block.SetColor("_Color", m_Master.color);
		block.SetFloat("_AlphaInside", m_Master.alphaInside);
		block.SetFloat("_AlphaOutside", m_Master.alphaOutside);
		block.SetFloat("_AttenuationLerpLinearQuad", m_Master.attenuationLerpLinearQuad);
		block.SetFloat("_DistanceFadeStart", m_Master.fadeStart);
		block.SetFloat("_DistanceFadeEnd", m_Master.fadeEnd);
		block.SetFloat("_DistanceCamClipping", m_Master.cameraClippingDistance);
		block.SetFloat("_FresnelPow", m_Master.fresnelPow);
		block.SetFloat("_GlareBehind", m_Master.glareBehind);
		block.SetFloat("_GlareFrontal", m_Master.glareFrontal);
		bool depth = m_Master.depthBlendDistance > 0f;
		if (depth) block.SetFloat("_DepthBlendDistance", m_Master.depthBlendDistance);
		bool noise = m_Master.NoiseEnabled && m_Master.noiseIntensity > 0f && Noise3D.isSupported;
		if (noise)
		{
			Noise3D.LoadIfNeeded();
			Vector3 velocity = m_Master.noiseVelocityLocal;
			block.SetVector("_NoiseLocal", new Vector4(velocity.x, velocity.y, velocity.z, m_Master.noiseScaleLocal));
			block.SetVector("_NoiseParam", new Vector3(m_Master.noiseIntensity,
				m_Master.noiseVelocityUseGlobal ? 1f : 0f, m_Master.noiseScaleUseGlobal ? 1f : 0f));
		}
		if (lodChanged || textureChanged || oldDepth != depth || oldNoise != noise)
			ChangeMat(noise, depth, clipping);
		meshRenderer.SetPropertyBlock(block);
		ComputeBounds();
	}
// RVA: 0x24E1580
	public void SetClippingPlane(Plane planeWS)
	{
		bool noise = material.IsKeywordEnabled("VLB_NOISE_3D");
		bool depth = material.IsKeywordEnabled("VLB_DEPTH_BLEND");
		Vector3 normal = planeWS.normal;
		ChangeMat(noise, depth, true);
		var block = MaterialPropertyBlockHelper.GetPropertyBlock(meshRenderer);
		block.SetVector("_ClippingPlaneWS", new Vector4(normal.x, normal.y, normal.z, planeWS.distance));
		meshRenderer.SetPropertyBlock(block);
	}
// RVA: 0x24E16F4
	public void SetClippingPlaneOff()
	{
		ChangeMat(material.IsKeywordEnabled("VLB_NOISE_3D"), material.IsKeywordEnabled("VLB_DEPTH_BLEND"), false);
	}
// RVA: 0x24E1788
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		DrawMeshBounds();
	}
// RVA: 0x24E18AC
	private void DrawRendererBounds()
	{
		Bounds bounds = meshRenderer.bounds;
		Gizmos.DrawWireCube(bounds.center, bounds.size);
	}
// RVA: 0x24E17B8
	private void DrawMeshBounds()
	{
		Bounds bounds = meshFilter.sharedMesh.bounds;
		Gizmos.matrix = transform.localToWorldMatrix;
		Gizmos.DrawWireCube(bounds.center, bounds.size);
	}
// RVA: 0x24E1948
	private void OnWillRenderObject()
	{
		if (!m_Master) return;
		Camera camera = Camera.current;
		if (!material) return;
		var block = MaterialPropertyBlockHelper.GetPropertyBlock(meshRenderer);
		Vector3 dir = transform.InverseTransformDirection(camera.transform.forward).normalized;
		float factor = camera.orthographic ? -1f : m_Master.GetInsideBeamFactor(camera.transform.position);
		block.SetVector("_CameraParams", new Vector4(dir.x, dir.y, dir.z, factor));
		meshRenderer.SetPropertyBlock(block);
	}
// RVA: 0x24E1B50
	public BeamGeometry()
	{
		front = true;
	}
}

}
