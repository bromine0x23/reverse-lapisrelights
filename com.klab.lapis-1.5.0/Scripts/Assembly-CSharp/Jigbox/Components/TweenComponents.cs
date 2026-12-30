using Jigbox.Delegatable;
using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class PeriodicMovementBase<TPeriodicMovement> : MonoBehaviour
        where TPeriodicMovement : IPeriodicMovement
    {
        public class TweenCompleteDelegate : EventDelegate<TPeriodicMovement>
        {
            // RVA: 0x221DF9C
            public TweenCompleteDelegate(EventDelegate<TPeriodicMovement>.Callback callback) : base(callback) { }
        }

        [SerializeField] private bool hasBeenInitialized; // 0x18
        [SerializeField] private bool playOnStart; // 0x19
        [SerializeField] protected DelegatableList onComplete; // 0x20

        // RVA: 0x221DFC0
        public DelegatableList OnComplete => onComplete;

        public abstract TPeriodicMovement PeriodicMovement { get; }

        // RVA: 0x221DFC8
        public void AddCompleteEvent(EventDelegate<TPeriodicMovement>.Callback callback)
        {
            OnComplete.Add(new TweenCompleteDelegate(callback));
        }

        // RVA: 0x221E048
        protected void OnCompleteTween(TPeriodicMovement tween)
        {
            if (OnComplete.Count >= 1) OnComplete.Execute(tween);
        }

        // RVA: 0x221E0BC
        protected virtual void Start()
        {
            if (playOnStart) PeriodicMovement.Start();
        }

        // RVA: 0x221E194
        protected virtual void OnDestroy()
        {
            PeriodicMovement.Kill();
        }

        // RVA: 0x221E25C
        protected PeriodicMovementBase()
        {
            onComplete = new DelegatableList();
        }
    }

    public abstract class TweenBase : PeriodicMovementBase<ITween>
    {
        // RVA: 0x1C9F8E4
        public override ITween PeriodicMovement => ITween;

        protected abstract ITween ITween { get; }

        // RVA: 0x1C9F69C
        protected TweenBase() { }
    }

    public abstract class TweenTransition : TweenBase
    {
        [UnityEngine.SerializeField] protected TweenVector3 tween; // 0x28

        // RVA: 0x1CA0648
        public TweenVector3 Tween => tween;

        // RVA: 0x1CA0650
        protected override ITween ITween => tween;

        // RVA: 0x1CA01E4
        protected TweenTransition() { }
    }

    public class TweenPosition : TweenTransition
    {
        // RVA: 0x1CA00F8
        protected virtual void Awake()
        {
            if (tween == null) tween = new TweenVector3();
            tween.OnUpdate(OnUpdateTween);
            tween.OnComplete(OnUpdateTween);
        }

        // RVA: 0x1CA01E0
        public TweenPosition() { }

        // RVA: 0x1CA01E8
        private void OnUpdateTween(ITween<Vector3> tw) => transform.localPosition = tw.Value;
    }

    public class TweenRotation : TweenTransition
    {
        // RVA: 0x1CA02C0
        protected virtual void Awake()
        {
            if (tween == null) tween = new TweenVector3();
            tween.OnUpdate(OnUpdateTween);
            tween.OnComplete(OnUpdateTween);
        }

        // RVA: 0x1CA03A8
        public TweenRotation() { }

        // RVA: 0x1CA03AC
        private void OnUpdateTween(ITween<Vector3> tw) => transform.localEulerAngles = tw.Value;
    }

    public class TweenScale : TweenTransition
    {
        // RVA: 0x1CA0484
        protected virtual void Awake()
        {
            if (tween == null) tween = new TweenVector3();
            tween.OnUpdate(OnUpdateTween);
            tween.OnComplete(OnUpdateTween);
        }

        // RVA: 0x1CA056C
        public TweenScale() { }

        // RVA: 0x1CA0570
        private void OnUpdateTween(ITween<Vector3> tw) => transform.localScale = tw.Value;
    }

    public class TweenAlpha : TweenBase
    {
        public enum TargetType
        {
            Renderer = 0,
            Graphic = 1,
            CanvasGroup = 2,
        }

        [UnityEngine.SerializeField] protected TweenSingle tween;        // 0x28
        [UnityEngine.SerializeField] protected TargetType type;          // 0x30
        protected ITweenAlphaTarget target; // 0x38

        // RVA: 0x1C9F314
        public TweenSingle Tween => tween;

        // RVA: 0x1C9F31C
        protected override ITween ITween => tween;

        // RVA: 0x1C9F324 / 0x1C9F32C
        public TargetType Type
        {
            get => type;
            set
            {
                if (type == value) return;
                type = value;
                InitTarget();
            }
        }

        // RVA: 0x1C9F344
        private void InitTarget()
        {
            switch (type)
            {
                case TargetType.CanvasGroup:
                    target = new TweenAlphaTargetCanvasGroup(gameObject);
                    break;
                case TargetType.Graphic:
                    target = new TweenColorTargetGraphic(gameObject);
                    break;
                default:
                    target = new TweenColorTargetRenderer(gameObject);
                    break;
            }
        }

        // RVA: 0x1C9F5A8
        protected virtual void Awake()
        {
            InitTarget();
            if (tween == null) tween = new TweenSingle();
            tween.OnUpdate(OnUpdateTween);
            tween.OnComplete(OnUpdateTween);
        }

        // RVA: 0x1C9F698
        public TweenAlpha() { }

        // RVA: 0x1C9F6EC
        private void OnUpdateTween(ITween<float> tw)
        {
            if (tw == null || target == null) return;
            target.Alpha = tw.Value;
        }
    }

    public class TweenColor : TweenBase
    {
        public enum TargetType
        {
            Renderer = 0,
            Graphic = 1,
            GraphicWithChildren = 2,
        }

        [UnityEngine.SerializeField] protected Jigbox.Tween.TweenColor tween; // 0x28
        [UnityEngine.SerializeField] protected TargetType type;              // 0x30
        protected ITweenColorTarget target;     // 0x38

        // RVA: 0x1C9F8F0
        public Jigbox.Tween.TweenColor Tween => tween;

        // RVA: 0x1C9F8F8
        protected override ITween ITween => tween;

        // RVA: 0x1C9F900 / 0x1C9F908
        public TargetType Type
        {
            get => type;
            set
            {
                if (type == value) return;
                type = value;
                InitTarget();
            }
        }

        // RVA: 0x1C9F920
        private void InitTarget()
        {
            switch (type)
            {
                case TargetType.GraphicWithChildren:
                    target = new TweenColorTargetGraphics(gameObject);
                    break;
                case TargetType.Graphic:
                    target = new TweenColorTargetGraphic(gameObject);
                    break;
                default:
                    target = new TweenColorTargetRenderer(gameObject);
                    break;
            }
        }

        // RVA: 0x1C9FAAC
        protected virtual void Awake()
        {
            InitTarget();
            if (tween == null) tween = new Jigbox.Tween.TweenColor();
            tween.OnUpdate(OnUpdateTween);
            tween.OnComplete(OnUpdateTween);
        }

        // RVA: 0x1C9FB9C
        public TweenColor() { }

        // RVA: 0x1C9FBA0
        private void OnUpdateTween(ITween<Color> tw)
        {
            if (tw == null || target == null) return;
            target.Color = tw.Value;
        }
    }
}
