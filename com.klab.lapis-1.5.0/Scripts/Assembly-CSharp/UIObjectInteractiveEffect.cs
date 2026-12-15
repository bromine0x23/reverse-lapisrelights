// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIObjectInteractiveEffect
//  指针按下/点击/离开时显隐交互对象与特效实例。
// =============================================================================

using Oz.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIObjectInteractiveEffect : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IPointerExitHandler
{
    public GameObject pointerDownActiveObj;
    public GameObject pointerDownEffectPrefab;
    public Vector3 pointerDownActiveObjScale;
    private Vector3 mPonterDownActiveObjInitScale;
    private GameObject mPointerDownEffect;

    // RVA: 0x1731750
    private void Start()
    {
        HideDownEffect();
        if (pointerDownActiveObj != null)
        {
            mPonterDownActiveObjInitScale = pointerDownActiveObj.transform.localScale;
        }
    }

    // RVA: 0x17318E0
    public void OnPointerDown(PointerEventData eventData)
    {
        if (pointerDownActiveObj != null)
        {
            pointerDownActiveObj.SetActive(true);
            if (mPonterDownActiveObjInitScale != pointerDownActiveObjScale)
            {
                pointerDownActiveObj.transform.localScale = pointerDownActiveObjScale;
            }
        }
        if (mPointerDownEffect == null)
        {
            if (pointerDownEffectPrefab != null)
            {
                CreatePointerDownEffect();
            }
        }
        else
        {
            mPointerDownEffect.SetActive(true);
        }
    }

    // RVA: 0x1731BEC
    public void OnPointerClick(PointerEventData eventData)
    {
        HideDownEffect();
    }

    // RVA: 0x1731BF0
    public void OnPointerExit(PointerEventData eventData)
    {
        HideDownEffect();
    }

    // RVA: 0x1731AB0
    private void CreatePointerDownEffect()
    {
        if (pointerDownEffectPrefab == null && mPointerDownEffect != null)
        {
            return;
        }
        GameObject gameObject = Object.Instantiate(pointerDownEffectPrefab);
        mPointerDownEffect = gameObject;
        GameObjectUtil.AttachGameObject(gameObject, base.gameObject, true);
    }

    // RVA: 0x17317F8
    private void HideDownEffect()
    {
        if (pointerDownActiveObj != null)
        {
            pointerDownActiveObj.SetActive(false);
        }
        if (mPointerDownEffect != null)
        {
            mPointerDownEffect.SetActive(false);
        }
    }

    // RVA: 0x1731BF4
    public UIObjectInteractiveEffect()
    {
        pointerDownActiveObjScale = Vector3.one;
    }
}
