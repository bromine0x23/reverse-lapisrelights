// Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
// Jackpot.CaseReturns：CLR 嵌套类型与约束取自 DummyDll，注释列出 ARM64 泛型实例。
using System;
using System.Collections.Generic;

namespace Jackpot
{
    public static class CaseReturns<TResult>
    {
        // RVA: 0x244632C
        public static Case<T1>.IResultMatcher<TResult> When<T1>(T1 value1, TResult result)
            where T1 : IEquatable<T1>
            => new Case<T1>.ResultMatcher<TResult>().When(value1, result);

        // RVA: 0x244622C
        public static Case<T1>.IResultMatcher<TResult> When<T1>(T1 value1, Func<TResult> callback)
            where T1 : IEquatable<T1>
            => new Case<T1>.ResultMatcher<TResult>().When(value1, callback);

        // RVA: 0x24462AC
        public static Case<T1>.IResultMatcher<TResult> When<T1>(T1 value1, Func<T1, TResult> callback)
            where T1 : IEquatable<T1>
            => new Case<T1>.ResultMatcher<TResult>().When(value1, callback);

        // RVA: 0x24461AC
        public static Case<T1>.IResultMatcher<TResult> When<T1>(Func<T1, bool> predicate, TResult result)
            where T1 : IEquatable<T1>
            => new Case<T1>.ResultMatcher<TResult>().When(predicate, result);

        // RVA: 0x24460AC
        public static Case<T1>.IResultMatcher<TResult> When<T1>(Func<T1, bool> predicate, Func<TResult> callback)
            where T1 : IEquatable<T1>
            => new Case<T1>.ResultMatcher<TResult>().When(predicate, callback);

        // RVA: 0x244612C
        public static Case<T1>.IResultMatcher<TResult> When<T1>(Func<T1, bool> predicate, Func<T1, TResult> callback)
            where T1 : IEquatable<T1>
            => new Case<T1>.ResultMatcher<TResult>().When(predicate, callback);

        // RVA: 0x24468EC
        public static Case<T1, T2>.IResultMatcher<TResult> When<T1, T2>(T1 value1, T2 value2, TResult result)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ResultMatcher<TResult>().When(value1, value2, result);

        // RVA: 0x24467CC
        public static Case<T1, T2>.IResultMatcher<TResult> When<T1, T2>(T1 value1, T2 value2, Func<TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ResultMatcher<TResult>().When(value1, value2, callback);

        // RVA: 0x244685C
        public static Case<T1, T2>.IResultMatcher<TResult> When<T1, T2>(T1 value1, T2 value2, Func<T1, T2, TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ResultMatcher<TResult>().When(value1, value2, callback);

        // RVA: 0x244674C
        public static Case<T1, T2>.IResultMatcher<TResult> When<T1, T2>(Func<T1, T2, bool> predicate, TResult result)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ResultMatcher<TResult>().When(predicate, result);

        // RVA: 0x244664C
        public static Case<T1, T2>.IResultMatcher<TResult> When<T1, T2>(Func<T1, T2, bool> predicate, Func<TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ResultMatcher<TResult>().When(predicate, callback);

        // RVA: 0x24466CC
        public static Case<T1, T2>.IResultMatcher<TResult> When<T1, T2>(Func<T1, T2, bool> predicate, Func<T1, T2, TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2>
            => new Case<T1, T2>.ResultMatcher<TResult>().When(predicate, callback);

        // RVA: 0x2446E5C
        public static Case<T1, T2, T3>.IResultMatcher<TResult> When<T1, T2, T3>(T1 value1, T2 value2, T3 value3, TResult result)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ResultMatcher<TResult>().When(value1, value2, value3, result);

        // RVA: 0x2446D2C
        public static Case<T1, T2, T3>.IResultMatcher<TResult> When<T1, T2, T3>(T1 value1, T2 value2, T3 value3, Func<TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ResultMatcher<TResult>().When(value1, value2, value3, callback);

        // RVA: 0x2446DC4
        public static Case<T1, T2, T3>.IResultMatcher<TResult> When<T1, T2, T3>(T1 value1, T2 value2, T3 value3, Func<T1, T2, T3, TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ResultMatcher<TResult>().When(value1, value2, value3, callback);

        // RVA: 0x2446CAC
        public static Case<T1, T2, T3>.IResultMatcher<TResult> When<T1, T2, T3>(Func<T1, T2, T3, bool> predicate, TResult result)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ResultMatcher<TResult>().When(predicate, result);

        // RVA: 0x2446BAC
        public static Case<T1, T2, T3>.IResultMatcher<TResult> When<T1, T2, T3>(Func<T1, T2, T3, bool> predicate, Func<TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ResultMatcher<TResult>().When(predicate, callback);

        // RVA: 0x2446C2C
        public static Case<T1, T2, T3>.IResultMatcher<TResult> When<T1, T2, T3>(Func<T1, T2, T3, bool> predicate, Func<T1, T2, T3, TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
            => new Case<T1, T2, T3>.ResultMatcher<TResult>().When(predicate, callback);

        // RVA: 0x2447414
        public static Case<T1, T2, T3, T4>.IResultMatcher<TResult> When<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4, TResult result)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ResultMatcher<TResult>().When(value1, value2, value3, value4, result);

        // RVA: 0x24472C4
        public static Case<T1, T2, T3, T4>.IResultMatcher<TResult> When<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4, Func<TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ResultMatcher<TResult>().When(value1, value2, value3, value4, callback);

        // RVA: 0x244736C
        public static Case<T1, T2, T3, T4>.IResultMatcher<TResult> When<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4, Func<T1, T2, T3, T4, TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ResultMatcher<TResult>().When(value1, value2, value3, value4, callback);

        // RVA: 0x2447244
        public static Case<T1, T2, T3, T4>.IResultMatcher<TResult> When<T1, T2, T3, T4>(Func<T1, T2, T3, T4, bool> predicate, TResult result)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ResultMatcher<TResult>().When(predicate, result);

        // RVA: 0x2447144
        public static Case<T1, T2, T3, T4>.IResultMatcher<TResult> When<T1, T2, T3, T4>(Func<T1, T2, T3, T4, bool> predicate, Func<TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ResultMatcher<TResult>().When(predicate, callback);

        // RVA: 0x24471C4
        public static Case<T1, T2, T3, T4>.IResultMatcher<TResult> When<T1, T2, T3, T4>(Func<T1, T2, T3, T4, bool> predicate, Func<T1, T2, T3, T4, TResult> callback)
            where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
            => new Case<T1, T2, T3, T4>.ResultMatcher<TResult>().When(predicate, callback);
    }
}
