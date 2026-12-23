using System;
using UnityEngine;

namespace Jigbox.Tween
{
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
        TValue Value { get; set; }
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

    public interface ITween<T> : ITween, IPeriodicMovement<T, TweenBase<T>>
    {
        ITween<T> OnRewind(Action<ITween<T>> callback);
        ITween<T> RemoveOnRewind(Action<ITween<T>> callback);
        ITween<T> RemoveAllOnRewind();
        new T Begin { get; set; }
        new T Final { get; set; }
        T Change { get; set; }
        ITween<T> EasingWith(MotionType motionType, EasingType easingType);
        ITween<T> EasingWith(MotionType motionType);
        ITween<T> EasingWith(EasingType easingType);
        ITween<T> EasingWith(Func<float, float> easingFunc);
        ITween<T> FromTo(T begin, T final, float duration);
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
        private float delay;
        private bool followTimeScale;
        private Action<TDerived> onStart;
        private Action<TDerived> onEndDelay;
        private Action<TDerived> onUpdate;
        private Action<TDerived> onComplete;
        private Action<TDerived> onKill;
        private Action<TDerived> onResume;
        private Action<TDerived> onPause;
        protected readonly TDerived derived;
        protected TweenStateMachine stateMachine;

        public abstract TValue Value { get; set; }
        public abstract float DeltaTime { get; }
        public abstract TValue ValueAt(float time);

        protected abstract void OnEnterStart();
        protected abstract void OnUpdateWorking(float deltaTime);
        protected abstract void OnEnterComplete();
        protected abstract void OnEnterForceComplete();

        public float Delay { get => delay; set => delay = value; }
        public bool FollowTimeScale { get => followTimeScale; set => followTimeScale = value; }
        public TweenState State => stateMachine.StateType;

        protected Movement()
        {
            derived = (TDerived)this;
            followTimeScale = true;
            stateMachine = new TweenStateMachine();
            InitStates();
        }

        public TDerived OnStart(Action<TDerived> callback) { onStart = callback; return derived; }
        public TDerived RemoveOnStart(Action<TDerived> callback) { if (callback != null) onStart -= callback; return derived; }
        public virtual TDerived RemoveAllOnStart() { onStart = null; return derived; }
        protected void NotifyOnStart(TDerived self) => onStart?.Invoke(self);

        public TDerived OnUpdate(Action<TDerived> callback) { onUpdate = callback; return derived; }
        public TDerived RemoveOnUpdate(Action<TDerived> callback) { if (callback != null) onUpdate -= callback; return derived; }
        public virtual TDerived RemoveAllOnUpdate() { onUpdate = null; return derived; }
        protected void NotifyOnUpdate(TDerived self) => onUpdate?.Invoke(self);

        public TDerived OnComplete(Action<TDerived> callback) { onComplete = callback; return derived; }
        public TDerived RemoveOnComplete(Action<TDerived> callback) { if (callback != null) onComplete -= callback; return derived; }
        public virtual TDerived RemoveAllOnComplete() { onComplete = null; return derived; }
        protected void NotifyOnComplete(TDerived self) => onComplete?.Invoke(self);

        public TDerived OnKill(Action<TDerived> callback) { onKill = callback; return derived; }
        public TDerived RemoveOnKill(Action<TDerived> callback) { if (callback != null) onKill -= callback; return derived; }
        public virtual TDerived RemoveAllOnKill() { onKill = null; return derived; }
        protected void NotifyOnKill(TDerived self) => onKill?.Invoke(self);

        public TDerived OnResume(Action<TDerived> callback) { onResume = callback; return derived; }
        public TDerived RemoveOnResume(Action<TDerived> callback) { if (callback != null) onResume -= callback; return derived; }
        public virtual TDerived RemoveAllOnResume() { onResume = null; return derived; }
        protected void NotifyOnResume(TDerived self) => onResume?.Invoke(self);

        public TDerived OnPause(Action<TDerived> callback) { onPause = callback; return derived; }
        public TDerived RemoveOnPause(Action<TDerived> callback) { if (callback != null) onPause -= callback; return derived; }
        public virtual TDerived RemoveAllOnPause() { onPause = null; return derived; }
        protected void NotifyOnPause(TDerived self) => onPause?.Invoke(self);

        public TDerived OnEndDelay(Action<TDerived> callback) { onEndDelay = callback; return derived; }
        public TDerived RemoveOnEndDelay(Action<TDerived> callback) { if (callback != null) onEndDelay -= callback; return derived; }
        public virtual TDerived RemoveAllOnEndDelay() { onEndDelay = null; return derived; }
        protected void NotifyOnEndDelay(TDerived self) => onEndDelay?.Invoke(self);

        public virtual void Update(float deltaTime)
        {
            if (State != TweenState.Working) return;
            if (delay > 0f)
            {
                delay -= deltaTime;
                if (delay > 0f) return;
                delay = 0f;
                NotifyOnEndDelay(derived);
            }
            OnUpdateWorking(deltaTime);
            NotifyOnUpdate(derived);
        }

        public virtual void Start()
        {
            if (State == TweenState.Working) return;
            stateMachine.Set(TweenState.Start);
            OnEnterStart();
            NotifyOnStart(derived);
            stateMachine.Set(TweenState.Working);
        }

        public virtual void Resume()
        {
            if (State != TweenState.Paused) return;
            if (stateMachine.Set(TweenState.Resume)) OnEnterResume();
            stateMachine.Set(TweenState.Working);
            NotifyOnResume(derived);
        }

        public virtual void Pause()
        {
            if (State != TweenState.Working) return;
            if (stateMachine.Set(TweenState.Paused)) OnEnterPause();
            NotifyOnPause(derived);
        }

        public virtual void Complete()
        {
            if (stateMachine.Set(TweenState.Complete)) OnEnterComplete();
            NotifyOnComplete(derived);
            stateMachine.Set(TweenState.Done);
        }

        public virtual void Kill()
        {
            if (stateMachine.Set(TweenState.Kill)) OnEnterKill();
            NotifyOnKill(derived);
            stateMachine.Set(TweenState.Done);
        }

        protected virtual void InitStates()
        {
            stateMachine.Add(TweenState.Start, null, null, null);
            stateMachine.Add(TweenState.Working, null, null, null);
            stateMachine.Add(TweenState.Resume, null, null, null);
            stateMachine.Add(TweenState.Paused, null, null, null);
            stateMachine.Add(TweenState.Complete, null, null, null);
            stateMachine.Add(TweenState.ForceComplete, null, null, null);
            stateMachine.Add(TweenState.Kill, null, null, null);
            stateMachine.Add(TweenState.Done, null, null, null);
        }

        protected virtual void OnEnterResume() { }
        protected virtual void OnEnterPause() { }
        protected virtual void OnEnterKill() { }
    }

    public abstract class PeriodicMovement<TValue, TDerived> : Movement<TValue, TDerived>,
        IPeriodicMovement<TValue, TDerived> where TDerived : PeriodicMovement<TValue, TDerived>
    {
        private float duration;
        private float interval;
        private LoopMode loopMode;
        private int loopCount;
        protected IPeriodicMovementBehaviour<TValue, TDerived> behaviour;
        private Action<TDerived> onLoopComplete;

        protected abstract IPeriodicMovementLoopBehaviour<TValue, TDerived> LoopBehaviour { get; }
        public abstract override TValue ValueAt(float time);
        protected abstract void CreateBehaviour();

        public float Duration { get => duration; set => duration = value; }
        public float Interval { get => interval; set => interval = value; }
        public virtual LoopMode LoopMode { get => loopMode; set => loopMode = value; }
        public int LoopCount { get => loopCount; set => loopCount = value; }
        private TValue simulatedValue;
        private bool hasSimulatedValue;

        public override TValue Value
        {
            get => hasSimulatedValue
                ? simulatedValue
                : (behaviour != null ? behaviour.Value : ValueAt(0f));
            set
            {
                simulatedValue = value;
                hasSimulatedValue = true;
            }
        }
        public float TotalSpan => duration + interval * Mathf.Max(0, loopCount - 1);
        public override float DeltaTime => behaviour != null ? behaviour.DeltaTime : 0f;
        protected IPeriodicMovementBehaviour<TValue, TDerived> Behaviour => behaviour;

        public TDerived OnLoopComplete(Action<TDerived> callback) { if (callback != null) onLoopComplete += callback; return derived; }
        public TDerived RemoveOnLoopComplete(Action<TDerived> callback) { if (callback != null) onLoopComplete -= callback; return derived; }
        public virtual TDerived RemoveAllOnLoopComplete() { onLoopComplete = null; return derived; }
        protected void NotifyOnLoopComplete() => onLoopComplete?.Invoke(derived);

        protected override void OnEnterStart()
        {
            hasSimulatedValue = false;
            if (behaviour == null) CreateBehaviour();
            behaviour?.Init();
        }

        protected override void OnUpdateWorking(float deltaTime)
        {
            if (behaviour == null) return;
            bool looped = behaviour.UpdateDeltaTime(deltaTime);
            if (looped) NotifyOnLoopComplete();
        }

        protected override void OnEnterComplete() { }
        protected override void OnEnterForceComplete() { }

        public TDerived LoopWith(LoopMode loopMode, float interval)
        {
            this.loopMode = loopMode;
            this.interval = interval;
            if (loopMode != LoopMode.NoLoop && loopCount < 1) loopCount = 1;
            return derived;
        }

        public TDerived LoopWith(LoopMode loopMode) => LoopWith(loopMode, interval);

        IPeriodicMovement IPeriodicMovement.LoopWith(LoopMode loopMode, float interval) => LoopWith(loopMode, interval);
        IPeriodicMovement IPeriodicMovement.LoopWith(LoopMode loopMode) => LoopWith(loopMode);
    }

    public abstract class PeriodicMovementBehaviour<TValue, TPeriodicMovement>
        : IPeriodicMovementBehaviour<TValue, TPeriodicMovement>
        where TPeriodicMovement : IPeriodicMovement<TValue, TPeriodicMovement>
    {
        protected TPeriodicMovement periodicMovement;
        protected float progressTime;
        protected TValue value;

        protected abstract TValue InitValue { get; }
        public abstract float Progress(float progress);

        public virtual float ProgressSpan => 1f;
        public float DeltaTime { get; protected set; }
        public virtual TValue Value => value;
        public bool IsCached { get; protected set; }

        protected PeriodicMovementBehaviour(TPeriodicMovement periodicMovement)
        {
            this.periodicMovement = periodicMovement;
        }

        public virtual void Init()
        {
            progressTime = 0f;
            DeltaTime = 0f;
            value = InitValue;
            IsCached = false;
        }

        public virtual bool UpdateDeltaTime(float deltaTime)
        {
            progressTime += deltaTime;
            float span = ProgressSpan;
            if (span <= 0f) return true;
            float progress = progressTime / span;
            if (progress >= 1f)
            {
                IsCached = true;
                DeltaTime = progressTime - span;
                progressTime = span;
                Progress(1f);
                return true;
            }
            Progress(progress);
            return false;
        }

        protected virtual float GetProgressTime() => progressTime;
    }

    public abstract class PeriodicMovementLoopBehaviour<TValue, TPeriodicMovement>
        : PeriodicMovementBehaviour<TValue, TPeriodicMovement>,
          IPeriodicMovementLoopBehaviour<TValue, TPeriodicMovement>
        where TPeriodicMovement : IPeriodicMovement<TValue, TPeriodicMovement>
    {
        public override float ProgressSpan => periodicMovement is IPeriodicMovement pm ? pm.Duration : 1f;
        public virtual float FirstProgressSpan => ProgressSpan;
        public virtual float TotalSpan => periodicMovement is IPeriodicMovement pm ? pm.TotalSpan : ProgressSpan;
        public int LoopCount { get; protected set; }
        public int LastCompleteCount { get; protected set; }

        protected PeriodicMovementLoopBehaviour(TPeriodicMovement periodicMovement) : base(periodicMovement) { }

        public override void Init()
        {
            base.Init();
            LoopCount = 0;
            LastCompleteCount = 0;
        }

        public override bool UpdateDeltaTime(float deltaTime)
        {
            progressTime += deltaTime;
            float span = ProgressSpan;
            if (span <= 0f) return true;

            int loops = Mathf.FloorToInt(progressTime / span);
            LoopCount = loops;

            float progress = GetLoopedProgressTime(progressTime / span);
            Progress(progress);

            if (LastCompleteCount < loops)
            {
                LastCompleteCount = loops;
                DeltaTime = progressTime - loops * span;
                return true;
            }
            return false;
        }

        protected override float GetProgressTime() => progressTime;

        protected virtual float GetLoopedProgressTime(float progressDelta)
            => progressDelta - Mathf.Floor(progressDelta);

        protected void CalculateLoopCount()
        {
            float span = ProgressSpan;
            LoopCount = span > 0f ? Mathf.FloorToInt(progressTime / span) : 0;
        }
    }

    public class TweenBehaviour<T> : PeriodicMovementBehaviour<T, TweenBase<T>>
    {
        protected override T InitValue => periodicMovement.ValueAt(0f);

        public TweenBehaviour(TweenBase<T> tween) : base(tween) { }

        public override float Progress(float progress)
        {
            value = periodicMovement.ValueAt(progress);
            return progress;
        }
    }

    public class TweenLoopBehaviour<T> : PeriodicMovementLoopBehaviour<T, TweenBase<T>>
    {
        protected override T InitValue => periodicMovement.ValueAt(0f);

        public TweenLoopBehaviour(TweenBase<T> tween) : base(tween) { }

        public override float Progress(float progress)
        {
            value = periodicMovement.ValueAt(progress);
            return progress;
        }
    }

    public class TweenYoyoBehaviour<T> : TweenLoopBehaviour<T>
    {
        public TweenYoyoBehaviour(TweenBase<T> periodicMovement) : base(periodicMovement) { }

        protected override float GetLoopedProgressTime(float progressDelta)
        {
            float loop = Mathf.Floor(progressDelta);
            if ((int)loop % 2 == 0) return progressDelta - loop;
            return 1f - (progressDelta - loop);
        }
    }

    public class TweenPingPongBehaviour<T> : TweenYoyoBehaviour<T>
    {
        public TweenPingPongBehaviour(TweenBase<T> periodicMovement) : base(periodicMovement) { }

        public override float Progress(float progress)
        {
            value = periodicMovement.ValueAt(progress);
            return progress;
        }
    }

    public abstract class TweenBase<T> : PeriodicMovement<T, TweenBase<T>>, ITween<T>
    {
        private MotionType motionType;
        private EasingType easingType;
        private AnimationCurve customMotion;
        private Func<float, float> easingFunc;
        private T begin;
        private T final;
        private Action<ITween<T>> onRewind;

        public virtual MotionType MotionType { get => motionType; set => motionType = value; }
        public virtual EasingType EasingType { get => easingType; set => easingType = value; }
        public virtual AnimationCurve CustomMotion { get => customMotion; set => customMotion = value; }
        public virtual T Begin { get => begin; set => begin = value; }
        public virtual T Final { get => final; set => final = value; }
        public abstract T Change { get; set; }

        protected override IPeriodicMovementLoopBehaviour<T, TweenBase<T>> LoopBehaviour
        {
            get
            {
                switch (LoopMode)
                {
                    case LoopMode.PingPong: return new TweenPingPongBehaviour<T>(this);
                    case LoopMode.Yoyo: return new TweenYoyoBehaviour<T>(this);
                    default: return new TweenLoopBehaviour<T>(this);
                }
            }
        }

        protected override void CreateBehaviour()
        {
            if (LoopMode == LoopMode.NoLoop) behaviour = new TweenBehaviour<T>(this);
            else behaviour = LoopBehaviour;
        }

        protected override void OnEnterComplete()
        {
            if (behaviour != null) Value = ValueAt(1f);
        }

        protected override void OnEnterForceComplete()
        {
            if (behaviour != null) Value = ValueAt(1f);
        }

        protected float Evaluate(float time)
        {
            float t = Duration > 0f ? Mathf.Clamp01(time / Duration) : 1f;
            if (easingFunc != null) return easingFunc(t);

            switch (easingType)
            {
                case EasingType.EaseIn: return t * t;
                case EasingType.EaseOut: return 1f - (1f - t) * (1f - t);
                case EasingType.EaseInOut:
                    return t < 0.5f ? 2f * t * t : 1f - 2f * (1f - t) * (1f - t);
                default: return t;
            }
        }

        public ITween<T> OnRewind(Action<ITween<T>> callback) { if (callback != null) onRewind += callback; return this; }
        public ITween<T> RemoveOnRewind(Action<ITween<T>> callback) { if (callback != null) onRewind -= callback; return this; }
        public ITween<T> RemoveAllOnRewind() { onRewind = null; return this; }

        public void Rewind(float force = 0f)
        {
            stateMachine.Set(TweenState.Idle);
            onRewind?.Invoke(this);
        }

        public virtual ITween<T> EasingWith(MotionType motionType, EasingType easingType)
        {
            this.motionType = motionType;
            this.easingType = easingType;
            return this;
        }

        public virtual ITween<T> EasingWith(MotionType motionType)
        {
            this.motionType = motionType;
            return this;
        }

        public virtual ITween<T> EasingWith(EasingType easingType)
        {
            this.easingType = easingType;
            return this;
        }

        public virtual ITween<T> EasingWith(Func<float, float> easingFunc)
        {
            this.easingFunc = easingFunc;
            return this;
        }

        public virtual ITween<T> FromTo(T begin, T final, float duration)
        {
            Begin = begin;
            Final = final;
            Duration = duration;
            return this;
        }

        ITween ITween.EasingWith(MotionType motionType, EasingType easingType) => EasingWith(motionType, easingType);
        ITween ITween.EasingWith(MotionType motionType) => EasingWith(motionType);
        ITween ITween.EasingWith(EasingType easingType) => EasingWith(easingType);

        // 兼容旧桩 API
        public void Play() => Start();
        public void Stop() => Kill();

        public void SimulateUpdate(T value)
        {
            Value = value;
            NotifyOnUpdate(this);
        }

        public void SimulateComplete() => NotifyOnComplete(this);
    }
}
