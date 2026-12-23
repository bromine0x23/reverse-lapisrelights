// <copyright file="AchievementManager.cs" company="Google Inc.">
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
    using System.Collections.Generic;
    using GooglePlayGames.OurUtils;
    using GooglePlayGames.Native.Cwrapper;
    using C = GooglePlayGames.Native.Cwrapper.AchievementManager;

    internal class AchievementManager
    {
        private readonly GameServices mServices;
        // RVA: 0x1C74EF4
        internal AchievementManager(GameServices services)
        {
            mServices = Misc.CheckNotNull(services);
        }

        // RVA: 0x1C74F64
        internal void ShowAllUI(Action<CommonErrorStatus.UIStatus> callback)
        {
            Misc.CheckNotNull(callback);
            C.AchievementManager_ShowAllUI(mServices.AsHandle(), Callbacks.InternalShowUICallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x1C750B0
        internal void FetchAll(Action<FetchAllResponse> callback)
        {
            Misc.CheckNotNull(callback);
            C.AchievementManager_FetchAll(mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, InternalFetchAllCallback, Callbacks.ToIntPtr<FetchAllResponse>(callback, FetchAllResponse.FromPointer));
        }

        // RVA: 0x1C74DEC
        [AOT.MonoPInvokeCallback(typeof(C.FetchAllCallback))]
        private static void InternalFetchAllCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("AchievementManager#InternalFetchAllCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C754A4
        internal void Fetch(string achId, Action<FetchResponse> callback)
        {
            Misc.CheckNotNull(achId);
            Misc.CheckNotNull(callback);
            C.AchievementManager_Fetch(mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, achId, InternalFetchCallback, Callbacks.ToIntPtr<FetchResponse>(callback, FetchResponse.FromPointer));
        }

        // RVA: 0x1C74E70
        [AOT.MonoPInvokeCallback(typeof(C.FetchCallback))]
        private static void InternalFetchCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("AchievementManager#InternalFetchCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C755F0
        internal void Increment(string achievementId, uint numSteps)
        {
            Misc.CheckNotNull(achievementId);
            C.AchievementManager_Increment(mServices.AsHandle(), achievementId, numSteps);
        }

        // RVA: 0x1C75670
        internal void SetStepsAtLeast(string achivementId, uint numSteps)
        {
            Misc.CheckNotNull(achivementId);
            C.AchievementManager_SetStepsAtLeast(mServices.AsHandle(), achivementId, numSteps);
        }

        // RVA: 0x1C756F0
        internal void Reveal(string achievementId)
        {
            Misc.CheckNotNull(achievementId);
            C.AchievementManager_Reveal(mServices.AsHandle(), achievementId);
        }

        // RVA: 0x1C75768
        internal void Unlock(string achievementId)
        {
            Misc.CheckNotNull(achievementId);
            C.AchievementManager_Unlock(mServices.AsHandle(), achievementId);
        }

        internal class FetchResponse : BaseReferenceHolder
        {
            // RVA: 0x1C75C94
            internal FetchResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x1C75D08
            internal CommonErrorStatus.ResponseStatus Status()
            {
                return C.AchievementManager_FetchResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x1C75D20
            internal NativeAchievement Achievement()
            {
                IntPtr p = C.AchievementManager_FetchResponse_GetData(SelfPtr());
                return new NativeAchievement(p);
            }

            // RVA: 0x1C75D98
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.AchievementManager_FetchResponse_Dispose(selfPointer);
            }

            // RVA: 0x1C75DA8
            internal static FetchResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new FetchResponse(pointer);
            }
        }

        internal class FetchAllResponse : BaseReferenceHolder, IEnumerable<NativeAchievement>
        {
            // RVA: 0x1C757E0
            internal FetchAllResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x1C758F8
            internal CommonErrorStatus.ResponseStatus Status()
            {
                return C.AchievementManager_FetchAllResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x1C7599C
            private UIntPtr Length()
            {
                return C.AchievementManager_FetchAllResponse_GetData_Length(SelfPtr());
            }

            // RVA: 0x1C759B4
            private NativeAchievement GetElement(UIntPtr index)
            {
                if (index.ToUInt64() >= Length().ToUInt64())
                {
                    throw new ArgumentOutOfRangeException();
                }

                return new NativeAchievement(C.AchievementManager_FetchAllResponse_GetData_GetElement(SelfPtr(), index));
            }

            // RVA: 0x1C75B18
            public IEnumerator<NativeAchievement> GetEnumerator()
            {
                return PInvokeUtilities.ToEnumerator(C.AchievementManager_FetchAllResponse_GetData_Length(SelfPtr()), (index) => GetElement(index));
            }

            // RVA: 0x1C75BE0
            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            // RVA: 0x1C75BE4
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.AchievementManager_FetchAllResponse_Dispose(selfPointer);
            }

            // RVA: 0x1C75BF4
            internal static FetchAllResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new FetchAllResponse(pointer);
            }
        }
    }
}
