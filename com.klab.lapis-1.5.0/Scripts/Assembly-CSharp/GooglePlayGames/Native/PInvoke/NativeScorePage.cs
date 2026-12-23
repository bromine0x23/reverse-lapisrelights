// <copyright file="NativeScorePage.cs" company="Google Inc.">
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
    using System.Collections.Generic;
    using System.Runtime.InteropServices;
    using GooglePlayGames.Native.Cwrapper;

    internal class NativeScorePage : BaseReferenceHolder
    {
        // RVA: 0x1C7F994
        internal NativeScorePage(IntPtr selfPtr) : base(selfPtr)
        {
        }

        // RVA: 0x1C7FA08
        protected override void CallDispose(HandleRef selfPointer)
        {
            ScorePage.ScorePage_Dispose(selfPointer);
        }

        // RVA: 0x1C7FA18
        internal Types.LeaderboardCollection GetCollection()
        {
            return ScorePage.ScorePage_Collection(SelfPtr());
        }

        // RVA: 0x1C7FA30
        private UIntPtr Length()
        {
            return ScorePage.ScorePage_Entries_Length(SelfPtr());
        }

        // RVA: 0x1C7FA48
        private NativeScoreEntry GetElement(UIntPtr index)
        {
            if (index.ToUInt64() >= Length().ToUInt64())
            {
                throw new ArgumentOutOfRangeException();
            }

            return new NativeScoreEntry(ScorePage.ScorePage_Entries_GetElement(SelfPtr(), index));
        }

        // RVA: 0x1C7B3A8
        public IEnumerator<NativeScoreEntry> GetEnumerator()
        {
            return PInvokeUtilities.ToEnumerator(ScorePage.ScorePage_Entries_Length(SelfPtr()), (index) => GetElement(index));
        }

        // RVA: 0x1C7B288
        internal bool HasNextScorePage()
        {
            return ScorePage.ScorePage_HasNextScorePage(SelfPtr());
        }

        // RVA: 0x1C7B318
        internal bool HasPrevScorePage()
        {
            return ScorePage.ScorePage_HasPreviousScorePage(SelfPtr());
        }

        // RVA: 0x1C7B2A0
        internal NativeScorePageToken GetNextScorePageToken()
        {
            return new NativeScorePageToken(ScorePage.ScorePage_NextScorePageToken(SelfPtr()));
        }

        // RVA: 0x1C7B330
        internal NativeScorePageToken GetPreviousScorePageToken()
        {
            return new NativeScorePageToken(ScorePage.ScorePage_PreviousScorePageToken(SelfPtr()));
        }

        // RVA: 0x1C7B270
        internal bool Valid()
        {
            return ScorePage.ScorePage_Valid(SelfPtr());
        }

        // RVA: 0x1C7FB38
        internal Types.LeaderboardTimeSpan GetTimeSpan()
        {
            return ScorePage.ScorePage_TimeSpan(SelfPtr());
        }

        // RVA: 0x1C7FB50
        internal Types.LeaderboardStart GetStart()
        {
            return ScorePage.ScorePage_Start(SelfPtr());
        }

        // RVA: 0x1C7FB68
        internal string GetLeaderboardId()
        {
            return PInvokeUtilities.OutParamsToString((out_string, out_size) => ScorePage.ScorePage_LeaderboardId(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C77E50
        internal static NativeScorePage FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new NativeScorePage(pointer);
        }
    }
}
