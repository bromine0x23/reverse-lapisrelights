// IDA ARM64: sean-postfx-final.json. 原命名空间中的 lib 为小写。
using UnityEngine;

namespace Seanlib.PostProcessV2
{
    public class LUT : PostEffectRender<LUTSetting>
    {
        private static class Keys
        {
            public static readonly int _LutTex;
            // RVA: 0x17D27B4
            static Keys() { _LutTex = Shader.PropertyToID("_LutTex"); }
        }

        private enum Passes { LookUpTexture, Debug }
        protected Texture3D m_Lut3D;

        public override bool Enable
        {
            // RVA: 0x17D1BC4
            get => GlobleEnable && Setting.enable;
            // RVA: 0x17D1C4C
            set => Setting.enable = value;
        }

        // RVA: 0x17D1CBC
        public override Material Operation => Context.materialFactory.Get("Hidden/LUT");

        // RVA: 0x17D1D20
        protected void SetIdentityLut()
        {
            const float step = 1f / 15f;
            var pixels = new Color[4096];
            for (int x = 0; x < 16; x++)
            for (int y = 0; y < 16; y++)
            for (int z = 0; z < 16; z++)
                pixels[x + y * 16 + z * 256] = new Color(x * step, y * step, z * step, 1f);

            if (m_Lut3D) Object.DestroyImmediate(m_Lut3D);
            m_Lut3D = new Texture3D(16, 16, 16, TextureFormat.ARGB32, false);
            m_Lut3D.hideFlags = HideFlags.HideAndDontSave;
            m_Lut3D.SetPixels(pixels);
            m_Lut3D.Apply();
            m_Lut3D.name = "";
        }

        // RVA: 0x17D1F3C
        public bool ValidDimensions(Texture2D tex2D)
        {
            if (tex2D == null) return false;
            return tex2D.height == Mathf.FloorToInt(Mathf.Sqrt(tex2D.width));
        }

        // RVA: 0x17D2034
        protected void ConvertBaseTexture()
        {
            if (!ValidDimensions(Setting.LutTexture)) return;
            int n = Setting.LutTexture.height;
            Color[] src = Setting.LutTexture.GetPixels();
            var dst = new Color[src.Length];
            for (int x = 0; x < n; x++)
            for (int y = 0; y < n; y++)
            for (int z = 0; z < n; z++)
                dst[x + y * n + z * n * n] = src[x + z * n + (n - 1 - y) * n * n];

            if (m_Lut3D) Object.DestroyImmediate(m_Lut3D);
            m_Lut3D = new Texture3D(n, n, n, TextureFormat.ARGB32, false);
            m_Lut3D.hideFlags = HideFlags.HideAndDontSave;
            m_Lut3D.wrapMode = TextureWrapMode.Clamp;
            m_Lut3D.SetPixels(dst);
            m_Lut3D.name = Setting.LutTexture.name + "3D";
            m_Lut3D.Apply();
        }

        // RVA: 0x17D22EC
        public override void Release()
        {
            base.Release();
            if (m_Lut3D)
            {
                Object.DestroyImmediate(m_Lut3D);
                m_Lut3D = null;
            }
        }

        // RVA: 0x17D23A0
        public override void OnSettingChanged()
        {
            base.OnSettingChanged();
            if (Setting.LutTexture == null)
            {
                if (m_Lut3D)
                {
                    Object.DestroyImmediate(m_Lut3D);
                    m_Lut3D = null;
                }
                return;
            }
            if (m_Lut3D == null || m_Lut3D.name != Setting.LutTexture.name + "3D")
                ConvertBaseTexture();
            Operation.SetTexture(Keys._LutTex, m_Lut3D);
        }

        // RVA: 0x17D25A4
        public override void RenderImage()
        {
            if (m_Lut3D == null) return;
            Context.command.Blit(Source.texture, Destination.texture, Operation, (int)Passes.LookUpTexture);
            base.RenderImage();
        }

        // RVA: 0x17D26BC
        public override void DebugRender()
        {
            Context.command.Blit(Source.texture, Destination.texture, Operation, (int)Passes.Debug);
        }

        // RVA: 0x17D2764
        public LUT() : base() { }
    }

    // 属性构造器 0x11508E8
    [System.Serializable, BindEffectRender(typeof(LUT))]
    [CreateAssetMenu(fileName = "LUT", menuName = "SeanPostProcessV2/PostFX/LUT")]
    public class LUTSetting : PostEffectSetting<LUTSetting>
    {
        public Texture2D LutTexture;
        // RVA: 0x17D2818
        public override string EffectName => "LUT";
        // RVA: 0x17D2860
        public override LUTSetting Clone() => base.Clone();
        // RVA: 0x17D28B0
        internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t) => base.Interp(from, to, t);
        // RVA: 0x17D28B8
        public override int DebugStepCount => 1;
        // RVA: 0x17D28C0
        public LUTSetting() : base() { }
    }
}
