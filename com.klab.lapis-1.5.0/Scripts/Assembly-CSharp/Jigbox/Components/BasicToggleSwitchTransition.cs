using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicToggleSwitchTransition : ToggleSwitchTransitionBase
    {
        protected TweenVector3 tween; // 0x58

        // RVA: 0x22B4334
        protected override void StartTransition()
        {
            tween.Kill();
            bool turnOn = status;
            tween.Begin = knob.transform.localPosition;
            tween.Final = turnOn ? PositionOn : PositionOff;
            tween.Start();
        }

        // RVA: 0x22B43FC
        protected override void StopTransition() => tween.Complete();

        // RVA: 0x22B4420
        protected virtual void OnUpdateTween(ITween<Vector3> tween)
        {
            knob.transform.localPosition = tween.Value;
        }

        // RVA: 0x22B44FC
        protected virtual void Awake()
        {
            tween = new TweenVector3();
            tween.Begin = PositionOn;
            tween.Final = PositionOff;
            tween.Duration = duration;
            tween.OnUpdate(OnUpdateTween);
        }

        // RVA: 0x22B4610
        public BasicToggleSwitchTransition() { }
    }
}
