// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MaterialFX
//  收集子节点 MaterialAnimator 并统一按 state 播放。
// =============================================================================

using UnityEngine;

public class MaterialFX : MonoBehaviour
{
    public MaterialAnimator[] anims;
    public string state;

    // RVA: 0x1F88010
    private void Start()
    {
        CollectAnimators();
    }

    // RVA: 0x1F88014
    public void CollectAnimators()
    {
        anims = gameObject.GetComponentsInChildren<MaterialAnimator>();
    }

    // RVA: 0x1F8807C
    public void Play()
    {
        for (int i = 0; i < anims.Length; i++)
        {
            anims[i].Play(state);
        }
    }

    // RVA: 0x1F880F4
    public MaterialFX()
    {
    }
}
