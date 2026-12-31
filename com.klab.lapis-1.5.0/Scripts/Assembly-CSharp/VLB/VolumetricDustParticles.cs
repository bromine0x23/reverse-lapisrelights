// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

// RVA: 0x2C6CB70  .cctor
namespace VLB
{
[ExecuteInEditMode]
[DisallowMultipleComponent]
[HelpURL("http://saladgamer.com/vlb-doc/comp-dustparticles/")]
public class VolumetricDustParticles : MonoBehaviour
{
	public enum Direction
	{
		Beam,
		Random
	}
	public float alpha;
	public float size;
	public Direction direction;
	public float speed;
	public float density;
	public float spawnMaxDistance;
	public bool cullingEnabled;
	public float cullingMaxDistance;
	public static bool isFeatureSupported = true;
	public bool isCulled
	{
// RVA: 0x2C6BBF0
		get;
// RVA: 0x2C6BBF8
		private set;
	}
	private ParticleSystem m_Particles;
	private static bool ms_NoMainCameraLogged;
	private static Camera ms_MainCamera;
	private VolumetricLightBeam m_Master;
	public bool particlesAreInstantiated
	{
// RVA: 0x2C6BC04
		get
		{
			return m_Particles;
		}
	}
	public int particlesCurrentCount
	{
// RVA: 0x2C6BC70
		get
		{
			return m_Particles ? m_Particles.particleCount : 0;
		}
	}
	public int particlesMaxCount
	{
// RVA: 0x2C6BD04
		get
		{
			return m_Particles ? m_Particles.main.maxParticles : 0;
		}
	}
	public Camera mainCamera
	{
// RVA: 0x2C6BDB0
		get
		{
			if (!ms_MainCamera)
			{
				ms_MainCamera = Camera.main;
				if (!ms_MainCamera && !ms_NoMainCameraLogged) ms_NoMainCameraLogged = true;
			}
			return ms_MainCamera;
		}
	}
// RVA: 0x2C6BF2C
	private void Start()
	{
		isCulled = false;
		m_Master = GetComponent<VolumetricLightBeam>();
		if (SeanLib.PostProcessV2.GlobleSetting.Get("VolumetricLight"))
		{
			InstantiateParticleSystem();
			SetActiveAndPlay();
		}
	}
// RVA: 0x2C6BFD8
	private void InstantiateParticleSystem()
	{
		var child = GetComponentInChildren<ParticleSystem>(true);
		m_Particles = child ? child : Config.Instance.NewVolumetricDustParticles();
		if (m_Particles) m_Particles.transform.SetParent(transform, false);
	}
// RVA: 0x2C6C1C8
	private void OnEnable()
	{
		SetActiveAndPlay();
	}
// RVA: 0x2C6C10C
	private void SetActiveAndPlay()
	{
		if (!m_Particles) return;
		m_Particles.gameObject.SetActive(true);
		SetParticleProperties();
		m_Particles.Play(true);
	}
// RVA: 0x2C6C628
	private void OnDisable()
	{
		if (m_Particles) m_Particles.gameObject.SetActive(false);
	}
// RVA: 0x2C6C6C8
	private void OnDestroy()
	{
		m_Particles = null;
	}
// RVA: 0x2C6C6D0
	private void Update()
	{
		if (Application.isPlaying) UpdateCulling();
		SetParticleProperties();
	}
// RVA: 0x2C6C1CC
	private void SetParticleProperties()
	{
		if (!m_Particles || !m_Particles.gameObject.activeSelf) return;
		float factor = Mathf.Clamp01(1f - m_Master.fresnelPow / Consts.FresnelPowMaxValue);
		float length = m_Master.fadeEnd * spawnMaxDistance;
		float rate = length * density;
		var main = m_Particles.main;
		var lifetime = main.startLifetime;
		lifetime.mode = ParticleSystemCurveMode.TwoConstants;
		lifetime.constantMin = 4f;
		lifetime.constantMax = 6f;
		main.startLifetime = lifetime;
		var startSize = main.startSize;
		startSize.mode = ParticleSystemCurveMode.TwoConstants;
		startSize.constantMin = size * 0.9f;
		startSize.constantMax = size * 1.1f;
		main.startSize = startSize;
		var startColor = main.startColor;
		Color color = m_Master.color;
		color.a *= alpha;
		startColor.mode = ParticleSystemGradientMode.Color;
		startColor.color = color;
		main.startColor = startColor;
		var startSpeed = main.startSpeed;
		startSpeed.constant = speed;
		main.startSpeed = startSpeed;
		main.maxParticles = (int)(rate * 4f);
		var shape = m_Particles.shape;
		shape.shapeType = ParticleSystemShapeType.ConeVolume;
		shape.radius = m_Master.coneRadiusStart * Mathf.Lerp(0.3f, 1f, factor);
		shape.angle = m_Master.coneAngle * 0.5f * Mathf.Lerp(0.7f, 1f, factor);
		shape.length = length;
		shape.arc = 360f;
		shape.randomDirectionAmount = direction == Direction.Random ? 1f : 0f;
		var emission = m_Particles.emission;
		var overTime = emission.rateOverTime;
		overTime.constant = rate;
		emission.rateOverTime = overTime;
	}
// RVA: 0x2C6C704
	private void UpdateCulling()
	{
		if (!m_Particles) return;
		bool active = true;
		if (cullingEnabled && m_Master.hasGeometry)
		{
			if (mainCamera)
				active = m_Master.bounds.SqrDistance(mainCamera.transform.position) <= cullingMaxDistance * cullingMaxDistance;
			else cullingEnabled = false;
		}
		if (m_Particles.gameObject.activeSelf != active) m_Particles.gameObject.SetActive(active);
		isCulled = !active;
		if (active && !m_Particles.isPlaying) m_Particles.Play();
	}
// RVA: 0x2C6CB30
	public VolumetricDustParticles()
	{
		alpha = 0.5f;
		size = 0.01f;
		direction = Direction.Random;
		speed = 0.03f;
		density = 5f;
		spawnMaxDistance = 0.7f;
		cullingEnabled = true;
		cullingMaxDistance = 10f;
	}
}

}
