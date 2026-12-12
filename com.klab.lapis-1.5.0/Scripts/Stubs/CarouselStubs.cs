using System;
using UnityEngine;

namespace Jigbox.Tween
{
    // 仅供 Carousel 编译及手动驱动回调；不模拟真实的 TweenBase 调度与插值。
    public class TweenVector3 : ITween<Vector3>
    {
        public Vector3 Value { get; set; }
        public Vector3 Begin { get; set; }
        public Vector3 Final { get; set; }
        public MotionType MotionType { get; set; }
        public EasingType EasingType { get; set; }
        public float Duration { get; set; }
        public TweenState State { get; private set; }
        private Action<ITween<Vector3>> update;
        private Action<ITween<Vector3>> complete;

        public ITween<Vector3> OnUpdate(Action<ITween<Vector3>> callback)
        {
            update += callback;
            return this;
        }

        public ITween<Vector3> OnComplete(Action<ITween<Vector3>> callback)
        {
            complete += callback;
            return this;
        }

        public ITween<Vector3> RemoveOnUpdate(Action<ITween<Vector3>> callback)
        {
            update -= callback;
            return this;
        }

        public ITween<Vector3> RemoveOnComplete(Action<ITween<Vector3>> callback)
        {
            complete -= callback;
            return this;
        }

        public void Play() => Start();
        public void Start() => State = TweenState.Working;
        public void Pause() => State = TweenState.Paused;
        public void Resume() => State = TweenState.Working;
        public void Stop() => State = TweenState.Idle;
        public void Kill() => State = TweenState.Kill;

        public void SimulateUpdate(Vector3 value)
        {
            Value = value;
            update?.Invoke(this);
        }

        public void SimulateComplete() => complete?.Invoke(this);
    }
}
