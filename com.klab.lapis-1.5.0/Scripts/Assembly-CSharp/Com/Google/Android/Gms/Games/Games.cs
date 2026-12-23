// <copyright file="Games.cs" company="Google Inc.">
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

//
// ****   GENERATED FILE  DO NOT EDIT !!!  ****//
//
// Lapis 1.5.0: Android, GameInfo and RVA annotations adapted from GPGS cddb95f.

using Com.Google.Android.Gms.Games.Stats;
using Google.Developers;
using System;
using Com.Google.Android.Gms.Common.Api;
using UnityEngine;

namespace Com.Google.Android.Gms.Games
{
    public class Games : JavaObjWrapper
    {
        // RVA: 0x21E22A0
        public Games(IntPtr ptr) : base(ptr)
        {
        }

        const string CLASS_NAME = "com/google/android/gms/games/Games";
        public static string EXTRA_PLAYER_IDS
        {
            // RVA: 0x21E22A8
            get
            {
                return JavaObjWrapper.GetStaticStringField(CLASS_NAME, "EXTRA_PLAYER_IDS");
            }
        }

        public static string EXTRA_STATUS
        {
            // RVA: 0x21E2300
            get
            {
                return JavaObjWrapper.GetStaticStringField(CLASS_NAME, "EXTRA_STATUS");
            }
        }

        public static object SCOPE_GAMES
        {
            // RVA: 0x21E2358
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "SCOPE_GAMES", "Lcom/google/android/gms/common/api/Scope;");
            }
        }

        public static object API
        {
            // RVA: 0x21E23C4
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "API", "Lcom/google/android/gms/common/api/Api;");
            }
        }

        public static object GamesMetadata
        {
            // RVA: 0x21E2430
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "GamesMetadata", "Lcom/google/android/gms/games/GamesMetadata;");
            }
        }

        public static object Achievements
        {
            // RVA: 0x21E249C
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "Achievements", "Lcom/google/android/gms/games/achievement/Achievements;");
            }
        }

        public static object Events
        {
            // RVA: 0x21E2508
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "Events", "Lcom/google/android/gms/games/event/Events;");
            }
        }

        public static object Leaderboards
        {
            // RVA: 0x21E2574
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "Leaderboards", "Lcom/google/android/gms/games/leaderboard/Leaderboards;");
            }
        }

        public static object Invitations
        {
            // RVA: 0x21E25E0
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "Invitations", "Lcom/google/android/gms/games/multiplayer/Invitations;");
            }
        }

        public static object TurnBasedMultiplayer
        {
            // RVA: 0x21E264C
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "TurnBasedMultiplayer", "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer;");
            }
        }

        public static object RealTimeMultiplayer
        {
            // RVA: 0x21E26B8
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "RealTimeMultiplayer", "Lcom/google/android/gms/games/multiplayer/realtime/RealTimeMultiplayer;");
            }
        }

        public static object Players
        {
            // RVA: 0x21E2724
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "Players", "Lcom/google/android/gms/games/Players;");
            }
        }

        public static object Notifications
        {
            // RVA: 0x21E2790
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "Notifications", "Lcom/google/android/gms/games/Notifications;");
            }
        }

        public static object Snapshots
        {
            // RVA: 0x21E27FC
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "Snapshots", "Lcom/google/android/gms/games/snapshot/Snapshots;");
            }
        }

        public static StatsObject Stats
        {
            // RVA: 0x21E2868
            get
            {
                return JavaObjWrapper.GetStaticObjectField<StatsObject>(CLASS_NAME, "Stats", "Lcom/google/android/gms/games/stats/Stats;");
            }
        }

        // RVA: 0x21E28D4
        public static string getAppId(GoogleApiClient arg_GoogleApiClient_1)
        {
            return JavaObjWrapper.StaticInvokeCall<string>(CLASS_NAME, "getAppId", "(Lcom/google/android/gms/common/api/GoogleApiClient;)Ljava/lang/String;", arg_GoogleApiClient_1);
        }

        // RVA: 0x21E29A4
        public static string getCurrentAccountName(GoogleApiClient arg_GoogleApiClient_1)
        {
            return JavaObjWrapper.StaticInvokeCall<string>(CLASS_NAME, "getCurrentAccountName", "(Lcom/google/android/gms/common/api/GoogleApiClient;)Ljava/lang/String;", arg_GoogleApiClient_1);
        }

        // RVA: 0x21E2A74
        public static int getSdkVariant(GoogleApiClient arg_GoogleApiClient_1)
        {
            return JavaObjWrapper.StaticInvokeCall<int>(CLASS_NAME, "getSdkVariant", "(Lcom/google/android/gms/common/api/GoogleApiClient;)I", arg_GoogleApiClient_1);
        }

        // RVA: 0x21E2B44
        public static object getSettingsIntent(GoogleApiClient arg_GoogleApiClient_1)
        {
            return JavaObjWrapper.StaticInvokeCall<object>(CLASS_NAME, "getSettingsIntent", "(Lcom/google/android/gms/common/api/GoogleApiClient;)Landroid/content/Intent;", arg_GoogleApiClient_1);
        }

        // RVA: 0x21E2C14
        public static void setGravityForPopups(GoogleApiClient arg_GoogleApiClient_1, int arg_int_2)
        {
            JavaObjWrapper.StaticInvokeCallVoid(CLASS_NAME, "setGravityForPopups", "(Lcom/google/android/gms/common/api/GoogleApiClient;I)V", arg_GoogleApiClient_1, arg_int_2);
        }

        // RVA: 0x21E2D30
        public static void setViewForPopups(GoogleApiClient arg_GoogleApiClient_1, object arg_object_2)
        {
            JavaObjWrapper.StaticInvokeCallVoid(CLASS_NAME, "setViewForPopups", "(Lcom/google/android/gms/common/api/GoogleApiClient;Landroid/view/View;)V", arg_GoogleApiClient_1, arg_object_2);
        }

        // RVA: 0x21E2E2C
        public static PendingResult<Status> signOut(GoogleApiClient arg_GoogleApiClient_1)
        {
            return JavaObjWrapper.StaticInvokeCall<PendingResult<Status>>(CLASS_NAME, "signOut", "(Lcom/google/android/gms/common/api/GoogleApiClient;)Lcom/google/android/gms/common/api/PendingResult;", arg_GoogleApiClient_1);
        }
    }
}//
// ****   GENERATED FILE  DO NOT EDIT !!!  ****//
//
