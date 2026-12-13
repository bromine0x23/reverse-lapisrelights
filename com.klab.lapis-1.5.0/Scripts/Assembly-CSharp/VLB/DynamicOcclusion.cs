// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace VLB
{
[ExecuteInEditMode]
[DisallowMultipleComponent]
[HelpURL("http://saladgamer.com/vlb-doc/comp-dynocclusion/")]
public class DynamicOcclusion : MonoBehaviour
{
	public enum PlaneAlignment
	{
		Surface,
		Beam
	}
	public LayerMask layerMask;
	public float minOccluderArea;
	public int waitFrameCount;
	public PlaneAlignment planeAlignment;
	public float planeOffset;
	private VolumetricLightBeam m_Master;
	private int m_FrameCountToWait;
// RVA: 0x2C69B2C
	private void OnValidate()
	{
	}
// RVA: 0x2C69BC4
	private void OnEnable()
	{
	}
// RVA: 0x2C69C1C
	private void OnDisable()
	{
	}
// RVA: 0x2C69C4C
	private void LateUpdate()
	{
	}
// RVA: 0x2C69D64
	private Vector3 GetRandomVectorAround(Vector3 direction, float angleDiff)
	{
		return default(Vector3);
	}
// RVA: 0x2C69E60
	private RaycastHit GetBestHit()
	{
		return default(RaycastHit);
	}
// RVA: 0x2C69C8C
	private void ProcessRaycasts()
	{
	}
// RVA: 0x2C6A140
	private void SetHit(RaycastHit hit)
	{
	}
// RVA: 0x2C69C34
	private void SetHitNull()
	{
	}
// RVA: 0x2C6A26C
	private void SetClippingPlane(Plane planeWS)
	{
	}
// RVA: 0x2C6A378
	private void SetClippingPlaneOff()
	{
	}
// RVA: 0x2C6A608
	public DynamicOcclusion()
	{
	}
}

}
