// <copyright file="IPlayGamesClient.cs" company="Google Inc.">
// Copyright (C) 2014 Google Inc. All Rights Reserved.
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
    using Multiplayer;
    using UnityEngine.SocialPlatforms;

    /// <summary>
    /// Delegate that handles an incoming invitation (for both RTMP and TBMP).
    /// </summary>
    /// <param name = "invitation">The invitation received.</param>
    /// <param name = "shouldAutoAccept">If this is true, then the game should immediately
    /// accept the invitation and go to the game screen without prompting the user. If
    /// false, you should prompt the user before accepting the invitation. As an example,
    /// when a user taps on the "Accept" button on a notification in Android, it is
    /// clear that they want to accept that invitation right away, so the plugin calls this
    /// delegate with shouldAutoAccept = true. However, if we receive an incoming invitation
    /// that the player hasn't specifically indicated they wish to accept (for example,
    /// we received one in the background from the server), this delegate will be called
    /// with shouldAutoAccept=false to indicate that you should confirm with the user
    /// to see if they wish to accept or decline the invitation.</param>
    public delegate void InvitationReceivedDelegate(Invitation invitation, bool shouldAutoAccept);
}
