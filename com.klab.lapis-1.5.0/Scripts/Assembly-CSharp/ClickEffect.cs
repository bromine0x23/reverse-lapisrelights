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
    private Camera m_Camera;             // 0x18
    private AssetRef m_Prefab;  // 0x20
    private GameObject m_ClickEffectMountNode;   // 0x28

    // RVA: 0x20F8668
    public void Initialize()
    {
        m_Camera = UIManager.UICamera;
        m_Prefab = ResourceManager.LoadSync("ClickEffect/Eff_Ui_Click", typeof(GameObject));
        m_Prefab.DontDisposeOnUnloadAll = true;
        EffectManager.Prewarm(m_Prefab, 5);

        m_ClickEffectMountNode = new GameObject("ClickEffectMountNode");
        m_ClickEffectMountNode.transform.SetParent(transform, false);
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

        if (m_Camera == null || m_Prefab == null)
        {
            return;
        }

        Vector3 position = m_Camera.ScreenToWorldPoint(
            new Vector3(current.position.x, current.position.y, 10f));
        EffectManager.Alloc(m_Prefab, m_ClickEffectMountNode.transform, position, 0.5f);
    }

    // RVA: 0x20F8A44
    private void OnDestroy()
    {
        if (m_Prefab != null && m_Prefab.IsVaild)
        {
            EffectManager.Clear(m_Prefab);
            ResourceManager.Unload(m_Prefab);
        }
    }

    // RVA: 0x20F8ADC
    public void SetActiveMountNode(bool active)
    {
        if (m_ClickEffectMountNode != null)
        {
            m_ClickEffectMountNode.SetActive(active);
        }
    }

    // RVA: 0x20F8B84
    public ClickEffect() : base() { }
}
