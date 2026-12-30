// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  CinemachineExtensionFov
//  来源：dump_model.json + IDA ARM64（0x20F1F40 / 0x20F212C）
// =============================================================================

using Cinemachine;
using UnityEngine;

public class CinemachineExtensionFov : CinemachineExtension
{
    private float fov;      // 0x28
    private Camera cam;     // 0x30

    // RVA: 0x20F1F40
    protected override void ConnectToVcam(bool connect)
    {
        base.ConnectToVcam(connect);

        CinemachineCore.CameraUpdatedEvent.RemoveListener(cameraUpdateCallBack);

        if (connect)
        {
            CinemachineCore.CameraUpdatedEvent.AddListener(cameraUpdateCallBack);
        }

        if (fov < 0f)
        {
            CinemachineVirtualCamera vcam = transform.GetComponent<CinemachineVirtualCamera>();
            float baseFov = vcam.m_Lens.FieldOfView;
            float aspect = (float)Screen.width / Screen.height;
            fov = Mathf.Max(baseFov, baseFov * (1.7777778f / aspect));
        }
    }

    // RVA: 0x20F212C
    private void cameraUpdateCallBack(CinemachineBrain arg0)
    {
        if (arg0 == null)
        {
            return;
        }

        CinemachineVirtualCameraBase active =
            arg0.ActiveVirtualCamera as CinemachineVirtualCameraBase;
        if (active != VirtualCamera)
        {
            return;
        }

        if (cam == null)
        {
            cam = arg0.GetComponent<Camera>();
        }

        if (cam != null)
        {
            cam.fieldOfView = fov;
        }
    }

    // RVA: 0x20F22C4
    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
    }

    // RVA: 0x20F22C8
    public CinemachineExtensionFov() : base()
    {
        fov = -1f;
    }
}
