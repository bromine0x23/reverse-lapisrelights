// Assembly-CSharp 1.5.0 — TypeDef 7096，IDA ARM64
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ARWebCamera : MonoBehaviour
{
    public bool FrontFacing;
    private bool camAvailable;
    private WebCamTexture cameraTexture;
    public RawImage background;
    public AspectRatioFitter fit;
    private WebCamDevice currentdevice;

    // RVA: 0x162F728
    private void Start()
    {
        StartCoroutine("InitCameraCor");
    }

    // RVA: 0x162F77C
    private void Update()
    {
        if (cameraTexture == null) return;

        fit.aspectRatio = (float)cameraTexture.width / cameraTexture.height;
        float y = cameraTexture.videoVerticallyMirrored ? -1f : 1f;
        float x = currentdevice.isFrontFacing && Screen.orientation == ScreenOrientation.LandscapeLeft
            ? -1f : 1f;
        background.rectTransform.localScale = new Vector3(x, y, 1f);
        int angle = -cameraTexture.videoRotationAngle;
        background.rectTransform.localEulerAngles = new Vector3(0f, 0f, angle);
    }

    // RVA: 0x162F954；<InitCameraCor>d__8.MoveNext: 0x162FAF0
    public IEnumerator InitCameraCor()
    {
        yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
        if (!Application.HasUserAuthorization(UserAuthorization.WebCam)) yield break;

        WebCamDevice[] devices = WebCamTexture.devices;
        if (devices.Length == 0)
        {
            AREvents.OnError.Dispatch("Desc_NeedOpenCameraPermissions");
            yield break;
        }

        string deviceName = string.Empty;
        for (int i = 0; i < devices.Length; i++)
        {
            if (FrontFacing != devices[i].isFrontFacing) continue;
            currentdevice = devices[i];
            deviceName = devices[i].name;
            break;
        }

        if (string.IsNullOrEmpty(deviceName))
        {
            AREvents.OnError.Dispatch("Desc_NotFoundCamera");
            yield break;
        }

        background.texture = null;
        background.color = Color.black;
        if (cameraTexture) cameraTexture.Stop();
        cameraTexture = new WebCamTexture(deviceName, Screen.width, Screen.height, 15);
        cameraTexture.Play();
        while (!background.texture)
        {
            if (cameraTexture && cameraTexture.didUpdateThisFrame)
            {
                background.color = Color.white;
                background.texture = cameraTexture;
            }
            yield return null;
        }
    }

    // RVA: 0x162F9F0
    public void ChangeCameraFacing(bool frontFacting)
    {
        FrontFacing = frontFacting;
        StartCoroutine("InitCameraCor");
    }

    // RVA: 0x162FA58
    private void OnDestroy()
    {
        if (cameraTexture)
        {
            cameraTexture.Stop();
            cameraTexture = null;
        }
    }

    // RVA: 0x162FAE4
    public ARWebCamera() : base() { }
}
