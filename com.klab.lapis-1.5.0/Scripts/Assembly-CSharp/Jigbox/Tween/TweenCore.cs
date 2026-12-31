using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.Tween
{
    public static partial class TweenUtils
    {
        // RVA: 0x1696168
        public static AnimationCurve MirrorAnimationCurve(AnimationCurve anim)
        {
            var keys = anim.keys;
            for (int i = 0; i < keys.Length; i++)
            {
                keys[i].time = 1f - keys[i].time;
                keys[i].inTangent = -keys[i].inTangent;
                keys[i].outTangent = -keys[i].outTangent;
            }
            return new AnimationCurve(keys);
        }
    }

    public enum TweenState
    {
        None = 0,
        Idle = 1,
        Start = 4,
        Working = 8,
        Resume = 16,
        Paused = 32,
        Kill = 64,
        Complete = 128,
        ForceComplete = 256,
        Done = 512,
        All = 65535,
    }

    public enum LoopMode
    {
        NoLoop = 0,
        Restart = 1,
        PingPong = 2,
        Yoyo = 3,
    }

    public interface IMovement
    {
        float Delay { get; set; }
        bool FollowTimeScale { get; set; }
        float DeltaTime { get; }
        TweenState State { get; }
        void Update(float deltaTime);
        void Start();
        void Resume();
        void Pause();
        void Complete();
        void Kill();
    }

    public interface IMovement<TValue, TDerived> : IMovement where TDerived : IMovement<TValue, TDerived>
    {
        TValue Value { get; }
        TValue ValueAt(float time);
        TDerived OnStart(Action<TDerived> callback);
        TDerived RemoveOnStart(Action<TDerived> callback);
        TDerived RemoveAllOnStart();
        TDerived OnUpdate(Action<TDerived> callback);
        TDerived RemoveOnUpdate(Action<TDerived> callback);
        TDerived RemoveAllOnUpdate();
        TDerived OnComplete(Action<TDerived> callback);
        TDerived RemoveOnComplete(Action<TDerived> callback);
        TDerived RemoveAllOnComplete();
        TDerived OnKill(Action<TDerived> callback);
        TDerived RemoveOnKill(Action<TDerived> callback);
        TDerived RemoveAllOnKill();
        TDerived OnResume(Action<TDerived> callback);
        TDerived RemoveOnResume(Action<TDerived> callback);
        TDerived RemoveAllOnResume();
        TDerived OnPause(Action<TDerived> callback);
        TDerived RemoveOnPause(Action<TDerived> callback);
        TDerived RemoveAllOnPause();
        TDerived OnEndDelay(Action<TDerived> callback);
        TDerived RemoveOnEndDelay(Action<TDerived> callback);
        TDerived RemoveAllOnEndDelay();
    }

    public interface IPeriodicMovement : IMovement
    {
        float Duration { get; set; }
        float Interval { get; set; }
        LoopMode LoopMode { get; set; }
        int LoopCount { get; set; }
        float TotalSpan { get; }
        IPeriodicMovement LoopWith(LoopMode loopMode, float interval);
        IPeriodicMovement LoopWith(LoopMode loopMode);
    }

    public interface IPeriodicMovement<TValue, TDerived> : IPeriodicMovement,
        IMovement<TValue, TDerived> where TDerived : IPeriodicMovement<TValue, TDerived>
    {
        TDerived OnLoopComplete(Action<TDerived> callback);
        TDerived RemoveOnLoopComplete(Action<TDerived> callback);
        TDerived RemoveAllOnLoopComplete();
        new TDerived LoopWith(LoopMode loopMode, float interval);
        new TDerived LoopWith(LoopMode loopMode);
    }

    public interface ITween : IPeriodicMovement
    {
        MotionType MotionType { get; set; }
        EasingType EasingType { get; set; }
        AnimationCurve CustomMotion { get; set; }
        ITween EasingWith(MotionType motionType, EasingType easingType);
        ITween EasingWith(MotionType motionType);
        ITween EasingWith(EasingType easingType);
        void Rewind(float force = 0f);
    }

    public interface ITween<T> : ITween, IPeriodicMovement<T, ITween<T>>
    {
        ITween<T> OnRewind(Action<ITween<T>> callback);
        ITween<T> RemoveOnRewind(Action<ITween<T>> callback);
        ITween<T> RemoveAllOnRewind();
        T Begin { get; set; }
        T Final { get; set; }
        T Change { get; set; }
        new ITween<T> EasingWith(MotionType motionType, EasingType easingType);
        new ITween<T> EasingWith(MotionType motionType);
        new ITween<T> EasingWith(EasingType easingType);
        ITween<T> EasingWith(Func<float, float> easingFunc);
        ITween<T> FromTo(T begin, T final, float duration);
        ITween<T> To(T final, float duration);
        ITween<T> Toward(T begin, T change, float duration);
        ITween<T> Toward(T change, float duration);
        ITween<T> PingPong();
        ITween<T> Yoyo();
    }

    public interface IPeriodicMovementBehaviour<TValue, TPeriodicMovement>
        where TPeriodicMovement : IPeriodicMovement<TValue, TPeriodicMovement>
    {
        float ProgressSpan { get; }
        float DeltaTime { get; }
        TValue Value { get; }
        bool IsCached { get; }
        void Init();
        bool UpdateDeltaTime(float deltaTime);
        float Progress(float progress);
    }

    public interface IPeriodicMovementLoopBehaviour<TValue, TPeriodicMovement>
        : IPeriodicMovementBehaviour<TValue, TPeriodicMovement>
        where TPeriodicMovement : IPeriodicMovement<TValue, TPeriodicMovement>
    {
        float FirstProgressSpan { get; }
        float TotalSpan { get; }
        int LoopCount { get; }
        int LastCompleteCount { get; }
    }

    public abstract class Movement<TValue, TDerived> : IMovement<TValue, TDerived>
        where TDerived : Movement<TValue, TDerived>
    {
        [UnityEngine.SerializeField] private float delay;
        [UnityEngine.SerializeField] private bool followTimeScale;
        private event Action<TDerived> onStart;
        private event Action<TDerived> onEndDelay;
        private event Action<TDerived> onUpdate;
        private event Action<TDerived> onComplete;
        private event Action<TDerived> onKill;
        private event Action<TDerived> onResume;
        private event Action<TDerived> onPause;
        protected readonly TDerived derived;
        protected TweenStateMachine stateMachine;

        public abstract TValue Value { get; }
        public abstract float DeltaTime { get; }
        public abstract TValue ValueAt(float time);

        protected abstract void OnEnterStart();
        protected abstract void OnUpdateWorking(float deltaTime);
        protected abstract void OnEnterComplete();
        protected abstract void OnEnterForceComplete();

        public float Delay { get => delay; set => delay = Mathf.Max(value, 0f); }
        public bool FollowTimeScale { get => followTimeScale; set => followTimeScale = value; }
        public TweenState State => stateMachine.StateType;

        protected Movement()
        {
            derived = (TDerived)this;
            stateMachine = new TweenStateMachine();
            InitStates();
        }

        public TDerived OnStart(Action<TDerived> callback) { onStart += callback; return derived; }
        public TDerived RemoveOnStart(Action<TDerived> callback) { if (callback != null) onStart -= callback; return derived; }
        public virtual TDerived RemoveAllOnStart() { onStart = null; return derived; }
        protected void NotifyOnStart(TDerived self) => onStart?.Invoke(self);

        public TDerived OnUpdate(Action<TDerived> callback) { onUpdate += callback; return derived; }
        public TDerived RemoveOnUpdate(Action<TDerived> callback) { if (callback != null) onUpdate -= callback; return derived; }
        public virtual TDerived RemoveAllOnUpdate() { onUpdate = null; return derived; }
        protected void NotifyOnUpdate(TDerived self) => onUpdate?.Invoke(self);

        public TDerived OnComplete(Action<TDerived> callback) { onComplete += callback; return derived; }
        public TDerived RemoveOnComplete(Action<TDerived> callback) { if (callback != null) onComplete -= callback; return derived; }
        public virtual TDerived RemoveAllOnComplete() { onComplete = null; return derived; }
        protected void NotifyOnComplete(TDerived self) => onComplete?.Invoke(self);

        public TDerived OnKill(Action<TDerived> callback) { onKill += callback; return derived; }
        public TDerived RemoveOnKill(Action<TDerived> callback) { if (callback != null) onKill -= callback; return derived; }
        public virtual TDerived RemoveAllOnKill() { onKill = null; return derived; }
        protected void NotifyOnKill(TDerived self) => onKill?.Invoke(self);

        public TDerived OnResume(Action<TDerived> callback) { onResume += callback; return derived; }
        public TDerived RemoveOnResume(Action<TDerived> callback) { if (callback != null) onResume -= callback; return derived; }
        public virtual TDerived RemoveAllOnResume() { onResume = null; return derived; }
        protected void NotifyOnResume(TDerived self) => onResume?.Invoke(self);

        public TDerived OnPause(Action<TDerived> callback) { onPause += callback; return derived; }
        public TDerived RemoveOnPause(Action<TDerived> callback) { if (callback != null) onPause -= callback; return derived; }
        public virtual TDerived RemoveAllOnPause() { onPause = null; return derived; }
        protected void NotifyOnPause(TDerived self) => onPause?.Invoke(self);

        public TDerived OnEndDelay(Action<TDerived> callback) { onEndDelay += callback; return derived; }
        public TDerived RemoveOnEndDelay(Action<TDerived> callback) { if (callback != null) onEndDelay -= callback; return derived; }
        public virtual TDerived RemoveAllOnEndDelay() { onEndDelay = null; return derived; }
        protected void NotifyOnEndDelay(TDerived self) => onEndDelay?.Invoke(self);

        // RVA: 0x2B2F894 起
        public virtual void Update(float deltaTime) => stateMachine.Update(deltaTime);
        public virtual void Start() => stateMachine.Set(TweenState.Start);
        public virtual void Resume() => stateMachine.Set(TweenState.Resume);
        public virtual void Pause() => stateMachine.Set(TweenState.Paused);
        public virtual void Complete() => stateMachine.Set(TweenState.ForceComplete);
        public virtual void Kill() => stateMachine.Set(TweenState.Kill);

        // RVA: 0x2B2FA50
        protected virtual void InitStates()
        {
            stateMachine.Add(TweenState.Start, OnEnterStart, null, null);
            stateMachine.Add(TweenState.Working, null, OnUpdateWorking, null, 0x14);
            stateMachine.Add(TweenState.Resume, OnEnterResume, null, null, 0x20);
            stateMachine.Add(TweenState.Paused, OnEnterPause, null, null, 8);
            stateMachine.Add(TweenState.Kill, OnEnterKill, null, null, 0xfdff);
            stateMachine.Add(TweenState.Complete, OnEnterComplete, null, null, 0xfdff);
            stateMachine.Add(TweenState.ForceComplete, OnEnterForceComplete, null, null, 0xfd7f);
            stateMachine.Add(TweenState.Done, null, null, null);
        }

        protected virtual void OnEnterResume()
        {
            NotifyOnResume(derived);
            if (!stateMachine.Changed) stateMachine.Set(TweenState.Working);
        }
        protected virtual void OnEnterPause() => NotifyOnPause(derived);
        protected virtual void OnEnterKill()
        {
            NotifyOnKill(derived);
            if (!stateMachine.Changed) stateMachine.Set(TweenState.Done);
        }
    }

    public abstract class PeriodicMovement<TValue, TDerived> : Movement<TValue, TDerived>,
        IPeriodicMovement<TValue, TDerived> where TDerived : PeriodicMovement<TValue, TDerived>
    {
        [UnityEngine.SerializeField] private float duration;
        [UnityEngine.SerializeField] private float interval;
        [UnityEngine.SerializeField] private LoopMode loopMode;
        [UnityEngine.SerializeField] private int loopCount;
        protected IPeriodicMovementBehaviour<TValue, TDerived> behaviour;
        private event Action<TDerived> onLoopComplete;

        protected abstract IPeriodicMovementLoopBehaviour<TValue, TDerived> LoopBehaviour { get; }
        public abstract override TValue ValueAt(float time);
        protected abstract void CreateBehaviour();

        public float Duration
        {
            get => duration;
            set
            {
                if (value < 0f) throw new ArgumentOutOfRangeException("value", $"Duration should be over 0. but ({value})");
                duration = value;
            }
        }
        public float Interval
        {
            get => interval;
            set
            {
                if (value < 0f) throw new ArgumentOutOfRangeException("value", $"Grace should be over 0. but ({value})");
                interval = value;
            }
        }
        public virtual LoopMode LoopMode
        {
            get => loopMode;
            set
            {
                if (loopMode == value) return;
                loopMode = value;
                behaviour = null;
            }
        }
        public int LoopCount
        {
            get => loopCount;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("value", $"LoopCount should be over 0. but ({value})");
                loopCount = value;
            }
        }
        // RVA: 0x2525D44 / 0x2525DE4 / 0x2525E80
        public override TValue Value => behaviour.Value;
        public float TotalSpan => behaviour.ProgressSpan;
        public override float DeltaTime => behaviour.DeltaTime;
        protected IPeriodicMovementBehaviour<TValue, TDerived> Behaviour
        {
            get
            {
                if (behaviour == null) CreateBehaviour();
                return behaviour;
            }
        }

        public TDerived OnLoopComplete(Action<TDerived> callback) { if (callback != null) onLoopComplete += callback; return derived; }
        public TDerived RemoveOnLoopComplete(Action<TDerived> callback) { if (callback != null) onLoopComplete -= callback; return derived; }
        public virtual TDerived RemoveAllOnLoopComplete() { onLoopComplete = null; return derived; }
        // RVA: 0x252613C
        protected override void OnEnterStart()
        {
            var current = Behaviour;
            current.Init();
            current.UpdateDeltaTime(0f);
            TweenWorker.Add(this);
            NotifyOnStart(derived);
            NotifyOnUpdate(derived);
            if (!stateMachine.Changed) stateMachine.Set(TweenState.Working);
        }

        // RVA: 0x25262F8
        protected override void OnUpdateWorking(float deltaTime)
        {
            var current = Behaviour;
            float previous = current.DeltaTime;
            bool finished = current.UpdateDeltaTime(current.DeltaTime + deltaTime);
            if (Delay > 0f && previous < Delay && current.DeltaTime >= Delay)
                NotifyOnEndDelay(derived);
            if (!current.IsCached) NotifyOnUpdate(derived);
            if (!finished) return;
            if (loopMode != LoopMode.NoLoop)
            {
                var loop = LoopBehaviour;
                if (onLoopComplete != null)
                    for (int i = 0; i < loop.LastCompleteCount; i++) onLoopComplete(derived);
                if (loopCount != loop.LoopCount) return;
            }
            if (!stateMachine.Changed) stateMachine.Set(TweenState.Complete);
        }

        // RVA: 0x2526844
        protected override void OnEnterComplete()
        {
            if (loopMode == LoopMode.NoLoop || LoopCount > 0) NotifyOnComplete(derived);
            if (!stateMachine.Changed) stateMachine.Set(TweenState.Done);
        }

        // RVA: 0x25268D0
        protected override void OnEnterForceComplete()
        {
            var current = Behaviour;
            float previous = current.DeltaTime;
            bool looping = LoopMode != LoopMode.NoLoop;
            if (looping && LoopCount < 1)
            {
                if (Delay > 0f && previous < Delay) NotifyOnEndDelay(derived);
            }
            else
            {
                current.UpdateDeltaTime(looping ? LoopBehaviour.TotalSpan : TotalSpan);
                if (Delay > 0f && previous < Delay) NotifyOnEndDelay(derived);
                if (!current.IsCached) NotifyOnUpdate(derived);
                if (looping && onLoopComplete != null)
                {
                    var loop = LoopBehaviour;
                    for (int i = 0; i < loop.LastCompleteCount; i++) onLoopComplete(derived);
                }
            }
            if (!stateMachine.Changed) stateMachine.Set(TweenState.Complete);
        }

        public TDerived LoopWith(LoopMode loopMode, float interval)
        {
            Interval = interval;
            LoopMode = loopMode;
            return derived;
        }

        public TDerived LoopWith(LoopMode loopMode)
        {
            LoopMode = loopMode;
            return derived;
        }

        IPeriodicMovement IPeriodicMovement.LoopWith(LoopMode loopMode, float interval) => LoopWith(loopMode, interval);
        IPeriodicMovement IPeriodicMovement.LoopWith(LoopMode loopMode) => LoopWith(loopMode);
    }

    public abstract class PeriodicMovementBehaviour<TValue, TPeriodicMovement>
        : IPeriodicMovementBehaviour<TValue, TPeriodicMovement>
        where TPeriodicMovement : IPeriodicMovement<TValue, TPeriodicMovement>
    {
        protected TPeriodicMovement periodicMovement;
        public float DeltaTime { get; protected set; }
        protected float progressTime;
        protected TValue value;
        public bool IsCached { get; protected set; }

        protected abstract TValue InitValue { get; }
        public abstract float Progress(float progress);

        public virtual float ProgressSpan => periodicMovement.Duration + periodicMovement.Delay;
        public virtual TValue Value
        {
            get
            {
                if (!IsCached)
                {
                    value = periodicMovement.ValueAt(progressTime);
                    IsCached = true;
                }
                return value;
            }
        }

        public PeriodicMovementBehaviour(TPeriodicMovement periodicMovement)
        {
            this.periodicMovement = periodicMovement;
        }

        public virtual void Init()
        {
            progressTime = 0f;
            DeltaTime = 0f;
            value = InitValue;
            IsCached = true;
        }

        public virtual bool UpdateDeltaTime(float deltaTime)
        {
            float elapsed = Mathf.Max(deltaTime, 0f);
            bool finished = elapsed > ProgressSpan;
            if (finished) elapsed = ProgressSpan;
            if (elapsed != DeltaTime)
            {
                DeltaTime = elapsed;
                float time = GetProgressTime();
                if (time != progressTime)
                {
                    progressTime = time;
                    IsCached = false;
                }
            }
            return finished;
        }

        protected virtual float GetProgressTime()
        {
            if (DeltaTime <= periodicMovement.Delay) return 0f;
            return DeltaTime < ProgressSpan ? DeltaTime - periodicMovement.Delay : periodicMovement.Duration;
        }
    }

    public abstract class PeriodicMovementLoopBehaviour<TValue, TPeriodicMovement>
        : PeriodicMovementBehaviour<TValue, TPeriodicMovement>,
          IPeriodicMovementLoopBehaviour<TValue, TPeriodicMovement>
        where TPeriodicMovement : IPeriodicMovement<TValue, TPeriodicMovement>
    {
        public override float ProgressSpan => periodicMovement.Duration + periodicMovement.Interval;
        public virtual float FirstProgressSpan => periodicMovement.Duration + periodicMovement.Delay;
        public virtual float TotalSpan => FirstProgressSpan + ProgressSpan * (periodicMovement.LoopCount - 1);
        public int LoopCount { get; protected set; }
        public int LastCompleteCount { get; protected set; }

        public PeriodicMovementLoopBehaviour(TPeriodicMovement periodicMovement) : base(periodicMovement) { }

        public override void Init()
        {
            base.Init();
            LoopCount = 0;
            LastCompleteCount = 0;
        }

        // RVA: 0x251FE20
        public override bool UpdateDeltaTime(float deltaTime)
        {
            int previous = LoopCount;
            float elapsed = Mathf.Max(deltaTime, 0f);
            if (DeltaTime != elapsed)
            {
                DeltaTime = elapsed;
                if (DeltaTime < FirstProgressSpan) LoopCount = 0;
                else CalculateLoopCount();
                float time = GetProgressTime();
                if (progressTime != time)
                {
                    progressTime = time;
                    IsCached = false;
                }
            }
            if (LoopCount <= previous) return false;
            LastCompleteCount = LoopCount - previous;
            return true;
        }

        // RVA: 0x2520078
        protected override float GetProgressTime()
        {
            if (LoopCount == 0)
                return DeltaTime <= periodicMovement.Delay ? 0f : DeltaTime - periodicMovement.Delay;
            float time = (DeltaTime - FirstProgressSpan) % ProgressSpan;
            return GetLoopedProgressTime(Mathf.Approximately(time, ProgressSpan) ? 0f : time);
        }

        // RVA: 0x25202C8
        protected virtual float GetLoopedProgressTime(float progressDelta)
            => progressDelta > periodicMovement.Interval
                ? progressDelta - periodicMovement.Interval : periodicMovement.Duration;

        // RVA: 0x2520470
        protected void CalculateLoopCount()
        {
            if (periodicMovement.LoopCount > 0 && DeltaTime >= TotalSpan)
            {
                DeltaTime = TotalSpan;
                LoopCount = periodicMovement.LoopCount;
            }
            else LoopCount = Mathf.FloorToInt((DeltaTime - FirstProgressSpan) / ProgressSpan) + 1;
        }
    }

    public class TweenBehaviour<T> : PeriodicMovementBehaviour<T, TweenBase<T>>
    {
        protected override T InitValue => periodicMovement.Begin;

        public TweenBehaviour(TweenBase<T> tween) : base(tween) { }

        public override float Progress(float progress)
        {
            if (periodicMovement.MotionType == MotionType.Custom && periodicMovement.CustomMotion != null)
                return periodicMovement.CustomMotion.Evaluate(progress);
            return Easing.EasingCreator.GetPresetNormalized(periodicMovement.MotionType, periodicMovement.EasingType)(progress);
        }
    }

    public class TweenLoopBehaviour<T> : PeriodicMovementLoopBehaviour<T, TweenBase<T>>
    {
        protected override T InitValue => periodicMovement.Begin;

        public TweenLoopBehaviour(TweenBase<T> tween) : base(tween) { }

        public override float Progress(float progress)
        {
            if (periodicMovement.MotionType == MotionType.Custom && periodicMovement.CustomMotion != null)
                return periodicMovement.CustomMotion.Evaluate(progress);
            return Easing.EasingCreator.GetPresetNormalized(periodicMovement.MotionType, periodicMovement.EasingType)(progress);
        }
    }

    public class TweenYoyoBehaviour<T> : TweenLoopBehaviour<T>
    {
        public TweenYoyoBehaviour(TweenBase<T> periodicMovement) : base(periodicMovement) { }

        protected override float GetLoopedProgressTime(float progressDelta)
        {
            float time = progressDelta > periodicMovement.Interval ? progressDelta - periodicMovement.Interval : 0f;
            return (LoopCount & 1) == 0 ? time : periodicMovement.Duration - time;
        }
    }

    public class TweenPingPongBehaviour<T> : TweenYoyoBehaviour<T>
    {
        protected AnimationCurve mirroredMotion;

        // RVA: 0x21102AC
        public TweenPingPongBehaviour(TweenBase<T> periodicMovement) : base(periodicMovement)
        {
            if (periodicMovement.MotionType == MotionType.Custom && periodicMovement.CustomMotion != null)
                mirroredMotion = MirrorAnimationCurve(periodicMovement.CustomMotion);
        }

        // RVA: 0x2110360
        public override float Progress(float progress)
        {
            bool reverse = LoopCount % 2 == 1;
            if (periodicMovement.MotionType == MotionType.Custom && periodicMovement.CustomMotion != null)
                return (reverse ? mirroredMotion : periodicMovement.CustomMotion).Evaluate(progress);
            var easing = periodicMovement.EasingType;
            if (reverse)
            {
                if (easing == EasingType.EaseIn) easing = EasingType.EaseOut;
                else if (easing == EasingType.EaseOut) easing = EasingType.EaseIn;
            }
            return Easing.EasingCreator.GetPresetNormalized(periodicMovement.MotionType, easing)(progress);
        }

        // RVA: 0x211052C
        protected AnimationCurve MirrorAnimationCurve(AnimationCurve animationCurve)
        {
            var keys = animationCurve.keys;
            for (int i = 1; i < keys.Length - 1; i++)
            {
                keys[i].value = 1f - keys[i].value;
                keys[i].time = 1f - keys[i].time;
            }
            return new AnimationCurve(keys);
        }
    }

    [System.Serializable] public abstract class TweenBase<T> : PeriodicMovement<T, TweenBase<T>>, ITween<T>
    {
        private class ActionTweenBaseTCounter
        {
            public Action<TweenBase<T>> Element { get; private set; }
            public int Count { get; set; }

            // RVA: 0x252E36C
            public ActionTweenBaseTCounter(Action<TweenBase<T>> element, int count)
            {
                Element = element;
                Count = count;
            }
        }

        [SerializeField, HideInInspector] private MotionType motionType;
        [SerializeField, HideInInspector] private EasingType easingType = EasingType.EaseInOut;
        [SerializeField, HideInInspector] private AnimationCurve customMotion =
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
        private Func<float, float> easingFunc;
        [SerializeField, HideInInspector] private T begin;
        [SerializeField, HideInInspector] private T final;
        private event Action<ITween<T>> onRewind;

        private readonly Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> onStartCallbacks =
            new Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter>();
        private readonly Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> onUpdateCallbacks =
            new Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter>();
        private readonly Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> onCompleteCallbacks =
            new Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter>();
        private readonly Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> onKillCallbacks =
            new Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter>();
        private readonly Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> onResumeCallbacks =
            new Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter>();
        private readonly Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> onPauseCallbacks =
            new Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter>();
        private readonly Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> onEndDelayCallbacks =
            new Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter>();
        private readonly Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> onLoopCompleteCallbacks =
            new Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter>();

        // The same adapter must be removed once per registration, even for duplicate delegates.
        private static Action<TweenBase<T>> Register(
            Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> callbacks, Action<ITween<T>> callback)
        {
            if (!callbacks.TryGetValue(callback, out var entry))
            {
                entry = new ActionTweenBaseTCounter(tween => callback(tween), 0);
                callbacks.Add(callback, entry);
            }
            entry.Count++;
            return entry.Element;
        }

        private static Action<TweenBase<T>> Unregister(
            Dictionary<Action<ITween<T>>, ActionTweenBaseTCounter> callbacks, Action<ITween<T>> callback)
        {
            if (!callbacks.TryGetValue(callback, out var entry)) return null;
            if (--entry.Count == 0) callbacks.Remove(callback);
            return entry.Element;
        }

        // RVA: 0x25329FC
        public ITween<T> OnStart(Action<ITween<T>> callback)
        {
            return base.OnStart(Register(onStartCallbacks, callback));
        }

        // RVA: 0x2532BC8
        public ITween<T> RemoveOnStart(Action<ITween<T>> callback)
        {
            var action = Unregister(onStartCallbacks, callback);
            return action == null ? derived : base.RemoveOnStart(action);
        }

        // RVA: 0x2532CE4
        public override TweenBase<T> RemoveAllOnStart()
        {
            onStartCallbacks.Clear();
            return base.RemoveAllOnStart();
        }

        ITween<T> IMovement<T, ITween<T>>.RemoveAllOnStart() => RemoveAllOnStart();

        // RVA: 0x2532D58
        public ITween<T> OnUpdate(Action<ITween<T>> callback)
        {
            return base.OnUpdate(Register(onUpdateCallbacks, callback));
        }

        // RVA: 0x2532F24
        public ITween<T> RemoveOnUpdate(Action<ITween<T>> callback)
        {
            var action = Unregister(onUpdateCallbacks, callback);
            return action == null ? derived : base.RemoveOnUpdate(action);
        }

        // RVA: 0x2533040
        public override TweenBase<T> RemoveAllOnUpdate()
        {
            onUpdateCallbacks.Clear();
            return base.RemoveAllOnUpdate();
        }

        ITween<T> IMovement<T, ITween<T>>.RemoveAllOnUpdate() => RemoveAllOnUpdate();

        // RVA: 0x25330B4
        public ITween<T> OnComplete(Action<ITween<T>> callback)
        {
            return base.OnComplete(Register(onCompleteCallbacks, callback));
        }

        // RVA: 0x2533280
        public ITween<T> RemoveOnComplete(Action<ITween<T>> callback)
        {
            var action = Unregister(onCompleteCallbacks, callback);
            return action == null ? derived : base.RemoveOnComplete(action);
        }

        // RVA: 0x253339C
        public override TweenBase<T> RemoveAllOnComplete()
        {
            onCompleteCallbacks.Clear();
            return base.RemoveAllOnComplete();
        }

        ITween<T> IMovement<T, ITween<T>>.RemoveAllOnComplete() => RemoveAllOnComplete();

        // RVA: 0x2533410
        public ITween<T> OnKill(Action<ITween<T>> callback)
        {
            return base.OnKill(Register(onKillCallbacks, callback));
        }

        // RVA: 0x25335DC
        public ITween<T> RemoveOnKill(Action<ITween<T>> callback)
        {
            var action = Unregister(onKillCallbacks, callback);
            return action == null ? derived : base.RemoveOnKill(action);
        }

        // RVA: 0x25336F8
        public override TweenBase<T> RemoveAllOnKill()
        {
            onKillCallbacks.Clear();
            return base.RemoveAllOnKill();
        }

        ITween<T> IMovement<T, ITween<T>>.RemoveAllOnKill() => RemoveAllOnKill();

        // RVA: 0x253376C
        public ITween<T> OnResume(Action<ITween<T>> callback)
        {
            return base.OnResume(Register(onResumeCallbacks, callback));
        }

        // RVA: 0x2533938
        public ITween<T> RemoveOnResume(Action<ITween<T>> callback)
        {
            var action = Unregister(onResumeCallbacks, callback);
            return action == null ? derived : base.RemoveOnResume(action);
        }

        // RVA: 0x2533A54
        public override TweenBase<T> RemoveAllOnResume()
        {
            onResumeCallbacks.Clear();
            return base.RemoveAllOnResume();
        }

        ITween<T> IMovement<T, ITween<T>>.RemoveAllOnResume() => RemoveAllOnResume();

        // RVA: 0x2533AC8
        public ITween<T> OnPause(Action<ITween<T>> callback)
        {
            return base.OnPause(Register(onPauseCallbacks, callback));
        }

        // RVA: 0x2533C94
        public ITween<T> RemoveOnPause(Action<ITween<T>> callback)
        {
            var action = Unregister(onPauseCallbacks, callback);
            return action == null ? derived : base.RemoveOnPause(action);
        }

        // RVA: 0x2533DB0
        public override TweenBase<T> RemoveAllOnPause()
        {
            onPauseCallbacks.Clear();
            return base.RemoveAllOnPause();
        }

        ITween<T> IMovement<T, ITween<T>>.RemoveAllOnPause() => RemoveAllOnPause();

        // RVA: 0x2533E24
        public ITween<T> OnEndDelay(Action<ITween<T>> callback)
        {
            return base.OnEndDelay(Register(onEndDelayCallbacks, callback));
        }

        // RVA: 0x2533FF0
        public ITween<T> RemoveOnEndDelay(Action<ITween<T>> callback)
        {
            var action = Unregister(onEndDelayCallbacks, callback);
            return action == null ? derived : base.RemoveOnEndDelay(action);
        }

        // RVA: 0x253410C
        public override TweenBase<T> RemoveAllOnEndDelay()
        {
            onEndDelayCallbacks.Clear();
            return base.RemoveAllOnEndDelay();
        }

        ITween<T> IMovement<T, ITween<T>>.RemoveAllOnEndDelay() => RemoveAllOnEndDelay();

        // RVA: 0x2534180
        public ITween<T> OnLoopComplete(Action<ITween<T>> callback)
        {
            return base.OnLoopComplete(Register(onLoopCompleteCallbacks, callback));
        }

        // RVA: 0x253434C
        public ITween<T> RemoveOnLoopComplete(Action<ITween<T>> callback)
        {
            var action = Unregister(onLoopCompleteCallbacks, callback);
            return action == null ? derived : base.RemoveOnLoopComplete(action);
        }

        // RVA: 0x2534468
        public override TweenBase<T> RemoveAllOnLoopComplete()
        {
            onLoopCompleteCallbacks.Clear();
            return base.RemoveAllOnLoopComplete();
        }

        ITween<T> IPeriodicMovement<T, ITween<T>>.RemoveAllOnLoopComplete() => RemoveAllOnLoopComplete();

        // RVA: 0x2531A44
        protected TweenBase() { }

        // RVA: 0x2531D9C
        protected TweenBase(Action<ITween<T>> onUpdate) : this() { OnUpdate(onUpdate); }

        // RVA: 0x2531DFC
        protected TweenBase(ITween<T> other) : this()
        {
            MotionType = other.MotionType;
            EasingType = other.EasingType;
            FollowTimeScale = other.FollowTimeScale;
            Begin = other.Begin;
            Final = other.Final;
            Duration = other.Duration;
            Delay = other.Delay;
            Interval = other.Interval;
            LoopMode = other.LoopMode;
        }

        // RVA: 0x2532310
        protected TweenBase(ITween<T> other, Action<ITween<T>> onUpdate) : this(other) { OnUpdate(onUpdate); }

        public virtual MotionType MotionType
        {
            get => motionType;
            set
            {
                if (motionType == value) return;
                motionType = value;
                if (value == MotionType.Custom && customMotion != null && LoopMode == LoopMode.PingPong)
                    behaviour = null;
            }
        }
        public virtual EasingType EasingType { get => easingType; set => easingType = value; }
        public virtual AnimationCurve CustomMotion
        {
            get => customMotion;
            set
            {
                if (customMotion == value) return;
                customMotion = value;
                if (value != null && motionType == MotionType.Custom && LoopMode == LoopMode.PingPong)
                    behaviour = null;
            }
        }
        public virtual T Begin { get => begin; set => begin = value; }
        public virtual T Final { get => final; set => final = value; }
        public abstract T Change { get; set; }

        protected override IPeriodicMovementLoopBehaviour<T, TweenBase<T>> LoopBehaviour => behaviour as TweenLoopBehaviour<T>;

        protected override void CreateBehaviour()
        {
            switch (LoopMode)
            {
                case LoopMode.Restart: behaviour = new TweenLoopBehaviour<T>(this); break;
                case LoopMode.PingPong: behaviour = new TweenPingPongBehaviour<T>(this); break;
                case LoopMode.Yoyo: behaviour = new TweenYoyoBehaviour<T>(this); break;
                default: behaviour = new TweenBehaviour<T>(this); break;
            }
            behaviour.Init();
        }

        // RVA: 0x25344DC
        protected float Progress(float time)
        {
            float t = time / Duration;
            if (MotionType == MotionType.Custom && easingFunc != null) return easingFunc(t);
            return behaviour.Progress(t);
        }

        public virtual ITween<T> OnRewind(Action<ITween<T>> callback) { if (callback != null) onRewind += callback; return this; }
        public virtual ITween<T> RemoveOnRewind(Action<ITween<T>> callback) { if (callback != null) onRewind -= callback; return this; }
        public virtual ITween<T> RemoveAllOnRewind() { onRewind = null; return this; }

        public virtual void Rewind(float force = 0f)
        {
            Behaviour.UpdateDeltaTime(force);
            onRewind?.Invoke(this);
            NotifyOnUpdate(this);
        }

        public virtual ITween<T> EasingWith(MotionType motionType, EasingType easingType)
        {
            MotionType = motionType;
            EasingType = easingType;
            return this;
        }

        public virtual ITween<T> EasingWith(MotionType motionType)
        {
            MotionType = motionType;
            return this;
        }

        public virtual ITween<T> EasingWith(EasingType easingType)
        {
            EasingType = easingType;
            return this;
        }

        public virtual ITween<T> EasingWith(Func<float, float> easingFunc)
        {
            MotionType = MotionType.Custom;
            EasingType = EasingType.Custom;
            this.easingFunc = easingFunc;
            return this;
        }

        public ITween<T> FromTo(T begin, T final, float duration)
        {
            Begin = begin;
            Final = final;
            Duration = duration;
            return this;
        }

        // RVA: 0x25325A0
        public ITween<T> To(T final, float duration)
        {
            Final = final;
            Duration = duration;
            return this;
        }

        // RVA: 0x2532604
        public virtual ITween<T> Toward(T begin, T change, float duration)
        {
            Begin = begin;
            Change = change;
            Duration = duration;
            return this;
        }

        // RVA: 0x2532684
        public virtual ITween<T> Toward(T change, float duration)
        {
            Change = change;
            Duration = duration;
            return this;
        }

        // RVA: 0x25327FC
        public ITween<T> PingPong()
        {
            var previous = Begin;
            Begin = Final;
            Final = previous;
            return this;
        }

        // RVA: 0x2532880
        public ITween<T> Yoyo()
        {
            if (MotionType == MotionType.Custom)
                customMotion = TweenUtils.MirrorAnimationCurve(customMotion);
            else
            {
                PingPong();
                if (EasingType == EasingType.EaseIn) EasingType = EasingType.EaseOut;
                else if (EasingType == EasingType.EaseOut) EasingType = EasingType.EaseIn;
            }
            return this;
        }

        ITween<T> IPeriodicMovement<T, ITween<T>>.LoopWith(LoopMode mode, float interval) => LoopWith(mode, interval);
        ITween<T> IPeriodicMovement<T, ITween<T>>.LoopWith(LoopMode mode) => LoopWith(mode);
        IPeriodicMovement IPeriodicMovement.LoopWith(LoopMode mode, float interval) => LoopWith(mode, interval);
        IPeriodicMovement IPeriodicMovement.LoopWith(LoopMode mode) => LoopWith(mode);
        ITween ITween.EasingWith(MotionType motionType, EasingType easingType) => EasingWith(motionType, easingType);
        ITween ITween.EasingWith(MotionType motionType) => EasingWith(motionType);
        ITween ITween.EasingWith(EasingType easingType) => EasingWith(easingType);

    }
}
