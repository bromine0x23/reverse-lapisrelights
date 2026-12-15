// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SimpleProjector
//  从自身 Transform 前向发射射线，命中时将投影 prefab 平滑移动到命中点并可缩放锥形光。
// =============================================================================

using UnityEngine;
using VLB;

public class SimpleProjector : MonoBehaviour
{
    public GameObject Prefab;
    public float Distance;
    public float Scale;
    public float Offset;
    private Ray ray;
    private RaycastHit hit;
    public GameObject prefabInstance;
    public VolumetricLightBeam VolumBeam;
    public LayerMask layermask;

    // RVA: 0x17D6AD0
    private void OnEnable()
    {
        if (prefabInstance)
        {
            prefabInstance.gameObject.SetActive(true);
            return;
        }
        if (Prefab)
        {
            prefabInstance = Instantiate(Prefab);
            prefabInstance.transform.SetParent(transform);
        }
    }

    // RVA: 0x17D6C18
    private void OnDestroy()
    {
        if (prefabInstance)
        {
            DestroyImmediate(prefabInstance);
        }
    }

    // RVA: 0x17D6CC8
    private void OnDisable()
    {
        if (prefabInstance)
        {
            prefabInstance.gameObject.SetActive(false);
        }
    }

    // RVA: 0x17D6D68
    private void LateUpdate()
    {
        ray.origin = transform.position;
        ray.direction = transform.forward;
        Physics.Raycast(ray, out hit, Distance, layermask);
        if (prefabInstance && hit.transform)
        {
            Vector3 target = hit.point + new Vector3(0f, Offset, 0f);
            prefabInstance.transform.position = Vector3.Lerp(target,
                prefabInstance.transform.position, Time.deltaTime);
            prefabInstance.transform.rotation = Quaternion.identity;
            prefabInstance.transform.localScale = new Vector3(Scale, Scale, Scale);
            if (VolumBeam)
            {
                Scale = hit.distance * Mathf.Tan(VolumBeam.spotAngle * 0.017453292f * 0.5f) * 2f;
                prefabInstance.transform.localScale =
                    new Vector3(Scale, Scale, Scale) * 1.15f;
            }
        }
    }

    // RVA: 0x17D716C
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(ray.origin, ray.origin + ray.direction * Distance);
        if (hit.transform)
        {
            Gizmos.DrawWireSphere(hit.point, 0.1f);
        }
    }

    // RVA: 0x17D7324
    public SimpleProjector()
    {
        Distance = 10f;
        Scale = 1f;
        Offset = 0.01f;
    }
}
