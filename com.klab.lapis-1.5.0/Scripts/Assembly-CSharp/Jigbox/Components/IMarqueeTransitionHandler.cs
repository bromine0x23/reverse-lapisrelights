// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.IMarqueeTransitionHandler
//  来源：Il2CppDumper 元数据（接口无方法体）
// =============================================================================

namespace Jigbox.Components
{
    public interface IMarqueeTransitionHandler
    {
        void OnStartTransition();
        void OnCompleteLayout();
        void OnCompleteStartDelay();
        void OnCompleteDuration();
        void OnCompleteInterval();
        void OnLoopStart();
        void OnCompleteLoopLayout();
        void OnCompleteLoopStartDelay();
        void OnCompleteLayoutContent(bool isScroll);
        void OnPause();
        void OnResume();
        void OnKillTransition();
    }
}
