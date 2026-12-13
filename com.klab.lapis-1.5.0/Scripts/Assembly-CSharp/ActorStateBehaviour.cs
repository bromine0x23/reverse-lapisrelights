// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ActorStateBehaviour
//  来源：dump_model.json + IDA ARM64（0x163B124 / 0x163B7E8）
// =============================================================================

using Oz.ActorModule;
using TimeLine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class ActorStateBehaviour : TimeLine.Behaviour
{
    // RVA: 0x163B124
    public override void OnSecoundFrame(Playable playable, FrameData info, object playerData)
    {
        base.OnSecoundFrame(playable, info, playerData);

        ActorRefObj actor = context.BindObject as ActorRefObj;
        if (actor == null)
        {
            return;
        }

        ActorStateClip clip = context.clip as ActorStateClip;
        ActorStateMixer mixer = context.mixer as ActorStateMixer;

        if (!Application.isPlaying)
        {
            return;
        }

        // [推断] 原生代码连续两次读取 gameObject.activeSelf，此处等价为单次读取。
        bool active = actor.gameObject.activeSelf;

        if (clip.EquipAvatar >= 1 && !actor.param.avatas.Contains(clip.EquipAvatar))
        {
            AvatarPart part = ScenarioKit.Instance.Actors.AvatarFactories[clip.EquipAvatar].Build(false);
            actor.GetComponent<Actor>().AvatarSystem.PutOn(part);
            actor.param.avatas.Add(clip.EquipAvatar);
        }

        if (clip.UnequipAvatar >= 1 && actor.param.avatas.Contains(clip.UnequipAvatar))
        {
            AvatarPart part = ScenarioKit.Instance.Actors.AvatarFactories[clip.UnequipAvatar].Build(false);
            actor.GetComponent<Actor>().AvatarSystem.TakeOff(part.Slot);
            actor.param.avatas.Remove(clip.UnequipAvatar);
        }

        actor.transform.localScale = Vector3.one * clip.Size;

        if (clip.SetHeight)
        {
            actor.Height = clip.footheight;
        }

        actor.MoveTo(clip.Postion.GUID, clip.MoveTime);

        Animator animator = actor.GetComponentInChildren<Animator>();
        if (animator != null)
        {
            if (clip.LoopAnimation != null)
            {
                mixer.overrider =
                    ActorAnimationState.SetLoopAnimation(animator, mixer.overrider, clip.LoopAnimation);
            }

            if (clip.PlayAnims != null && clip.PlayAnims.Count >= 1)
            {
                ActorAnimationState.PlayAnim(animator, mixer.overrider, clip.PlayAnims);
            }
        }

        if (clip.LookAt != null)
        {
            IKHeadController ik = actor.GetComponentInChildren<IKHeadController>();
            Transform target = clip.LookAt.Resolve<Transform>();

            if (ik != null)
            {
                if (active)
                {
                    ik.SetLookAtTarget(target, clip.LookWeight);
                }
                else
                {
                    ik.SetLookAtTargetImmediate(target, clip.LookWeight);
                }

                if (clip.IsMarryBerry)
                {
                    ik.WeightParts = new Vector4(0f, 1f, 0f, 0.5f);
                }
            }
        }

        if (clip.expression != eFaceExpression.UNKNOWN)
        {
            ExpressionAnimator expression = actor.GetComponentInChildren<ExpressionAnimator>();
            if (expression != null)
            {
                if (expression.LipSyncVoice != null)
                {
                    // 原生侧对 LipSyncVoice 再次判空，无附加行为。
                    _ = expression.LipSyncVoice;
                }

                expression.CrossFade(clip.expression, clip.expressionMouth, (float)playable.GetDuration());
            }
        }

        ExpressionEffector effector = actor.GetComponentInChildren<ExpressionEffector>();
        if (effector != null)
        {
            if (string.IsNullOrEmpty(clip.expressionEffect))
            {
                effector.Stop();
            }
            else
            {
                effector.Play(clip.expressionEffect);
            }
        }
    }

    // RVA: 0x163B7E8
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        base.ProcessFrame(playable, info, playerData);

        if (!Application.isPlaying)
        {
            return;
        }

        ActorStateClip clip = (ActorStateClip)context.clip;
        if (string.IsNullOrEmpty(clip.Emoji))
        {
            return;
        }

        ReferenceObject reference = ReferenceRoot.Instance.Get("Maryberry_Emoji");
        if (reference == null)
        {
            return;
        }

        Text text = reference.GetComponent<Text>();
        text.text = clip.Emoji;
    }

    // RVA: 0x163B988
    public ActorStateBehaviour() : base() { }
}
