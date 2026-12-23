// <copyright file="TurnBasedMatch.cs" company="Google Inc.">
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
    using System.Collections.Generic;
    using System.Linq;
    using GooglePlayGames.OurUtils;

    /// <summary>
    /// Represents a turn-based match.
    /// </summary>
    public class TurnBasedMatch
    {
        public enum MatchStatus
        {
            Active,
            AutoMatching,
            Cancelled,
            Complete,
            Expired,
            Unknown,
            Deleted
        }

        public enum MatchTurnStatus
        {
            Complete,
            Invited,
            MyTurn,
            TheirTurn,
            Unknown
        }

        private string mMatchId;
        private byte[] mData;
        private bool mCanRematch;
        private uint mAvailableAutomatchSlots;
        private string mSelfParticipantId;
        private List<Participant> mParticipants;
        private string mPendingParticipantId;
        private MatchTurnStatus mTurnStatus;
        private MatchStatus mMatchStatus;
        private uint mVariant;
        private uint mVersion;
        // RVA: 0x1937320
        internal TurnBasedMatch(string matchId, byte[] data, bool canRematch, string selfParticipantId, List<Participant> participants, uint availableAutomatchSlots, string pendingParticipantId, MatchTurnStatus turnStatus, MatchStatus matchStatus, uint variant, uint version)
        {
            mMatchId = matchId;
            mData = data;
            mCanRematch = canRematch;
            mSelfParticipantId = selfParticipantId;
            mParticipants = participants;
            // participant list is always sorted!
            mParticipants.Sort();
            mAvailableAutomatchSlots = availableAutomatchSlots;
            mPendingParticipantId = pendingParticipantId;
            mTurnStatus = turnStatus;
            mMatchStatus = matchStatus;
            mVariant = variant;
            mVersion = version;
        }

        /// Match ID.
        public string MatchId
        {
            // RVA: 0x19373F4
            get
            {
                return mMatchId;
            }
        }

        /// The data associated with the match. The meaning of this data is defined by the game.
        public byte[] Data
        {
            // RVA: 0x19373FC
            get
            {
                return mData;
            }
        }

        /// If true, this match can be rematched.
        public bool CanRematch
        {
            // RVA: 0x1937404
            get
            {
                return mCanRematch;
            }
        }

        /// The participant ID that represents the current player.
        public string SelfParticipantId
        {
            // RVA: 0x193740C
            get
            {
                return mSelfParticipantId;
            }
        }

        /// The participant that represents the current player in the match.
        public Participant Self
        {
            // RVA: 0x1937414
            get
            {
                return GetParticipant(mSelfParticipantId);
            }
        }

        /// Gets a participant by ID. Returns null if not found.
        // RVA: 0x193741C
        public Participant GetParticipant(string participantId)
        {
            foreach (Participant p in mParticipants)
            {
                if (p.ParticipantId.Equals(participantId))
                {
                    return p;
                }
            }

            Logger.w("Participant not found in turn-based match: " + participantId);
            return null;
        }

        /// Returns the list of participants. Guaranteed to be sorted by participant ID.
        public List<Participant> Participants
        {
            // RVA: 0x19375A0
            get
            {
                return mParticipants;
            }
        }

        /// Returns the pending participant ID (whose turn it is).
        public string PendingParticipantId
        {
            // RVA: 0x19375A8
            get
            {
                return mPendingParticipantId;
            }
        }

        /// Returns the pending participant (whose turn it is).
        public Participant PendingParticipant
        {
            // RVA: 0x19375B0
            get
            {
                return mPendingParticipantId == null ? null : GetParticipant(mPendingParticipantId);
            }
        }

        /// Returns the turn status (whether it's my turn).
        public MatchTurnStatus TurnStatus
        {
            // RVA: 0x19375C4
            get
            {
                return mTurnStatus;
            }
        }

        /// Returns the status of the match.
        public MatchStatus Status
        {
            // RVA: 0x19375CC
            get
            {
                return mMatchStatus;
            }
        }

        /// Returns the match variant being played. 0 for default.
        public uint Variant
        {
            // RVA: 0x19375D4
            get
            {
                return mVariant;
            }
        }

        /// Returns the version for the contained match.
        public uint Version
        {
            // RVA: 0x19375DC
            get
            {
                return mVersion;
            }
        }

        // Returns how many automatch slots are still open in the match.
        public uint AvailableAutomatchSlots
        {
            // RVA: 0x19375E4
            get
            {
                return mAvailableAutomatchSlots;
            }
        }

        // RVA: 0x19375EC
        public override string ToString()
        {
            return string.Format("[TurnBasedMatch: mMatchId={0}, mData={1}, mCanRematch={2}, " + "mSelfParticipantId={3}, mParticipants={4}, mPendingParticipantId={5}, " + "mTurnStatus={6}, mMatchStatus={7}, mVariant={8}, mVersion={9}]", mMatchId, mData, mCanRematch, mSelfParticipantId, string.Join(",", mParticipants.Select(p => p.ToString()).ToArray()), mPendingParticipantId, mTurnStatus, mMatchStatus, mVariant, mVersion);
        }
    }
}
