// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jackpot.Extensions.TupleExtensions
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Jackpot.Extensions
{
    public static class TupleExtensions
    {

        public static void Unpack<T1>(this Tuple<T1> self, Action<T1> action)
        {
            action(self.Item1);
        }

        public static TResult Unpack<T1, TResult>(this Tuple<T1> self, Func<T1, TResult> func)
        {
            return func(self.Item1);
        }

        public static void Unpack<T1, T2>(this Tuple<T1, T2> self, Action<T1, T2> action)
        {
            action(self.Item1, self.Item2);
        }

        public static TResult Unpack<T1, T2, TResult>(this Tuple<T1, T2> self, Func<T1, T2, TResult> func)
        {
            return func(self.Item1, self.Item2);
        }

        public static void Unpack<T1, T2, T3>(this Tuple<T1, T2, T3> self, Action<T1, T2, T3> action)
        {
            action(self.Item1, self.Item2, self.Item3);
        }

        public static TResult Unpack<T1, T2, T3, TResult>(this Tuple<T1, T2, T3> self, Func<T1, T2, T3, TResult> func)
        {
            return func(self.Item1, self.Item2, self.Item3);
        }

        public static void Unpack<T1, T2, T3, T4>(this Tuple<T1, T2, T3, T4> self, Action<T1, T2, T3, T4> action)
        {
            action(self.Item1, self.Item2, self.Item3, self.Item4);
        }

        public static TResult Unpack<T1, T2, T3, T4, TResult>(this Tuple<T1, T2, T3, T4> self, Func<T1, T2, T3, T4, TResult> func)
        {
            return func(self.Item1, self.Item2, self.Item3, self.Item4);
        }

        public static void Unpack<T1, T2, T3, T4, T5>(this Tuple<T1, T2, T3, T4, T5> self, Action<T1, T2, T3, T4, T5> action)
        {
            action(self.Item1, self.Item2, self.Item3, self.Item4, self.Item5);
        }

        public static TResult Unpack<T1, T2, T3, T4, T5, TResult>(this Tuple<T1, T2, T3, T4, T5> self, Func<T1, T2, T3, T4, T5, TResult> func)
        {
            return func(self.Item1, self.Item2, self.Item3, self.Item4, self.Item5);
        }

        public static void Unpack<T1, T2, T3, T4, T5, T6>(this Tuple<T1, T2, T3, T4, T5, T6> self, Action<T1, T2, T3, T4, T5, T6> action)
        {
            action(self.Item1, self.Item2, self.Item3, self.Item4, self.Item5, self.Item6);
        }

        public static TResult Unpack<T1, T2, T3, T4, T5, T6, TResult>(this Tuple<T1, T2, T3, T4, T5, T6> self, Func<T1, T2, T3, T4, T5, T6, TResult> func)
        {
            return func(self.Item1, self.Item2, self.Item3, self.Item4, self.Item5, self.Item6);
        }

        public static void Unpack<T1, T2, T3, T4, T5, T6, T7>(this Tuple<T1, T2, T3, T4, T5, T6, T7> self, Action<T1, T2, T3, T4, T5, T6, T7> action)
        {
            action(self.Item1, self.Item2, self.Item3, self.Item4, self.Item5, self.Item6, self.Item7);
        }

        public static TResult Unpack<T1, T2, T3, T4, T5, T6, T7, TResult>(this Tuple<T1, T2, T3, T4, T5, T6, T7> self, Func<T1, T2, T3, T4, T5, T6, T7, TResult> func)
        {
            return func(self.Item1, self.Item2, self.Item3, self.Item4, self.Item5, self.Item6, self.Item7);
        }

        public static void Unpack<T1, T2, T3, T4, T5, T6, T7, TRest>(this Tuple<T1, T2, T3, T4, T5, T6, T7, TRest> self, Action<T1, T2, T3, T4, T5, T6, T7, TRest> action)
        {
            action(self.Item1, self.Item2, self.Item3, self.Item4, self.Item5, self.Item6, self.Item7, self.Rest);
        }

        public static TResult Unpack<T1, T2, T3, T4, T5, T6, T7, TRest, TResult>(this Tuple<T1, T2, T3, T4, T5, T6, T7, TRest> self, Func<T1, T2, T3, T4, T5, T6, T7, TRest, TResult> func)
        {
            return func(self.Item1, self.Item2, self.Item3, self.Item4, self.Item5, self.Item6, self.Item7, self.Rest);
        }
    }
}
