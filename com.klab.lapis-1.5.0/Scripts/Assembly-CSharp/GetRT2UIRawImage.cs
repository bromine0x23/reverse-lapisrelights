// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GetRT2UIRawImage / PutGlobalTexture2RawImage
//  来源：dump_model.json + IDA ARM64（0x1931474/0x153F330）
// =============================================================================

using SeanLib.PostProcessV2;
using UnityEngine;
using UnityEngine.UI;

public class GetRT2UIRawImage : MonoBehaviour
{
    public ProcessBuffer buffer;        // 0x18
    public SceneReference bufferRef;    // 0x20
    private RawImage rawImage;          // 0x28

    // RVA: 0x1931474
    public void LateUpdate()
    {
        if (buffer == null)
        {
            buffer = bufferRef.Resolve<ProcessBuffer>();
        }

        if (rawImage == null)
        {
            rawImage = GetComponent<RawImage>();
        }

        if (buffer != null)
        {
            rawImage.texture = buffer.ScreenCapRT;

            float width = rawImage.rectTransform.rect.width;
            float height = rawImage.rectTransform.rect.height;
            buffer.GetComponent<Camera>().aspect = width / height;
        }
    }

    // RVA: 0x193166C
    public GetRT2UIRawImage() : base()
    {
        bufferRef = new SceneReference();
    }
}

public class PutGlobalTexture2RawImage : MonoBehaviour
{
    // RVA: 0x153F330
    private void Update()
    {
        Camera camera = Camera.main;
        if (camera != null)
        {
            SeanPostProcessLayer layer = camera.GetComponent<SeanPostProcessLayer>();
            if (layer != null)
            {
                RawImage rawImage = GetComponent<RawImage>();
                rawImage.texture = camera.GetComponent<SeanPostProcessLayer>().OutputRT();
            }
        }
    }

    // RVA: 0x153F454
    public PutGlobalTexture2RawImage() : base() { }
}
