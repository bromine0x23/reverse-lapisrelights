// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ImageDownloader
//  通过 UnityWebRequest 下载 Texture2D 并生成 Sprite 赋给 Image。
// =============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ImageDownloader : MonoBehaviour
{
    public string imageURL;
    private Image m_Image;

    // RVA: 0x175B450
    private void Awake()
    {
        m_Image = GetComponent<Image>();
    }

    // RVA: 0x175B4A8
    private void Start()
    {
        StartCoroutine(LoadFromWeb(imageURL));
    }

    // RVA: 0x175B4D8
    public void Download(string url)
    {
        StartCoroutine(LoadFromWeb(url));
    }

    // RVA: 0x175B504（状态机 ImageDownloader.<LoadFromWeb>d__5：0x175B580/0x175B5B4/0x175B5B8/0x175B7A8/0x175B7B0/0x175B810）
    private IEnumerator LoadFromWeb(string url)
    {
        UnityWebRequest wr = new UnityWebRequest(url);
        DownloadHandlerTexture texDl = new DownloadHandlerTexture(true);
        wr.downloadHandler = texDl;
        yield return wr.SendWebRequest();

        if (!wr.isNetworkError && !wr.isHttpError)
        {
            Texture2D texture = texDl.texture;
            m_Image.sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                Vector2.zero,
                1f);
        }

        wr.Dispose();
    }

    // RVA: 0x175B5AC
    public ImageDownloader()
    {
    }
}
