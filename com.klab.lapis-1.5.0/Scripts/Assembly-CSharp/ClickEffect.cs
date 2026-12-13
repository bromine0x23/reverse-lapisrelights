// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClickEffect
//  来源：dump_model.json + IDA ARM64
//        0x20F8668 / 0x20F87B0 / 0x20F8A44 / 0x20F8ADC
// =============================================================================

using Oz.Framework.EffectModule;
using Oz.Framework.UIModule;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickEffect : MonoBehaviour
{
    private Camera cam;             // 0x18
    private AssetRef effectPrefab;  // 0x20
    private GameObject mountNode;   // 0x28

    // RVA: 0x20F8668
    public void Initialize()
    {
        cam = UIManager.UICamera;
        effectPrefab = ResourceManager.LoadSync("ClickEffect/Eff_Ui_Click", typeof(GameObject));
        effectPrefab.DontDisposeOnUnloadAll = true;
        EffectManager.Prewarm(effectPrefab, 5);

        mountNode = new GameObject("ClickEffectMountNode");
        mountNode.transform.SetParent(transform, false);
    }

    // RVA: 0x20F87B0
    private void Update()
    {
        bool pressed = Input.GetMouseButtonDown(0);

        if (!pressed)
        {
            if (Input.touchCount >= 1)
            {
                Touch touch = Input.GetTouch(0);
                pressed = touch.phase == TouchPhase.Began;
            }
        }

        if (!pressed)
        {
            return;
        }

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            return;
        }

        Touch current = Input.GetTouch(0);
        if (eventSystem.IsPointerOverGameObject(current.fingerId))
        {
            return;
        }

        if (cam == null || effectPrefab == null)
        {
            return;
        }

        Vector3 position = cam.ScreenToWorldPoint(
            new Vector3(current.position.x, current.position.y, 10f));
        EffectManager.Alloc(effectPrefab, mountNode.transform, position, 0.5f);
    }

    // RVA: 0x20F8A44
    private void OnDestroy()
    {
        if (effectPrefab != null && effectPrefab.IsVaild)
        {
            EffectManager.Clear(effectPrefab);
            ResourceManager.Unload(effectPrefab);
        }
    }

    // RVA: 0x20F8ADC
    public void SetActiveMountNode(bool active)
    {
        if (mountNode != null)
        {
            mountNode.SetActive(active);
        }
    }

    // RVA: 0x20F8B84
    public ClickEffect() : base() { }
}
