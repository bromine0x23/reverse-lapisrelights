// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Runtime.CompilerServices;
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
	public static bool isFeatureSupported;
	private ParticleSystem m_Particles;
	private static bool ms_NoMainCameraLogged;
	private static Camera ms_MainCamera;
	private VolumetricLightBeam m_Master;
	public bool isCulled
	{
// RVA: 0x2C6BBF0
		[CompilerGenerated]
		get
		{
			return default(bool);
		}
// RVA: 0x2C6BBF8
		[CompilerGenerated]
		private set
		{
		}
	}
	public bool particlesAreInstantiated
	{
// RVA: 0x2C6BC04
		get
		{
			return default(bool);
		}
	}
	public int particlesCurrentCount
	{
// RVA: 0x2C6BC70
		get
		{
			return default(int);
		}
	}
	public int particlesMaxCount
	{
// RVA: 0x2C6BD04
		get
		{
			return default(int);
		}
	}
	public Camera mainCamera
	{
// RVA: 0x2C6BDB0
		get
		{
			return null;
		}
	}
// RVA: 0x2C6BF2C
	private void Start()
	{
	}
// RVA: 0x2C6BFD8
	private void InstantiateParticleSystem()
	{
	}
// RVA: 0x2C6C1C8
	private void OnEnable()
	{
	}
// RVA: 0x2C6C10C
	private void SetActiveAndPlay()
	{
	}
// RVA: 0x2C6C628
	private void OnDisable()
	{
	}
// RVA: 0x2C6C6C8
	private void OnDestroy()
	{
	}
// RVA: 0x2C6C6D0
	private void Update()
	{
	}
// RVA: 0x2C6C1CC
	private void SetParticleProperties()
	{
	}
// RVA: 0x2C6C704
	private void UpdateCulling()
	{
	}
// RVA: 0x2C6CB30
	public VolumetricDustParticles()
	{
	}
}

}
