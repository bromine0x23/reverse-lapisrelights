// =============================================================================
//  Lapis Re:Lights 1.5.0 → Assembly-CSharp.dll
//  UI3DRenderControl
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using LuaInterface;
using Oz.GameFramework.Runtime.Resource;
using SeanLib.PostProcessV2;
using UnityEngine;
using UnityEngine.UI;

public class UI3DRenderControl : MonoBehaviour
{
    private RawImage m_RawImage;                 // 0x18
    private LayerMask m_LayerMask;               // 0x20
    private RenderTexture m_RenderTexture;       // 0x28
    private Camera m_Camera;                     // 0x30
    private Light m_Light;                       // 0x38
    private GameObject m_Plane;                  // 0x40
    private ProcessBuffer m_ProcessBuffer;       // 0x48
    private SettingsProfile m_SettingsProfile;   // 0x50
    private AssetRef m_SettingsProfileAssRef;    // 0x58
    private AssetRef m_ARShadowMatRef;           // 0x60

    // RVA: 0x19CAA64
    private void Awake()
    {
        m_RawImage = GetComponent<RawImage>();
        m_LayerMask = LayerMask.NameToLayer("RT");

        GameObject rtCameraObject = new GameObject("RTCamera");
        m_Camera = rtCameraObject.AddComponent<Camera>();
        m_Camera.cullingMask = 1 << (int)m_LayerMask;
        m_Camera.depth = 0f;
        m_Camera.fieldOfView = 30f;
        m_Camera.clearFlags = (CameraClearFlags)2;
        m_Camera.backgroundColor = new Color(0f, 0f, 0f, 1f);
        m_Camera.allowMSAA = true;
        m_Camera.allowHDR = false;
        m_Camera.tag = "MainCamera";

        GameObject rtLightObject = new GameObject("RTLight");
        m_Light = rtLightObject.AddComponent<Light>();
        m_Light.transform.rotation = Quaternion.Euler(60f, 45f, 0f);
        m_Light.shadows = (LightShadows)2;
        m_Light.shadowBias = 0.01f;
        m_Light.shadowNormalBias = 0f;
        m_Light.shadowStrength = 0.6f;
        m_Light.cullingMask = 1 << (int)m_LayerMask;
        m_Light.type = (LightType)1;

        m_Plane = GameObject.CreatePrimitive((PrimitiveType)4);
        m_Plane.transform.localScale = new Vector3(0.25f, 1f, 0.25f);
        MeshRenderer meshRenderer = m_Plane.GetComponent<MeshRenderer>();
        m_ARShadowMatRef = ResourceManager.LoadSync("AR/ARShadow", typeof(Material));
        meshRenderer.sharedMaterial = (Material)m_ARShadowMatRef.Asset;
        m_Plane.layer = (int)m_LayerMask;

        SeanPostProcessLayer layer = rtCameraObject.AddComponent<SeanPostProcessLayer>();
        layer.forceRenderTexture = true;
        m_SettingsProfileAssRef = ResourceManager.LoadSync(
            "UI/Public/PreviewActorSetting", typeof(SettingsProfile));
        m_SettingsProfile = (SettingsProfile)m_SettingsProfileAssRef.Asset;
        layer.volumeMachine.Default = m_SettingsProfile;
        layer.SetRuntimeSetting(m_SettingsProfile.setting);
        layer.OnPreRender();

        m_ProcessBuffer = rtCameraObject.AddComponent<ProcessBuffer>();
        m_ProcessBuffer.ScreenCap = true;

        GetRT2UIRawImage getRT = m_RawImage.gameObject.AddComponent<GetRT2UIRawImage>();
        getRT.buffer = m_ProcessBuffer;
    }

    // RVA: 0x19CAFE0
    public Transform GetRTCameraTransform()
    {
        return m_Camera.transform;
    }

    // RVA: 0x19CAFFC
    private void Start()
    {
        if (m_RenderTexture == null) { }
    }

    // RVA: 0x19CB06C
    private void OnDestroy()
    {
        if (m_Camera != null)
        {
            UnityEngine.Object.Destroy(m_Camera.gameObject);
        }
        if (m_Light != null)
        {
            UnityEngine.Object.Destroy(m_Light.gameObject);
        }
        if (m_Plane != null)
        {
            UnityEngine.Object.Destroy(m_Plane);
        }
        if (m_RenderTexture != null)
        {
            RenderTexture.ReleaseTemporary(m_RenderTexture);
        }
        if (m_SettingsProfileAssRef != null)
        {
            ResourceManager.Unload(m_SettingsProfileAssRef);
        }
        if (m_ARShadowMatRef != null)
        {
            ResourceManager.Unload(m_ARShadowMatRef);
        }
    }

    // RVA: 0x19CB2A0
    private void CreateRenderTexture(int width, int height, int depth, RenderTextureFormat format)
    {
        if (m_RenderTexture != null)
        {
            RenderTexture.ReleaseTemporary(m_RenderTexture);
        }
        RenderTextureDescriptor descriptor =
            new RenderTextureDescriptor(width, height, format, depth);
        descriptor.autoGenerateMips = false;
        descriptor.bindMS = false;
        descriptor.enableRandomWrite = false;
        descriptor.msaaSamples =
            QualitySettings.antiAliasing < 2 ? 1 : QualitySettings.antiAliasing;
        m_RenderTexture = RenderTexture.GetTemporary(descriptor);
    }

    // RVA: 0x19CB404
    private void BindRenderTexture()
    {
        if (m_Camera != null)
        {
            m_Camera.targetTexture = m_RenderTexture;
        }
        if (m_RawImage != null)
        {
            m_RawImage.texture = m_RenderTexture;
        }
    }

    // RVA: 0x19CB4EC
    public void BindMainCameraRenderTexture()
    {
        GameObject gameObject = GameObject.Find("Main Camera");
        if (gameObject != null)
        {
            Camera component = gameObject.GetComponent<Camera>();
            m_Camera.targetTexture = null;
            component.targetTexture = m_RenderTexture;
        }
    }

    // RVA: 0x19CB5D0
    public void Reset(int width, int height)
    {
        CreateRenderTexture(width, height, 24, (RenderTextureFormat)7);
        BindRenderTexture();
    }

    // RVA: 0x19CB5FC
    [NoToLua]
    public void SetCameraPosition(Vector3 position)
    {
        m_Camera.transform.position = position;
    }

    // RVA: 0x19CB650
    public void SetCameraPosition(float x, float y, float z)
    {
        Vector3 position = new Vector3(x, y, z);
        m_Camera.transform.position = position;
    }

    // RVA: 0x19CB6DC
    [NoToLua]
    public void SetCameraRotation(Vector3 euler)
    {
        m_Camera.transform.rotation = Quaternion.Euler(euler);
    }

    // RVA: 0x19CB794
    public void SetCameraRotation(float x, float y, float z)
    {
        m_Camera.transform.rotation = Quaternion.Euler(x, y, z);
    }

    // RVA: 0x19CB84C
    public void SetCullingMask(string layer)
    {
        m_LayerMask = LayerMask.NameToLayer(layer);
        m_Camera.cullingMask = 1 << (int)m_LayerMask;
    }

    // RVA: 0x19CB8A8
    public UI3DRenderControl() : base()
    {
    }
}
