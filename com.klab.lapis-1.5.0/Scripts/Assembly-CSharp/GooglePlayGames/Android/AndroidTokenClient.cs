// <copyright file="AndroidTokenClient.cs" company="Google Inc.">
// Copyright (C) 2015 Google Inc.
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
//  limitations under the License.
// </copyright>
// Lapis 1.5.0: Android, GameInfo and RVA annotations adapted from GPGS cddb95f.

namespace GooglePlayGames.Android
{
    using System;
    using BasicApi;
    using OurUtils;
    using Com.Google.Android.Gms.Common.Api;
    using UnityEngine;
    using System.Collections.Generic;

    internal class AndroidTokenClient : TokenClient
    {
        private const string TokenFragmentClass = "com.google.games.bridge.TokenFragment";
        /*
         * fetchToken(Activity parentActivity,
                      boolean silent,
                      boolean requestAuthCode,
                      boolean requestEmail,
                      boolean requestIdToken,
                      String webClientId,
                      boolean forceRefreshToken,
                      String[] additionalScopes,
                      boolean hidePopups,
                      String accountName)
         */
        private const string FetchTokenSignature = "(Landroid/app/Activity;ZZZZLjava/lang/String;Z[Ljava/lang/String;ZLjava/lang/String;)Lcom/google/android/gms/common/api/PendingResult;";
        private const string FetchTokenMethod = "fetchToken";
        private const string GetAnotherAuthCodeMethod = "getAnotherAuthCode";
        private const string GetAnotherAuthCodeSignature = "(Landroid/app/Activity;ZLjava/lang/String;)Lcom/google/android/gms/common/api/PendingResult;";
        // These are the configuration values.
        private bool requestEmail;
        private bool requestAuthCode;
        private bool requestIdToken;
        private List<string> oauthScopes;
        private string webClientId;
        private bool forceRefresh;
        private bool hidePopups;
        private string accountName;
        // These are the results
        private string email;
        private string authCode;
        private string idToken;
        // RVA: 0x1932DFC
        public static AndroidJavaObject CreateInvisibleView()
        {
            using (var jc = new AndroidJavaClass(TokenFragmentClass))
            {
                return jc.CallStatic<AndroidJavaObject>("createInvisibleView", GetActivity());
            }
        }

        // RVA: 0x1932FA8
        public static AndroidJavaObject GetActivity()
        {
            using (var jc = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                return jc.GetStatic<AndroidJavaObject>("currentActivity");
            }
        }

        // RVA: 0x19330E8
        public void SetRequestAuthCode(bool flag, bool forceRefresh)
        {
            requestAuthCode = flag;
            this.forceRefresh = forceRefresh;
        }

        // RVA: 0x19330FC
        public void SetRequestEmail(bool flag)
        {
            requestEmail = flag;
        }

        // RVA: 0x1933108
        public void SetRequestIdToken(bool flag)
        {
            requestIdToken = flag;
        }

        // RVA: 0x1933114
        public void SetWebClientId(string webClientId)
        {
            this.webClientId = webClientId;
        }

        // RVA: 0x193311C
        public void SetHidePopups(bool flag)
        {
            this.hidePopups = flag;
        }

        // RVA: 0x1933128
        public void SetAccountName(string accountName)
        {
            this.accountName = accountName;
        }

        // RVA: 0x1933130
        public void AddOauthScopes(params string[] scopes)
        {
            if (scopes != null)
            {
                if (oauthScopes == null)
                {
                    oauthScopes = new List<string>();
                }

                oauthScopes.AddRange(scopes);
            }
        }

        // RVA: 0x19331DC
        public void Signout()
        {
            authCode = null;
            email = null;
            idToken = null;
            PlayGamesHelperObject.RunOnGameThread(() =>
            {
                Debug.Log("Calling Signout in token client");
                AndroidJavaClass cls = new AndroidJavaClass(TokenFragmentClass);
                cls.CallStatic("signOut", GetActivity());
            });
        }

        // RVA: 0x19332DC
        public void FetchTokens(bool silent, Action<int> callback)
        {
            PlayGamesHelperObject.RunOnGameThread(() => DoFetchToken(silent, callback));
        }

        // RVA: 0x19333BC
        internal void DoFetchToken(bool silent, Action<int> callback)
        {
            object[] objectArray = new object[10];
            jvalue[] jArgs = AndroidJNIHelper.CreateJNIArgArray(objectArray);
            try
            {
                using (var bridgeClass = new AndroidJavaClass(TokenFragmentClass))
                {
                    using (var currentActivity = GetActivity())
                    {
                        // Unity no longer supports constructing an AndroidJavaObject using an IntPtr,
                        // so I have to manually munge with JNI here.
                        IntPtr methodId = AndroidJNI.GetStaticMethodID(bridgeClass.GetRawClass(), FetchTokenMethod, FetchTokenSignature);
                        jArgs[0].l = currentActivity.GetRawObject();
                        jArgs[1].z = silent;
                        jArgs[2].z = requestAuthCode;
                        jArgs[3].z = requestEmail;
                        jArgs[4].z = requestIdToken;
                        jArgs[5].l = AndroidJNI.NewStringUTF(webClientId);
                        jArgs[6].z = forceRefresh;
                        jArgs[7].l = AndroidJNIHelper.ConvertToJNIArray(oauthScopes.ToArray());
                        jArgs[8].z = hidePopups;
                        jArgs[9].l = AndroidJNI.NewStringUTF(accountName);
                        IntPtr ptr = AndroidJNI.CallStaticObjectMethod(bridgeClass.GetRawClass(), methodId, jArgs);
                        PendingResult<TokenResult> pr = new PendingResult<TokenResult>(ptr);
                        pr.setResultCallback(new TokenResultCallback((rc, authCode, email, idToken) =>
                        {
                            this.authCode = authCode;
                            this.email = email;
                            this.idToken = idToken;
                            callback(rc);
                        }));
                    }
                }
            }
            catch (Exception e)
            {
                OurUtils.Logger.e("Exception launching token request: " + e.Message);
                OurUtils.Logger.e(e.ToString());
            }
            finally
            {
                AndroidJNIHelper.DeleteJNIArgArray(objectArray, jArgs);
            }
        }

        /// <summary>Gets the email selected by the current player.</summary>
        /// <remarks>This is not necessarily the email address of the player.  It
        /// is just the account selected by the player from a list of accounts
        /// present on the device.
        /// </remarks>
        /// <returns>A string representing the email.</returns>
        // RVA: 0x1933B70
        public string GetEmail()
        {
            return email;
        }

        // RVA: 0x1933B78
        public string GetAuthCode()
        {
            return authCode;
        }

        /// <summary>
        /// Gets another server auth code.
        /// </summary>
        /// <remarks>This method should be called after authenticating, and exchanging
        /// the initial server auth code for a token.  This is implemented by signing in
        /// silently, which if successful returns almost immediately and with a new
        /// server auth code.
        /// </remarks>
        /// <param name = "reAuthenticateIfNeeded">Calls Authenticate if needed when
        /// retrieving another auth code. </param>
        /// <param name = "callback">Callback.</param>
        // RVA: 0x1933B80
        public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
        {
            object[] objectArray = new object[3];
            jvalue[] jArgs = AndroidJNIHelper.CreateJNIArgArray(objectArray);
            try
            {
                using (var bridgeClass = new AndroidJavaClass(TokenFragmentClass))
                {
                    using (var currentActivity = GetActivity())
                    {
                        // Unity no longer supports constructing an AndroidJavaObject using an IntPtr,
                        // so I have to manually munge with JNI here.
                        IntPtr methodId = AndroidJNI.GetStaticMethodID(bridgeClass.GetRawClass(), GetAnotherAuthCodeMethod, GetAnotherAuthCodeSignature);
                        jArgs[0].l = currentActivity.GetRawObject();
                        jArgs[1].z = reAuthenticateIfNeeded;
                        jArgs[2].l = AndroidJNI.NewStringUTF(webClientId);
                        IntPtr ptr = AndroidJNI.CallStaticObjectMethod(bridgeClass.GetRawClass(), methodId, jArgs);
                        PendingResult<TokenResult> pr = new PendingResult<TokenResult>(ptr);
                        pr.setResultCallback(new TokenResultCallback((rc, authCode, email, idToken) =>
                        {
                            this.authCode = authCode;
                            callback(authCode);
                        }));
                    }
                }
            }
            catch (Exception e)
            {
                OurUtils.Logger.e("Exception launching auth code request: " + e.Message);
                OurUtils.Logger.e(e.ToString());
            }
            finally
            {
                AndroidJNIHelper.DeleteJNIArgArray(objectArray, jArgs);
            }
        }

        /// <summary>Gets the OpenID Connect ID token for authentication with a server backend.</summary>
        /// <param name = "serverClientId">Server client ID from console.developers.google.com or the Play Games
        /// services console.</param>
        /// <param name = "idTokenCallback"> A callback to be invoked after token is retrieved. Will be passed null value
        /// on failure. </param>
        // RVA: 0x19341B8
        public string GetIdToken()
        {
            return idToken;
        }
    }
}
