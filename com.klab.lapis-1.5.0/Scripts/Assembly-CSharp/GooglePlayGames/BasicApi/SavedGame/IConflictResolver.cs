// <copyright file="ISavedGameClient.cs" company="Google Inc.">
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

namespace GooglePlayGames.BasicApi.SavedGame
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// An interface that allows developers to resolve metadata conflicts that may be encountered while
    /// opening saved games.
    /// </summary>
    public interface IConflictResolver
    {
        /// <summary>
        /// Resolves the conflict by choosing the passed metadata to be canonical. The passed metadata
        /// must be one of the two instances passed as parameters into <see cref = "ConflictCallback"/> -
        /// this instance will be kept as the cannonical value in the cloud.
        /// </summary>
        /// <param name = "chosenMetadata">The chosen metadata. This metadata must be open. If it is not
        /// open, the invokation of <see cref = "NativeSavedGameClient.OpenWithManualConflictResolution"/> that produced this
        /// ConflictResolver will immediately fail with <see cref = "SelectUIStatus.BadInputError"/>.</param>
        void ChooseMetadata(ISavedGameMetadata chosenMetadata);
        /// <summary>
        /// Resolves the conflict and updates the data.
        /// </summary>
        /// <param name = "chosenMetadata">Metadata for the chosen version.  This is either the
        /// original or unmerged metadata provided when the callback is invoked.</param>
        /// <param name = "metadataUpdate">Metadata update, same as when committing changes.</param>
        /// <param name = "updatedData">Updated data to use when resolving the conflict.</param>
        void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData);
    }
}
