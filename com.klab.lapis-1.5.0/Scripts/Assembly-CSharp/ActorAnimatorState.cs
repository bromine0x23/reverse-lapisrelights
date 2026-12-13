// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ActorAnimatorState / AnimState
//  来源：dump_model.json + IDA ARM64（smallbatch6.json）
// =============================================================================

using UnityEngine;
using UnityEngine.Animations;

public class ActorAnimatorState : StateMachineBehaviour
{
    // RVA: 0x16353D0
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex, controller);
    }

    // RVA: 0x1635404
    public ActorAnimatorState() : base() { }
}

public class AnimState : StateMachineBehaviour
{
    // RVA: 0x1CC08B4
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);

        animator.SetBool("AnimState", true);
        animator.SetBool("IdleState", false);
        animator.SetBool("fastAnim", false);
    }

    // RVA: 0x1CC099C
    public AnimState() : base() { }
}
