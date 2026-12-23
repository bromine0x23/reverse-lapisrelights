// Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
// Jackpot.CaseAction：CLR 嵌套类型与约束取自 DummyDll，注释列出 ARM64 泛型实例。
using System;
using System.Collections.Generic;

namespace Jackpot
{
    public static class CaseAction
    {
        // RVA: 0x2445FAC
        public static Case<T1>.IMatcher When<T1>(T1 value1, Action callback)
            where T1 : IEquatable<T1>
            => new Case<T1>.ActionMatcher().When(value1, callback);

        // RVA: 0x244602C
        public static Case<T1>.IMatcher When<T1>(T1 value1, Action<T1> callback)
            where T1 : IEquatable<T1>
            => new Case<T1>.ActionMatcher().When(value1, callback);

        // RVA: 0x2445EAC
        public static Case<T1>.IMatcher When<T1>(Func<T1, bool> predicate, Action callback)
            where T1 : IEquatable<T1>
            => new Case<T1>.ActionMatcher().When(predicate, callback);

        // RVA: 0x2445F2C
        public static Case<T1>.IMatcher When<T1>(Func<T1, bool> predicate, Action<T1> callback)
            where T1 : IEquatable<T1>
            => new Case<T1>.ActionMatcher().When(predicate, callback);

        // RVA: 0x244652C
        public static Case<T1, T2>.IMatcher When<T1, T2>(T1 value1, T2 value2, Action callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ActionMatcher().When(value1, value2, callback);

        // RVA: 0x24465BC
        public static Case<T1, T2>.IMatcher When<T1, T2>(T1 value1, T2 value2, Action<T1, T2> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ActionMatcher().When(value1, value2, callback);

        // RVA: 0x24463AC, 0x244642C
        public static Case<T1, T2>.IMatcher When<T1, T2>(Func<T1, T2, bool> predicate, Action callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ActionMatcher().When(predicate, callback);

        // RVA: 0x24464AC
        public static Case<T1, T2>.IMatcher When<T1, T2>(Func<T1, T2, bool> predicate, Action<T1, T2> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ActionMatcher().When(predicate, callback);

        // RVA: 0x2446A7C
        public static Case<T1, T2, T3>.IMatcher When<T1, T2, T3>(T1 value1, T2 value2, T3 value3, Action callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ActionMatcher().When(value1, value2, value3, callback);

        // RVA: 0x2446B14
        public static Case<T1, T2, T3>.IMatcher When<T1, T2, T3>(T1 value1, T2 value2, T3 value3, Action<T1, T2, T3> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ActionMatcher().When(value1, value2, value3, callback);

        // RVA: 0x244697C
        public static Case<T1, T2, T3>.IMatcher When<T1, T2, T3>(Func<T1, T2, T3, bool> predicate, Action callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ActionMatcher().When(predicate, callback);

        // RVA: 0x24469FC
        public static Case<T1, T2, T3>.IMatcher When<T1, T2, T3>(Func<T1, T2, T3, bool> predicate, Action<T1, T2, T3> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ActionMatcher().When(predicate, callback);

        // RVA: 0x2446FF4
        public static Case<T1, T2, T3, T4>.IMatcher When<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4, Action callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ActionMatcher().When(value1, value2, value3, value4, callback);

        // RVA: 0x244709C
        public static Case<T1, T2, T3, T4>.IMatcher When<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4, Action<T1, T2, T3, T4> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ActionMatcher().When(value1, value2, value3, value4, callback);

        // RVA: 0x2446EF4
        public static Case<T1, T2, T3, T4>.IMatcher When<T1, T2, T3, T4>(Func<T1, T2, T3, T4, bool> predicate, Action callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ActionMatcher().When(predicate, callback);

        // RVA: 0x2446F74
        public static Case<T1, T2, T3, T4>.IMatcher When<T1, T2, T3, T4>(Func<T1, T2, T3, T4, bool> predicate, Action<T1, T2, T3, T4> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ActionMatcher().When(predicate, callback);
    }
}
