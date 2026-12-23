// <copyright file="ParticipantResults.cs" company="Google Inc.">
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

namespace GooglePlayGames.Native.PInvoke
{
    using System;
    using System.Runtime.InteropServices;
    using C = GooglePlayGames.Native.Cwrapper.ParticipantResults;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;

    internal class ParticipantResults : BaseReferenceHolder
    {
        // RVA: 0x1C80C44
        internal ParticipantResults(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C724B4
        internal bool HasResultsForParticipant(string participantId)
        {
            return C.ParticipantResults_HasResultsForParticipant(SelfPtr(), participantId);
        }

        // RVA: 0x1C72504
        internal uint PlacingForParticipant(string participantId)
        {
            return C.ParticipantResults_PlaceForParticipant(SelfPtr(), participantId);
        }

        // RVA: 0x1C724DC
        internal Types.MatchResult ResultsForParticipant(string participantId)
        {
            return C.ParticipantResults_MatchResultForParticipant(SelfPtr(), participantId);
        }

        // RVA: 0x1C7252C
        internal ParticipantResults WithResult(string participantId, uint placing, Types.MatchResult result)
        {
            return new ParticipantResults(C.ParticipantResults_WithResult(SelfPtr(), participantId, placing, result));
        }

        // RVA: 0x1C82E2C
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.ParticipantResults_Dispose(selfPointer);
        }
    }
}
