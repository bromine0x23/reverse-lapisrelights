// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  IdleState / ExpressionStateMachineBehaviour
//  来源：dump_model.json + IDA ARM64（smallbatch14.json）
// =============================================================================

using UnityEngine;
using Oz.ActorModule;

public class IdleState : StateMachineBehaviour
{
    // RVA: 0x175B2F0
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);

        animator.SetBool("IdleState", true);
        animator.SetBool("AnimState", false);
        animator.SetBool("fastIdle", false);

        if (ScenarioKit.Instance != null)
        {
            ScenarioKit.Instance.Events.AnimIdle.Dispatch(animator);
        }
    }

    // RVA: 0x175B448
    public IdleState() : base() { }
}

public class ExpressionStateMachineBehaviour : StateMachineBehaviour
{
    public eFaceExpression expression;   // 0x18
    public bool mouthOpen;               // 0x1C
    public float durtaion;               // 0x20
    public bool Exp;                     // 0x24

    // RVA: 0x174FFF0
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator == null) return;

        ExpressionAnimator expressionAnimator = animator.GetComponent<ExpressionAnimator>();
        if (expressionAnimator != null)
        {
            expressionAnimator.CrossFade(expression, mouthOpen, durtaion);
        }
    }

    // RVA: 0x17500BC
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!Exp || animator == null) return;

        ExpressionEffector effector = animator.GetComponent<ExpressionEffector>();
        if (effector != null)
        {
            effector.Stop();
        }
    }

    // RVA: 0x1750184
    public ExpressionStateMachineBehaviour() : base()
    {
        expression = eFaceExpression.USUALLY;
        durtaion = 0.3f;
        Exp = true;
    }
}
