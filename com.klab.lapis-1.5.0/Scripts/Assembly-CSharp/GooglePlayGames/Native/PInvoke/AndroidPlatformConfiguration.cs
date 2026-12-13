// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.AndroidPlatformConfiguration
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using NativeConfig = GooglePlayGames.Native.Cwrapper.AndroidPlatformConfiguration;

namespace GooglePlayGames.Native.PInvoke
{
    internal sealed class AndroidPlatformConfiguration : PlatformConfiguration
    {
        private delegate void IntentHandlerInternal(IntPtr intent, IntPtr userData);

        // RVA: 0x1C75EC8
        private AndroidPlatformConfiguration(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C75F40
        internal void SetActivity(IntPtr activity)
        {
            NativeConfig.AndroidPlatformConfiguration_SetActivity(SelfPtr(), activity);
        }

        // RVA: 0x1C75F68
        internal void SetOptionalIntentHandlerForUI(Action<IntPtr> intentHandler)
        {
            NativeConfig.AndroidPlatformConfiguration_SetOptionalIntentHandlerForUI(SelfPtr(),
                InternalIntentHandler, Callbacks.ToIntPtr(intentHandler));
        }

        // RVA: 0x1C76040
        internal void SetOptionalViewForPopups(IntPtr view)
        {
            NativeConfig.AndroidPlatformConfiguration_SetOptionalViewForPopups(SelfPtr(), view);
        }

        // RVA: 0x1C76068
        protected override void CallDispose(HandleRef selfPointer)
        {
            NativeConfig.AndroidPlatformConfiguration_Dispose(selfPointer);
        }

        // RVA: 0x1C75E44
        private static void InternalIntentHandler(IntPtr intent, IntPtr userData)
        {
            Action<IntPtr> callback = Callbacks.IntPtrToTempCallback<Action<IntPtr>>(userData);
            callback?.Invoke(intent);
        }

        // RVA: 0x1C76078
        internal static AndroidPlatformConfiguration Create()
        {
            return new AndroidPlatformConfiguration(NativeConfig.AndroidPlatformConfiguration_Construct());
        }
    }
}
