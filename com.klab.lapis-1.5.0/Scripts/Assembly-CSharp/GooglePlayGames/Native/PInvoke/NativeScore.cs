// <copyright file="NativeScore.cs" company="Google Inc.">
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

    internal class NativeScore : BaseReferenceHolder
    {
        private const ulong MinusOne = 18446744073709551615L;
        // RVA: 0x1C7F5A0
        internal NativeScore(IntPtr selfPtr) : base(selfPtr)
        {
        }

        // RVA: 0x1C7F614
        protected override void CallDispose(HandleRef selfPointer)
        {
            Score.Score_Dispose(SelfPtr());
        }

        // RVA: 0x1C7F62C
        internal ulong GetDate()
        {
            // Not implemented in the C++ SDK....
            return MinusOne;
        }

        // RVA: 0x1C7F634
        internal string GetMetadata()
        {
            return PInvokeUtilities.OutParamsToString((out_string, out_size) => Score.Score_Metadata(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7F6C4
        internal ulong GetRank()
        {
            return Score.Score_Rank(SelfPtr());
        }

        // RVA: 0x1C7F6DC
        internal ulong GetValue()
        {
            return Score.Score_Value(SelfPtr());
        }

        // RVA: 0x1C7AB88
        internal PlayGamesScore AsScore(string leaderboardId, string selfPlayerId)
        {
            DateTime date;
            DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            ulong val = GetDate();
            if (val == MinusOne)
            {
                val = 0;
            }

            date = UnixEpoch.AddMilliseconds(val);
            PlayGamesScore retval = new PlayGamesScore(date, leaderboardId, GetRank(), selfPlayerId, GetValue(), GetMetadata());
            return retval;
        }

        // RVA: 0x1C7F6F4
        internal static NativeScore FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new NativeScore(pointer);
        }
    }
}

namespace GooglePlayGames.Native.PInvoke
{
    using System;
    using System.Runtime.InteropServices;
    using GooglePlayGames.Native.Cwrapper;

    internal class NativeScoreEntry : BaseReferenceHolder
    {
        private const ulong MinusOne = 18446744073709551615L;
        // RVA: 0x1C7F7C0
        internal NativeScoreEntry(IntPtr selfPtr) : base(selfPtr)
        {
        }

        // RVA: 0x1C7F834
        protected override void CallDispose(HandleRef selfPointer)
        {
            ScorePage.ScorePage_Entry_Dispose(selfPointer);
        }

        // RVA: 0x1C7F844
        internal ulong GetLastModifiedTime()
        {
            return ScorePage.ScorePage_Entry_LastModifiedTime(SelfPtr());
        }

        // RVA: 0x1C7F85C
        internal string GetPlayerId()
        {
            return PInvokeUtilities.OutParamsToString((out_string, out_size) => ScorePage.ScorePage_Entry_PlayerId(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7F8EC
        internal NativeScore GetScore()
        {
            return new NativeScore(ScorePage.ScorePage_Entry_Score(SelfPtr()));
        }

        // RVA: 0x1C7B470
        internal PlayGamesScore AsScore(string leaderboardId)
        {
            DateTime date;
            DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            ulong val = GetLastModifiedTime();
            if (val == MinusOne)
            {
                val = 0;
            }

            date = UnixEpoch.AddMilliseconds(val);
            PlayGamesScore score = new PlayGamesScore(date, leaderboardId, GetScore().GetRank(), GetPlayerId(), GetScore().GetValue(), GetScore().GetMetadata());
            return score;
        }
    }
}
