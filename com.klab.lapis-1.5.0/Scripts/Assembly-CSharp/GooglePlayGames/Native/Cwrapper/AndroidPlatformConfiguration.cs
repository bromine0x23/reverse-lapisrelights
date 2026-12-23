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

namespace GooglePlayGames.Native.Cwrapper
{
    using System;
    using System.Runtime.InteropServices;

    internal static class AndroidPlatformConfiguration
    {
        internal delegate void IntentHandler(/* from(jobject) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void OnLaunchedWithSnapshotCallback(/* from(SnapshotMetadata_t) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void OnLaunchedWithQuestCallback(/* from(Quest_t) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        // RVA: 0x2DD7854
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AndroidPlatformConfiguration_SetOnLaunchedWithSnapshot(HandleRef self, /* from(AndroidPlatformConfiguration_OnLaunchedWithSnapshotCallback_t) */
        OnLaunchedWithSnapshotCallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x2DD78F4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(AndroidPlatformConfiguration_t) */ IntPtr AndroidPlatformConfiguration_Construct();
        // RVA: 0x2DD7968
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AndroidPlatformConfiguration_SetOptionalIntentHandlerForUI(HandleRef self, /* from(AndroidPlatformConfiguration_IntentHandler_t) */
        IntentHandler intent_handler, /* from(void *) */
        IntPtr intent_handler_arg);
        // RVA: 0x2DD7A08
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AndroidPlatformConfiguration_Dispose(HandleRef self);
        // RVA: 0x2DD7A88
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool AndroidPlatformConfiguration_Valid(HandleRef self);
        // RVA: 0x2DD7B10
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AndroidPlatformConfiguration_SetActivity(HandleRef self, /* from(jobject) */
        IntPtr android_app_activity);
        // RVA: 0x2DD7BA0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AndroidPlatformConfiguration_SetOnLaunchedWithQuest(HandleRef self, /* from(AndroidPlatformConfiguration_OnLaunchedWithQuestCallback_t) */
        OnLaunchedWithQuestCallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x2DD7C40
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AndroidPlatformConfiguration_SetOptionalViewForPopups(HandleRef self, /* from (jobject) */
        IntPtr android_view);
    }
}
