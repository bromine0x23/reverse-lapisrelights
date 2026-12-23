// <copyright file="PlayerStatsObject.cs" company="Google Inc.">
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

using Google.Developers;
using System;
using System.Reflection;
using UnityEngine;

namespace Com.Google.Android.Gms.Games.Stats
{
    public class PlayerStatsObject : JavaObjWrapper, PlayerStats
    {
        const string CLASS_NAME = "com/google/android/gms/games/stats/PlayerStats";
        // RVA: 0x21E2EFC
        public PlayerStatsObject(IntPtr ptr) : base(ptr)
        {
        }

        public static float UNSET_VALUE
        {
            // RVA: 0x21E2F04
            get
            {
                return JavaObjWrapper.GetStaticFloatField(CLASS_NAME, "UNSET_VALUE");
            }
        }

        public static int CONTENTS_FILE_DESCRIPTOR
        {
            // RVA: 0x21E2F5C
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "CONTENTS_FILE_DESCRIPTOR");
            }
        }

        public static int PARCELABLE_WRITE_RETURN_VALUE
        {
            // RVA: 0x21E2FB4
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "PARCELABLE_WRITE_RETURN_VALUE");
            }
        }

        // RVA: 0x21E300C
        public float getAverageSessionLength()
        {
            return InvokeCall<float>("getAverageSessionLength", "()F");
        }

        // RVA: 0x21E3108
        public float getChurnProbability()
        {
            return InvokeCall<float>("getChurnProbability", "()F");
        }

        // RVA: 0x21E3204
        public int getDaysSinceLastPlayed()
        {
            return InvokeCall<int>("getDaysSinceLastPlayed", "()I");
        }

        // RVA: 0x21E3300
        public int getNumberOfPurchases()
        {
            return InvokeCall<int>("getNumberOfPurchases", "()I");
        }

        // RVA: 0x21E33FC
        public int getNumberOfSessions()
        {
            return InvokeCall<int>("getNumberOfSessions", "()I");
        }

        // RVA: 0x21E34F8
        public float getSessionPercentile()
        {
            return InvokeCall<float>("getSessionPercentile", "()F");
        }

        // RVA: 0x21E35F4
        public float getSpendPercentile()
        {
            return InvokeCall<float>("getSpendPercentile", "()F");
        }

        // RVA: 0x21E36F0
        public float getSpendProbability()
        {
            return InvokeCall<float>("getSpendProbability", "()F");
        }

        // RVA: 0x21E37EC
        public float getHighSpenderProbability()
        {
            return InvokeCall<float>("getHighSpenderProbability", "()F");
        }

        // RVA: 0x21E38E8
        public float getTotalSpendNext28Days()
        {
            return InvokeCall<float>("getTotalSpendNext28Days", "()F");
        }
    }
}//
// ****   GENERATED FILE  DO NOT EDIT !!!  ****//
//
