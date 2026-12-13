// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MaterialControll
//  来源：dump_model.json + IDA ARM64（smallbatch6.json）
// =============================================================================

using UnityEngine;

public class MaterialControll : MonoBehaviour
{
    public Animator[] anims;   // 0x18
    public string state;       // 0x20

    // RVA: 0x1F87F24
    private void Start()
    {
        anims = gameObject.GetComponentsInChildren<Animator>();
    }

    // RVA: 0x1F87F8C
    public void Play()
    {
        for (int i = 0; i < anims.Length; i++)
            anims[i].Play(state);
    }

    // RVA: 0x1F88008
    public MaterialControll() : base() { }
}
