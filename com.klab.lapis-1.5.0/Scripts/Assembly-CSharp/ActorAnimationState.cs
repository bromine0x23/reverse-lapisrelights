// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ActorAnimationState
//  来源：dump_model.json + IDA ARM64
//        0x1633C90 / 0x1633F84 / 0x1634168 / 0x1634358 / 0x16343D8
//  说明：AnimatorOverrideController 的 Idle/Idle1、AnimStart/AnimStart1、StateN
//        槽位切换由 Animator 自身 bool 状态驱动；StateN 循环下标按自然语义还原，标 [推断]。
// =============================================================================

using System.Collections.Generic;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;

public class ActorAnimationState
{
    // RVA: 0x1633C90
    public static AnimatorOverrideController SetLoopAnimation(Animator animator, AnimatorOverrideController overrider, AnimationClip loopanim)
    {
        if (animator == null)
        {
            throw new System.NullReferenceException();
        }

        bool isOverride = animator.runtimeAnimatorController is AnimatorOverrideController;

        if (!isOverride && overrider != animator.runtimeAnimatorController)
        {
            overrider = new AnimatorOverrideController();
            overrider.runtimeAnimatorController = animator.runtimeAnimatorController;
            animator.runtimeAnimatorController = overrider;
            overrider["Idle"] = loopanim;
            overrider["Idle1"] = loopanim;
        }

        if (overrider == null)
        {
            overrider = (AnimatorOverrideController)animator.runtimeAnimatorController;
        }

        if (animator.GetBool("Idle1"))
        {
            if (overrider["Idle1"] != loopanim)
            {
                overrider["Idle"] = loopanim;
            }
        }
        else
        {
            if (overrider["Idle"] != loopanim)
            {
                overrider["Idle1"] = loopanim;
            }
        }

        animator.SetBool("Idle1", !animator.GetBool("Idle1"));
        return overrider;
    }

    // RVA: 0x1633F84
    public static void PlayAnim(Animator animator, AnimatorOverrideController overrider, List<AnimationClip> anims)
    {
        if (anims == null)
        {
            throw new System.NullReferenceException();
        }

        if (anims.Count == 0)
        {
            return;
        }

        if (animator == null)
        {
            return;
        }

        if (overrider == null)
        {
            throw new System.NullReferenceException();
        }

        AnimationClip first = anims[0];

        if (animator.GetBool("AnimStart1"))
        {
            overrider["AnimStart"] = first;
        }
        else
        {
            overrider["AnimStart1"] = first;
        }

        animator.SetBool("AnimStart1", !animator.GetBool("AnimStart1"));

        // [推断] 多段动画槽位 StateN 的循环区间无法从反汇编唯一确定，
        //        这里采用 1..Count-1 的自然下标。
        for (int i = 1; i < anims.Count; i++)
        {
            overrider["State" + i] = anims[i];
        }

        animator.SetInteger("AnimCount", anims.Count);
        animator.SetTrigger("PlayAnim");
    }

    // RVA: 0x1634168
    public static void PlayAnim(Animator animator, AnimationClip anim)
    {
        if (animator == null)
        {
            throw new System.NullReferenceException();
        }

        AnimatorOverrideController overrider =
            animator.runtimeAnimatorController as AnimatorOverrideController;
        if (overrider == null)
        {
            return;
        }

        if (animator.GetBool("Idle1"))
        {
            if (overrider["Body@Idle1"] != anim)
            {
                overrider["Body@Idle"] = anim;
            }
        }
        else
        {
            if (overrider["Body@Idle"] != anim)
            {
                overrider["Body@Idle1"] = anim;
            }
        }

        animator.SetBool("Idle1", !animator.GetBool("Idle1"));
    }

    // RVA: 0x1634358
    public static void PlayAnimRef(Animator animator, AssetRef anim)
    {
        if (anim == null)
        {
            throw new System.NullReferenceException();
        }

        PlayAnim(animator, anim.Asset as AnimationClip);
    }

    // RVA: 0x16343D8
    public static void PlayAnimRef(Animator animator, AnimatorOverrideController overrider, List<AssetRef> anims)
    {
        List<AnimationClip> clips = new List<AnimationClip>();

        foreach (AssetRef anim in anims)
        {
            clips.Add(anim.Asset as AnimationClip);
        }

        PlayAnim(animator, overrider, clips);
    }

    // RVA: 0x163455C
    public ActorAnimationState() { }
}
