// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UINumberFlip
//  来源：dump_model.json + IDA ARM64（0x1730548 / 0x17305A8 / 0x1730754）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;

public class UINumberFlip : MonoBehaviour
{
    private class NumberInfo
    {
        public int idx;             // 0x10
        public float startTime;     // 0x14
        public float endTime;       // 0x18
        public string strText;      // 0x20

        // RVA: 0x17308D0
        public NumberInfo()
        {
            idx = 0;
            startTime = 0f;
            endTime = 0f;
            strText = "";
        }
    }

    public float duration;          // 0x18
    public float startInterval;     // 0x1C
    private Text mText;             // 0x20
    private float mNumber;          // 0x28
    private bool mIsPlaying;        // 0x2C
    private float mCounter;         // 0x30
    private Action mOnComplete;     // 0x38
    private NumberInfo[] mCurInfos; // 0x40

    // RVA: 0x1730548
    private void Awake()
    {
        mText = GetComponent<Text>();
        mIsPlaying = false;
        mCounter = 0f;
    }

    // RVA: 0x17305A8
    private void Update()
    {
        if (!mIsPlaying || mCurInfos == null)
        {
            return;
        }

        mCounter += Time.unscaledDeltaTime;

        string result = string.Empty;
        bool anyRolling = false;

        for (int i = 0; i < mCurInfos.Length; i++)
        {
            NumberInfo info = mCurInfos[i];

            if (mCounter >= info.startTime && mCounter <= info.endTime)
            {
                info.idx = UnityEngine.Random.Range(0, 9);
                info.strText = info.idx.ToString();
                anyRolling = true;
            }

            result = string.Concat(info.strText, result);
        }

        mText.text = result;

        if (!anyRolling)
        {
            mIsPlaying = false;
            mCounter = 0f;
            mText.text = mNumber.ToString();

            if (mOnComplete != null)
            {
                mOnComplete();
            }
        }
    }

    // RVA: 0x1730754
    public void Play(float number, Action onComplete)
    {
        mOnComplete = onComplete;
        mNumber = number;

        mCurInfos = new NumberInfo[1];
        mCurInfos[0] = new NumberInfo();
        mCurInfos[0].idx = 0;
        mCurInfos[0].startTime = startInterval * 0f;
        mCurInfos[0].endTime = duration + startInterval * 0f;
        // 原生字符串字面量 StringLiteral_73，用于单数字滚动起始占位。
        mCurInfos[0].strText = "0";

        mIsPlaying = true;
        mCounter = 0f;
    }

    // RVA: 0x1730934
    public UINumberFlip() : base()
    {
        duration = 1f;
        startInterval = 0.2f;
    }
}
