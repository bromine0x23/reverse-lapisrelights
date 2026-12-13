// IDA ARM64: sean-postfx-final.json
using UnityEngine;

namespace Seanlib.PostProcessV2
{
    public class SplitCamera : PostEffectRender<SplitCameraSetting>
    {
        private enum Passes { SplitCamera, Debug }
        public static class Keys
        {
            public const string SplitParam = "_SplitParam";
        }

        public override bool Enable
        {
            // RVA: 0x17D2910
            get => GlobleEnable && Setting.enable;
            // RVA: 0x17D2998
            set => Setting.enable = value;
        }

        // RVA: 0x17D2A08
        public override Material Operation => Context.materialFactory.Get("Hidden/SplitCamera");
        // RVA: 0x17D2A6C
        public override void Release() => base.Release();
        // RVA: 0x17D2A74
        public override void OnSettingChanged() => base.OnSettingChanged();

        // RVA: 0x17D2AC4
        public override void RenderImage()
        {
            Operation.SetVector(Keys.SplitParam, new Vector4((int)Setting.direction,
                Setting.range.value.x, Setting.range.value.y, 0f));
            Context.command.Blit(Source.texture, Destination.texture, Operation, (int)Passes.SplitCamera);
            base.RenderImage();
        }

        // RVA: 0x17D2C58
        public override void DebugRender()
        {
            Context.command.Blit(Source.texture, Destination.texture, Operation, (int)Passes.Debug);
        }

        // RVA: 0x17D2D00
        public SplitCamera() : base() { }
    }

    // 属性构造器 0x1150984
    [System.Serializable, BindEffectRender(typeof(SplitCamera))]
    [CreateAssetMenu(fileName = "SplitCamera", menuName = "SeanPostProcessV2/PostFX/SplitCamera")]
    public class SplitCameraSetting : PostEffectSetting<SplitCameraSetting>
    {
        public enum Direction { Horizon, Vertical }
        public Direction direction;
        public InterpVector2 range = new InterpVector2(new Vector2(0.3f, 0.7f));

        // RVA: 0x17D2D50
        public override string EffectName => "SPLITCAMERA";
        // RVA: 0x17D2D98
        public override SplitCameraSetting Clone() => base.Clone();
        // RVA: 0x17D2DE8
        internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
        {
            base.Interp(from, to, t);
            var a = from as SplitCameraSetting;
            var b = to as SplitCameraSetting;
            direction = b.direction;
            range.Interp(a.range, b.range, t);
        }
        // RVA: 0x17D2EF8
        public override int DebugStepCount => 0;
        // RVA: 0x17D2F00
        public SplitCameraSetting() : base() { }
    }
}
