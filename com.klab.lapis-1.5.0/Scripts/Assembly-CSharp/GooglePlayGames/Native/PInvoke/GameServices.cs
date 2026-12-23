// <copyright file="GameServices.cs" company="Google Inc.">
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

namespace GooglePlayGames.Native.PInvoke
{
    using System;
    using System.Runtime.InteropServices;
    using System.Collections.Generic;
    using GooglePlayGames.Native.Cwrapper;
    using GooglePlayGames.OurUtils;
    using C = GooglePlayGames.Native.Cwrapper.GameServices;

    class GameServices : BaseReferenceHolder
    {
        // RVA: 0x1C78178
        internal GameServices(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C781EC
        internal bool IsAuthenticated()
        {
            return C.GameServices_IsAuthorized(SelfPtr());
        }

        // RVA: 0x1C78204
        internal void SignOut()
        {
            C.GameServices_SignOut(SelfPtr());
        }

        // RVA: 0x1C7821C
        internal void StartAuthorizationUI()
        {
            C.GameServices_StartAuthorizationUI(SelfPtr());
        }

        // RVA: 0x1C78234
        public AchievementManager AchievementManager()
        {
            return new AchievementManager(this);
        }

        // RVA: 0x1C78294
        public LeaderboardManager LeaderboardManager()
        {
            return new LeaderboardManager(this);
        }

        // RVA: 0x1C78364
        public PlayerManager PlayerManager()
        {
            return new PlayerManager(this);
        }

        // RVA: 0x1C78434
        public StatsManager StatsManager()
        {
            return new StatsManager(this);
        }

        // RVA: 0x1C75044
        internal HandleRef AsHandle()
        {
            return SelfPtr();
        }

        // RVA: 0x1C78498
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.GameServices_Dispose(selfPointer);
        }
    }
}
