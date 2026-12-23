// Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
// Jackpot.Case：CLR 嵌套类型与约束取自 DummyDll，注释列出 ARM64 泛型实例。
using System;
using System.Collections.Generic;

namespace Jackpot
{
    public static partial class Case<T1> where T1 : IEquatable<T1>
    {
        public interface IApplyer
        {
            void Apply(T1 candidate1);
        }

        public interface IMatcher : IApplyer
        {
            IMatcher When(T1 value, Action callback);
            IMatcher When(T1 value, Action<T1> callback);
            IMatcher When(Func<T1, bool> predicate, Action callback);
            IMatcher When(Func<T1, bool> predicate, Action<T1> callback);
            IMatcher Default(Action defaultCallback);
            IMatcher Default(Action<T1> defaultCallback);
        }

        public class ActionMatcher : IMatcher
        {
            private class Pair : Case.PairBase<Func<T1, bool>, Action<T1>>
            {
                // RVA: 0x2212040
                public Pair(Func<T1, bool> predicate, Action<T1> callback) : base(predicate, callback) { }
            }

            private readonly List<Pair> pairs;
            private readonly Action<T1> defaultCallback;

            // RVA: 0x22128A8
            internal ActionMatcher() : this(new List<Pair>(), null) { }

            // RVA: 0x2212930
            private ActionMatcher(List<Pair> pairs, Action<T1> defaultCallback)
            {
                this.pairs = pairs;
                this.defaultCallback = defaultCallback;
            }

            // RVA: 0x2212064
            public IMatcher When(T1 value, Action callback)
                => When((a1) => object.Equals(a1, value), (a1) => callback());

            // RVA: 0x221218C
            public IMatcher When(T1 value, Action<T1> callback)
                => When((a1) => object.Equals(a1, value), callback);

            // RVA: 0x2212270
            public IMatcher When(Func<T1, bool> predicate, Action callback)
                => When(predicate, (a1) => callback());

            // RVA: 0x2212354
            public IMatcher When(Func<T1, bool> predicate, Action<T1> callback)
            {
                Case.ValidateWhenArguments(predicate, callback);
                var copy = new List<Pair>(pairs) { new Pair(predicate, callback) };
                return new ActionMatcher(copy, defaultCallback);
            }

            // RVA: 0x22124D8
            public IMatcher Default(Action defaultCallback)
                => Default((a1) => defaultCallback());

            // RVA: 0x22125AC
            public IMatcher Default(Action<T1> defaultCallback)
                => new ActionMatcher(pairs, defaultCallback);

            // RVA: 0x2212620
            public void Apply(T1 candidate1)
            {
                foreach (Pair pair in pairs)
                {
                    if (!pair.Predicate(candidate1)) continue;
                    pair.Callback(candidate1);
                    return;
                }
                defaultCallback?.Invoke(candidate1);
            }
        }
    }

    public static partial class Case<T1, T2> where T1 : IEquatable<T1> where T2 : IEquatable<T2>
    {
        public interface IApplyer
        {
            void Apply(T1 candidate1, T2 candidate2);
        }

        public interface IMatcher : IApplyer
        {
            IMatcher When(T1 value1, T2 value2, Action callback);
            IMatcher When(T1 value1, T2 value2, Action<T1, T2> callback);
            IMatcher When(Func<T1, T2, bool> predicate, Action callback);
            IMatcher When(Func<T1, T2, bool> predicate, Action<T1, T2> callback);
            IMatcher Default(Action defaultCallback);
            IMatcher Default(Action<T1, T2> defaultCallback);
        }

        public class ActionMatcher : IMatcher
        {
            private class Pair : Case.PairBase<Func<T1, T2, bool>, Action<T1, T2>>
            {
                // RVA: 0x2213ABC, 0x2213AE0
                public Pair(Func<T1, T2, bool> predicate, Action<T1, T2> callback) : base(predicate, callback) { }
            }

            private readonly List<Pair> pairs;
            private readonly Action<T1, T2> defaultCallback;

            // RVA: 0x2214370, 0x2214CA0
            internal ActionMatcher() : this(new List<Pair>(), null) { }

            // RVA: 0x22143F8, 0x2214D28
            private ActionMatcher(List<Pair> pairs, Action<T1, T2> defaultCallback)
            {
                this.pairs = pairs;
                this.defaultCallback = defaultCallback;
            }

            // RVA: 0x2213B04, 0x2214438
            public IMatcher When(T1 value1, T2 value2, Action callback)
                => When((a1, a2) => object.Equals(a1, value1) && object.Equals(a2, value2), (a1, a2) => callback());

            // RVA: 0x2213C34, 0x2214568
            public IMatcher When(T1 value1, T2 value2, Action<T1, T2> callback)
                => When((a1, a2) => object.Equals(a1, value1) && object.Equals(a2, value2), callback);

            // RVA: 0x2213D20, 0x2214650
            public IMatcher When(Func<T1, T2, bool> predicate, Action callback)
                => When(predicate, (a1, a2) => callback());

            // RVA: 0x2213E04, 0x2214734
            public IMatcher When(Func<T1, T2, bool> predicate, Action<T1, T2> callback)
            {
                Case.ValidateWhenArguments(predicate, callback);
                var copy = new List<Pair>(pairs) { new Pair(predicate, callback) };
                return new ActionMatcher(copy, defaultCallback);
            }

            // RVA: 0x2213F88, 0x22148B8
            public IMatcher Default(Action defaultCallback)
                => Default((a1, a2) => defaultCallback());

            // RVA: 0x221405C, 0x221498C
            public IMatcher Default(Action<T1, T2> defaultCallback)
                => new ActionMatcher(pairs, defaultCallback);

            // RVA: 0x22140D0, 0x2214A00
            public void Apply(T1 candidate1, T2 candidate2)
            {
                foreach (Pair pair in pairs)
                {
                    if (!pair.Predicate(candidate1, candidate2)) continue;
                    pair.Callback(candidate1, candidate2);
                    return;
                }
                defaultCallback?.Invoke(candidate1, candidate2);
            }
        }
    }

    public static partial class Case<T1, T2, T3> where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
    {
        public interface IApplyer
        {
            void Apply(T1 candidate1, T2 candidate2, T3 candidate3);
        }

        public interface IMatcher : IApplyer
        {
            IMatcher When(T1 value1, T2 value2, T3 value3, Action callback);
            IMatcher When(T1 value1, T2 value2, T3 value3, Action<T1, T2, T3> callback);
            IMatcher When(Func<T1, T2, T3, bool> predicate, Action callback);
            IMatcher When(Func<T1, T2, T3, bool> predicate, Action<T1, T2, T3> callback);
            IMatcher Default(Action defaultCallback);
            IMatcher Default(Action<T1, T2, T3> defaultCallback);
        }

        public class ActionMatcher : IMatcher
        {
            private class Pair : Case.PairBase<Func<T1, T2, T3, bool>, Action<T1, T2, T3>>
            {
                // RVA: 0x2215DA4
                public Pair(Func<T1, T2, T3, bool> predicate, Action<T1, T2, T3> callback) : base(predicate, callback) { }
            }

            private readonly List<Pair> pairs;
            private readonly Action<T1, T2, T3> defaultCallback;

            // RVA: 0x221665C
            internal ActionMatcher() : this(new List<Pair>(), null) { }

            // RVA: 0x22166E4
            private ActionMatcher(List<Pair> pairs, Action<T1, T2, T3> defaultCallback)
            {
                this.pairs = pairs;
                this.defaultCallback = defaultCallback;
            }

            // RVA: 0x2215DC8
            public IMatcher When(T1 value1, T2 value2, T3 value3, Action callback)
                => When((a1, a2, a3) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3), (a1, a2, a3) => callback());

            // RVA: 0x2215F04
            public IMatcher When(T1 value1, T2 value2, T3 value3, Action<T1, T2, T3> callback)
                => When((a1, a2, a3) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3), callback);

            // RVA: 0x2215FFC
            public IMatcher When(Func<T1, T2, T3, bool> predicate, Action callback)
                => When(predicate, (a1, a2, a3) => callback());

            // RVA: 0x22160E0
            public IMatcher When(Func<T1, T2, T3, bool> predicate, Action<T1, T2, T3> callback)
            {
                Case.ValidateWhenArguments(predicate, callback);
                var copy = new List<Pair>(pairs) { new Pair(predicate, callback) };
                return new ActionMatcher(copy, defaultCallback);
            }

            // RVA: 0x2216264
            public IMatcher Default(Action defaultCallback)
                => Default((a1, a2, a3) => defaultCallback());

            // RVA: 0x2216338
            public IMatcher Default(Action<T1, T2, T3> defaultCallback)
                => new ActionMatcher(pairs, defaultCallback);

            // RVA: 0x22163AC
            public void Apply(T1 candidate1, T2 candidate2, T3 candidate3)
            {
                foreach (Pair pair in pairs)
                {
                    if (!pair.Predicate(candidate1, candidate2, candidate3)) continue;
                    pair.Callback(candidate1, candidate2, candidate3);
                    return;
                }
                defaultCallback?.Invoke(candidate1, candidate2, candidate3);
            }
        }
    }

    public static partial class Case<T1, T2, T3, T4> where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3> where T4 : IEquatable<T4>
    {
        public interface IApplyer
        {
            void Apply(T1 candidate1, T2 candidate2, T3 candidate3, T4 candidate4);
        }

        public interface IMatcher : IApplyer
        {
            IMatcher When(T1 value1, T2 value2, T3 value3, T4 value4, Action callback);
            IMatcher When(T1 value1, T2 value2, T3 value3, T4 value4, Action<T1, T2, T3, T4> callback);
            IMatcher When(Func<T1, T2, T3, T4, bool> predicate, Action callback);
            IMatcher When(Func<T1, T2, T3, T4, bool> predicate, Action<T1, T2, T3, T4> callback);
            IMatcher Default(Action defaultCallback);
            IMatcher Default(Action<T1, T2, T3, T4> defaultCallback);
        }

        public class ActionMatcher : IMatcher
        {
            private class Pair : Case.PairBase<Func<T1, T2, T3, T4, bool>, Action<T1, T2, T3, T4>>
            {
                // RVA: 0x221783C
                public Pair(Func<T1, T2, T3, T4, bool> predicate, Action<T1, T2, T3, T4> callback) : base(predicate, callback) { }
            }

            private readonly List<Pair> pairs;
            private readonly Action<T1, T2, T3, T4> defaultCallback;

            // RVA: 0x2218118
            internal ActionMatcher() : this(new List<Pair>(), null) { }

            // RVA: 0x22181A0
            private ActionMatcher(List<Pair> pairs, Action<T1, T2, T3, T4> defaultCallback)
            {
                this.pairs = pairs;
                this.defaultCallback = defaultCallback;
            }

            // RVA: 0x2217860
            public IMatcher When(T1 value1, T2 value2, T3 value3, T4 value4, Action callback)
                => When((a1, a2, a3, a4) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3) && object.Equals(a4, value4), (a1, a2, a3, a4) => callback());

            // RVA: 0x22179A4
            public IMatcher When(T1 value1, T2 value2, T3 value3, T4 value4, Action<T1, T2, T3, T4> callback)
                => When((a1, a2, a3, a4) => object.Equals(a1, value1) && object.Equals(a2, value2) && object.Equals(a3, value3) && object.Equals(a4, value4), callback);

            // RVA: 0x2217AA0
            public IMatcher When(Func<T1, T2, T3, T4, bool> predicate, Action callback)
                => When(predicate, (a1, a2, a3, a4) => callback());

            // RVA: 0x2217B84
            public IMatcher When(Func<T1, T2, T3, T4, bool> predicate, Action<T1, T2, T3, T4> callback)
            {
                Case.ValidateWhenArguments(predicate, callback);
                var copy = new List<Pair>(pairs) { new Pair(predicate, callback) };
                return new ActionMatcher(copy, defaultCallback);
            }

            // RVA: 0x2217D08
            public IMatcher Default(Action defaultCallback)
                => Default((a1, a2, a3, a4) => defaultCallback());

            // RVA: 0x2217DDC
            public IMatcher Default(Action<T1, T2, T3, T4> defaultCallback)
                => new ActionMatcher(pairs, defaultCallback);

            // RVA: 0x2217E50
            public void Apply(T1 candidate1, T2 candidate2, T3 candidate3, T4 candidate4)
            {
                foreach (Pair pair in pairs)
                {
                    if (!pair.Predicate(candidate1, candidate2, candidate3, candidate4)) continue;
                    pair.Callback(candidate1, candidate2, candidate3, candidate4);
                    return;
                }
                defaultCallback?.Invoke(candidate1, candidate2, candidate3, candidate4);
            }
        }
    }

    internal static partial class Case
    {
        // RVA: 0x1789578
        internal static void ValidateWhenArguments(object predicate, object callback)
        {
            if (predicate == null)
            {
                throw new ArgumentNullException("predicate");
            }

            if (callback == null)
            {
                throw new ArgumentNullException("callback");
            }
        }

        // RVA: 0x1789624
        static Case()
        {
        }
    }
}
