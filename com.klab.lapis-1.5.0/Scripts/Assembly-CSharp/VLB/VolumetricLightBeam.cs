// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace VLB
{
[ExecuteInEditMode]
[DisallowMultipleComponent]
[SelectionBase]
[HelpURL("http://saladgamer.com/vlb-doc/comp-lightbeam/")]
public class VolumetricLightBeam : MonoBehaviour
{
	public enum LOD
	{
		Level0,
		Level1
	}
	public enum AttenuationEquation
	{
		Linear,
		Quadratic,
		Blend
	}
	public LOD lod;
	public bool colorFromLight;
	public Renderer QuadRenderer;
	[FormerlySerializedAs("colorValue")]
	public Color color;
	public float Intensity;
	public float alphaInside;
	public float alphaOutside;
	[FormerlySerializedAs("angleFromLight")]
	public bool spotAngleFromLight;
	public float spotAngle;
	[FormerlySerializedAs("radiusStart")]
	public float coneRadiusStart;
	public int geomSides;
	public bool geomCap;
	public bool fadeEndFromLight;
	public AttenuationEquation attenuationEquation;
	public float attenuationCustomBlending;
	public float fadeStart;
	public float fadeEnd;
	public float depthBlendDistance;
	public float cameraClippingDistance;
	public float glareFrontal;
	public float glareBehind;
	[Obsolete]
	public float boostDistanceInside;
	[Obsolete]
	public float fresnelPowInside;
	[FormerlySerializedAs("fresnelPowOutside")]
	public float fresnelPow;
	[SerializeField]
	public bool noiseEnabled;
	public float noiseIntensity;
	public bool noiseScaleUseGlobal;
	public float noiseScaleLocal;
	public bool noiseVelocityUseGlobal;
	public Vector3 noiseVelocityLocal;
	[SerializeField]
	[FormerlySerializedAs("trackChangesDuringPlaytime")]
	private bool _TrackChangesDuringPlaytime;
	[SerializeField]
	private BeamGeometry m_BeamGeom;
	[SerializeField]
	private BeamGeometry m_BeamGeom_back;
	private Coroutine m_CoPlaytimeUpdate;
	public Texture2D OverrideTexture;
	private Light _CachedLight;
	public float coneAngle
	{
// RVA: 0x2C6C8C0
		get
		{
			return Mathf.Atan2(coneRadiusEnd - coneRadiusStart, fadeEnd) * Mathf.Rad2Deg * 2f;
		}
	}
	public float coneRadiusEnd
	{
// RVA: 0x2C6CBDC
		get
		{
			return fadeEnd * Mathf.Tan(spotAngle * Mathf.Deg2Rad * 0.5f);
		}
	}
	public float coneVolume
	{
// RVA: 0x2C6CC68
		get
		{
			float a = coneRadiusStart, b = coneRadiusEnd;
			return fadeEnd * ((a * a + a * b + b * b) * (Mathf.PI / 3f));
		}
	}
	public float coneApexOffsetZ
	{
// RVA: 0x2C6CCBC
		get
		{
			float ratio = coneRadiusStart / coneRadiusEnd;
			return ratio == 1f ? 0f : ratio * fadeEnd / (1f - ratio);
		}
	}
	public float attenuationLerpLinearQuad
	{
// RVA: 0x2C6CD10
		get
		{
			if (attenuationEquation == AttenuationEquation.Linear) return 0f;
			if (attenuationEquation == AttenuationEquation.Quadratic) return 1f;
			return attenuationCustomBlending;
		}
	}
	public bool NoiseEnabled
	{
// RVA: 0x2C6CD38
		get
		{
			return SystemInfo.supports3DTextures && noiseEnabled;
		}
// RVA: 0x2C6CD74
		set
		{
			noiseEnabled = value;
		}
	}
	public bool trackChangesDuringPlaytime
	{
// RVA: 0x2C6CD80
		get
		{
			return _TrackChangesDuringPlaytime;
		}
// RVA: 0x2C6CD88
		set
		{
			_TrackChangesDuringPlaytime = value;
		}
	}
	public bool isCurrentlyTrackingChanges
	{
// RVA: 0x2C6CD94
		get
		{
			return m_CoPlaytimeUpdate != null;
		}
	}
	public bool hasGeometry
	{
// RVA: 0x2C6C960
		get
		{
			return m_BeamGeom != null;
		}
	}
	public Bounds bounds
	{
// RVA: 0x2C6C9D0
		get
		{
			return hasGeometry && m_BeamGeom.meshRenderer ? m_BeamGeom.meshRenderer.bounds : new Bounds(Vector3.zero, Vector3.zero);
		}
	}
	public string meshStats
	{
// RVA: 0x2C6CDA4
		get
		{
			Mesh mesh = m_BeamGeom ? m_BeamGeom.coneMesh : null;
			if (!mesh) return "no mesh available";
			return string.Format("Cone angle: {0:0.0} degrees\nMesh: {1} vertices, {2} triangles",
				coneAngle, mesh.vertexCount, mesh.triangles.Length / 3);
		}
	}
	private Light lightSpotAttached
	{
// RVA: 0x2C6CF2C
		get
		{
			if (_CachedLight == null) TryGetComponent(out _CachedLight);
			return _CachedLight && _CachedLight.type == LightType.Spot ? _CachedLight : null;
		}
	}
// RVA: 0x2C6A4B0
	public void SetClippingPlane(Plane planeWS)
	{
		if (m_BeamGeom) m_BeamGeom.SetClippingPlane(planeWS);
	}
// RVA: 0x2C6A578
	public void SetClippingPlaneOff()
	{
		if (m_BeamGeom) m_BeamGeom.SetClippingPlaneOff();
	}
// RVA: 0x2C6D020
	public float GetInsideBeamFactor(Vector3 posWS)
	{
		Vector3 local = transform.InverseTransformPoint(posWS);
		if (local.z < 0f) return -1f;
		Vector2 direction = new Vector2(local.xy().magnitude, local.z + coneApexOffsetZ).normalized;
		float slope = Mathf.Sin(coneAngle * Mathf.Deg2Rad * 0.5f);
		return Mathf.Clamp((Mathf.Abs(slope) - Mathf.Abs(direction.x)) / 0.1f, -1f, 1f);
	}
// RVA: 0x2C6D1BC
	public void GenerateGeometry()
	{
		ValidateProperties();
		if (m_BeamGeom == null) m_BeamGeom = Utils.NewWithComponent<BeamGeometry>("Beam Geometry");
		m_BeamGeom.Initialize(this);
		m_BeamGeom.visible = enabled;
		if (m_BeamGeom_back == null)
		{
			m_BeamGeom_back = Utils.NewWithComponent<BeamGeometry>("Beam Geometry");
			m_BeamGeom_back.front = false;
		}
		m_BeamGeom_back.Initialize(this);
		m_BeamGeom_back.visible = enabled;
	}
// RVA: 0x2C6D364
	public void UpdateAfterManualPropertyChange()
	{
		if (QuadRenderer)
		{
			var block = MaterialPropertyBlockHelper.GetPropertyBlock(QuadRenderer.GetComponent<Renderer>());
			block.SetColor("_Color", color * Intensity);
			QuadRenderer.GetComponent<Renderer>().SetPropertyBlock(block);
		}
		if (m_BeamGeom) m_BeamGeom.UpdateMaterialFast();
		if (m_BeamGeom_back) m_BeamGeom_back.UpdateMaterialFast();
	}
// RVA: 0x2C6D508
	private void Start()
	{
		GenerateGeometry();
	}
// RVA: 0x2C6D50C
	private void LateUpdate()
	{
		if (!SystemInfo.supportsInstancing)
		{
			if (m_BeamGeom) m_BeamGeom.gameObject.SetActive(false);
			if (m_BeamGeom_back) m_BeamGeom_back.gameObject.SetActive(false);
			return;
		}
		bool active = SeanLib.PostProcessV2.GlobleSetting.Get("VolumetricLight");
		if (m_BeamGeom && m_BeamGeom.gameObject.activeSelf != active) m_BeamGeom.gameObject.SetActive(active);
		if (m_BeamGeom_back && m_BeamGeom_back.gameObject.activeSelf != active) m_BeamGeom_back.gameObject.SetActive(active);
		if (active) UpdateAfterManualPropertyChange();
	}
// RVA: 0x2C6D7F4
	private void OnEnable()
	{
		if (m_BeamGeom) m_BeamGeom.visible = true;
		if (m_BeamGeom_back) m_BeamGeom_back.visible = true;
	}
// RVA: 0x2C6D8D4
	private void OnDisable()
	{
		if (m_BeamGeom) m_BeamGeom.visible = false;
		if (m_BeamGeom_back) m_BeamGeom_back.visible = false;
		m_CoPlaytimeUpdate = null;
	}
// RVA: 0x2C6D9AC
	private void OnDestroy()
	{
		if (m_BeamGeom)
		{
			DestroyImmediate(m_BeamGeom.gameObject);
			m_BeamGeom = null;
		}
		if (m_BeamGeom_back)
		{
			DestroyImmediate(m_BeamGeom_back.gameObject);
			m_BeamGeom_back = null;
		}
	}
// RVA: 0x2C6DAD8
	private void AssignPropertiesFromSpotLight(Light lightSpot)
	{
		if (!lightSpot || lightSpot.type != LightType.Spot) return;
		if (fadeEndFromLight) fadeEnd = lightSpot.range;
		if (spotAngleFromLight) spotAngle = lightSpot.spotAngle;
		if (colorFromLight) color = lightSpot.color;
	}
// RVA: 0x2C6DBB8
	private void ClampProperties()
	{
		alphaInside = Mathf.Clamp01(alphaInside);
		alphaOutside = Mathf.Clamp01(alphaOutside);
		attenuationCustomBlending = Mathf.Clamp01(attenuationCustomBlending);
		fadeEnd = Mathf.Max(Consts.FadeMinThreshold, fadeEnd);
		fadeStart = Mathf.Clamp(fadeStart, 0f, fadeEnd - Consts.FadeMinThreshold);
		spotAngle = Mathf.Clamp(spotAngle, Consts.SpotAngleMin, Consts.SpotAngleMax);
		coneRadiusStart = Mathf.Max(coneRadiusStart, 0.001f);
		depthBlendDistance = Mathf.Max(depthBlendDistance, 0f);
		cameraClippingDistance = Mathf.Max(cameraClippingDistance, 0f);
		geomSides = Mathf.Clamp(geomSides, Consts.GeomSidesMin, Consts.GeomSidesMax);
		fresnelPow = Mathf.Max(0f, fresnelPow);
		glareBehind = Mathf.Clamp01(glareBehind);
		glareFrontal = Mathf.Clamp01(glareFrontal);
		noiseIntensity = Mathf.Clamp01(noiseIntensity);
	}
// RVA: 0x2C6D334
	private void ValidateProperties()
	{
		AssignPropertiesFromSpotLight(lightSpotAttached);
		ClampProperties();
	}
// RVA: 0x2C6DD70
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawLine(transform.position + transform.forward * -coneApexOffsetZ, transform.position);
	}
// RVA: 0x2C6DEF8
	public VolumetricLightBeam()
	{
		colorFromLight = true;
		color = Color.white;
		Intensity = alphaInside = alphaOutside = 1f;
		spotAngleFromLight = true;
		spotAngle = Consts.SpotAngleDefault;
		coneRadiusStart = Consts.ConeRadiusStart;
		geomSides = Consts.GeomSidesDefault;
		fadeEndFromLight = true;
		attenuationEquation = Consts.AttenuationEquation;
		attenuationCustomBlending = Consts.AttenuationCustomBlending;
		fadeEnd = Consts.FadeEnd;
		glareFrontal = Consts.GlareFrontal;
		glareBehind = Consts.GlareBehind;
		boostDistanceInside = 0.5f;
		fresnelPowInside = 6f;
		fresnelPow = Consts.FresnelPow;
		noiseIntensity = Consts.NoiseIntensityDefault;
		noiseScaleUseGlobal = noiseVelocityUseGlobal = true;
		noiseScaleLocal = Consts.NoiseScaleDefault;
		noiseVelocityLocal = Consts.NoiseVelocityDefault;
	}
}

}
