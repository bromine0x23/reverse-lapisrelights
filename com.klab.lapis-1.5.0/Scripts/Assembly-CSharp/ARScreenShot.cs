// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ARScreenShot
//  来源：dump_model.json + IDA ARM64（0x162ED7C / 0x162F06C / 0x162F4D0）
// =============================================================================

using System;
using AR;
using UnityEngine;
using UnityEngine.UI;

public class ARScreenShot : MonoBehaviour
{
    public RawImage rawImage;      // 0x18
    public Camera[] cameras;       // 0x20

    // RVA: 0x162ED7C
    public void Capture()
    {
        GameObject mount = GameObject.Find("ClickEffectMountNode");
        if (mount != null)
        {
            mount.SetActive(false);
        }

        ARUI arUI = ARRoot.Instance != null ? ARRoot.Instance.GetModule<ARUI>() : null;
        if (arUI != null)
        {
            arUI.HideVisualARPlane();
        }

        if (rawImage != null)
        {
            if (rawImage.texture != null)
            {
                Destroy(rawImage.texture);
            }
        }

        Rect rect = new Rect(0f, 0f, Screen.width, Screen.height);
        rawImage.texture = CaptureCamera(rect, cameras);

        GameObject origin = GameObject.Find("AR Session Origin");
        if (origin != null)
        {
            PlaceOnPlane place = origin.GetComponent<PlaceOnPlane>();
            if (place != null)
            {
                if (place.spawnedObject == null || !place.spawnedObject.activeSelf)
                {
                    if (arUI != null)
                    {
                        arUI.ShowVisualARPlane();
                    }
                }
            }
        }

        if (mount != null)
        {
            mount.SetActive(true);
        }
    }

    // RVA: 0x162F06C
    public static Texture2D CaptureCamera(Rect rect, params Camera[] cameras)
    {
        RenderTexture renderTexture = new RenderTexture(Screen.width, Screen.height, 24);

        if (cameras != null)
        {
            for (int i = 0; i < cameras.Length; i++)
            {
                if (cameras[i] != null)
                {
                    cameras[i].targetTexture = renderTexture;
                    cameras[i].Render();
                }
            }
        }

        RenderTexture.active = renderTexture;

        Texture2D texture = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGB24, false);
        texture.ReadPixels(rect, 0, 0);
        texture.Apply();

        if (cameras != null)
        {
            for (int i = 0; i < cameras.Length; i++)
            {
                if (cameras[i] != null)
                {
                    cameras[i].targetTexture = null;
                }
            }
        }

        RenderTexture.active = null;

        string fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-ff") + ".jpg";
        if (OzSDKManager.Instance != null)
        {
            OzSDKManager.Instance.SaveToAlbum(texture, fileName);
        }

        Destroy(renderTexture);
        return texture;
    }

    // RVA: 0x162F4D0
    private void OnDestroy()
    {
        if (rawImage != null && rawImage.texture != null)
        {
            Destroy(rawImage.texture);
        }
    }

    // RVA: 0x162F5C0
    public ARScreenShot() : base() { }
}
