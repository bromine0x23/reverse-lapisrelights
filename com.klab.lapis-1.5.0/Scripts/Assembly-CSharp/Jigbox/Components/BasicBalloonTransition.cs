using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicBalloonTransition : BalloonTransitionBase
    {
        [UnityEngine.SerializeField] private float duration;              // 0x20
        protected TweenVector3 TweenScale;   // 0x28
        private Vector3 defaultScale;        // 0x30

        // RVA: 0x22B18F8 / 0x22B1900
        public float Duration { get => duration; set => duration = value; }
        // RVA: 0x22B1980 / 0x22B198C
        protected Vector3 DefaultScale { get => defaultScale; set => defaultScale = value; }

        // RVA: 0x22B1998
        protected virtual void SetTween()
        {
            if (TweenScale != null) TweenScale.Complete();
            TweenScale = new TweenVector3();
            TweenScale.OnUpdate(OnUpdateTween);
            TweenScale.Duration = duration;
        }

        // RVA: 0x22B1A84
        public override void SetHandler(IBalloonTransitionHandler handler)
        {
            if (Handler != null) return;
            Handler = handler;
            var t = transform;
            if (!ReferenceEquals(t, null)) DefaultScale = t.localScale;
        }

        // RVA: 0x22B1ACC
        public override void OpenTransition()
        {
            SetTween();
            TweenScale.Begin = Vector3.zero;
            TweenScale.Final = DefaultScale;
            TweenScale.OnComplete(OnCompleteOpenTween);
            var go = gameObject;
            if (!ReferenceEquals(go, null)) go.SetActive(true);
            NoticeOnBeginOpen();
            TweenScale.Start();
        }

        // RVA: 0x22B1C20
        public override void CloseTransition()
        {
            SetTween();
            TweenScale.Begin = DefaultScale;
            TweenScale.Final = Vector3.zero;
            TweenScale.OnComplete(OnCompleteCloseTween);
            NoticeOnBeginClose();
            TweenScale.Start();
        }

        // RVA: 0x22B1D58
        public BasicBalloonTransition()
        {
            duration = 0.12f;
            TweenScale = new TweenVector3();
        }

        // RVA: 0x22B1DCC
        private void OnUpdateTween(ITween<Vector3> tween) => transform.localScale = tween.Value;

        // RVA: 0x22B1EA4
        private void OnCompleteOpenTween(ITween<Vector3> _) => NoticeOnCompleteOpen();

        // RVA: 0x22B1EB0
        private void OnCompleteCloseTween(ITween<Vector3> _)
        {
            NoticeOnCompleteClose();
            var go = gameObject;
            if (!ReferenceEquals(go, null)) go.SetActive(false);
        }
    }
}
