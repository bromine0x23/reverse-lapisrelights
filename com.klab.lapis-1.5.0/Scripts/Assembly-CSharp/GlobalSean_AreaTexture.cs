// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AreaTexture / SearchTexture（全局命名空间，SMAA 查找表）
//  来源：dump_model.json + IDA ARM64（smaa.json）；字节数据见 GlobalSean_SMAATables.cs
// =============================================================================

using UnityEngine;

public class AreaTexture
{
    public Texture2D alphaTex;    // 0x10
    public Texture2D luminTex;    // 0x18
    private static readonly byte[] areaTexBytes = SMAATables.Area;

    // RVA: 0x288DF28
    public AreaTexture()
    {
        alphaTex = new Texture2D(160, 560, TextureFormat.Alpha8, false);
        alphaTex.wrapMode = TextureWrapMode.Repeat;
        alphaTex.anisoLevel = 0;
        alphaTex.filterMode = FilterMode.Point;

        luminTex = new Texture2D(160, 560, TextureFormat.Alpha8, false);
        luminTex.wrapMode = TextureWrapMode.Repeat;
        luminTex.anisoLevel = 0;
        luminTex.filterMode = FilterMode.Point;

        for (int i = 0; i < 89600; i++)
        {
            int x = i % 160;
            int y = i / 160;
            alphaTex.SetPixel(x, y, new Color(0f, 0f, 0f, areaTexBytes[2 * i] / 255f));
            luminTex.SetPixel(x, y, new Color(0f, 0f, 0f, areaTexBytes[2 * i + 1] / 255f));
        }

        alphaTex.Apply();
        luminTex.Apply();
    }

    // RVA: 0x288E1D4
    static AreaTexture()
    {
    }
}

public class SearchTexture
{
    public Texture2D alphaTex;          // 0x10
    public static byte[] searchTexBytes = SMAATables.Search;

    // RVA: 0x17D2FA0
    public SearchTexture()
    {
        alphaTex = new Texture2D(64, 16, TextureFormat.Alpha8, false);
        alphaTex.wrapMode = TextureWrapMode.Repeat;
        alphaTex.anisoLevel = 0;
        alphaTex.filterMode = FilterMode.Point;

        for (int i = 0; i < 1024; i++)
        {
            int x = i % 64;
            int y = i / 64;
            alphaTex.SetPixel(x, y, new Color(0f, 0f, 0f, searchTexBytes[i] / 255f));
        }

        alphaTex.Apply();
    }

    // RVA: 0x17D3134
    static SearchTexture()
    {
    }
}
