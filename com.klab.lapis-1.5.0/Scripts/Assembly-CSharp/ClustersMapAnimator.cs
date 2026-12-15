// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClustersMapAnimator
//  地图动画控制器：播放动画贴图并更新实例化属性缓存。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using UnityEngine;

public class ClustersMapAnimator : MapAnimator
{
    public ClustersRender Renderer;
    private VisibleCache<float> AnimLength;
    private VisibleCache<float> AnimOffset;

    // RVA: 0x20FD86C
    public override void Play(string ClipName)
    {
        int index = animMaps.FindIndex(e => e.Name == ClipName);
        if (index < 0)
        {
            return;
        }
        if (!Renderer)
        {
            return;
        }
        CurrentIndex = index;
        AnimLength = Renderer.Cache.GetProperty<float>("_AnimLen");
        AnimOffset = Renderer.Cache.GetProperty<float>("_AnimTimeOffset");
        for (int i = 0; i < Renderer.Cache.Visible.Length; i++)
        {
            AnimLength.All[i] = Current.Length;
        }
        for (int i = 0; i < Renderer.Materials.Count; i++)
        {
            Renderer.Materials[i].SetTexture("_AnimMap", Current.Data);
        }
    }

    // RVA: 0x20FDAC0
    public override void SetAnimLength(float length)
    {
        for (int i = 0; i < Renderer.Cache.Visible.Length; i++)
        {
            AnimLength.All[i] = Current.Length;
        }
        Renderer.Cache.VisiblityChanged = true;
    }

    // RVA: 0x20FDB68
    public override void RandomeAnimOffset()
    {
        for (int i = 0; i < Renderer.Cache.Visible.Length; i++)
        {
            AnimOffset.All[i] = Random.Range(0f, 0.3f);
        }
        Renderer.Cache.VisiblityChanged = true;
    }

    // RVA: 0x20FDC1C
    public override void SetAnimOffset(float offset)
    {
        for (int i = 0; i < Renderer.Cache.Visible.Length; i++)
        {
            AnimOffset.All[i] = offset;
        }
    }

    // RVA: 0x20FDC94
    public ClustersMapAnimator()
    {
    }
}
