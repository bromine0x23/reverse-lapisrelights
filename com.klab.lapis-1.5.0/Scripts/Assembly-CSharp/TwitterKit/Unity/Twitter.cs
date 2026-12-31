// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterKit.Unity.Twitter
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;
using TwitterKit.Internal;
using TwitterKit.Unity.Settings;

namespace TwitterKit.Unity
{
    public sealed class Twitter : ScriptableObject
    {
        private static ITwitter twitter;          // 0x0
        private static GameObject twitterGameObject; // 0x8

        // RVA: 0x19C7E14
        public static void AwakeInit()
        {
            twitterGameObject = new GameObject("TwitterGameObject");
            twitterGameObject.AddComponent<TwitterComponent>();
            twitter = new AndroidTwitterImpl();
        }

        // RVA: 0x19C7ED4
        public static void Init()
        {
            if (string.IsNullOrEmpty(TwitterSettings.ConsumerKey))
                Utils.LogError(TwitterSettings.API_KEY_NOT_SET);
            else if (string.IsNullOrEmpty(TwitterSettings.ConsumerSecret))
                Utils.LogError(TwitterSettings.API_SECRET_NOT_SET);
            else
                twitter.Init(TwitterSettings.ConsumerKey, TwitterSettings.ConsumerSecret);
        }

        // RVA: 0x19C8048
        public static void LogIn(Action<TwitterSession> successCallback = null,
            Action<ApiError> failureCallback = null)
        {
            twitterGameObject.GetComponent<TwitterComponent>().loginSuccessAction = successCallback;
            twitterGameObject.GetComponent<TwitterComponent>().loginFailureAction = failureCallback;
            twitter.LogIn();
        }

        // RVA: 0x19C8160
        public static void LogOut()
        {
            twitter.LogOut();
        }

        // RVA: 0x19C8220
        public static TwitterSession Session
        {
            get { return twitter.Session(); }
        }

        // RVA: 0x19C82E0
        public static void RequestEmail(TwitterSession session,
            Action<string> successCallback = null, Action<ApiError> failureCallback = null)
        {
            twitterGameObject.GetComponent<TwitterComponent>().emailSuccessAction = successCallback;
            twitterGameObject.GetComponent<TwitterComponent>().emailFailureAction = failureCallback;
            twitter.RequestEmail(session);
        }

        // RVA: 0x19C8408
        public static void Compose(TwitterSession session, string imageUri, string text,
            string[] hashtags = null, Action<string> successCallback = null,
            Action<ApiError> failureCallback = null, Action cancelCallback = null)
        {
            twitterGameObject.GetComponent<TwitterComponent>().tweetSuccessAction = successCallback;
            twitterGameObject.GetComponent<TwitterComponent>().tweetFailureAction = failureCallback;
            twitterGameObject.GetComponent<TwitterComponent>().tweetCancelAction = cancelCallback;
            twitter.Compose(session, imageUri, text, hashtags);
        }

        // RVA: 0x19C857C
        public Twitter() { }
    }
}
