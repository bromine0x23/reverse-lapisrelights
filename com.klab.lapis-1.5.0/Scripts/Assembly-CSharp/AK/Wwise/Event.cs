// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.Event（Wwise 事件包装）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

namespace AK.Wwise
{
    [Serializable]
    public class Event : BaseType
    {
        public WwiseEventReference WwiseObjectReference;   // 0x20

        // RVA: 0x1629DE4
        public override WwiseObjectReference ObjectReference
        {
            get { return WwiseObjectReference; }
            // RVA: 0x1629DEC
            set { WwiseObjectReference = value as WwiseEventReference; }
        }

        // RVA: 0x1629E7C
        public override WwiseObjectType WwiseObjectType
        {
            get { return WwiseObjectType.Event; }
        }

        // RVA: 0x1629E84（空方法）
        private void VerifyPlayingID(uint playingId)
        {
        }

        // RVA: 0x1629E88
        public uint Post(GameObject gameObject)
        {
            if (!IsValid())   // 0x1629ED4
            {
                return 0;
            }

            return AkSoundEngine.PostEvent(Id, gameObject);   // 0x1629F20
        }

        // RVA: 0x1629F38
        public uint Post(GameObject gameObject, CallbackFlags flags, AkCallbackManager.EventCallback callback, object cookie = null)
        {
            if (!IsValid())   // 0x1629F94
            {
                return 0;
            }

            return AkSoundEngine.PostEvent(Id, gameObject, flags.value, callback, cookie);   // 0x1629FF4
        }

        // RVA: 0x162A014
        public uint Post(GameObject gameObject, uint flags, AkCallbackManager.EventCallback callback, object cookie = null)
        {
            if (!IsValid())   // 0x162A070
            {
                return 0;
            }

            return AkSoundEngine.PostEvent(Id, gameObject, flags, callback, cookie);   // 0x162A0CC
        }

        // RVA: 0x162A0E8
        public void Stop(GameObject gameObject, int transitionDuration = 0,
            AkCurveInterpolation curveInterpolation = AkCurveInterpolation.AkCurveInterpolation_Linear)
        {
            ExecuteAction(gameObject, AkActionOnEventType.AkActionOnEventType_Stop, transitionDuration, curveInterpolation);   // 0x162A0F4
        }

        // RVA: 0x162A0F8
        public void ExecuteAction(GameObject gameObject, AkActionOnEventType actionOnEventType,
            int transitionDuration, AkCurveInterpolation curveInterpolation)
        {
            if (!IsValid())   // 0x162A154
            {
                return;
            }

            AkSoundEngine.ExecuteActionOnEvent(Id, actionOnEventType, gameObject, transitionDuration, curveInterpolation);   // 0x162A1B0
        }

        // RVA: 0x162A1C8
        public void PostMIDI(GameObject gameObject, AkMIDIPostArray array)
        {
            if (!IsValid())   // 0x162A1F4
            {
                return;
            }

            array.PostOnEvent(Id, gameObject);   // 0x162A220
        }

        // RVA: 0x162A238
        public void PostMIDI(GameObject gameObject, AkMIDIPostArray array, int count)
        {
            if (!IsValid())   // 0x162A268
            {
                return;
            }

            array.PostOnEvent(Id, gameObject, count);   // 0x162A298
        }

        // RVA: 0x162A2B0
        public void StopMIDI(GameObject gameObject)
        {
            if (!IsValid())   // 0x162A2FC
            {
                return;
            }

            AkSoundEngine.StopMIDIOnEvent(Id, gameObject);   // 0x162A348
        }

        // RVA: 0x162A35C
        public void StopMIDI()
        {
            if (!IsValid())   // 0x162A3A0
            {
                return;
            }

            AkSoundEngine.StopMIDIOnEvent(Id);   // 0x162A3E4
        }

        // RVA: 0x162A3F4
        public Event()
        {
        }
    }
}
