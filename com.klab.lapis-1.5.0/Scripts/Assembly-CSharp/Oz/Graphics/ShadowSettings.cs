// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.Graphics.ShadowSettings
//  来源：libil2cpp.so (ARM64) Hex-Rays 伪代码 + Il2CppDumper 元数据
//        ApplyToScene 仅写 QualitySettings.shadowDistance；Reset 复原为 12。
// =============================================================================

using UnityEngine;

namespace Oz.Graphics
{
    [System.Serializable]
    public class ShadowSettings
    {
        [SerializeField] private float m_ShadowDistance; // 0x10
        [SerializeField] private bool m_UseGeometryShadow; // 0x14
        [SerializeField] private bool m_ForceGeometryShadow; // 0x15
        [SerializeField] private Mesh m_ShadowMesh; // 0x18
        [SerializeField] private Material m_ShadowMaterial; // 0x20
        [SerializeField] private bool m_UseRaycast; // 0x28
        [SerializeField] private Transform m_RaycastOrigin; // 0x30
        [SerializeField] private LayerMask m_CullingMask; // 0x38
        [SerializeField] private float m_WorldHeight; // 0x3C
        [SerializeField] private float m_MaxHeight; // 0x40
        [SerializeField] private Vector3 m_Rotation; // 0x44
        [SerializeField] private AnimationCurve m_ScaleCurve; // 0x50
        [SerializeField] private AnimationCurve m_OffsetCurve; // 0x58
        [SerializeField] private AnimationCurve m_AlphaCurve; // 0x60

        public float ShadowDistance { get => m_ShadowDistance; set => m_ShadowDistance = value; }
        public bool UseGeometryShadow => m_UseGeometryShadow;
        public bool ForceGeometryShadow => m_ForceGeometryShadow;
        public Mesh ShadowMesh => m_ShadowMesh;
        public Material ShadowMaterial => m_ShadowMaterial;
        public bool UseRaycast => m_UseRaycast;
        public Transform RaycastOrigin => m_RaycastOrigin;
        public LayerMask CullingMask => m_CullingMask;
        public float WorldHeight => m_WorldHeight;
        public float MaxHeight => m_MaxHeight;
        public Vector3 Rotation => m_Rotation;
        public AnimationCurve ScaleCurve => m_ScaleCurve;
        public AnimationCurve OffsetCurve => m_OffsetCurve;
        public AnimationCurve AlphaCurve => m_AlphaCurve;

        // RVA: 0x13D5F14
        public void ApplyToScene()
        {
            QualitySettings.shadowDistance = ShadowDistance;
        }

        // RVA: 0x13D5F20
        public void Reset()
        {
            QualitySettings.shadowDistance = 12f;
        }

        // RVA: 0x13D5FA8
        public ShadowSettings()
        {
            ShadowDistance = 15f;
            m_UseGeometryShadow = true;
            m_CullingMask = 0;
            m_Rotation = Vector3.zero;
            m_ScaleCurve = new AnimationCurve();
            m_OffsetCurve = new AnimationCurve();
            m_AlphaCurve = new AnimationCurve();
        }
    }
}
