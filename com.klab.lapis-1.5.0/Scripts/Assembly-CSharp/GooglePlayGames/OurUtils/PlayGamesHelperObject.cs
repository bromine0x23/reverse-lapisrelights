// <copyright file="PlayGamesHelperObject.cs" company="Google Inc.">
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

namespace GooglePlayGames.OurUtils
{
    using System;
    using System.Collections;
    using UnityEngine;
    using System.Collections.Generic;

    public class PlayGamesHelperObject : MonoBehaviour
    {
        // our (singleton) instance
        private static PlayGamesHelperObject instance = null;
        // are we a dummy instance (used in the editor?)
        private static bool sIsDummy = false;
        // queue of actions to run on the game thread
        private static List<System.Action> sQueue = new List<Action>();
        // member variable used to copy actions from the sQueue and
        // execute them on the game thread.  It is a member variable
        // to help minimize memory allocations.
        List<System.Action> localQueue = new List<System.Action>();
        // flag that alerts us that we should check the queue
        // (we do this just so we don't have to lock() the queue every
        // frame to check if it's empty or not).
        private volatile static bool sQueueEmpty = true;
        // callback for application pause and focus events
        private static List<Action<bool>> sPauseCallbackList = new List<Action<bool>>();
        private static List<Action<bool>> sFocusCallbackList = new List<Action<bool>>();
        // Call this once from the game thread
        // RVA: 0x17FCDB4
        public static void CreateObject()
        {
            if (instance != null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                // add an invisible game object to the scene
                GameObject obj = new GameObject("PlayGames_QueueRunner");
                DontDestroyOnLoad(obj);
                instance = obj.AddComponent<PlayGamesHelperObject>();
            }
            else
            {
                instance = new PlayGamesHelperObject();
                sIsDummy = true;
            }
        }

        // RVA: 0x17FCFB4
        public void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        // RVA: 0x17FD030
        public void OnDisable()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        // RVA: 0x17FD100
        public static void RunCoroutine(IEnumerator action)
        {
            if (instance != null)
            {
                RunOnGameThread(() => instance.StartCoroutine(action));
            }
        }

        // RVA: 0x17FC33C
        public static void RunOnGameThread(System.Action action)
        {
            if (action == null)
            {
                throw new ArgumentNullException("action");
            }

            if (sIsDummy)
            {
                return;
            }

            lock (sQueue)
            {
                sQueue.Add(action);
                sQueueEmpty = false;
            }
        }

        // RVA: 0x17FD234
        public void Update()
        {
            if (sIsDummy || sQueueEmpty)
            {
                return;
            }

            // first copy the shared queue into a local queue
            localQueue.Clear();
            lock (sQueue)
            {
                // transfer the whole queue to our local queue
                localQueue.AddRange(sQueue);
                sQueue.Clear();
                sQueueEmpty = true;
            }

            // execute queued actions (from local queue)
            // use a loop to avoid extra memory allocations using the
            // forEach
            for (int i = 0; i < localQueue.Count; i++)
            {
                localQueue[i].Invoke();
            }
        }

        // RVA: 0x17FD444
        public void OnApplicationFocus(bool focused)
        {
            foreach (Action<bool> cb in sFocusCallbackList)
            {
                try
                {
                    cb(focused);
                }
                catch (Exception e)
                {
                    Debug.LogError("Exception in OnApplicationFocus:" + e.Message + "\n" + e.StackTrace);
                }
            }
        }

        // RVA: 0x17FD6CC
        public void OnApplicationPause(bool paused)
        {
            foreach (Action<bool> cb in sPauseCallbackList)
            {
                try
                {
                    cb(paused);
                }
                catch (Exception e)
                {
                    Debug.LogError("Exception in OnApplicationPause:" + e.Message + "\n" + e.StackTrace);
                }
            }
        }

        /// <summary>
        /// Adds a callback that is called when the Unity method OnApplicationFocus
        /// is called.
        /// </summary>
        /// <see cref = "OnApplicationFocus"/>
        /// <param name = "callback">Callback.</param>
        // RVA: 0x17FD954
        public static void AddFocusCallback(Action<bool> callback)
        {
            if (!sFocusCallbackList.Contains(callback))
            {
                sFocusCallbackList.Add(callback);
            }
        }

        /// <summary>
        /// Removes the callback from the list to call when handling OnApplicationFocus
        /// is called.
        /// </summary>
        /// <returns><c>true</c>, if focus callback was removed, <c>false</c> otherwise.</returns>
        /// <param name = "callback">Callback.</param>
        // RVA: 0x17FDA24
        public static bool RemoveFocusCallback(Action<bool> callback)
        {
            return sFocusCallbackList.Remove(callback);
        }

        /// <summary>
        /// Adds a callback that is called when the Unity method OnApplicationPause
        /// is called.
        /// </summary>
        /// <see cref = "OnApplicationPause"/>
        /// <param name = "callback">Callback.</param>
        // RVA: 0x17FDAA8
        public static void AddPauseCallback(Action<bool> callback)
        {
            if (!sPauseCallbackList.Contains(callback))
            {
                sPauseCallbackList.Add(callback);
            }
        }

        /// <summary>
        /// Removes the callback from the list to call when handling OnApplicationPause
        /// is called.
        /// </summary>
        /// <returns><c>true</c>, if focus callback was removed, <c>false</c> otherwise.</returns>
        /// <param name = "callback">Callback.</param>
        // RVA: 0x17FDB78
        public static bool RemovePauseCallback(Action<bool> callback)
        {
            return sPauseCallbackList.Remove(callback);
        }
    }
}
