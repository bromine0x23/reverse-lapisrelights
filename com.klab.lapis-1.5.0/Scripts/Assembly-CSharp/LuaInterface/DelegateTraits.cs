// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.DelegateTraits / LuaOut
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;

namespace LuaInterface
{
    public static class DelegateTraits<T>
    {
        private static DelegateFactory.DelegateCreate _Create;

        // RVA: 0x2112464 (shared)
        public static void Init(DelegateFactory.DelegateCreate func)
        {
            _Create = func;
        }

        // RVA: 0x211255C
        public static Delegate Create(LuaFunction func)
        {
            if (!(func != null)) return _Create(null, null, false);
            LuaState state = func.GetLuaState();
            LuaDelegate cached = state.GetLuaDelegate(func);
            if (cached != null) return Delegate.CreateDelegate(typeof(T), cached, cached.method);
            Delegate result = _Create(func, null, false);
            state.AddLuaDelegate((LuaDelegate)result.Target, func);
            return result;
        }

        // RVA: 0x2112868
        public static Delegate Create(LuaFunction func, LuaTable self)
        {
            if (!(func != null)) return _Create(null, null, true);
            LuaState state = func.GetLuaState();
            LuaDelegate cached = state.GetLuaDelegate(func, self);
            if (cached != null) return Delegate.CreateDelegate(typeof(T), cached, cached.method);
            Delegate result = _Create(func, self, true);
            state.AddLuaDelegate((LuaDelegate)result.Target, func, self);
            return result;
        }

        // RVA: 0x2112B90
        static DelegateTraits() { }
    }

    public class LuaOut<T>
    {
        public LuaOut()
        {
        }
    }
}
