// <copyright file="AndroidPlatformConfiguration.cs" company="Google Inc.">
// Copyright (C) 2014 Google Inc. All Rights Reserved.
//
//  Licensed under the Apache License, Version 2.0 (the "License");
//  you may not use this file except in compliance with the License.
//  You may obtain a copy of the License at
//
//  http://www.apache.org/licenses/LICENSE-2.0
//
//  Unless required by applicable law or agreed to in writing, software
//  distributed under the License is distributed on an "AS IS" BASIS,
//  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//  See the License for the specific language governing permissions and
//    limitations under the License.
// </copyright>
// Lapis 1.5.0: Android, GameInfo and RVA annotations adapted from GPGS cddb95f.

namespace GooglePlayGames.Native.PInvoke
{
    using System;
    using System.Runtime.InteropServices;
    using GooglePlayGames.Native.Cwrapper;
    using GooglePlayGames.OurUtils;
    using C = GooglePlayGames.Native.Cwrapper.AndroidPlatformConfiguration;

    sealed class AndroidPlatformConfiguration : PlatformConfiguration
    {
        private delegate void IntentHandlerInternal(IntPtr intent, IntPtr userData);
        // RVA: 0x1C75EC8
        private AndroidPlatformConfiguration(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C75F40
        internal void SetActivity(System.IntPtr activity)
        {
            C.AndroidPlatformConfiguration_SetActivity(SelfPtr(), activity);
        }

        // RVA: 0x1C75F68
        internal void SetOptionalIntentHandlerForUI(Action<IntPtr> intentHandler)
        {
            Misc.CheckNotNull(intentHandler);
            C.AndroidPlatformConfiguration_SetOptionalIntentHandlerForUI(SelfPtr(), InternalIntentHandler, Callbacks.ToIntPtr(intentHandler));
        }

        // RVA: 0x1C76040
        internal void SetOptionalViewForPopups(IntPtr view)
        {
            C.AndroidPlatformConfiguration_SetOptionalViewForPopups(SelfPtr(), view);
        }

        // RVA: 0x1C76068
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.AndroidPlatformConfiguration_Dispose(selfPointer);
        }

        // RVA: 0x1C75E44
        [AOT.MonoPInvokeCallback(typeof(IntentHandlerInternal))]
        private static void InternalIntentHandler(IntPtr intent, IntPtr userData)
        {
            Callbacks.PerformInternalCallback("AndroidPlatformConfiguration#InternalIntentHandler", Callbacks.Type.Permanent, intent, userData);
        }

        // RVA: 0x1C76078
        internal static AndroidPlatformConfiguration Create()
        {
            IntPtr p = C.AndroidPlatformConfiguration_Construct();
            return new AndroidPlatformConfiguration(p);
        }
    }
}
