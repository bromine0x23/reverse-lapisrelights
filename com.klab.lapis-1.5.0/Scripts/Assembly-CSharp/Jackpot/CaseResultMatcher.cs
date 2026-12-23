// Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
// Jackpot.CaseResultMatcher：CLR 嵌套类型与约束取自 DummyDll，注释列出 ARM64 泛型实例。
using System;
using System.Collections.Generic;

namespace Jackpot
{
    public static partial class Case<T1> where T1 : IEquatable<T1>
    {
        public interface IApplyer<TResult>
        {
            TResult Apply(T1 candidate1);
        }

        public interface IResultMatcher<TResult> : IApplyer<TResult>
        {
            IResultMatcher<TResult> When(T1 value, TResult result);
            IResultMatcher<TResult> When(T1 value, Func<TResult> callback);
            IResultMatcher<TResult> When(T1 value, Func<T1, TResult> callback);
            IResultMatcher<TResult> When(Func<T1, bool> value, TResult result);
            IResultMatcher<TResult> When(Func<T1, bool> value, Func<TResult> callback);
            IResultMatcher<TResult> When(Func<T1, bool> predicate, Func<T1, TResult> callback);
            IResultMatcher<TResult> Default(TResult defaultResult);
            IResultMatcher<TResult> Default(Func<TResult> defaultCallback);
            IResultMatcher<TResult> Default(Func<T1, TResult> defaultCallback);
        }

        public class ResultMatcher<TResult> : IResultMatcher<TResult>
        {
            private class Pair : Case.PairBase<Func<T1, bool>, Func<T1, TResult>>
            {
                // RVA: 0x2212AE4
                public Pair(Func<T1, bool> predicate, Func<T1, TResult> callback) : base(predicate, callback) { }
            }

            private readonly List<Pair> pairs;
            private readonly Func<T1, TResult> defaultCallback;

            // RVA: 0x221365C
            internal ResultMatcher() : this(new List<Pair>(), null) { }

            // RVA: 0x22136E4
            private ResultMatcher(List<Pair> pairs, Func<T1, TResult> defaultCallback)
            {
                this.pairs = pairs;
                this.defaultCallback = defaultCallback;
            }

            // RVA: 0x2212B08
            public IResultMatcher<TResult> When(T1 value, TResult result)
                => When((a1) => object.Equals(a1, value), (a1) => result);

            // RVA: 0x2212C30
            public IResultMatcher<TResult> When(T1 value, Func<TResult> callback)
                => When((a1) => object.Equals(a1, value), (a1) => callback());

            // RVA: 0x2212D58
            public IResultMatcher<TResult> When(T1 value, Func<T1, TResult> callback)
                => When((a1) => object.Equals(a1, value), callback);

            // RVA: 0x2212E3C
            public IResultMatcher<TResult> When(Func<T1, bool> predicate, TResult result)
                => When(predicate, (a1) => result);

            // RVA: 0x2212F20
            public IResultMatcher<TResult> When(Func<T1, bool> predicate, Func<TResult> callback)
                => When(predicate, (a1) => callback());

            // RVA: 0x2213004
            public IResultMatcher<TResult> When(Func<T1, bool> predicate, Func<T1, TResult> callback)
            {
                Case.ValidateWhenArguments(predicate, callback);
                var copy = new List<Pair>(pairs) { new Pair(predicate, callback) };
                return new ResultMatcher<TResult>(copy, defaultCallback);
            }

            // RVA: 0x2213188
            public IResultMatcher<TResult> Default(TResult defaultValue)
                => Default((a1) => defaultValue);

            // RVA: 0x221325C
            public IResultMatcher<TResult> Default(Func<TResult> defaultCallback)
                => Default((a1) => defaultCallback());

            // RVA: 0x2213330
            public IResultMatcher<TResult> Default(Func<T1, TResult> defaultCallback)
                => new ResultMatcher<TResult>(pairs, defaultCallback);

            // RVA: 0x22133A4
            public TResult Apply(T1 candidate1)
            {
                foreach (Pair pair in pairs)
                {
                    if (!pair.Predicate(candidate1)) continue;
                    return pair.Callback(candidate1);
                }
                return defaultCallback == null ? default(TResult) : defaultCallback(candidate1);
            }
        }
    }

    public static partial class Case<T1, T2> where T1 : IEquatable<T1> where T2 : IEquatable<T2>
    {
        public interface IApplyer<TResult>
        {
            TResult Apply(T1 candidate1, T2 candidate2);
        }

        public interface IResultMatcher<TResult> : IApplyer<TResult>
        {
            IResultMatcher<TResult> When(T1 value1, T2 value2, TResult result);
            IResultMatcher<TResult> When(T1 value1, T2 value2, Func<TResult> callback);
            IResultMatcher<TResult> When(T1 value1, T2 value2, Func<T1, T2, TResult> callback);
            IResultMatcher<TResult> When(Func<T1, T2, bool> predicate, TResult result);
            IResultMatcher<TResult> When(Func<T1, T2, bool> predicate, Func<TResult> callback);
            IResultMatcher<TResult> When(Func<T1, T2, bool> predicate, Func<T1, T2, TResult> callback);
            IResultMatcher<TResult> Default(TResult defaultResult);
            IResultMatcher<TResult> Default(Func<TResult> defaultCallback);
            IResultMatcher<TResult> Default(Func<T1, T2, TResult> defaultCallback);
        }

        public class ResultMatcher<TResult> : IResultMatcher<TResult>
        {
            private class Pair : Case.PairBase<Func<T1, T2, bool>, Func<T1, T2, TResult>>
            {
                // RVA: 0x2214F9C
                public Pair(Func<T1, T2, bool> predicate, Func<T1, T2, TResult> callback) : base(predicate, callback) { }
            }

            private readonly List<Pair> pairs;
            private readonly Func<T1, T2, TResult> defaultCallback;

            // RVA: 0x2215B38
            internal ResultMatcher() : this(new List<Pair>(), null) { }

            // RVA: 0x2215BC0
            private ResultMatcher(List<Pair> pairs, Func<T1, T2, TResult> defaultCallback)
            {
                this.pairs = pairs;
                this.defaultCallback = defaultCallback;
            }

            // RVA: 0x2214FC0
            public IResultMatcher<TResult> When(T1 value1, T2 value2, TResult result)
                => When((a1, a2) => object.Equals(a1, value1) && object.Equals(a2, value2), (a1, a2) => result);

            // RVA: 0x22150F0
            public IResultMatcher<TResult> When(T1 value1, T2 value2, Func<TResult> callback)
                => When((a1, a2) => object.Equals(a1, value1) && object.Equals(a2, value2), (a1, a2) => callback());

            // RVA: 0x2215220
            public IResultMatcher<TResult> When(T1 value1, T2 value2, Func<T1, T2, TResult> callback)
                => When((a1, a2) => object.Equals(a1, value1) && object.Equals(a2, value2), callback);

            // RVA: 0x2215308
            public IResultMatcher<TResult> When(Func<T1, T2, bool> predicate, TResult result)
                => When(predicate, (a1, a2) => result);

            // RVA: 0x22153EC
            public IResultMatcher<TResult> When(Func<T1, T2, bool> predicate, Func<TResult> callback)
                => When(predicate, (a1, a2) => callback());

            // RVA: 0x22154D0
            public IResultMatcher<TResult> When(Func<T1, T2, bool> predicate, Func<T1, T2, TResult> callback)
            {
                Case.ValidateWhenArguments(predicate, callback);
                var copy = new List<Pair>(pairs) { new Pair(predicate, callback) };
                return new ResultMatcher<TResult>(copy, defaultCallback);
            }

            // RVA: 0x2215654
            public IResultMatcher<TResult> Default(TResult defaultResult)
                => Default((a1, a2) => defaultResult);

            // RVA: 0x2215728
            public IResultMatcher<TResult> Default(Func<TResult> defaultCallback)
                => Default((a1, a2) => defaultCallback());

            // RVA: 0x22157FC
            public IResultMatcher<TResult> Default(Func<T1, T2, TResult> defaultCallback)
                => new ResultMatcher<TResult>(pairs, defaultCallback);

            // RVA: 0x2215870
            public TResult Apply(T1 candidate1, T2 candidate2)
            {
                foreach (Pair pair in pairs)
                {
                    if (!pair.Predicate(candidate1, candidate2)) continue;
                    return pair.Callback(candidate1, candidate2);
                }
                return defaultCallback == null ? default(TResult) : defaultCallback(candidate1, candidate2);
            }
        }
    }

    public static partial class Case<T1, T2, T3> where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
    {
        public interface IApplyer<TResult>
        {
            TResult Apply(T1 candidate1, T2 candidate2, T3 candidate3);
        }

        public interface IResultMatcher<TResult> : IApplyer<TResult>
        {
            IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, TResult result);
            IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, Func<TResult> callback);
            IResultMatcher<TResult> When(T1 value, T2 value2, T3 value3, Func<T1, T2, T3, TResult> callback);
            IResultMatcher<TResult> When(Func<T1, T2, T3, bool> predicate, TResult result);
            IResultMatcher<TResult> When(Func<T1, T2, T3, bool> predicate, Func<TResult> calllback);
            IResultMatcher<TResult> When(Func<T1, T2, T3, bool> predicate, Func<T1, T2, T3, TResult> callback);
            IResultMatcher<TResult> Default(TResult defaultResult);
            IResultMatcher<TResult> Default(Func<TResult> defaultCallback);
            IResultMatcher<TResult> Default(Func<T1, T2, T3, TResult> defaultCallback);
        }

        public class ResultMatcher<TResult> : IResultMatcher<TResult>
        {
            private class Pair : Case.PairBase<Func<T1, T2, T3, bool>, Func<T1, T2, T3, TResult>>
            {
                // RVA: 0x22169C4
                public Pair(Func<T1, T2, T3, bool> predicate, Func<T1, T2, T3, TResult> callback) : base(predicate, callback) { }
            }

            private readonly List<Pair> pairs;
            private readonly Func<T1, T2, T3, TResult> defaultCallback;

            // RVA: 0x22175A0
            internal ResultMatcher() : this(new List<Pair>(), null) { }

            // RVA: 0x2217628
            private ResultMatcher(List<Pair> pairs, Func<T1, T2, T3, TResult> defaultCallback)
            {
                this.pairs = pairs;
                this.defaultCallback = defaultCallback;
            }

            // RVA: 0x22169E8
            public IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, TResult result)
                => When((a1, a2, a3) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3), (a1, a2, a3) => result);

            // RVA: 0x2216B24
            public IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, Func<TResult> callback)
                => When((a1, a2, a3) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3), (a1, a2, a3) => callback());

            // RVA: 0x2216C60
            public IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, Func<T1, T2, T3, TResult> callback)
                => When((a1, a2, a3) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3), callback);

            // RVA: 0x2216D58
            public IResultMatcher<TResult> When(Func<T1, T2, T3, bool> predicate, TResult result)
                => When(predicate, (a1, a2, a3) => result);

            // RVA: 0x2216E3C
            public IResultMatcher<TResult> When(Func<T1, T2, T3, bool> predicate, Func<TResult> callback)
                => When(predicate, (a1, a2, a3) => callback());

            // RVA: 0x2216F20
            public IResultMatcher<TResult> When(Func<T1, T2, T3, bool> predicate, Func<T1, T2, T3, TResult> callback)
            {
                Case.ValidateWhenArguments(predicate, callback);
                var copy = new List<Pair>(pairs) { new Pair(predicate, callback) };
                return new ResultMatcher<TResult>(copy, defaultCallback);
            }

            // RVA: 0x22170A4
            public IResultMatcher<TResult> Default(TResult defaultResult)
                => Default((a1, a2, a3) => defaultResult);

            // RVA: 0x2217178
            public IResultMatcher<TResult> Default(Func<TResult> defaultCallback)
                => Default((a1, a2, a3) => defaultCallback());

            // RVA: 0x221724C
            public IResultMatcher<TResult> Default(Func<T1, T2, T3, TResult> defaultCallback)
                => new ResultMatcher<TResult>(pairs, defaultCallback);

            // RVA: 0x22172C0
            public TResult Apply(T1 candidate1, T2 candidate2, T3 candidate3)
            {
                foreach (Pair pair in pairs)
                {
                    if (!pair.Predicate(candidate1, candidate2, candidate3)) continue;
                    return pair.Callback(candidate1, candidate2, candidate3);
                }
                return defaultCallback == null ? default(TResult) : defaultCallback(candidate1, candidate2, candidate3);
            }
        }
    }

    public static partial class Case<T1, T2, T3, T4> where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
    {
        public interface IApplyer<TResult>
        {
            TResult Apply(T1 candidate1, T2 candidate2, T3 candidate3, T4 candidate4);
        }

        public interface IResultMatcher<TResult> : IApplyer<TResult>
        {
            IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, T4 value4, TResult result);
            IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, T4 value4, Func<TResult> callback);
            IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, T4 value4, Func<T1, T2, T3, T4, TResult> callback);
            IResultMatcher<TResult> When(Func<T1, T2, T3, T4, bool> predicate, TResult result);
            IResultMatcher<TResult> When(Func<T1, T2, T3, T4, bool> predicate, Func<TResult> callback);
            IResultMatcher<TResult> When(Func<T1, T2, T3, T4, bool> predicate, Func<T1, T2, T3, T4, TResult> callback);
            IResultMatcher<TResult> Default(TResult defaultResult);
            IResultMatcher<TResult> Default(Func<TResult> defaultCallback);
            IResultMatcher<TResult> Default(Func<T1, T2, T3, T4, TResult> defaultCallback);
        }

        public class ResultMatcher<TResult> : IResultMatcher<TResult>
        {
            private class Pair : Case.PairBase<Func<T1, T2, T3, T4, bool>, Func<T1, T2, T3, T4, TResult>>
            {
                // RVA: 0x22184C8
                public Pair(Func<T1, T2, T3, T4, bool> predicate, Func<T1, T2, T3, T4, TResult> callback) : base(predicate, callback) { }
            }

            private readonly List<Pair> pairs;
            private readonly Func<T1, T2, T3, T4, TResult> defaultCallback;

            // RVA: 0x22190CC
            internal ResultMatcher() : this(new List<Pair>(), null) { }

            // RVA: 0x2219154
            private ResultMatcher(List<Pair> pairs, Func<T1, T2, T3, T4, TResult> defaultCallback)
            {
                this.pairs = pairs;
                this.defaultCallback = defaultCallback;
            }

            // RVA: 0x22184EC
            public IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, T4 value4, TResult result)
                => When((a1, a2, a3, a4) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3) && object.Equals(a4, value4), (a1, a2, a3, a4) => result);

            // RVA: 0x2218630
            public IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, T4 value4, Func<TResult> callback)
                => When((a1, a2, a3, a4) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3) && object.Equals(a4, value4), (a1, a2, a3, a4) => callback());

            // RVA: 0x2218774
            public IResultMatcher<TResult> When(T1 value1, T2 value2, T3 value3, T4 value4, Func<T1, T2, T3, T4, TResult> callback)
                => When((a1, a2, a3, a4) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3) && object.Equals(a4, value4), callback);

            // RVA: 0x2218870
            public IResultMatcher<TResult> When(Func<T1, T2, T3, T4, bool> predicate, TResult result)
                => When(predicate, (a1, a2, a3, a4) => result);

            // RVA: 0x2218954
            public IResultMatcher<TResult> When(Func<T1, T2, T3, T4, bool> predicate, Func<TResult> callback)
                => When(predicate, (a1, a2, a3, a4) => callback());

            // RVA: 0x2218A38
            public IResultMatcher<TResult> When(Func<T1, T2, T3, T4, bool> predicate, Func<T1, T2, T3, T4, TResult> callback)
            {
                Case.ValidateWhenArguments(predicate, callback);
                var copy = new List<Pair>(pairs) { new Pair(predicate, callback) };
                return new ResultMatcher<TResult>(copy, defaultCallback);
            }

            // RVA: 0x2218BBC
            public IResultMatcher<TResult> Default(TResult defaultResult)
                => Default((a1, a2, a3, a4) => defaultResult);

            // RVA: 0x2218C90
            public IResultMatcher<TResult> Default(Func<TResult> defaultCallback)
                => Default((a1, a2, a3, a4) => defaultCallback());

            // RVA: 0x2218D64
            public IResultMatcher<TResult> Default(Func<T1, T2, T3, T4, TResult> defaultCallback)
                => new ResultMatcher<TResult>(pairs, defaultCallback);

            // RVA: 0x2218DD8
            public TResult Apply(T1 candidate1, T2 candidate2, T3 candidate3, T4 candidate4)
            {
                foreach (Pair pair in pairs)
                {
                    if (!pair.Predicate(candidate1, candidate2, candidate3, candidate4)) continue;
                    return pair.Callback(candidate1, candidate2, candidate3, candidate4);
                }
                return defaultCallback == null ? default(TResult) : defaultCallback(candidate1, candidate2, candidate3, candidate4);
            }
        }
    }
}
