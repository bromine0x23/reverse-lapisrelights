// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  CinemachineBrainControll
//  来源：dump_model.json + IDA ARM64
//        0x20F12F8 / 0x20F1458 / 0x20F1578 / 0x20F16C8
// =============================================================================

using Cinemachine;
using UnityEngine;

public class CinemachineBrainControll : CinemachineExtension
{
    public RangeFloat ratioScaleRange;   // 0x28
    public float ratio;                  // 0x30
    public bool orthographic;            // 0x34

    // RVA: 0x20F12F8
    protected override void ConnectToVcam(bool connect)
    {
        base.ConnectToVcam(connect);

        CinemachineCore.CameraUpdatedEvent.RemoveListener(cameraUpdateCallBack);

        if (connect)
        {
            CinemachineCore.CameraUpdatedEvent.AddListener(cameraUpdateCallBack);
        }
    }

    // RVA: 0x20F1458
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

        Camera camera = arg0.GetComponent<Camera>();
        if (camera != null)
        {
            camera.orthographic = orthographic;
        }
    }

    // RVA: 0x20F1578
    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (vcam != VirtualCamera)
        {
            return;
        }

        CinemachineVirtualCamera virtualCamera = vcam as CinemachineVirtualCamera;
        if (virtualCamera == null)
        {
            return;
        }

        float aspect = (float)Screen.height / Screen.width;
        float orthographicSize = Mathf.Clamp(ratio * aspect,
            ratioScaleRange.start, ratioScaleRange.end);
        virtualCamera.m_Lens.OrthographicSize = orthographicSize;
    }

    // RVA: 0x20F16C8
    private void LateUpdate()
    {
        Camera camera = GetComponent<Camera>();
        if (camera == null)
        {
            return;
        }

        float aspect = (float)Screen.height / Screen.width;
        float orthographicSize = Mathf.Clamp(ratio * aspect,
            ratioScaleRange.start, ratioScaleRange.end);
        camera.orthographicSize = orthographicSize;
    }

    // RVA: 0x20F1800
    public CinemachineBrainControll() : base()
    {
        ratioScaleRange = new RangeFloat(0.3f, 2f);
        ratio = 0.8f;
    }
}
