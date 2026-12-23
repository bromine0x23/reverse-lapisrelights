// <copyright file="NativePlayerStats.cs" company="Google Inc.">
// Copyright (C) 2015 Google Inc. All Rights Reserved.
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
    using GooglePlayGames;
    using GooglePlayGames.BasicApi;
    using UnityEngine;
    using C = GooglePlayGames.Native.Cwrapper.PlayerStats;

    internal class NativePlayerStats : BaseReferenceHolder
    {
        // RVA: 0x1C7EF10
        internal NativePlayerStats(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C7EF84
        internal bool Valid()
        {
            return C.PlayerStats_Valid(SelfPtr());
        }

        // RVA: 0x1C7EF9C
        internal bool HasAverageSessionLength()
        {
            return C.PlayerStats_HasAverageSessionLength(SelfPtr());
        }

        // RVA: 0x1C7EFB4
        internal float AverageSessionLength()
        {
            return C.PlayerStats_AverageSessionLength(SelfPtr());
        }

        // RVA: 0x1C7EFCC
        internal bool HasChurnProbability()
        {
            return C.PlayerStats_HasChurnProbability(SelfPtr());
        }

        // RVA: 0x1C7EFE4
        internal float ChurnProbability()
        {
            return C.PlayerStats_ChurnProbability(SelfPtr());
        }

        // RVA: 0x1C7EFFC
        internal bool HasDaysSinceLastPlayed()
        {
            return C.PlayerStats_HasDaysSinceLastPlayed(SelfPtr());
        }

        // RVA: 0x1C7F014
        internal int DaysSinceLastPlayed()
        {
            return C.PlayerStats_DaysSinceLastPlayed(SelfPtr());
        }

        // RVA: 0x1C7F02C
        internal bool HasNumberOfPurchases()
        {
            return C.PlayerStats_HasNumberOfPurchases(SelfPtr());
        }

        // RVA: 0x1C7F044
        internal int NumberOfPurchases()
        {
            return C.PlayerStats_NumberOfPurchases(SelfPtr());
        }

        // RVA: 0x1C7F05C
        internal bool HasNumberOfSessions()
        {
            return C.PlayerStats_HasNumberOfSessions(SelfPtr());
        }

        // RVA: 0x1C7F074
        internal int NumberOfSessions()
        {
            return C.PlayerStats_NumberOfSessions(SelfPtr());
        }

        // RVA: 0x1C7F08C
        internal bool HasSessionPercentile()
        {
            return C.PlayerStats_HasSessionPercentile(SelfPtr());
        }

        // RVA: 0x1C7F0A4
        internal float SessionPercentile()
        {
            return C.PlayerStats_SessionPercentile(SelfPtr());
        }

        // RVA: 0x1C7F0BC
        internal bool HasSpendPercentile()
        {
            return C.PlayerStats_HasSpendPercentile(SelfPtr());
        }

        // RVA: 0x1C7F0D4
        internal float SpendPercentile()
        {
            return C.PlayerStats_SpendPercentile(SelfPtr());
        }

        // RVA: 0x1C7F0EC
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.PlayerStats_Dispose(selfPointer);
        }

        // RVA: 0x1C7F0FC
        internal PlayerStats AsPlayerStats()
        {
            PlayerStats playerStats = new PlayerStats();
            playerStats.Valid = Valid();
            if (Valid())
            {
                playerStats.AvgSessonLength = AverageSessionLength();
                playerStats.ChurnProbability = ChurnProbability();
                playerStats.DaysSinceLastPlayed = DaysSinceLastPlayed();
                playerStats.NumberOfPurchases = NumberOfPurchases();
                playerStats.NumberOfSessions = NumberOfSessions();
                playerStats.SessPercentile = SessionPercentile();
                playerStats.SpendPercentile = SpendPercentile();
                playerStats.SpendProbability = -1.0f;
            }

            return playerStats;
        }
    }
}
