using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Tween
{
    public abstract class TweenOrder
    {
        protected MotionType motionType;   // 0x10
        protected EasingType easingType;   // 0x14
        protected float duration;          // 0x18
        protected float delay;             // 0x1C
        protected float interval;          // 0x20
        protected bool followTimeScale;    // 0x24
        protected LoopMode loopMode;       // 0x28
        protected int loopCount;           // 0x2C

        // RVA: 0x168E938 / 0x168E940
        public MotionType MotionType { get => motionType; set => motionType = value; }
        // RVA: 0x168E948 / 0x168E950
        public EasingType EasingType { get => easingType; set => easingType = value; }
        // RVA: 0x168E958 / 0x168E960
        public float Duration { get => duration; set => duration = value; }
        // RVA: 0x168E968 / 0x168E970
        public float Delay { get => delay; set => delay = value; }
        // RVA: 0x168E978 / 0x168E980
        public float Interval { get => interval; set => interval = value; }
        // RVA: 0x168E988 / 0x168E990
        public bool FollowTimeScale { get => followTimeScale; set => followTimeScale = value; }
        // RVA: 0x168E99C / 0x168E9A4
        public LoopMode LoopMode { get => loopMode; set => loopMode = value; }
        // RVA: 0x168E9AC / 0x168E9B4
        public int LoopCount { get => loopCount; set => loopCount = value; }

        // RVA: 0x168D4FC
        public TweenOrder(float duration)
        {
            easingType = EasingType.EaseInOut;
            this.duration = duration;
            followTimeScale = true;
        }

        // RVA: 0x168E9BC
        public void SetProperties(ITween tween)
        {
            if (tween == null) return;
            tween.MotionType = motionType;
            tween.EasingType = easingType;
            tween.Duration = duration;
            tween.Delay = delay;
            tween.Interval = interval;
            tween.FollowTimeScale = followTimeScale;
            tween.LoopMode = loopMode;
            tween.LoopCount = loopCount;
        }
    }

    public abstract class TweenTransformOrder : TweenOrder
    {
        protected float? x; // 0x30
        protected float? y; // 0x38
        protected float? z; // 0x40

        // RVA: 0x16905B0 / 0x16905B8
        public float? X { get => x; set => x = value; }
        // RVA: 0x16905C0 / 0x16905C8
        public float? Y { get => y; set => y = value; }
        // RVA: 0x16905D0 / 0x16905D8
        public float? Z { get => z; set => z = value; }

        // RVA: 0x168EDE0
        public TweenTransformOrder(float duration) : base(duration) { }
        // RVA: 0x168EE2C
        public TweenTransformOrder(float duration, float x, float y) : base(duration) { this.x = x; this.y = y; }
        // RVA: 0x168EEF8
        public TweenTransformOrder(float duration, float x, float y, float z) : base(duration)
        { this.x = x; this.y = y; this.z = z; }
        // RVA: 0x168EFE4
        public TweenTransformOrder(float duration, Vector2 vector) : base(duration) { x = vector.x; y = vector.y; }
        // RVA: 0x168F0B0
        public TweenTransformOrder(float duration, Vector3 vector) : base(duration)
        { x = vector.x; y = vector.y; z = vector.z; }

        // RVA: 0x16905E0
        public Vector3 GetToValue()
        {
            Vector3 value = Vector3.zero;
            if (x.HasValue) value.x = x.Value;
            if (y.HasValue) value.y = y.Value;
            if (z.HasValue) value.z = z.Value;
            return value;
        }

        // RVA: 0x16906CC
        public Vector3 GetFromValue() => GetToValue();

        // RVA: 0x16907B8
        public Vector3 GetByValue(Vector3 baseValue)
        {
            if (x.HasValue) baseValue.x += x.Value;
            if (y.HasValue) baseValue.y += y.Value;
            if (z.HasValue) baseValue.z += z.Value;
            return baseValue;
        }

        // RVA: 0x168F2C0
        protected abstract class UpdateCallback
        {
            protected Transform transform; // 0x10
            protected bool updateX;        // 0x18
            protected bool updateY;        // 0x19
            protected bool updateZ;        // 0x1A

            public UpdateCallback(Transform transform, bool updateX, bool updateY, bool updateZ)
            {
                this.transform = transform;
                this.updateX = updateX;
                this.updateY = updateY;
                this.updateZ = updateZ;
            }

            public abstract void OnUpdate(ITween<Vector3> tween);
        }

        public abstract Action<ITween<Vector3>> CreateOnUpdate(Transform transform);
    }

    public class TweenPositionOrder : TweenTransformOrder
    {
        // RVA: 0x168ED98
        public TweenPositionOrder(float duration) : base(duration) { }
        // RVA: 0x168EE28
        public TweenPositionOrder(float duration, float x, float y) : base(duration, x, y) { }
        // RVA: 0x168EEF4
        public TweenPositionOrder(float duration, float x, float y, float z) : base(duration, x, y, z) { }
        // RVA: 0x168EFE0
        public TweenPositionOrder(float duration, Vector2 position) : base(duration, position) { }
        // RVA: 0x168F0AC
        public TweenPositionOrder(float duration, Vector3 position) : base(duration, position) { }

        // RVA: 0x168F198
        public override Action<ITween<Vector3>> CreateOnUpdate(Transform transform)
            => new PositionUpdateCallback(transform, x.HasValue, y.HasValue, z.HasValue).OnUpdate;

        protected class PositionUpdateCallback : UpdateCallback
        {
            // RVA: 0x168F260
            public PositionUpdateCallback(Transform transform, bool updateX, bool updateY, bool updateZ)
                : base(transform, updateX, updateY, updateZ) { }

            // RVA: 0x168F320
            public override void OnUpdate(ITween<Vector3> tween)
            {
                Vector3 value = tween.Value;
                Vector3 position = transform.localPosition;
                if (updateX) position.x = value.x;
                if (updateY) position.y = value.y;
                if (updateZ) position.z = value.z;
                transform.localPosition = position;
            }
        }
    }

    public class TweenRotationOrder : TweenTransformOrder
    {
        // RVA: 0x168F98C
        public TweenRotationOrder(float duration) : base(duration) { }
        // RVA: 0x168F9D4
        public TweenRotationOrder(float duration, float x, float y, float z) : base(duration, x, y, z) { }
        // RVA: 0x168F9D8
        public TweenRotationOrder(float duration, Vector3 angle) : base(duration, angle) { }

        // RVA: 0x168F9DC
        public override Action<ITween<Vector3>> CreateOnUpdate(Transform transform)
            => new RotationUpdateCallback(transform, x.HasValue, y.HasValue, z.HasValue).OnUpdate;

        protected class RotationUpdateCallback : UpdateCallback
        {
            // RVA: 0x168FAA4
            public RotationUpdateCallback(Transform transform, bool updateX, bool updateY, bool updateZ)
                : base(transform, updateX, updateY, updateZ) { }

            // RVA: 0x168FB04
            public override void OnUpdate(ITween<Vector3> tween)
            {
                Vector3 value = tween.Value;
                Vector3 angles = transform.localEulerAngles;
                if (updateX) angles.x = value.x;
                if (updateY) angles.y = value.y;
                if (updateZ) angles.z = value.z;
                transform.localEulerAngles = angles;
            }
        }
    }

    public class TweenScaleOrder : TweenTransformOrder
    {
        // RVA: 0x168FC44
        public TweenScaleOrder(float duration) : base(duration) { }
        // RVA: 0x168FC8C
        public TweenScaleOrder(float duration, float x, float y) : base(duration, x, y) { }
        // RVA: 0x168FC90
        public TweenScaleOrder(float duration, float x, float y, float z) : base(duration, x, y, z) { }
        // RVA: 0x168FC94
        public TweenScaleOrder(float duration, Vector2 position) : base(duration, position) { }
        // RVA: 0x168FC98
        public TweenScaleOrder(float duration, Vector3 position) : base(duration, position) { }

        // RVA: 0x168FC9C
        public override Action<ITween<Vector3>> CreateOnUpdate(Transform transform)
            => new ScaleUpdateCallback(transform, x.HasValue, y.HasValue, z.HasValue).OnUpdate;

        protected class ScaleUpdateCallback : UpdateCallback
        {
            // RVA: 0x168FD64
            public ScaleUpdateCallback(Transform transform, bool updateX, bool updateY, bool updateZ)
                : base(transform, updateX, updateY, updateZ) { }

            // RVA: 0x168FDC4
            public override void OnUpdate(ITween<Vector3> tween)
            {
                Vector3 value = tween.Value;
                Vector3 scale = transform.localScale;
                if (updateX) scale.x = value.x;
                if (updateY) scale.y = value.y;
                if (updateZ) scale.z = value.z;
                transform.localScale = scale;
            }
        }
    }

    public class TweenColorOrder : TweenOrder
    {
        protected float? r; // 0x30
        protected float? g; // 0x38
        protected float? b; // 0x40
        protected float? a; // 0x48

        // RVA: 0x168DDD4 / 0x168DDDC
        public float? R { get => r; set => r = value; }
        // RVA: 0x168DDE4 / 0x168DDEC
        public float? G { get => g; set => g = value; }
        // RVA: 0x168DDF4 / 0x168DDFC
        public float? B { get => b; set => b = value; }
        // RVA: 0x168DE04 / 0x168DE0C
        public float? A { get => a; set => a = value; }

        // RVA: 0x168DE14
        public TweenColorOrder(float duration) : base(duration) { }
        // RVA: 0x168DE5C
        public TweenColorOrder(float duration, float r, float g, float b) : base(duration)
        { this.r = r; this.g = g; this.b = b; }
        // RVA: 0x168DF44
        public TweenColorOrder(float duration, float r, float g, float b, float a) : base(duration)
        { this.r = r; this.g = g; this.b = b; this.a = a; }
        // RVA: 0x168E054
        public TweenColorOrder(float duration, int r, int g, int b) : base(duration)
        { this.r = r / 255f; this.g = g / 255f; this.b = b / 255f; }
        // RVA: 0x168E158
        public TweenColorOrder(float duration, int r, int g, int b, int a) : base(duration)
        { this.r = r / 255f; this.g = g / 255f; this.b = b / 255f; this.a = a / 255f; }
        // RVA: 0x168E280
        public TweenColorOrder(float duration, Color color) : base(duration)
        { r = color.r; g = color.g; b = color.b; a = color.a; }

        // RVA: 0x168E390
        public Color GetToValue()
        {
            Color value = Color.white;
            if (r.HasValue) value.r = r.Value;
            if (g.HasValue) value.g = g.Value;
            if (b.HasValue) value.b = b.Value;
            if (a.HasValue) value.a = a.Value;
            return value;
        }

        // RVA: 0x168E484
        public Color GetFromValue() => GetToValue();

        // RVA: 0x168E578
        public Color GetByValue(Color baseColor)
        {
            if (r.HasValue) baseColor.r += r.Value;
            if (g.HasValue) baseColor.g += g.Value;
            if (b.HasValue) baseColor.b += b.Value;
            if (a.HasValue) baseColor.a += a.Value;
            return baseColor;
        }

        // RVA: 0x168E668
        public Action<ITween<Color>> CreateOnUpdate(Graphic graphic)
            => new ColorUpdateCallback(graphic, r.HasValue, g.HasValue, b.HasValue, a.HasValue).OnUpdate;

        protected class ColorUpdateCallback
        {
            protected Graphic graphic; // 0x10
            protected bool updateR;    // 0x18
            protected bool updateG;    // 0x19
            protected bool updateB;    // 0x1A
            protected bool updateA;    // 0x1B

            // RVA: 0x168E734
            public ColorUpdateCallback(Graphic graphic, bool updateR, bool updateG, bool updateB,
                bool updateA)
            {
                this.graphic = graphic;
                this.updateR = updateR;
                this.updateG = updateG;
                this.updateB = updateB;
                this.updateA = updateA;
            }

            // RVA: 0x168E7A0
            public void OnUpdate(ITween<Color> tween)
            {
                Color value = tween.Value;
                Color color = graphic.color;
                if (updateR) color.r = value.r;
                if (updateG) color.g = value.g;
                if (updateB) color.b = value.b;
                if (updateA) color.a = value.a;
                graphic.color = color;
            }
        }
    }

    public class TweenAlphaOrder : TweenOrder
    {
        protected float? alpha; // 0x30

        // RVA: 0x168D4A4 / 0x168D4AC
        public float? A { get => alpha; set => alpha = value; }

        // RVA: 0x168D4B4
        public TweenAlphaOrder(float duration) : base(duration) { }
        // RVA: 0x168D544
        public TweenAlphaOrder(float duration, float alpha) : base(duration) { this.alpha = alpha; }

        // RVA: 0x168D5E4
        public float GetToValue() => alpha ?? 0f;

        // RVA: 0x168D64C
        public float GetFromValue() => alpha ?? 0f;

        // RVA: 0x168D6B4
        public float GetByValue(float baseAlpha) => baseAlpha + (alpha ?? 0f);

        // RVA: 0x168D728
        // DisplayClass9_0: ctor 0x168D7C8, callback 0x168D944
        public Action<ITween<float>> CreateOnUpdate(Graphic graphic)
            => tween =>
            {
                Color color = graphic.color;
                color.a = tween.Value;
                graphic.color = color;
            };

        // RVA: 0x168D7D0
        // DisplayClass10_0: ctor 0x168D870, callback 0x168D878
        public Action<ITween<float>> CreateOnUpdate(CanvasGroup canvasGroup)
            => tween => canvasGroup.alpha = tween.Value;
    }
}
