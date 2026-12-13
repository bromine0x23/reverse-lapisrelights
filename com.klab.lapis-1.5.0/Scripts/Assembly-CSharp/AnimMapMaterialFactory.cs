// Assembly-CSharp 1.5.0 — TypeDef 6811/6812，IDA ARM64
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AnimMapMaterialFactory
{
    [System.Serializable]
    public class AnimMaterail
    {
        public int index;
        public Material MatInstance;

        // RVA: 0x1CC0830
        public AnimMaterail(Material baseMat, int count)
        {
            MatInstance = new Material(baseMat);
            index = count;
        }
    }

    private static AnimMapMaterialFactory m_AnimMapMaterialFactory;
    public Dictionary<Material, Dictionary<Texture, AnimMaterail>> MatInstances =
        new Dictionary<Material, Dictionary<Texture, AnimMaterail>>();

    // RVA: 0x1CC02A8
    public AnimMapMaterialFactory()
    {
        SceneManager.activeSceneChanged -= Clear;
        SceneManager.activeSceneChanged += Clear;
    }

    // RVA: 0x1CC03B0
    public void Clear(Scene arg0, Scene arg1)
    {
        foreach (var material in MatInstances)
        {
            foreach (var texture in material.Value)
            {
                Object.Destroy(texture.Value.MatInstance);
            }
        }
        MatInstances.Clear();
    }

    // RVA: 0x1CC0628
    public static AnimMapMaterialFactory Instance
    {
        get
        {
            if (m_AnimMapMaterialFactory == null)
            {
                m_AnimMapMaterialFactory = new AnimMapMaterialFactory();
            }
            return m_AnimMapMaterialFactory;
        }
    }

    // RVA: 0x1CC06A4
    public AnimMaterail GetInstance(Material baseMat, Texture animData)
    {
        if (!MatInstances.ContainsKey(baseMat))
        {
            MatInstances[baseMat] = new Dictionary<Texture, AnimMaterail>();
        }
        var textures = MatInstances[baseMat];
        if (!textures.ContainsKey(animData))
        {
            textures[animData] = new AnimMaterail(baseMat, MatInstances.Count * 100 + textures.Count);
        }
        return textures[animData];
    }
}
