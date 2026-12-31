using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicBalloonTransition : BalloonTransitionBase
    {
        [UnityEngine.SerializeField] private float duration;              // 0x20
        protected TweenVector3 TweenScale;   // 0x28

        // RVA: 0x22B18F8 / 0x22B1900
        public float Duration { get => duration; set => duration = Mathf.Max(0f, value); }
        // RVA: 0x22B1980 / 0x22B198C
        protected Vector3 DefaultScale { get; set; }

        // RVA: 0x22B1998
        protected virtual void SetTween()
        {
            TweenScale.Complete();
            TweenScale = new TweenVector3();
            // RVA: 0x22B1DCC
            TweenScale.OnUpdate(tween => transform.localScale = tween.Value);
            TweenScale.Duration = duration;
        }

        // RVA: 0x22B1A84
        public override void SetHandler(IBalloonTransitionHandler handler)
        {
            if (Handler != null) return;
            Handler = handler;
            DefaultScale = transform.localScale;
        }

        // RVA: 0x22B1ACC
        public override void OpenTransition()
        {
            SetTween();
            TweenScale.Begin = Vector3.zero;
            TweenScale.Final = DefaultScale;
            // RVA: 0x22B1EA4
            TweenScale.OnComplete(_ => NoticeOnCompleteOpen());
            gameObject.SetActive(true);
            NoticeOnBeginOpen();
            TweenScale.Start();
        }

        // RVA: 0x22B1C20
        public override void CloseTransition()
        {
            SetTween();
            TweenScale.Begin = DefaultScale;
            TweenScale.Final = Vector3.zero;
            // RVA: 0x22B1EB0
            TweenScale.OnComplete(_ =>
            {
                NoticeOnCompleteClose();
                transform.localScale = DefaultScale;
                gameObject.SetActive(false);
            });
            NoticeOnBeginClose();
            TweenScale.Start();
        }

        // RVA: 0x22B1D58
        public BasicBalloonTransition()
        {
            duration = 0.12f;
            TweenScale = new TweenVector3();
        }

    }
}
