// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MeshMapAnimator
//  基于 MeshRenderer 与 AnimMapMaterialFactory 的贴图动画控制器。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class MeshMapAnimator : MapAnimator
{
    public List<Renderer> AnimRenderers;
    public Material MaterialTemplate;
    private MaterialPropertyBlock props;

    private MaterialPropertyBlock PropsBlock
    {
        // RVA: 0x1F88B8C
        get
        {
            if (props == null)
            {
                props = new MaterialPropertyBlock();
            }
            return props;
        }
    }

    // RVA: 0x1F88BF8（<>c__DisplayClass5_0..ctor 0x1F88E6C / <Play>b__0 0x1F892D0）
    public override void Play(string ClipName)
    {
        int index = animMaps.FindIndex(e => e.Name == ClipName);
        if (index < 0)
        {
            return;
        }
        if (AnimRenderers.Count < 1)
        {
            return;
        }
        CurrentIndex = index;
        AnimMapMaterialFactory.AnimMaterail mat = AnimMapMaterialFactory.Instance.GetInstance(
            MaterialTemplate, Current.Data);
        mat.MatInstance.SetTexture("_AnimMap", Current.Data);
        PropsBlock.SetFloat("_AnimLen", Current.Length);
        foreach (Renderer renderer in AnimRenderers)
        {
            renderer.material = mat.MatInstance;
            renderer.sortingOrder = mat.index;
            renderer.SetPropertyBlock(PropsBlock);
        }
    }

    // RVA: 0x1F88E74
    public void GetChildren()
    {
        AnimRenderers = new List<Renderer>(GetComponentsInChildren<MeshRenderer>());
    }

    // RVA: 0x1F88F04
    public override void SetAnimOffset(float f)
    {
        PropsBlock.SetFloat("_AnimTimeOffset", f);
        foreach (Renderer renderer in AnimRenderers)
        {
            renderer.SetPropertyBlock(PropsBlock);
        }
    }

    // RVA: 0x1F89044
    public override void RandomeAnimOffset()
    {
        PropsBlock.SetFloat("_AnimTimeOffset", Random.Range(0f, 1f));
        foreach (Renderer renderer in AnimRenderers)
        {
            renderer.SetPropertyBlock(PropsBlock);
        }
    }

    // RVA: 0x1F8918C
    public override void SetAnimLength(float L)
    {
        PropsBlock.SetFloat("_AnimLen", L);
        foreach (Renderer renderer in AnimRenderers)
        {
            renderer.SetPropertyBlock(PropsBlock);
        }
    }

    // RVA: 0x1F892CC
    public MeshMapAnimator()
    {
    }
}
