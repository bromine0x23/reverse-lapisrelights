// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  DoTweenScaleAndFadeout
//  来源：dump_model.json + libil2cpp.so ARM64（离线 capstone 反汇编）
//        Awake 0x17442D8 / PlayAnimation 0x17443D4 / AddPos 0x17446C4
//        ctor 0x1744770 / <PlayAnimation>b__9_0 0x17447FC / b__9_1 0x1744818
// =============================================================================

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class DoTweenScaleAndFadeout : MonoBehaviour
{
    public float m_FromScale;          // 0x18
    public float m_ToScale;            // 0x1C
    public float m_FadeOutDelay;       // 0x20
    public Vector3 m_MoveOffset;       // 0x24
    public TweenCallback onComplete;   // 0x30
    private Vector3 _OldPos;           // 0x38
    private Image _Image;              // 0x48
    private RectTransform _rtTrans;    // 0x50

    // RVA: 0x17442D8
    private void Awake()
    {
        _rtTrans = transform as RectTransform;
        if (_rtTrans != null)
        {
            _OldPos = _rtTrans.anchoredPosition3D;
        }

        _Image = GetComponent<Image>();
        if (_Image != null)
        {
            _Image.color = Color.white;
        }
    }

    // RVA: 0x17443D4
    private void PlayAnimation()
    {
        transform.localScale = new Vector3(m_FromScale, m_FromScale, m_FromScale);
        transform.DOScale(m_ToScale, 1.5f);

        _Image.color = Color.white;
        Tweener fade = _Image.DOFade(0f, 1f).SetDelay(m_FadeOutDelay);
        fade.onComplete = onComplete;

        if (m_MoveOffset != Vector3.zero && _rtTrans != null)
        {
            _rtTrans.anchoredPosition3D = _OldPos;

            DOTween.To(
                () => _rtTrans.anchoredPosition3D,
                x => _rtTrans.anchoredPosition3D = x,
                _rtTrans.anchoredPosition3D + m_MoveOffset,
                1.5f).SetTarget(_rtTrans);
        }
    }

    // RVA: 0x17446C4
    private void AddPos()
    {
        Vector2 position = _rtTrans.anchoredPosition;
        position.y += 60f;
        _rtTrans.anchoredPosition3D = position;
    }

    // RVA: 0x1744770
    public DoTweenScaleAndFadeout() : base()
    {
        m_FromScale = 1f;
        m_ToScale = 2f;
        m_FadeOutDelay = 0.5f;
        m_MoveOffset = Vector3.zero;
    }
}
