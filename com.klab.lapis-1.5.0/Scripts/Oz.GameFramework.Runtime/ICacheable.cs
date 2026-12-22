// =============================================================================
//  Lapis Re:Lights 1.5.0 — Oz.GameFramework.Runtime.dll
//  Oz.GameFramework.Runtime.ICacheable
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

namespace Oz.GameFramework.Runtime
{
    public interface ICacheable
    {
        public abstract void Reset();
    }

    public interface ICacheable<T> : ICacheable
    {
        T Index { get; }
    }
}
