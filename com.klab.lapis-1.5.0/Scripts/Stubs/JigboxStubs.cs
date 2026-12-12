// =============================================================================
//  Lapis Re:Lights 1.5.0 — Stubs
//  Jigbox 组件与 Tween 的最小桩（仅覆盖已还原代码引用到的成员）
// =============================================================================

using System;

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
}

namespace Jigbox.Tween
{
    public interface ITween<T>
    {
        T Value { get; set; }
        T Begin { get; set; }
        T Final { get; set; }
        float Duration { get; set; }
        TweenState State { get; }
        ITween<T> OnComplete(Action<ITween<T>> callback);
        ITween<T> OnUpdate(Action<ITween<T>> callback);
        void Play();
        void Start();
        void Pause();
        void Resume();
        void Stop();
        void Kill();
    }

    public class TweenSingle : ITween<float>
    {
        public float Value { get; set; }
        public float Begin { get; set; }
        public float Final { get; set; }
        public float Duration { get; set; }
        public TweenState State { get; set; }
        private Action<ITween<float>> onComplete;
        private Action<ITween<float>> onUpdate;

        public TweenSingle() { }
        public TweenSingle(Action<ITween<float>> onUpdate) { }
        public TweenSingle(ITween<float> other) { }
        public TweenSingle(ITween<float> other, Action<ITween<float>> onUpdate) { }

        public ITween<float> OnComplete(Action<ITween<float>> callback)
        {
            onComplete = callback;
            return this;
        }

        public ITween<float> OnUpdate(Action<ITween<float>> callback)
        {
            onUpdate = callback;
            return this;
        }

        public void Start()
        {
            State = TweenState.Start;
            onUpdate?.Invoke(this);
            State = TweenState.Working;
        }

        public void Pause()
        {
            State = TweenState.Paused;
        }

        public void Resume()
        {
            State = TweenState.Working;
        }

        public void Kill()
        {
            State = TweenState.Kill;
        }

        public void Play()
        {
            Action<ITween<float>> callback = onComplete;
            onComplete = null;
            if (callback != null)
            {
                callback(this);
            }
        }

        public void Stop()
        {
            onComplete = null;
        }
    }
}
