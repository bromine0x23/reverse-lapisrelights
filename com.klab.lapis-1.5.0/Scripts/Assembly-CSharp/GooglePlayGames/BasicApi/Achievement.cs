// <copyright file="Achievement.cs" company="Google Inc.">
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

namespace GooglePlayGames.BasicApi
{
    using System;

    /// <summary>Data interface for retrieving achievement information.</summary>
    /// <remarks>
    /// There are 3 states an achievement can be in:
    /// <para>
    ///    Hidden - indicating the name and description of the achievement is
    ///     not visible to the player.
    /// </para><para>
    ///    Revealed - indicating the name and description of the achievement is
    ///     visible to the player.
    ///    Unlocked - indicating the player has unlocked, or achieved, the achievment.
    /// </para><para>
    /// Achievements has two types, standard which is unlocked in one step,
    /// and incremental, which require multiple steps to unlock.
    /// </para>
    /// </remarks>
    public class Achievement
    {
        static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        private string mId = string.Empty;
        private bool mIsIncremental = false;
        private bool mIsRevealed = false;
        private bool mIsUnlocked = false;
        private int mCurrentSteps = 0;
        private int mTotalSteps = 0;
        private string mDescription = string.Empty;
        private string mName = string.Empty;
        private long mLastModifiedTime = 0;
        private ulong mPoints;
        private string mRevealedImageUrl;
        private string mUnlockedImageUrl;
        /// <summary>
        /// Returns a <see cref = "System.String"/> that represents the current <see cref = "GooglePlayGames.BasicApi.Achievement"/>.
        /// </summary>
        /// <returns>A <see cref = "System.String"/> that represents the current <see cref = "GooglePlayGames.BasicApi.Achievement"/>.</returns>
        // RVA: 0x1934A7C
        public override string ToString()
        {
            return string.Format("[Achievement] id={0}, name={1}, desc={2}, type={3}, revealed={4}, unlocked={5}, steps={6}/{7}", mId, mName, mDescription, mIsIncremental ? "INCREMENTAL" : "STANDARD", mIsRevealed, mIsUnlocked, mCurrentSteps, mTotalSteps);
        }

        // RVA: 0x1934D00
        public Achievement()
        {
        }

        /// <summary>
        /// Indicates whether this achievement is incremental.
        /// </summary>
        public bool IsIncremental
        {
            // RVA: 0x1934D78
            get
            {
                return mIsIncremental;
            }

            // RVA: 0x1934D80
            set
            {
                mIsIncremental = value;
            }
        }

        /// <summary>
        /// The number of steps the user has gone towards unlocking this achievement.
        /// </summary>
        public int CurrentSteps
        {
            // RVA: 0x1934D8C
            get
            {
                return mCurrentSteps;
            }

            // RVA: 0x1934D94
            set
            {
                mCurrentSteps = value;
            }
        }

        /// <summary>
        /// The total number of steps needed to unlock this achievement.
        /// </summary>
        public int TotalSteps
        {
            // RVA: 0x1934D9C
            get
            {
                return mTotalSteps;
            }

            // RVA: 0x1934DA4
            set
            {
                mTotalSteps = value;
            }
        }

        /// <summary>
        /// Indicates whether the achievement is unlocked or not.
        /// </summary>
        public bool IsUnlocked
        {
            // RVA: 0x1934DAC
            get
            {
                return mIsUnlocked;
            }

            // RVA: 0x1934DB4
            set
            {
                mIsUnlocked = value;
            }
        }

        /// <summary>
        /// Indicates whether the achievement is revealed or not (hidden).
        /// </summary>
        public bool IsRevealed
        {
            // RVA: 0x1934DC0
            get
            {
                return mIsRevealed;
            }

            // RVA: 0x1934DC8
            set
            {
                mIsRevealed = value;
            }
        }

        /// <summary>
        /// The ID string of this achievement.
        /// </summary>
        public string Id
        {
            // RVA: 0x1934DD4
            get
            {
                return mId;
            }

            // RVA: 0x1934DDC
            set
            {
                mId = value;
            }
        }

        /// <summary>
        /// The description of this achievement.
        /// </summary>
        public string Description
        {
            // RVA: 0x1934DE4
            get
            {
                return this.mDescription;
            }

            // RVA: 0x1934DEC
            set
            {
                mDescription = value;
            }
        }

        /// <summary>
        /// The name of this achievement.
        /// </summary>
        public string Name
        {
            // RVA: 0x1934DF4
            get
            {
                return this.mName;
            }

            // RVA: 0x1934DFC
            set
            {
                mName = value;
            }
        }

        /// <summary>
        /// The date and time the state of the achievement was modified.
        /// </summary>
        /// <remarks>
        /// The value is invalid (-1 long) if the achievement state has
        /// never been updated.
        /// </remarks>
        public DateTime LastModifiedTime
        {
            // RVA: 0x1934E04
            get
            {
                return UnixEpoch.AddMilliseconds(mLastModifiedTime);
            }

            // RVA: 0x1934E94
            set
            {
                TimeSpan ts = value - UnixEpoch;
                mLastModifiedTime = (long)ts.TotalMilliseconds;
            }
        }

        /// <summary>
        /// The number of experience points earned for unlocking this Achievement.
        /// </summary>
        public ulong Points
        {
            // RVA: 0x1934F5C
            get
            {
                return mPoints;
            }

            // RVA: 0x1934F64
            set
            {
                mPoints = value;
            }
        }

        /// <summary>
        /// The URL to the image to display when the achievement is revealed.
        /// </summary>
        public string RevealedImageUrl
        {
            // RVA: 0x1934F6C
            get
            {
                return mRevealedImageUrl;
            }

            // RVA: 0x1934F74
            set
            {
                mRevealedImageUrl = value;
            }
        }

        /// <summary>
        /// The URL to the image to display when the achievement is unlocked.
        /// </summary>
        public string UnlockedImageUrl
        {
            // RVA: 0x1934F7C
            get
            {
                return mUnlockedImageUrl;
            }

            // RVA: 0x1934F84
            set
            {
                mUnlockedImageUrl = value;
            }
        }
    }
}
