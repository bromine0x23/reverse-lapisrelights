// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.PInvokeUtilities
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.PInvoke
{
    internal static class PInvokeUtilities
    {
        internal delegate UIntPtr OutStringMethod([In][Out] byte[] out_bytes, UIntPtr out_size);
        internal delegate UIntPtr OutMethod<T>([In][Out] T[] out_bytes, UIntPtr out_size);

        private static readonly DateTime UnixEpoch;

        // RVA: 0x1C764EC
        internal static HandleRef CheckNonNull(HandleRef reference)
        {
            if (IsNull(reference))
            {
                throw new InvalidOperationException("Null native handle.");
            }
            return reference;
        }

        // RVA: 0x1C76488
        internal static bool IsNull(HandleRef reference)
        {
            return IsNull(reference.Handle);
        }

        // RVA: 0x1C7BC8C
        internal static bool IsNull(IntPtr pointer)
        {
            return pointer.Equals(IntPtr.Zero);
        }

        // RVA: 0x1C80024
        internal static DateTime FromMillisSinceUnixEpoch(long millisSinceEpoch)
        {
            return UnixEpoch.Add(TimeSpan.FromMilliseconds(millisSinceEpoch));
        }

        // RVA: 0x1C7B828
        internal static string OutParamsToString(OutStringMethod outStringMethod)
        {
            UIntPtr size = outStringMethod(null, UIntPtr.Zero);
            int length = (int)size.ToUInt32();
            if (length <= 0) return string.Empty;

            byte[] bytes = new byte[length];
            outStringMethod(bytes, size);
            return Encoding.UTF8.GetString(bytes, 0, length - 1);
        }

        internal static T[] OutParamsToArray<T>(OutMethod<T> outMethod)
        {
            UIntPtr size = outMethod(null, UIntPtr.Zero);
            int length = (int)size.ToUInt32();
            T[] array = new T[length];
            if (length > 0) outMethod(array, size);
            return array;
        }

        internal static IEnumerable<T> ToEnumerable<T>(UIntPtr size, Func<UIntPtr, T> getElement)
        {
            for (ulong i = 0; i < size.ToUInt64(); i++)
            {
                yield return getElement(new UIntPtr(i));
            }
        }

        internal static IEnumerator<T> ToEnumerator<T>(UIntPtr size, Func<UIntPtr, T> getElement)
        {
            return ToEnumerable(size, getElement).GetEnumerator();
        }

        internal static UIntPtr ArrayToSizeT<T>(T[] array)
        {
            return new UIntPtr((uint)array.Length);
        }

        // RVA: 0x1C82C10
        internal static long ToMilliseconds(TimeSpan span)
        {
            double millis = span.TotalMilliseconds;
            if (millis > long.MaxValue) return long.MaxValue;
            if (millis < long.MinValue) return long.MinValue;
            return Convert.ToInt64(millis);
        }

        // RVA: 0x1C82CCC
        static PInvokeUtilities()
        {
            UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        }
    }
}
