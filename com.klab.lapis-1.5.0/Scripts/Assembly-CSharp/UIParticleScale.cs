// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIParticleScale
//  来源：dump_model.json + IDA ARM64（smallbatch8.json）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class UIParticleScale : MonoBehaviour
{
    private class ScaleData
    {
        public Transform transform;        // 0x10
        public Vector3 beginScale;         // 0x18

        // RVA: 0x1733FFC
        public ScaleData()
        {
            beginScale = Vector3.one;
        }
    }

    private List<ScaleData> scaleDatas;    // 0x18

    // RVA: 0x1733EA0
    private void Awake()
    {
        scaleDatas = new List<ScaleData>();

        ParticleSystem[] particles = transform.GetComponentsInChildren<ParticleSystem>(true);
        for (int i = 0; i < particles.Length; i++)
        {
            ParticleSystem particle = particles[i];
            ScaleData data = new ScaleData();
            data.transform = particle.transform;
            data.beginScale = particle.transform.localScale;
            scaleDatas.Add(data);
        }
    }

    // RVA: 0x1734074
    private void Start()
    {
        float ratio = (float)Screen.width / Screen.height;
        float threshold = 16f / 9f;

        foreach (ScaleData data in scaleDatas)
        {
            if (data.transform != null)
            {
                if (ratio < threshold)
                    data.transform.localScale = data.beginScale * (ratio / threshold);
                else
                    data.transform.localScale = data.beginScale;
            }
        }
    }

    // RVA: 0x173429C
    public UIParticleScale() : base() { }
}
