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
		minOccluderArea = Mathf.Max(minOccluderArea, 0f);
		waitFrameCount = Mathf.Clamp(waitFrameCount, 1, 60);
	}
// RVA: 0x2C69BC4
	private void OnEnable()
	{
		m_Master = GetComponent<VolumetricLightBeam>();
	}
// RVA: 0x2C69C1C
	private void OnDisable()
	{
		SetClippingPlaneOff();
	}
// RVA: 0x2C69C4C
	private void LateUpdate()
	{
		if (m_FrameCountToWait <= 0)
		{
			ProcessRaycasts();
			m_FrameCountToWait = waitFrameCount;
		}
		m_FrameCountToWait--;
	}
// RVA: 0x2C69D64
	private Vector3 GetRandomVectorAround(Vector3 direction, float angleDiff)
	{
		float half = angleDiff * 0.5f;
		return Quaternion.Euler(Random.Range(-half, half), Random.Range(-half, half), Random.Range(-half, half)) * direction;
	}
// RVA: 0x2C69E60
	private RaycastHit GetBestHit()
	{
		Vector3 direction = transform.forward;
		var hits = Physics.RaycastAll(transform.position, direction, m_Master.fadeEnd, layerMask.value);
		float distance = float.MaxValue;
		int best = -1;
		for (int i = 0; i < hits.Length; i++)
		{
			if (hits[i].collider.bounds.GetMaxArea2D() < minOccluderArea || hits[i].distance >= distance) continue;
			distance = hits[i].distance;
			best = i;
		}
		return best == -1 ? default(RaycastHit) : hits[best];
	}
// RVA: 0x2C69C8C
	private void ProcessRaycasts()
	{
		RaycastHit hit = GetBestHit();
		if (hit.collider) SetHit(hit);
		else SetHitNull();
	}
// RVA: 0x2C6A140
	private void SetHit(RaycastHit hit)
	{
		Vector3 normal = planeAlignment == PlaneAlignment.Beam ? -transform.forward : hit.normal;
		SetClippingPlane(new Plane(normal, hit.point));
	}
// RVA: 0x2C69C34
	private void SetHitNull()
	{
		SetClippingPlaneOff();
	}
// RVA: 0x2C6A26C
	private void SetClippingPlane(Plane planeWS)
	{
		m_Master.SetClippingPlane(planeWS.TranslateCustom(planeWS.normal * planeOffset));
	}
// RVA: 0x2C6A378
	private void SetClippingPlaneOff()
	{
		m_Master.SetClippingPlaneOff();
	}
// RVA: 0x2C6A608
	public DynamicOcclusion()
	{
		layerMask = -1;
		waitFrameCount = 3;
		planeOffset = 0.1f;
	}
}

}
