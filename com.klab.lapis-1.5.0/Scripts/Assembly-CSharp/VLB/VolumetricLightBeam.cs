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
			return default(float);
		}
	}
	public float coneRadiusEnd
	{
// RVA: 0x2C6CBDC
		get
		{
			return default(float);
		}
	}
	public float coneVolume
	{
// RVA: 0x2C6CC68
		get
		{
			return default(float);
		}
	}
	public float coneApexOffsetZ
	{
// RVA: 0x2C6CCBC
		get
		{
			return default(float);
		}
	}
	public float attenuationLerpLinearQuad
	{
// RVA: 0x2C6CD10
		get
		{
			return default(float);
		}
	}
	public bool NoiseEnabled
	{
// RVA: 0x2C6CD38
		get
		{
			return default(bool);
		}
// RVA: 0x2C6CD74
		set
		{
		}
	}
	public bool trackChangesDuringPlaytime
	{
// RVA: 0x2C6CD80
		get
		{
			return default(bool);
		}
// RVA: 0x2C6CD88
		set
		{
		}
	}
	public bool isCurrentlyTrackingChanges
	{
// RVA: 0x2C6CD94
		get
		{
			return default(bool);
		}
	}
	public bool hasGeometry
	{
// RVA: 0x2C6C960
		get
		{
			return default(bool);
		}
	}
	public Bounds bounds
	{
// RVA: 0x2C6C9D0
		get
		{
			return default(Bounds);
		}
	}
	public string meshStats
	{
// RVA: 0x2C6CDA4
		get
		{
			return null;
		}
	}
	private Light lightSpotAttached
	{
// RVA: 0x2C6CF2C
		get
		{
			return null;
		}
	}
// RVA: 0x2C6A4B0
	public void SetClippingPlane(Plane planeWS)
	{
	}
// RVA: 0x2C6A578
	public void SetClippingPlaneOff()
	{
	}
// RVA: 0x2C6D020
	public float GetInsideBeamFactor(Vector3 posWS)
	{
		return default(float);
	}
// RVA: 0x2C6D1BC
	public void GenerateGeometry()
	{
	}
// RVA: 0x2C6D364
	public void UpdateAfterManualPropertyChange()
	{
	}
// RVA: 0x2C6D508
	private void Start()
	{
	}
// RVA: 0x2C6D50C
	private void LateUpdate()
	{
	}
// RVA: 0x2C6D7F4
	private void OnEnable()
	{
	}
// RVA: 0x2C6D8D4
	private void OnDisable()
	{
	}
// RVA: 0x2C6D9AC
	private void OnDestroy()
	{
	}
// RVA: 0x2C6DAD8
	private void AssignPropertiesFromSpotLight(Light lightSpot)
	{
	}
// RVA: 0x2C6DBB8
	private void ClampProperties()
	{
	}
// RVA: 0x2C6D334
	private void ValidateProperties()
	{
	}
// RVA: 0x2C6DD70
	private void OnDrawGizmosSelected()
	{
	}
// RVA: 0x2C6DEF8
	public VolumetricLightBeam()
	{
	}
}

}
