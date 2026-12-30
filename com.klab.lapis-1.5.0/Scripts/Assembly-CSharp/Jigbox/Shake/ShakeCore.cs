using System;
using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Shake
{
    [System.Serializable] public class Wave
    {
        [UnityEngine.SerializeField] protected float amplitude; // 0x10
        [UnityEngine.SerializeField] protected float frequency; // 0x14

        // RVA: 0x1810100 / 0x1810108
        public float Amplitude { get => amplitude; set => amplitude = value; }
        // RVA: 0x1810110 / 0x1810118
        public float Frequency { get => frequency; set => frequency = value; }

        // RVA: 0x180F3DC
        public virtual float Calculate(float time)
            => amplitude * Mathf.Sin(frequency * time);

        // RVA: 0x180F474
        public Wave() { }
    }

    [System.Serializable] public class EnvelopedWave : Wave
    {
        [UnityEngine.SerializeField] protected AnimationCurve envelopeCurve;        // 0x18
        protected Func<float, float> envelopeFunc;     // 0x20

        // RVA: 0x180F2B4 / 0x180F2BC
        public AnimationCurve EnvelopeCurve { get => envelopeCurve; set => envelopeCurve = value; }
        // RVA: 0x180F2C4 / 0x180F2CC
        public Func<float, float> EnvelopeFunc { get => envelopeFunc; set => envelopeFunc = value; }
        // RVA: 0x180F2D4 / 0x180F2DC
        public Func<float, float> Progress { get; set; }

        // RVA: 0x180F2E4
        protected float EnvelopeAt(float time)
        {
            if (envelopeFunc != null) return envelopeFunc(Progress != null ? Progress(time) : time);
            if (envelopeCurve != null) return envelopeCurve.Evaluate(time);
            return 1f;
        }

        // RVA: 0x180F39C
        public override float Calculate(float time)
            => base.Calculate(time) * EnvelopeAt(time);

        // RVA: 0x180F46C
        public EnvelopedWave() { }
    }

    public interface IShake<TValue, TWave, TDerived> : IMovement<TValue, TDerived>
        where TWave : Wave
        where TDerived : IShake<TValue, TWave, TDerived>
    {
        TWave Wave { get; set; }
        TValue Origin { get; set; }
    }

    [System.Serializable] public abstract class SpringShake<TValue, TDerived> : PeriodicMovement<TValue, TDerived>,
        IShake<TValue, EnvelopedWave, TDerived>
        where TDerived : SpringShake<TValue, TDerived>
    {
        [UnityEngine.SerializeField] protected EnvelopedWave wave;
        [UnityEngine.SerializeField] protected TValue origin;

        public override LoopMode LoopMode { get => base.LoopMode; set => base.LoopMode = value; }
        public virtual EnvelopedWave Wave { get => wave; set => wave = value; }
        public virtual TValue Origin { get => origin; set => origin = value; }

        private SpringShakeLoopBehaviour<TValue, TDerived> loopBehaviour;
        protected override IPeriodicMovementLoopBehaviour<TValue, TDerived> LoopBehaviour
        {
            get
            {
                if (loopBehaviour == null)
                    loopBehaviour = new SpringShakeLoopBehaviour<TValue, TDerived>(derived);
                return loopBehaviour;
            }
        }

        protected SpringShake() : base() { InitializeProperties(); }
        protected SpringShake(Action<TDerived> onUpdate) : this() { OnUpdate(onUpdate); }
        protected SpringShake(TDerived other) : this()
        {
            if (other == null) return;
            Delay = other.Delay;
            Duration = other.Duration;
            Interval = other.Interval;
            LoopMode = other.LoopMode;
            LoopCount = other.LoopCount;
            origin = other.origin;
            wave = other.wave;
        }
        protected SpringShake(TDerived other, Action<TDerived> onUpdate) : this(other) { OnUpdate(onUpdate); }

        protected virtual void InitializeProperties()
        {
            wave = new EnvelopedWave();
            wave.Progress = time => time;
        }

        protected float CalculateWave(float time)
            => wave == null ? 0f : wave.Calculate(time);

        protected override void CreateBehaviour()
        {
            behaviour = LoopMode == LoopMode.NoLoop
                ? new SpringShakeBehaviour<TValue, TDerived>(derived)
                : (IPeriodicMovementBehaviour<TValue, TDerived>)LoopBehaviour;
        }
    }

    public class SpringShakeBehaviour<TValue, TSpringShake> : PeriodicMovementBehaviour<TValue, TSpringShake>
        where TSpringShake : SpringShake<TValue, TSpringShake>
    {
        protected override TValue InitValue => periodicMovement.Origin;

        public SpringShakeBehaviour(TSpringShake periodicMovement) : base(periodicMovement) { }

        public override float Progress(float progress)
        {
            float span = periodicMovement.Duration;
            value = periodicMovement.ValueAt(progress * span);
            return progress;
        }
    }

    public class SpringShakeLoopBehaviour<TValue, TSpringShake> : PeriodicMovementLoopBehaviour<TValue, TSpringShake>
        where TSpringShake : SpringShake<TValue, TSpringShake>
    {
        protected override TValue InitValue => periodicMovement.Origin;

        public SpringShakeLoopBehaviour(TSpringShake periodicMovement) : base(periodicMovement) { }

        public override float Progress(float progress)
        {
            value = periodicMovement.ValueAt(progress * ProgressSpan);
            return progress;
        }
    }

    public class SpringShakeSingle : SpringShake<float, SpringShakeSingle>
    {
        // RVA: 0x180F47C
        public SpringShakeSingle() : base() { }
        // RVA: 0x180F4CC
        public SpringShakeSingle(Action<SpringShakeSingle> onUpdate) : base(onUpdate) { }
        // RVA: 0x180F52C
        public SpringShakeSingle(SpringShakeSingle other) : base(other) { }
        // RVA: 0x180F58C
        public SpringShakeSingle(SpringShakeSingle other, Action<SpringShakeSingle> onUpdate) : base(other, onUpdate) { }

        // RVA: 0x180F5F4
        public override float ValueAt(float time) => Origin + CalculateWave(time);

        // RVA: 0x180F674
        private static void Mono2xFullAotWorkaround()
        {
            new SpringShakeBehaviour<float, SpringShakeSingle>(null).Init();
        }
    }

    [System.Serializable] public class SpringShakeVector3 : SpringShake<Vector3, SpringShakeVector3>
    {
        [UnityEngine.SerializeField] protected bool xAxis;               // 0x94
        [UnityEngine.SerializeField] protected bool yAxis;               // 0x95
        [UnityEngine.SerializeField] protected bool zAxis;               // 0x96
        [UnityEngine.SerializeField] protected float angleRandomness;    // 0x98
        protected int dimension;            // 0x9C
        private float previouseValue;       // 0xA0
        protected Vector3 direction;        // 0xA4
        protected Vector3 directionAngle;   // 0xB0

        // RVA: 0x180F6F0 / 0x180F6F8
        public bool XAxis { get => xAxis; set => xAxis = value; }
        // RVA: 0x180F704 / 0x180F70C
        public bool YAxis { get => yAxis; set => yAxis = value; }
        // RVA: 0x180F718 / 0x180F720
        public bool ZAxis { get => zAxis; set => zAxis = value; }
        // RVA: 0x180F72C / 0x180F734
        public float AngleRandomness { get => angleRandomness; set => angleRandomness = value; }

        // RVA: 0x180F73C
        public SpringShakeVector3() : base() { }
        // RVA: 0x180F78C
        public SpringShakeVector3(Action<SpringShakeVector3> onUpdate) : base(onUpdate) { }
        // RVA: 0x180F7EC
        public SpringShakeVector3(SpringShakeVector3 other) : base(other)
        {
            xAxis = other.xAxis;
            yAxis = other.yAxis;
            zAxis = other.zAxis;
            angleRandomness = other.angleRandomness;
        }
        // RVA: 0x180F878
        public SpringShakeVector3(SpringShakeVector3 other, Action<SpringShakeVector3> onUpdate) : this(other)
        {
            OnUpdate(onUpdate);
        }

        // RVA: 0x180F8E8
        public override void Start()
        {
            dimension = (xAxis ? 1 : 0) + (yAxis ? 1 : 0) + (zAxis ? 1 : 0);
            base.Start();
        }

        // RVA: 0x180FBE0
        public override Vector3 ValueAt(float time)
        {
            float waveValue = CalculateWave(time);
            previouseValue = waveValue;

            float x = xAxis ? waveValue : 0f;
            float y = yAxis ? waveValue : 0f;
            float z = zAxis ? waveValue : 0f;
            Vector3 offset = new Vector3(x, y, z);

            if (dimension == 3 && angleRandomness > 0f)
            {
                direction = new Vector3(
                    UnityEngine.Random.Range(-angleRandomness, angleRandomness),
                    UnityEngine.Random.Range(-angleRandomness, angleRandomness),
                    UnityEngine.Random.Range(-angleRandomness, angleRandomness));
                offset = Quaternion.Euler(direction) * offset;
            }
            else if (dimension == 2 && angleRandomness > 0f)
            {
                direction = new Vector3(0f, 0f,
                    UnityEngine.Random.Range(-angleRandomness, angleRandomness));
                offset = Quaternion.Euler(direction) * offset;
            }

            return Origin + offset;
        }

        // RVA: 0x1810084
        private static void Mono2xFullAotWorkaround()
        {
            new SpringShakeBehaviour<Vector3, SpringShakeVector3>(null).Init();
        }
    }

    [System.Serializable] public class WaveShake : Movement<float, WaveShake>, IShake<float, Wave, WaveShake>
    {
        [UnityEngine.SerializeField] protected Wave wave;          // 0x60
        [UnityEngine.SerializeField] protected float origin;       // 0x68
        protected float value;        // 0x6C
        protected bool isValueCached; // 0x70
        protected float progressTime; // 0x74
        protected float deltaTime;    // 0x78

        // RVA: 0x1810120 / 0x1810128
        public Wave Wave { get => wave; set => wave = value; }
        // RVA: 0x1810130 / 0x1810138
        public float Origin { get => origin; set => origin = value; }

        // RVA: 0x1810140
        public override float Value
        {
            get
            {
                if (!isValueCached)
                {
                    value = origin + ValueAt(progressTime);
                    isValueCached = true;
                }
                return value;
            }
        }

        // RVA: 0x1810190
        public override float DeltaTime => deltaTime;

        // RVA: 0x1810198
        protected override void OnEnterStart()
        {
            progressTime = 0f;
            deltaTime = 0f;
            value = 0f;
            isValueCached = true;
            UpdateDeltaTime(0f);
            TweenWorker.Add(this);
            UpdateDeltaTime(0f);
            NotifyOnStart(derived);
            NotifyOnUpdate(derived);
            if (!stateMachine.Changed) stateMachine.Set(TweenState.Working);
        }

        // RVA: 0x181027C
        protected void UpdateDeltaTime(float deltaTime)
        {
            float clamped = Mathf.Max(0f, deltaTime);
            if (this.deltaTime == clamped) return;
            this.deltaTime = clamped;
            progressTime = Mathf.Max(0f, clamped - Delay);
            isValueCached = false;
        }

        // RVA: 0x1810340
        protected override void OnUpdateWorking(float deltaUpdateTime)
        {
            float previous = DeltaTime;
            UpdateDeltaTime(DeltaTime + deltaUpdateTime);
            if (Delay > 0f && previous < Delay && DeltaTime >= Delay) NotifyOnEndDelay(derived);
            if (!isValueCached) NotifyOnUpdate(derived);
        }

        // RVA: 0x1810428
        protected override void OnEnterComplete()
        {
            NotifyOnComplete(derived);
            if (!stateMachine.Changed) stateMachine.Set(TweenState.Done);
        }

        // RVA: 0x18104A8
        protected override void OnEnterForceComplete()
        {
            value = origin;
            isValueCached = true;
            if (Delay > 0f && DeltaTime < Delay) NotifyOnEndDelay(derived);
            if (!stateMachine.Changed) stateMachine.Set(TweenState.Complete);
        }

        // RVA: 0x1810564
        public WaveShake()
        {
            wave = new Wave();
        }

        // RVA: 0x1810264
        protected void Init()
        {
            progressTime = 0f;
            deltaTime = 0f;
            value = 0f;
            isValueCached = true;
            UpdateDeltaTime(0f);
        }

        // RVA: 0x18105D4
        public override float ValueAt(float time)
        {
            if (wave == null) return 0f;
            return wave.Calculate(time);
        }
    }
}
