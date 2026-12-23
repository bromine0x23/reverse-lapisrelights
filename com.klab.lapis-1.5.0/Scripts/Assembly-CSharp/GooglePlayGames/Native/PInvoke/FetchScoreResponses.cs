// <copyright file="LeaderboardManager.cs" company="Google Inc.">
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
    using GooglePlayGames.BasicApi;
    using GooglePlayGames.OurUtils;
    using C = GooglePlayGames.Native.Cwrapper.LeaderboardManager;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;
    using UnityEngine.SocialPlatforms;

    internal class FetchScorePageResponse : BaseReferenceHolder
    {
        // RVA: 0x1C77D90
        internal FetchScorePageResponse(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C77E04
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.LeaderboardManager_FetchScorePageResponse_Dispose(SelfPtr());
        }

        // RVA: 0x1C77E1C
        internal Status.ResponseStatus GetStatus()
        {
            return C.LeaderboardManager_FetchScorePageResponse_GetStatus(SelfPtr());
        }

        // RVA: 0x1C77E34
        internal NativeScorePage GetScorePage()
        {
            return NativeScorePage.FromPointer(C.LeaderboardManager_FetchScorePageResponse_GetData(SelfPtr()));
        }

        // RVA: 0x1C77EEC
        internal static FetchScorePageResponse FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new FetchScorePageResponse(pointer);
        }
    }
}

namespace GooglePlayGames.Native.PInvoke
{
    using System;
    using System.Runtime.InteropServices;
    using GooglePlayGames.BasicApi;
    using GooglePlayGames.OurUtils;
    using C = GooglePlayGames.Native.Cwrapper.LeaderboardManager;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;
    using UnityEngine.SocialPlatforms;

    internal class FetchResponse : BaseReferenceHolder
    {
        // RVA: 0x1C77B98
        internal FetchResponse(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C77C0C
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.LeaderboardManager_FetchResponse_Dispose(SelfPtr());
        }

        // RVA: 0x1C77C24
        internal NativeLeaderboard Leaderboard()
        {
            return NativeLeaderboard.FromPointer(C.LeaderboardManager_FetchResponse_GetData(SelfPtr()));
        }

        // RVA: 0x1C77CDC
        internal Status.ResponseStatus GetStatus()
        {
            return C.LeaderboardManager_FetchResponse_GetStatus(SelfPtr());
        }

        // RVA: 0x1C77CF4
        internal static FetchResponse FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new FetchResponse(pointer);
        }
    }
}

namespace GooglePlayGames.Native.PInvoke
{
    using System;
    using System.Runtime.InteropServices;
    using GooglePlayGames.BasicApi;
    using GooglePlayGames.OurUtils;
    using C = GooglePlayGames.Native.Cwrapper.LeaderboardManager;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;
    using UnityEngine.SocialPlatforms;

    internal class FetchScoreSummaryResponse : BaseReferenceHolder
    {
        // RVA: 0x1C77F88
        internal FetchScoreSummaryResponse(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C77FFC
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.LeaderboardManager_FetchScoreSummaryResponse_Dispose(selfPointer);
        }

        // RVA: 0x1C7800C
        internal Status.ResponseStatus GetStatus()
        {
            return C.LeaderboardManager_FetchScoreSummaryResponse_GetStatus(SelfPtr());
        }

        // RVA: 0x1C78024
        internal NativeScoreSummary GetScoreSummary()
        {
            return NativeScoreSummary.FromPointer(C.LeaderboardManager_FetchScoreSummaryResponse_GetData(SelfPtr()));
        }

        // RVA: 0x1C780DC
        internal static FetchScoreSummaryResponse FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new FetchScoreSummaryResponse(pointer);
        }
    }
}
