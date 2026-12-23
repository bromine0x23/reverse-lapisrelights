// <copyright file="NativeEventClient.cs" company="Google Inc.">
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

namespace GooglePlayGames.Native
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using GooglePlayGames.BasicApi;
    using GooglePlayGames.BasicApi.Events;
    using GooglePlayGames.OurUtils;
    using GooglePlayGames.Native.PInvoke;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;

    internal class NativeEventClient : IEventsClient
    {
        private readonly EventManager mEventManager;
        // RVA: 0x1CE4A98
        internal NativeEventClient(EventManager manager)
        {
            this.mEventManager = Misc.CheckNotNull(manager);
        }

        // RVA: 0x1CE99D8
        public void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback)
        {
            Misc.CheckNotNull(callback);
            callback = CallbackUtils.ToOnGameThread<ResponseStatus, List<IEvent>>(callback);
            mEventManager.FetchAll(ConversionUtils.AsDataSource(source), response =>
            {
                var responseStatus = ConversionUtils.ConvertResponseStatus(response.ResponseStatus());
                if (!response.RequestSucceeded())
                {
                    callback(responseStatus, new List<IEvent>());
                }
                else
                {
                    callback(responseStatus, response.Data().Cast<IEvent>().ToList());
                }
            });
        }

        // RVA: 0x1CE9AE4
        public void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback)
        {
            Misc.CheckNotNull(eventId);
            Misc.CheckNotNull(callback);
            mEventManager.Fetch(ConversionUtils.AsDataSource(source), eventId, response =>
            {
                var responseStatus = ConversionUtils.ConvertResponseStatus(response.ResponseStatus());
                if (!response.RequestSucceeded())
                {
                    callback(responseStatus, null);
                }
                else
                {
                    callback(responseStatus, response.Data());
                }
            });
        }

        // RVA: 0x1CE9BFC
        public void IncrementEvent(string eventId, uint stepsToIncrement)
        {
            Misc.CheckNotNull(eventId);
            mEventManager.Increment(eventId, stepsToIncrement);
        }
    }
}
