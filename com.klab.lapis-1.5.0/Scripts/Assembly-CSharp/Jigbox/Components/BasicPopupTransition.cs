using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicPopupTransition : PopupTransitionBase
    {
        protected static readonly float DefaultDuration; // 0x0
        [SerializeField] protected float duration;       // 0x20
        protected TweenSingle scaleTween;                // 0x28

        // RVA: 0x22B3A44
        public override void Open()
        {
            scaleTween.Begin = 0f;
            scaleTween.Final = 1f;
            scaleTween.RemoveAllOnComplete();
            scaleTween.OnComplete(OnCompleteOpen);
            NotifyOnBeginOpen();
            scaleTween.Start();
        }

        // RVA: 0x22B3B50
        public override void Close()
        {
            scaleTween.Begin = 1f;
            scaleTween.Final = 0f;
            scaleTween.RemoveAllOnComplete();
            scaleTween.OnComplete(OnCompleteClose);
            NotifyOnBeginClose();
            scaleTween.Start();
        }

        // RVA: 0x22B3C5C
        protected virtual void OnUpdateTween(ITween<float> tween)
            => transform.localScale = new Vector3(tween.Value, tween.Value, tween.Value);

        // RVA: 0x22B3D74
        protected virtual void OnCompleteOpen(ITween<float> tween) => NotifyOnCompleteOpen();

        // RVA: 0x22B3D7C
        protected virtual void OnCompleteClose(ITween<float> tween) => NotifyOnCompleteClose();

        // RVA: 0x22B3D84
        protected virtual void Awake()
        {
            scaleTween.Duration = duration;
            scaleTween.OnUpdate(OnUpdateTween);
        }

        // RVA: 0x22B3E38
        public BasicPopupTransition()
        {
            duration = DefaultDuration;
            scaleTween = new TweenSingle();
        }

        // RVA: 0x22B3ED0
        static BasicPopupTransition()
        {
            DefaultDuration = 0.15f;
        }
    }
}
