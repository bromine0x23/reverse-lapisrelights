// <copyright file="PlayGamesLeaderboard.cs" company="Google Inc.">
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

namespace GooglePlayGames
{
    using System.Collections.Generic;
    using GooglePlayGames.BasicApi;
    using UnityEngine;
    using UnityEngine.SocialPlatforms;

    public class PlayGamesLeaderboard : ILeaderboard
    {
        private string mId;
        private UserScope mUserScope;
        private Range mRange;
        private TimeScope mTimeScope;
        private string[] mFilteredUserIds;
        private bool mLoading;
        private IScore mLocalUserScore;
        private uint mMaxRange;
        private List<PlayGamesScore> mScoreList = new List<PlayGamesScore>();
        private string mTitle;
        // RVA: 0x17FE86C
        public PlayGamesLeaderboard(string id)
        {
            mId = id;
        }

        // RVA: 0x17FE8F0
        public void SetUserFilter(string[] userIDs)
        {
            mFilteredUserIds = userIDs;
        }

        // RVA: 0x17FE8F8
        public void LoadScores(System.Action<bool> callback)
        {
            PlayGamesPlatform.Instance.LoadScores(this, callback);
        }

        public bool loading
        {
            // RVA: 0x17FEFC0
            get
            {
                return mLoading;
            }

            // RVA: 0x17FEFC8
            internal set
            {
                mLoading = value;
            }
        }

        public string id
        {
            // RVA: 0x17FEFD4
            get
            {
                return mId;
            }

            // RVA: 0x17FEFDC
            set
            {
                mId = value;
            }
        }

        public UserScope userScope
        {
            // RVA: 0x17FEFE4
            get
            {
                return mUserScope;
            }

            // RVA: 0x17FEFEC
            set
            {
                mUserScope = value;
            }
        }

        public Range range
        {
            // RVA: 0x17FEFF4
            get
            {
                return mRange;
            }

            // RVA: 0x17FEFFC
            set
            {
                mRange = value;
            }
        }

        public TimeScope timeScope
        {
            // RVA: 0x17FF004
            get
            {
                return mTimeScope;
            }

            // RVA: 0x17FF00C
            set
            {
                mTimeScope = value;
            }
        }

        public IScore localUserScore
        {
            // RVA: 0x17FF014
            get
            {
                return mLocalUserScore;
            }
        }

        public uint maxRange
        {
            // RVA: 0x17FF01C
            get
            {
                return mMaxRange;
            }
        }

        public IScore[] scores
        {
            // RVA: 0x17FF024
            get
            {
                PlayGamesScore[] arr = new PlayGamesScore[mScoreList.Count];
                mScoreList.CopyTo(arr);
                return arr;
            }
        }

        public string title
        {
            // RVA: 0x17FF0AC
            get
            {
                return mTitle;
            }
        }

        // RVA: 0x17FF0B4
        internal bool SetFromData(LeaderboardScoreData data)
        {
            if (data.Valid)
            {
                Debug.Log("Setting leaderboard from: " + data);
                SetMaxRange(data.ApproximateCount);
                SetTitle(data.Title);
                SetLocalUserScore((PlayGamesScore)data.PlayerScore);
                foreach (IScore score in data.Scores)
                {
                    AddScore((PlayGamesScore)score);
                }

                mLoading = data.Scores.Length == 0 || HasAllScores();
            }

            return data.Valid;
        }

        // RVA: 0x17FF294
        internal void SetMaxRange(ulong val)
        {
            mMaxRange = (uint)val;
        }

        // RVA: 0x17FF3F4
        internal void SetTitle(string value)
        {
            mTitle = value;
        }

        // RVA: 0x17FF3FC
        internal void SetLocalUserScore(PlayGamesScore score)
        {
            mLocalUserScore = score;
        }

        // RVA: 0x17FF29C
        internal int AddScore(PlayGamesScore score)
        {
            if (mFilteredUserIds == null || mFilteredUserIds.Length == 0)
            {
                mScoreList.Add(score);
            }
            else
            {
                foreach (string fid in mFilteredUserIds)
                {
                    if (fid.Equals(score.userID))
                    {
                        return mScoreList.Count;
                    }
                }

                mScoreList.Add(score);
            }

            return mScoreList.Count;
        }

        public int ScoreCount
        {
            // RVA: 0x17FF404
            get
            {
                return mScoreList.Count;
            }
        }

        // RVA: 0x17FF384
        internal bool HasAllScores()
        {
            return mScoreList.Count >= mRange.count || mScoreList.Count >= maxRange;
        }
    }
}
