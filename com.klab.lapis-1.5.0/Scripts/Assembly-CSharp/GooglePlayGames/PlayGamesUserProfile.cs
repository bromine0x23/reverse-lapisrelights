// <copyright file="PlayGamesUserProfile.cs" company="Google Inc.">
// Copyright (C) 2014 Google Inc.  All Rights Reserved.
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
    using System;
    using System.Collections;
    using GooglePlayGames.OurUtils;
    using UnityEngine;
    using UnityEngine.SocialPlatforms;

    /// <summary>
    /// Represents a Google Play Games user profile. In the current implementation,
    /// this is only used as a base class of <see cref = "PlayGamesLocalUser"/>
    /// and should not be used directly.
    /// </summary>
    public class PlayGamesUserProfile : IUserProfile
    {
        private string mDisplayName;
        private string mPlayerId;
        private string mAvatarUrl;
        private volatile bool mImageLoading = false;
        private Texture2D mImage;
        // RVA: 0x17FF4E4
        internal PlayGamesUserProfile(string displayName, string playerId, string avatarUrl)
        {
            mDisplayName = displayName;
            mPlayerId = playerId;
            mAvatarUrl = avatarUrl;
            mImageLoading = false;
        }

        // RVA: 0x17FFFD4
        protected void ResetIdentity(string displayName, string playerId, string avatarUrl)
        {
            mDisplayName = displayName;
            mPlayerId = playerId;
            if (mAvatarUrl != avatarUrl)
            {
                mImage = null;
                mAvatarUrl = avatarUrl;
            }

            mImageLoading = false;
        }

        public string userName
        {
            // RVA: 0x1804D44
            get
            {
                return mDisplayName;
            }
        }

        public string id
        {
            // RVA: 0x1804D4C
            get
            {
                return mPlayerId;
            }
        }

        public bool isFriend
        {
            // RVA: 0x1804D54
            get
            {
                return true;
            }
        }

        public UserState state
        {
            // RVA: 0x1804D5C
            get
            {
                return UserState.Online;
            }
        }

        public Texture2D image
        {
            // RVA: 0x1804D64
            get
            {
                if (!mImageLoading && mImage == null && !string.IsNullOrEmpty(AvatarURL))
                {
                    Debug.Log("Starting to load image: " + AvatarURL);
                    mImageLoading = true;
                    PlayGamesHelperObject.RunCoroutine(LoadImage());
                }

                return mImage;
            }
        }

        public string AvatarURL
        {
            // RVA: 0x1804EFC
            get
            {
                return mAvatarUrl;
            }
        }

        /// <summary>
        /// Loads the local user's image from the url.  Loading urls
        /// is asynchronous so the return from this call is fast,
        /// the image is returned once it is loaded.  null is returned
        /// up to that point.
        /// </summary>
        // RVA: 0x1804E8C
        internal IEnumerator LoadImage()
        {
            // the url can be null if the user does not have an
            // avatar configured.
            if (!string.IsNullOrEmpty(AvatarURL))
            {
                WWW www = new WWW(AvatarURL);
                while (!www.isDone)
                {
                    yield return null;
                }

                if (www.error == null)
                {
                    this.mImage = www.texture;
                }
                else
                {
                    mImage = Texture2D.blackTexture;
                    Debug.Log("Error downloading image: " + www.error);
                }

                mImageLoading = false;
            }
            else
            {
                Debug.Log("No URL found.");
                mImage = Texture2D.blackTexture;
                mImageLoading = false;
            }
        }

        // RVA: 0x1804F30
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            PlayGamesUserProfile other = obj as PlayGamesUserProfile;
            if (other == null)
            {
                return false;
            }

            return StringComparer.Ordinal.Equals(mPlayerId, other.mPlayerId);
        }

        // RVA: 0x1805060
        public override int GetHashCode()
        {
            return typeof(PlayGamesUserProfile).GetHashCode() ^ mPlayerId.GetHashCode();
        }

        // RVA: 0x180510C
        public override string ToString()
        {
            return string.Format("[Player: '{0}' (id {1})]", mDisplayName, mPlayerId);
        }
    }
}
