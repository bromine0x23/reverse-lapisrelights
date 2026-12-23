// <copyright file="AchievementManager.cs" company="Google Inc.">
// Copyright (C) 2014 Google Inc.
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

    internal static class AchievementManager
    {
        internal delegate void FetchAllCallback(/* from(AchievementManager_FetchAllResponse_t) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void FetchCallback(/* from(AchievementManager_FetchResponse_t) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void ShowAllUICallback(/* from(UIStatus_t) */
        CommonErrorStatus.UIStatus arg0, /* from(void *) */
        IntPtr arg1);
        // RVA: 0x193C7E0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AchievementManager_FetchAll(HandleRef self, /* from(DataSource_t) */
        Types.DataSource data_source, /* from(AchievementManager_FetchAllCallback_t) */
        FetchAllCallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x193C890
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AchievementManager_Reveal(HandleRef self, /* from(char const *) */
        string achievement_id);
        // RVA: 0x193C934
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AchievementManager_Unlock(HandleRef self, /* from(char const *) */
        string achievement_id);
        // RVA: 0x193C9D8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AchievementManager_ShowAllUI(HandleRef self, /* from(AchievementManager_ShowAllUICallback_t) */
        ShowAllUICallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x193CA78
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AchievementManager_SetStepsAtLeast(HandleRef self, /* from(char const *) */
        string achievement_id, /* from(uint32_t) */
        uint steps);
        // RVA: 0x193CB24
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AchievementManager_Increment(HandleRef self, /* from(char const *) */
        string achievement_id, /* from(uint32_t) */
        uint steps);
        // RVA: 0x193CBD0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AchievementManager_Fetch(HandleRef self, /* from(DataSource_t) */
        Types.DataSource data_source, /* from(char const *) */
        string achievement_id, /* from(AchievementManager_FetchCallback_t) */
        FetchCallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x193CC9C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AchievementManager_FetchAllResponse_Dispose(HandleRef self);
        // RVA: 0x193CD1C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ResponseStatus_t) */ CommonErrorStatus.ResponseStatus AchievementManager_FetchAllResponse_GetStatus(HandleRef self);
        // RVA: 0x193CD9C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr AchievementManager_FetchAllResponse_GetData_Length(HandleRef self);
        // RVA: 0x193CE1C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(Achievement_t) */ IntPtr AchievementManager_FetchAllResponse_GetData_GetElement(HandleRef self, /* from(size_t) */
        UIntPtr index);
        // RVA: 0x193CEAC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void AchievementManager_FetchResponse_Dispose(HandleRef self);
        // RVA: 0x193CF2C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ResponseStatus_t) */ CommonErrorStatus.ResponseStatus AchievementManager_FetchResponse_GetStatus(HandleRef self);
        // RVA: 0x193CFAC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(Achievement_t) */ IntPtr AchievementManager_FetchResponse_GetData(HandleRef self);
    }
}
