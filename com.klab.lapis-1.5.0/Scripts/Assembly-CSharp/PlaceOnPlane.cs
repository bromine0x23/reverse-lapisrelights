using System.Collections.Generic;
using AR;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceOnPlane : MonoBehaviour
{
    [SerializeField, Tooltip("Instantiates this prefab on a plane at the touch location.")]
    private GameObject m_PlacedPrefab;
    public Camera WorldCamera;

    // RVA: 0x1534FE4 / 0x1534FEC
    public GameObject placedPrefab
    {
        get => m_PlacedPrefab;
        set => m_PlacedPrefab = value;
    }

    // RVA: 0x1534FF4 / 0x1534FFC
    public GameObject spawnedObject { get; set; }
    public ARPlaneManager planemanager;
    public bool planeDetected;
    private static List<ARRaycastHit> s_Hits;
    private ARRaycastManager m_RaycastManager;

    // RVA: 0x1535004
    private void Awake()
    {
        m_RaycastManager = GetComponent<ARRaycastManager>();
        planemanager = GetComponent<ARPlaneManager>();
        planemanager.planesChanged -= planeChanged;
        planemanager.planesChanged += planeChanged;
        planeDetected = false;
    }

    // RVA: 0x153510C
    private void planeChanged(ARPlanesChangedEventArgs obj)
    {
        if (obj.added.Count > 0) planeDetected = true;
    }

    // RVA: 0x1535178
    private bool TryGetTouchPosition(out Vector2 touchPosition)
    {
        if (Input.touchCount > 0)
        {
            touchPosition = Input.GetTouch(0).position;
            return true;
        }
        touchPosition = default(Vector2);
        return false;
    }

    // RVA: 0x15351FC
    public void DoPut(Vector2 touchPosition)
    {
        if (!m_RaycastManager.Raycast(touchPosition, s_Hits, TrackableType.PlaneWithinPolygon)) return;
        Pose pose = s_Hits[0].pose;
        if (spawnedObject == null) spawnedObject = placedPrefab;
        spawnedObject.SetActive(true);
        spawnedObject.transform.position = pose.position;
        Vector3 direction = WorldCamera.transform.position - spawnedObject.transform.position;
        Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
        spawnedObject.transform.rotation = Quaternion.Euler(new Vector3(0f, facing.eulerAngles.y, 0f));
        ARRoot.Instance.GetModule<ARUI>().HideVisualARPlane();
    }

    // RVA: 0x1535544
    public PlaceOnPlane() : base() { }

    // RVA: 0x153554C
    static PlaceOnPlane() => s_Hits = new List<ARRaycastHit>();
}
