// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LineSupport
//  LINE 分享支持：通过 Android 相册辅助类保存/查询截图路径并启动 LINE 分享。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.IO;
using UnityEngine;

public class LineSupport : BasePlatformSupport<LineSupport>
{
    private static AndroidJavaClass m_photolib;
    private bool isInitialized;

    private static AndroidJavaClass PhotoLib
    {
        // RVA: 0x13365D4
        get
        {
            if (m_photolib == null)
            {
                m_photolib = new AndroidJavaClass("com.mason.photo.PhotoHelper");
            }
            return m_photolib;
        }
    }

    // RVA: 0x13366B0
    public static string GetPhotoAlbumPath(string filePath, string ablum = "LapisGallery")
    {
        AndroidJavaClass photoLib = PhotoLib;
        object[] args = new object[2];
        args[0] = ablum;
        args[1] = filePath;
        return photoLib.CallStatic<string>("GetPhotoAlbumPath", args);
    }

    // RVA: 0x13367D0
    public static bool IsAppInstalled(string package)
    {
        AndroidJavaClass photoLib = PhotoLib;
        object[] args = new object[1];
        args[0] = package;
        return photoLib.CallStatic<bool>("IsInstalledApp", args);
    }

    // RVA: 0x13368C4
    public override void Initialize()
    {
        if (!isInitialized)
        {
            isInitialized = true;
        }
    }

    // RVA: 0x13368DC
    public override void Logout()
    {
    }

    // RVA: 0x13368E0
    public override void Reset()
    {
        base.Reset();
    }

    // RVA: 0x1336930
    private void StartShare(string imgPath, Action<string> callback)
    {
        string url = string.Format("line://msg/{0}/{1}", "image", imgPath);
        bool launched = Jackpot.Platform.LaunchApp(url, "jp.naver.line.android");
        string result = launched ? "successed" : "not_installed";
        callback(result);
    }

    // RVA: 0x13369E8
    public override void ShareGameScreenShot(
        Action<string> callback, string text, string topic, Texture2D texture = null)
    {
        string imgPath = saveTextureAndroid(texture);
        StartShare(imgPath, callback);
    }

    // RVA: 0x1336A64
    private static string saveTextureAndroid(Texture2D texture = null)
    {
        Texture2D tex;
        if (texture != null)
        {
            tex = texture;
        }
        else
        {
            tex = ScreenCapture.CaptureScreenshotAsTexture();
        }

        string filename = string.Format(
            "ScreenShoot_{0}.jpg", DateTime.UtcNow.Ticks.ToString());
        NativeGallery.SaveImageToGallery(tex, "LapisGallery", filename, null);
        string path = GetPhotoAlbumPath(filename, "LapisGallery");
        return "file://" + path;
    }

    // RVA: 0x1336BF0
    public static string saveTextureToPath(Texture2D texture = null)
    {
        Texture2D tex;
        if (texture != null)
        {
            tex = texture;
        }
        else
        {
            tex = ScreenCapture.CaptureScreenshotAsTexture();
        }

        string persistentPath = Application.persistentDataPath;
        string filename = string.Format(
            "ScreenShoot_{0}.jpg", DateTime.UtcNow.Ticks.ToString());
        string path = Path.Combine(persistentPath, filename);
        using (FileStream stream = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite))
        {
            byte[] data = ImageConversion.EncodeToJPG(tex);
            stream.Write(data, 0, data.Length);
        }
        return "file://" + path;
    }

    // RVA: 0x1336E58
    public LineSupport()
    {
    }

    // RVA: 0x1336EA8
    static LineSupport()
    {
    }
}
