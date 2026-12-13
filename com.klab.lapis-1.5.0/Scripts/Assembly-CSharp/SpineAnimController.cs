// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SpineAnimController
//  来源：dump_model.json + IDA ARM64（smallbatch19.json）
// =============================================================================

using Spine;
using Spine.Unity;
using UnityEngine;

public class SpineAnimController : MonoBehaviour
{
    public string FirstAnimName;    // 0x18
    public bool FirstAnimLoop;      // 0x20
    public string SecondAnimName;   // 0x28
    public bool SecondAnimLoop;     // 0x30
    public float DelayTime;         // 0x34
    public float MixTime;           // 0x38
    private SkeletonGraphic skeletonGraphic;   // 0x40
    private Spine.Animation fisrtAnim;               // 0x48
    private Spine.Animation secondAnim;              // 0x50

    // RVA: 0x17D9934
    private void Awake()
    {
        skeletonGraphic = GetComponent<SkeletonGraphic>();
        if (skeletonGraphic == null || skeletonGraphic.SkeletonData == null) return;

        fisrtAnim = skeletonGraphic.SkeletonData.FindAnimation(FirstAnimName);
        secondAnim = skeletonGraphic.SkeletonData.FindAnimation(SecondAnimName);

        if (fisrtAnim != null)
        {
            skeletonGraphic.AnimationState.SetAnimation(0, fisrtAnim, FirstAnimLoop);
        }

        if (secondAnim != null)
        {
            skeletonGraphic.AnimationState.AddAnimation(0, secondAnim, SecondAnimLoop, DelayTime);
        }

        skeletonGraphic.AnimationState.Data.SetMix(fisrtAnim, secondAnim, MixTime);
    }

    // RVA: 0x17D9A70
    private void Start()
    {
    }

    // RVA: 0x17D9A74
    public SpineAnimController() : base() { }
}
