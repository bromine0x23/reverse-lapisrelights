// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterKit.Unity.Twitter
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;
using TwitterKit.Internal;

namespace TwitterKit.Unity
{
    public sealed class Twitter : ScriptableObject
    {
        private static ITwitter twitter;          // 0x0
        private static GameObject twitterGameObject; // 0x8

        // RVA: 0x19C7E14
        public static void AwakeInit()
        {
            if (twitterGameObject != null) return;

            twitterGameObject = new GameObject("TwitterKit");
            UnityEngine.Object.DontDestroyOnLoad(twitterGameObject);
            twitterGameObject.AddComponent<TwitterComponent>();
            twitter = new AndroidTwitterImpl();
        }

        // RVA: 0x19C7ED4
        public static void Init()
        {
            if (twitter != null) return;

            string key = TwitterKit.Unity.Settings.TwitterSettings.ConsumerKey;
            string secret = TwitterKit.Unity.Settings.TwitterSettings.ConsumerSecret;
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(secret))
            {
                TwitterKit.Internal.Utils.LogError("Twitter API Key/Secret is not set.");
                return;
            }

            AwakeInit();
            twitter.Init(key, secret);
        }

        // RVA: 0x19C8048
        public static void LogIn(Action<TwitterSession> successCallback = null,
            Action<ApiError> failureCallback = null)
        {
            Init();
            if (twitter == null) return;

            TwitterComponent component = twitterGameObject.GetComponent<TwitterComponent>();
            component.loginSuccessAction = successCallback;
            component.loginFailureAction = failureCallback;
            twitter.LogIn();
        }

        // RVA: 0x19C8160
        public static void LogOut()
        {
            if (twitter == null) return;
            twitter.LogOut();
        }

        // RVA: 0x19C8220
        public static TwitterSession Session
        {
            get { return twitter?.Session(); }
        }

        // RVA: 0x19C82E0
        public static void RequestEmail(TwitterSession session,
            Action<string> successCallback = null, Action<ApiError> failureCallback = null)
        {
            if (twitter == null) return;

            TwitterComponent component = twitterGameObject.GetComponent<TwitterComponent>();
            component.emailSuccessAction = successCallback;
            component.emailFailureAction = failureCallback;
            twitter.RequestEmail(session);
        }

        // RVA: 0x19C8408
        public static void Compose(TwitterSession session, string imageUri, string text,
            string[] hashtags = null, Action<string> successCallback = null,
            Action<ApiError> failureCallback = null, Action cancelCallback = null)
        {
            if (twitter == null) return;

            TwitterComponent component = twitterGameObject.GetComponent<TwitterComponent>();
            component.tweetSuccessAction = successCallback;
            component.tweetFailureAction = failureCallback;
            component.tweetCancelAction = cancelCallback;
            twitter.Compose(session, imageUri, text, hashtags);
        }

        // RVA: 0x19C857C
        public Twitter() { }
    }
}
