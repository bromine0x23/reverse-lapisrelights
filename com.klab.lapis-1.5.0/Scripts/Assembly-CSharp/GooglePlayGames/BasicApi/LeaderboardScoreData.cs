// <copyright file="LeaderboardScoreData.cs" company="Google Inc.">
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

namespace GooglePlayGames.BasicApi
{
    using System.Collections.Generic;
    using UnityEngine.SocialPlatforms;

    /// <summary>
    /// Leaderboard score data. This is the callback data
    /// when loading leaderboard scores.  There are several SDK
    /// API calls needed to be made to collect all the required data,
    /// so this class is used to simplify the response.
    /// </summary>
    public class LeaderboardScoreData
    {
        private string mId;
        private ResponseStatus mStatus;
        private ulong mApproxCount;
        private string mTitle;
        private IScore mPlayerScore;
        private ScorePageToken mPrevPage;
        private ScorePageToken mNextPage;
        private List<PlayGamesScore> mScores = new List<PlayGamesScore>();
        // RVA: 0x1935FF0
        internal LeaderboardScoreData(string leaderboardId)
        {
            mId = leaderboardId;
        }

        // RVA: 0x1935760
        internal LeaderboardScoreData(string leaderboardId, ResponseStatus status)
        {
            mId = leaderboardId;
            mStatus = status;
        }

        public bool Valid
        {
            // RVA: 0x1936074
            get
            {
                return mStatus == ResponseStatus.Success || mStatus == ResponseStatus.SuccessWithStale;
            }
        }

        public ResponseStatus Status
        {
            // RVA: 0x1936088
            get
            {
                return mStatus;
            }

            // RVA: 0x1936090
            internal set
            {
                mStatus = value;
            }
        }

        public ulong ApproximateCount
        {
            // RVA: 0x1936098
            get
            {
                return mApproxCount;
            }

            // RVA: 0x19360A0
            internal set
            {
                mApproxCount = value;
            }
        }

        public string Title
        {
            // RVA: 0x19360A8
            get
            {
                return mTitle;
            }

            // RVA: 0x19360B0
            internal set
            {
                mTitle = value;
            }
        }

        public string Id
        {
            // RVA: 0x19360B8
            get
            {
                return mId;
            }

            // RVA: 0x19360C0
            internal set
            {
                mId = value;
            }
        }

        public IScore PlayerScore
        {
            // RVA: 0x19360C8
            get
            {
                return mPlayerScore;
            }

            // RVA: 0x19360D0
            internal set
            {
                mPlayerScore = value;
            }
        }

        public IScore[] Scores
        {
            // RVA: 0x19360D8
            get
            {
                return mScores.ToArray();
            }
        }

        // RVA: 0x1936130
        internal int AddScore(PlayGamesScore score)
        {
            mScores.Add(score);
            return mScores.Count;
        }

        public ScorePageToken PrevPageToken
        {
            // RVA: 0x19361A8
            get
            {
                return mPrevPage;
            }

            // RVA: 0x19361B0
            internal set
            {
                mPrevPage = value;
            }
        }

        public ScorePageToken NextPageToken
        {
            // RVA: 0x19361B8
            get
            {
                return mNextPage;
            }

            // RVA: 0x19361C0
            internal set
            {
                mNextPage = value;
            }
        }

        // RVA: 0x19361C8
        public override string ToString()
        {
            return string.Format("[LeaderboardScoreData: mId={0}, " + " mStatus={1}, mApproxCount={2}, mTitle={3}]", mId, mStatus, mApproxCount, mTitle);
        }
    }
}
