// <copyright file="ITurnBasedMultiplayerClient.cs" company="Google Inc.">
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

namespace GooglePlayGames.BasicApi.Multiplayer
{
    using System;

    /// <summary>
    /// Match delegate. Called when a match arrives.
    /// <param name = "shouldAutoLaunch">If this is true, then the game should immediately
    /// proceed to the game screen to play this match, without prompting the user. If
    /// false, you should prompt the user before going to the match screen. As an example,
    /// when a user taps on the "Play" button on a notification in Android, it is
    /// clear that they want to play that match right away, so the plugin calls this
    /// delegate with shouldAutoLaunch = true. However, if we receive an incoming notification
    /// that the player hasn't specifically indicated they wish to accept (for example,
    /// we received one in the background from the server), this delegate will be called
    /// with shouldAutoLaunch=false to indicate that you should confirm with the user
    /// before switching to the game.</param>
    /// </summary>
    public delegate void MatchDelegate(TurnBasedMatch match, bool shouldAutoLaunch);
}
