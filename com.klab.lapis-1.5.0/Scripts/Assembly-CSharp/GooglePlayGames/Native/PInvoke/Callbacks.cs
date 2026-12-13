// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.Callbacks
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Collections;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
    internal static class Callbacks
    {
        internal delegate void ShowUICallbackInternal(CommonErrorStatus.UIStatus status, IntPtr data);

        internal enum Type
        {
            Permanent,
            Temporary
        }

        internal static readonly Action<CommonErrorStatus.UIStatus> NoopUICallback = status =>
            Logger.d("Received UI callback: " + status);

        // RVA: 0x1C76A5C
        static Callbacks() { }

        internal static IntPtr ToIntPtr<T>(Action<T> callback, Func<IntPtr, T> conversionFunction)
            where T : BaseReferenceHolder
        {
            if (callback == null) return IntPtr.Zero;

            Action<IntPtr> callbackPtr = ptr =>
            {
                T converted = conversionFunction(ptr);
                callback(converted);
            };
            return ToIntPtr(callbackPtr);
        }

        internal static IntPtr ToIntPtr<T, P>(Action<T, P> callback, Func<IntPtr, P> conversionFunction)
            where P : BaseReferenceHolder
        {
            if (callback == null) return IntPtr.Zero;

            Action<IntPtr, IntPtr> callbackPtr = (param1, param2) =>
            {
                P converted = conversionFunction(param2);
                callback((T)(object)param1, converted);
            };
            return ToIntPtr(callbackPtr);
        }

        // RVA: 0x1C75048
        internal static IntPtr ToIntPtr(Delegate callback)
        {
            if (callback == null) return IntPtr.Zero;
            GCHandle handle = GCHandle.Alloc(callback, GCHandleType.Normal);
            return GCHandle.ToIntPtr(handle);
        }

        internal static T IntPtrToTempCallback<T>(IntPtr handle) where T : class
        {
            return IntPtrToCallback<T>(handle, true);
        }

        private static T IntPtrToCallback<T>(IntPtr handle, bool unpinHandle) where T : class
        {
            if (PInvokeUtilities.IsNull(handle)) return null;

            GCHandle gcHandle = GCHandle.FromIntPtr(handle);
            T result = gcHandle.Target as T;
            if (unpinHandle) gcHandle.Free();
            return result;
        }

        internal static T IntPtrToPermanentCallback<T>(IntPtr handle) where T : class
        {
            return IntPtrToCallback<T>(handle, false);
        }

        // RVA: 0x1C767C0
        internal static void InternalShowUICallback(CommonErrorStatus.UIStatus status, IntPtr data)
        {
            if (PInvokeUtilities.IsNull(data)) return;

            Action<CommonErrorStatus.UIStatus> callback =
                IntPtrToTempCallback<Action<CommonErrorStatus.UIStatus>>(data);
            callback?.Invoke(status);
        }

        // RVA: 0x1C751E0
        internal static void PerformInternalCallback(string callbackName, Type callbackType,
            IntPtr response, IntPtr userData)
        {
            Logger.d("Entering internal callback for " + callbackName);

            Action<IntPtr> callback = callbackType == Type.Permanent
                ? IntPtrToPermanentCallback<Action<IntPtr>>(userData)
                : IntPtrToTempCallback<Action<IntPtr>>(userData);

            if (callback == null) return;

            try
            {
                callback(response);
            }
            catch (Exception ex)
            {
                Logger.e("Error encountered executing " + callbackName + ". " +
                         "Smothering to avoid passing exception into Native: " + ex);
            }
        }

        internal static void PerformInternalCallback<T>(string callbackName, Type callbackType,
            T param1, IntPtr param2, IntPtr userData)
        {
            Logger.d("Entering internal callback for " + callbackName);

            Action<T, IntPtr> callback = callbackType == Type.Permanent
                ? IntPtrToPermanentCallback<Action<T, IntPtr>>(userData)
                : IntPtrToTempCallback<Action<T, IntPtr>>(userData);

            if (callback == null) return;

            try
            {
                callback(param1, param2);
            }
            catch (Exception ex)
            {
                Logger.e("Error encountered executing " + callbackName + ". " +
                         "Smothering to avoid passing exception into Native: " + ex);
            }
        }

        internal static Action<T> AsOnGameThreadCallback<T>(Action<T> toInvokeOnGameThread)
        {
            if (toInvokeOnGameThread == null) return null;

            return result => PlayGamesHelperObject.RunOnGameThread(() => toInvokeOnGameThread(result));
        }

        internal static Action<T1, T2> AsOnGameThreadCallback<T1, T2>(
            Action<T1, T2> toInvokeOnGameThread)
        {
            if (toInvokeOnGameThread == null) return null;

            return (result1, result2) => PlayGamesHelperObject.RunOnGameThread(
                () => toInvokeOnGameThread(result1, result2));
        }

        // RVA: 0x1C6F630
        internal static void AsCoroutine(IEnumerator routine)
        {
            PlayGamesHelperObject.RunCoroutine(routine);
        }

        // RVA: 0x1C76980
        internal static byte[] IntPtrAndSizeToByteArray(IntPtr data, UIntPtr dataLength)
        {
            int length = (int)dataLength.ToUInt32();
            byte[] bytes = new byte[length];
            if (length > 0) Marshal.Copy(data, bytes, 0, length);
            return bytes;
        }
    }
}
