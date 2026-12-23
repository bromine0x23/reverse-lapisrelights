// <copyright file="NativeScoreSummary.cs" company="Google Inc.">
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
    using GooglePlayGames.Native.Cwrapper;

    internal class NativeScoreSummary : BaseReferenceHolder
    {
        // RVA: 0x1C7FC3C
        internal NativeScoreSummary(IntPtr selfPtr) : base(selfPtr)
        {
        }

        // RVA: 0x1C7FCB0
        protected override void CallDispose(HandleRef selfPointer)
        {
            ScoreSummary.ScoreSummary_Dispose(selfPointer);
        }

        // RVA: 0x1C7AB54
        internal ulong ApproximateResults()
        {
            return ScoreSummary.ScoreSummary_ApproximateNumberOfScores(SelfPtr());
        }

        // RVA: 0x1C7AB6C
        internal NativeScore LocalUserScore()
        {
            return NativeScore.FromPointer(ScoreSummary.ScoreSummary_CurrentPlayerScore(SelfPtr()));
        }

        // RVA: 0x1C78040
        internal static NativeScoreSummary FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new NativeScoreSummary(pointer);
        }
    }
}
