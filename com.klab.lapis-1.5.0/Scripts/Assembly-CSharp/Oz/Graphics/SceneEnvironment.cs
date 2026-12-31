// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.Graphics.SceneEnvironment
//  来源：libil2cpp.so (ARM64) Hex-Rays 伪代码 + Il2CppDumper 元数据
//        Awake/OnEnable/OnDisable 控制 ApplyOnEnable / ResetOnDisable 语义；
//        Apply 依次应用 Rendering/Shader/Shadow 与后处理；
//        LateUpdate 维护场景中的几何投影（Raycast 取地面高度 + 曲线驱动缩放）。
// =============================================================================

using System.Collections.Generic;
using SeanLib.PostProcessV2;
using Oz.GameFramework.Runtime;
using UnityEngine;
using Oz.Utility;

namespace Oz.Graphics
{
    public class SceneEnvironment : MonoBehaviour
    {
        public static bool ForbidApplyOnFirstEnable;
        public bool ApplyOnEnable { get; private set; }
        public bool ResetOnDisable { get; private set; }
        [SerializeField]
        private bool m_ApplyOnFirstEnable;
        [SerializeField] private BatchSettings m_BatchSettings; // 0x20
        [SerializeField] private RenderingSettings m_RenderingSettings; // 0x28
        [SerializeField] private ShadowSettings m_ShadowSettings; // 0x30
        [SerializeField] private ShaderSettings m_ShaderSettings; // 0x38
        [SerializeField] private SettingsProfile m_SettingsProfile; // 0x40
        private SeanPostProcessLayer m_PostProcessLayer; // 0x48
        [SerializeField] private LightSettings m_LightSettings; // 0x50

        public BatchSettings BatchSettings => m_BatchSettings;
        public RenderingSettings RenderingSettings => m_RenderingSettings;
        public ShadowSettings ShadowSettings => m_ShadowSettings;
        public ShaderSettings ShaderSettings => m_ShaderSettings;
        public SettingsProfile SettingsProfile => m_SettingsProfile;
        // RVA: 0x18930A0
        public SeanPostProcessLayer PostProcessLayer
        {
            get
            {
                if (m_PostProcessLayer == null)
                {
                    GameObject camera = GameObject.Find("[Predeploy]/Camera");
                    if (camera != null)
                        m_PostProcessLayer = GameObjectExtentions.AddMissingComponent<SeanPostProcessLayer>(camera);
                }
                return m_PostProcessLayer;
            }
        }
        public LightSettings LightSettings => m_LightSettings;

        // RVA: 0x189318C
        private void Awake()
        {
            ApplyOnEnable = m_ApplyOnFirstEnable && !ForbidApplyOnFirstEnable;
            ResetOnDisable = m_ApplyOnFirstEnable && !ForbidApplyOnFirstEnable;

            if (Application.isPlaying)
            {
                BatchSettings.ApplyToScene();
            }
        }

        // RVA: 0x1893270
        private void OnEnable()
        {
            if (ApplyOnEnable)
            {
                Apply();
            }
            ApplyOnEnable = true;
        }

        // RVA: 0x18932F8
        private void OnDisable()
        {
            if (ResetOnDisable)
            {
                RenderingSettings.Reset();
                ShaderSettings.Reset();
                ShadowSettings.Reset();
                LightSettings.Clear();
            }
            ResetOnDisable = true;
        }

        // RVA: 0x18932A4
        public void Apply()
        {
            RenderingSettings.ApplyToScene();
            ShaderSettings.ApplyToScene();
            ShadowSettings.ApplyToScene();
            ApplyPostProcess(SettingsProfile);
        }

        // RVA: 0x1893364
        public void ApplyPostProcess(SettingsProfile settingsProfile)
        {
            if (PostProcessLayer == null)
            {
                return;
            }

            PostProcessLayer.volumeMachine.Default = settingsProfile;
            if (settingsProfile != null)
            {
                PostProcessLayer.SetRuntimeSetting(settingsProfile.setting);
            }
        }

        // RVA: 0x1893464
        private List<GeometricShadowCast> GetGeometricShadowCastInScene()
        {
            if (Application.isPlaying)
            {
                return GeometricShadowCast.geometricShadowCasts;
            }
            return new List<GeometricShadowCast>(Object.FindObjectsOfType<GeometricShadowCast>());
        }

        // RVA: 0x1893540
        private void Update()
        {
            int count = LightSettings.UsePixelLights ? LightSettings.PixelLights.Count : 0;
            if (count > 0)
            {
                LightSettings.SetLight1();
                if (count != 1) LightSettings.SetLight2();
            }
            else if (Shader.IsKeywordEnabled("PIXELLIGHT1") || Shader.IsKeywordEnabled("PIXELLIGHT2"))
            {
                LightSettings.Clear();
            }
        }

        // RVA: 0x1893618
        private void LateUpdate()
        {
            // 阴影关闭时清空所有几何投影
            if (!this.ShadowSettings.ForceGeometryShadow
                && (!this.ShadowSettings.UseGeometryShadow || QualitySettingUtil.GetShadows()))
            {
                List<GeometricShadowCast> casts = GetGeometricShadowCastInScene();
                for (int i = 0; i < casts.Count; i++)
                {
                    casts[i].meshFilter.sharedMesh = null;
                    casts[i].meshRenderer.sharedMaterial = null;
                }
                return;
            }

            List<GeometricShadowCast> shadowCasts = GetGeometricShadowCastInScene();
            float worldHeight;
            if (this.ShadowSettings.UseRaycast && shadowCasts.Count >= 1 && this.ShadowSettings.RaycastOrigin != null)
            {
                Ray ray = new Ray(this.ShadowSettings.RaycastOrigin.position, -Vector3.up);
                worldHeight = 0f;

                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 10f, this.ShadowSettings.CullingMask))
                {
                    worldHeight = hit.point.y;
                }
            }
            else
            {
                worldHeight = this.ShadowSettings.WorldHeight;
            }

            Mesh mesh = ShadowSettings.ShadowMesh;
            Material material = ShadowSettings.ShadowMaterial;
            for (int i = 0; i < shadowCasts.Count; i++)
            {
                GeometricShadowCast cast = shadowCasts[i];

                cast.meshFilter.sharedMesh = mesh;
                cast.meshRenderer.sharedMaterial = material;

                Transform t = cast.transform;
                Vector3 parentPosition = t.parent.position;
                float parentY = t.parent.position.y;

                float h = Mathf.Clamp01((parentY - worldHeight) / this.ShadowSettings.MaxHeight);
                float scale = this.ShadowSettings.ScaleCurve.Evaluate(h);
                float offset = this.ShadowSettings.OffsetCurve.Evaluate(h);
                float alpha = this.ShadowSettings.AlphaCurve.Evaluate(h);

                MaterialPropertyBlock block = MaterialPropertyBlockHelper.GetPropertyBlock(cast.meshRenderer);
                block.SetVector("_Value", new Vector4(scale, offset, alpha, 0f));
                cast.meshRenderer.SetPropertyBlock(block);

                t.rotation = Quaternion.Euler(this.ShadowSettings.Rotation);
                t.position = new Vector3(parentPosition.x, worldHeight + 0.01f, parentPosition.z);
            }
        }

        // RVA: 0x1893B14
        public SceneEnvironment()
        {
            m_BatchSettings = new BatchSettings();
            m_RenderingSettings = new RenderingSettings();
            m_ShadowSettings = new ShadowSettings();
            m_ShaderSettings = new ShaderSettings();
            m_LightSettings = new LightSettings();
        }

        // RVA: 0x1893BF8
        static SceneEnvironment()
        {
        }
    }
}
