// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SpineAspectRatioFitter
//  根据 CanvasScaler 参考分辨率、屏幕宽高和设计宽高，按 AspectMode 计算比例并缩放 Transform。
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class SpineAspectRatioFitter : MonoBehaviour
{
    public enum AspectMode
    {
        None = 0,
        FitHeight = 1,
        FitWidth = 2,
        FitScreen = 3,
        EnvelopeScreen = 4,
    }

    [SerializeField]
    private AspectMode m_AspectMode;
    private float m_AspectRatio = 1f;
    public float designWidth = 1920f;
    public float designHeight = 1080f;
    private CanvasScaler canvasScaler;
    private Vector3 oringinScale;

    public AspectMode aspectMode
    {
        // RVA: 0x17D9A7C
        get { return m_AspectMode; }
        // RVA: 0x17D9A84
        set { m_AspectMode = value; }
    }

    public float aspectRatio
    {
        // RVA: 0x17D9A8C
        get { return m_AspectRatio; }
        // RVA: 0x17D9A94
        set { m_AspectRatio = value; }
    }

    // RVA: 0x17D9A9C
    private void Start()
    {
        canvasScaler = transform.GetComponentInParent<CanvasScaler>();
        oringinScale = transform.localScale;
    }

    // RVA: 0x17D9B24
    private void OnDestroy()
    {
        transform.localScale = oringinScale;
    }

    // RVA: 0x17D9B5C
    private void Update()
    {
        if (canvasScaler == null)
        {
            return;
        }
        switch (m_AspectMode)
        {
            case AspectMode.None:
                m_AspectRatio = 1f;
                transform.localScale = oringinScale;
                break;
            case AspectMode.FitHeight:
                if (canvasScaler.referenceResolution.x / canvasScaler.referenceResolution.y <
                    (float)Screen.width / (float)Screen.height)
                {
                    m_AspectRatio = canvasScaler.referenceResolution.y / designHeight;
                }
                else
                {
                    m_AspectRatio = ((float)Screen.height / designHeight) /
                        ((float)Screen.width / canvasScaler.referenceResolution.x);
                }
                break;
            case AspectMode.FitWidth:
                if (canvasScaler.referenceResolution.x / canvasScaler.referenceResolution.y <
                    (float)Screen.width / (float)Screen.height)
                {
                    m_AspectRatio = ((float)Screen.width / designWidth) /
                        ((float)Screen.height / canvasScaler.referenceResolution.y);
                }
                else
                {
                    m_AspectRatio = canvasScaler.referenceResolution.x / designWidth;
                }
                break;
            case AspectMode.FitScreen:
                if (canvasScaler.referenceResolution.x / canvasScaler.referenceResolution.y <
                    (float)Screen.width / (float)Screen.height)
                {
                    m_AspectRatio = canvasScaler.referenceResolution.y / designHeight;
                }
                else
                {
                    m_AspectRatio = canvasScaler.referenceResolution.x / designWidth;
                }
                break;
            case AspectMode.EnvelopeScreen:
                if (canvasScaler.referenceResolution.x / canvasScaler.referenceResolution.y >=
                    (float)Screen.width / (float)Screen.height)
                {
                    m_AspectRatio = ((float)Screen.height / designHeight) /
                        ((float)Screen.width / canvasScaler.referenceResolution.x);
                }
                else if ((float)Screen.width / (float)Screen.height < designWidth / designHeight)
                {
                    m_AspectRatio = canvasScaler.referenceResolution.y / designHeight;
                }
                else
                {
                    m_AspectRatio = ((float)Screen.width / designWidth) /
                        ((float)Screen.height / canvasScaler.referenceResolution.y);
                }
                break;
        }
        transform.localScale = oringinScale * m_AspectRatio;
    }

    // RVA: 0x17D9D88
    public SpineAspectRatioFitter()
    {
    }
}
