// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.Graphics.BatchSettings
//  来源：libil2cpp.so (ARM64) Hex-Rays 伪代码 + Il2CppDumper 元数据
//        ApplyToScene 在开启自动合批时对 StaticRoot 执行 StaticBatchingUtility.Combine。
// =============================================================================

using UnityEngine;

namespace Oz.Graphics
{
    [System.Serializable]
    public class BatchSettings
    {
        [SerializeField] public bool m_AutoBatching; // 0x10
        [SerializeField] public GameObject m_StaticRoot; // 0x18
        [SerializeField] public GameObject m_DynamicRoot; // 0x20

        public bool AutoBatching => m_AutoBatching;
        public GameObject StaticRoot => m_StaticRoot;
        public GameObject DynamicRoot => m_DynamicRoot;

        // RVA: 0x1892DE0
        public void ApplyToScene()
        {
            if (AutoBatching && StaticRoot != null)
            {
                StaticBatchingUtility.Combine(StaticRoot);
            }
        }

        // RVA: 0x1892E74
        public BatchSettings()
        {
        }
    }
}
