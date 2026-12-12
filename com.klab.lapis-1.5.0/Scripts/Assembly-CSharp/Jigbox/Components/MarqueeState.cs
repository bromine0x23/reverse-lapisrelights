// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeState
//  来源：Il2CppDumper 元数据
//  说明：取值为位标志（All = 0xFFFF），dump 未标注 [Flags]，此处不添加。
// =============================================================================

namespace Jigbox.Components
{
    public enum MarqueeState
    {
        None = 0,
        Idle = 2,
        Start = 4,
        Layout = 8,
        StartDelay = 16,
        Duration = 32,
        Interval = 64,
        LoopStart = 128,
        LoopLayout = 256,
        LoopStartDelay = 512,
        Kill = 1024,
        Done = 2048,
        IfNeeded = 4096,
        All = 65535,
    }
}
