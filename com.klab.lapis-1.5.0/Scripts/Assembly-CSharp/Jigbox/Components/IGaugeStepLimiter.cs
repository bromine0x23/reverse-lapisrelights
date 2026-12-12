// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.IGaugeStepLimiter
//  来源：Il2CppDumper 元数据（接口方法无 RVA）
// =============================================================================

namespace Jigbox.Components
{
    public interface IGaugeStepLimiter : IGaugeLimiter
    {
        int LimitCurrentStep(int steps, int currentStep, int nextStep);
    }
}
