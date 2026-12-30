// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.Graphics.RenderingSettings
//  来源：libil2cpp.so (ARM64) Hex-Rays 伪代码 + Il2CppDumper 元数据
//        ApplyToScene 逐项写入 RenderSettings；Reset 复原环境光与雾。
// =============================================================================

using UnityEngine;
using UnityEngine.Rendering;

namespace Oz.Graphics
{
    [System.Serializable] public class RenderingSettings
    {
        [SerializeField] private AmbientMode m_AmbientMode;
        [SerializeField] private Color m_AmbientGroundColor;
        [SerializeField] private Color m_AmbientEquatorColor;
        [SerializeField] private Color m_AmbientSkyColor;
        [SerializeField] private float m_AmbientIntensity;
        [SerializeField] private bool m_Fog;
        [SerializeField] private FogMode m_FogMode;
        [SerializeField] private Color m_FogColor;
        [SerializeField] private float m_FogDensity;
        [SerializeField] private float m_LinearFogStart;
        [SerializeField] private float m_LinearFogEnd;

        // RVA: 0x1892E7C
        public AmbientMode AmbientMode => m_AmbientMode;
        // RVA: 0x1892E84
        public Color AmbientGroundColor => m_AmbientGroundColor;
        // RVA: 0x1892E90
        public Color AmbientEquatorColor => m_AmbientEquatorColor;
        // RVA: 0x1892E9C
        public Color AmbientSkyColor => m_AmbientSkyColor;
        // RVA: 0x1892EA8
        public float AmbientIntensity => m_AmbientIntensity;
        // RVA: 0x1892EB0
        public bool Fog => m_Fog;
        // RVA: 0x1892EB8
        public FogMode FogMode => m_FogMode;
        // RVA: 0x1892EC0
        public Color FogColor => m_FogColor;
        // RVA: 0x1892ECC
        public float FogDensity => m_FogDensity;
        // RVA: 0x1892ED4
        public float LinearFogStart => m_LinearFogStart;
        // RVA: 0x1892EDC
        public float LinearFogEnd => m_LinearFogEnd;

        // RVA: 0x1892EE4
        public void ApplyToScene()
        {
            RenderSettings.ambientMode = AmbientMode;
            RenderSettings.ambientGroundColor = AmbientGroundColor;
            RenderSettings.ambientEquatorColor = AmbientEquatorColor;
            RenderSettings.ambientSkyColor = AmbientSkyColor;
            RenderSettings.ambientIntensity = AmbientIntensity;
            RenderSettings.fog = Fog;
            RenderSettings.fogMode = FogMode;
            RenderSettings.fogColor = FogColor;
            RenderSettings.fogDensity = FogDensity;
            RenderSettings.fogStartDistance = LinearFogStart;
            RenderSettings.fogEndDistance = LinearFogEnd;
        }

        // RVA: 0x1892F90
        public void Reset()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientGroundColor = Color.black;
            RenderSettings.fog = false;
        }

        // RVA: 0x1892FC4
        public RenderingSettings()
        {
            m_AmbientMode = AmbientMode.Flat;
            m_AmbientGroundColor = Color.clear;
            m_AmbientEquatorColor = Color.clear;
            m_AmbientSkyColor = Color.clear;
            m_Fog = true;
            m_FogMode = FogMode.Linear;
            m_FogColor = Color.white;
            m_FogDensity = 0.01f;
            m_LinearFogEnd = 300f;
        }
    }
}
