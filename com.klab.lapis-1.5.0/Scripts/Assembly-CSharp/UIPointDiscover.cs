// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIPointDiscover
//  来源：dump_model.json + IDA ARM64（smallbatch8.json）
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;

public class UIPointDiscover : MonoBehaviour
{
    public delegate void OnDiscover();

    public OnDiscover onDiscover;   // 0x18

    // RVA: 0x17342A4
    private void Awake()
    {
    }

    // RVA: 0x17342A8
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null)
            {
                Touch touch = Input.GetTouch(0);
                if (EventSystem.current.IsPointerOverGameObject(touch.fingerId) && onDiscover != null)
                    onDiscover();
            }
        }
        else if (Input.touchCount >= 1 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            if (EventSystem.current != null)
            {
                Touch touch = Input.GetTouch(0);
                if (EventSystem.current.IsPointerOverGameObject(touch.fingerId) && onDiscover != null)
                    onDiscover();
            }
        }
    }

    // RVA: 0x1734640
    public UIPointDiscover() : base() { }
}
