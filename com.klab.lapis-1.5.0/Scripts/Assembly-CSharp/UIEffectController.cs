// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIEffectController
//  控制 UI 特效 Animator 播放并延迟等待动画结束后恢复显示与回调 onComplete。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIEffectController : MonoBehaviour
{
    public Action onComplete;
    public bool needShowWhenComplete;
    private Dictionary<UIEffectController.StateInfo, AnimationClip> mStateInfoToClip;
    private Animator mAnimator;
    private UIEffectController.StateInfo mCurPlayStateInfo;
    private Coroutine mMonitorCoroutine;

    private class StateInfo
    {
        public int stateNameHash;
        public int layerIdx;

        // RVA: 0x19DDF58
        public StateInfo(int nStateNameHash, int nlayerIdx)
        {
            stateNameHash = nStateNameHash;
            layerIdx = nlayerIdx;
        }

        // RVA: 0x19DE484
        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != typeof(StateInfo))
            {
                return false;
            }
            StateInfo stateInfo = (StateInfo)obj;
            return layerIdx == stateInfo.layerIdx && stateNameHash == stateInfo.stateNameHash;
        }

        // RVA: 0x19DE59C
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }

    // RVA: 0x19DDDA0
    private void Awake()
    {
        mAnimator = GetComponent<Animator>();
        mStateInfoToClip = new Dictionary<StateInfo, AnimationClip>();
    }

    // RVA: 0x19DDE20
    private void Start()
    {
        AnimatorStateInfo stateInfo = mAnimator.GetCurrentAnimatorStateInfo(0);
        AnimatorClipInfo[] currentAnimatorClipInfo = mAnimator.GetCurrentAnimatorClipInfo(0);
        if (currentAnimatorClipInfo.Length != 0)
        {
            mCurPlayStateInfo = new StateInfo(stateInfo.fullPathHash, 0);
            mStateInfoToClip[mCurPlayStateInfo] = currentAnimatorClipInfo[0].clip;
        }
        MonitorCurAnim(0f);
    }

    // RVA: 0x19DDF90
    private void MonitorCurAnim(float normalizedTime)
    {
        if (mCurPlayStateInfo == null)
        {
            return;
        }
        AnimationClip clip;
        if (!mStateInfoToClip.TryGetValue(mCurPlayStateInfo, out clip))
        {
            return;
        }
        if (clip.wrapMode == WrapMode.Loop)
        {
            return;
        }
        if (mMonitorCoroutine != null)
        {
            StopCoroutine(mMonitorCoroutine);
            mMonitorCoroutine = null;
        }
        float time = clip.length - normalizedTime;
        mMonitorCoroutine = StartCoroutine(CoWaitForSec(time));
    }

    // RVA: 0x19DE110
    private IEnumerator CoWaitForSec(float time)
    {
        yield return new WaitForSeconds(time);
        mMonitorCoroutine = null;
        gameObject.SetActive(needShowWhenComplete);
        if (onComplete != null)
        {
            onComplete();
        }
    }

    // RVA: 0x19DE0E0
    public void StopMonitorCoroutine()
    {
        if (mMonitorCoroutine != null)
        {
            StopCoroutine(mMonitorCoroutine);
            mMonitorCoroutine = null;
        }
    }

    // RVA: 0x19DE1BC
    public void Play(int stateNameHash, int layer, float normalizedTime)
    {
        if (mMonitorCoroutine != null)
        {
            StopCoroutine(mMonitorCoroutine);
            mMonitorCoroutine = null;
        }
        StateInfo stateInfo = new StateInfo(stateNameHash, layer);
        AnimationClip clip;
        if (!mStateInfoToClip.TryGetValue(stateInfo, out clip))
        {
            AnimatorClipInfo[] currentAnimatorClipInfo = mAnimator.GetCurrentAnimatorClipInfo(layer);
            if (currentAnimatorClipInfo.Length > stateNameHash)
            {
                clip = currentAnimatorClipInfo[stateNameHash].clip;
            }
            mStateInfoToClip[stateInfo] = clip;
        }
        gameObject.SetActive(true);
        mAnimator.Play(stateNameHash, layer, normalizedTime);
        MonitorCurAnim(normalizedTime);
    }

    // RVA: 0x19DE32C
    public UIEffectController()
    {
    }
}
