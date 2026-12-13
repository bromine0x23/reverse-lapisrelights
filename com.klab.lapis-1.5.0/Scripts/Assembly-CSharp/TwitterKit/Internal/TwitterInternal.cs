// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterKit.Internal
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

namespace TwitterKit.Internal
{
    internal interface ITwitter
    {
        void Init(string consumerKey, string consumerSecret);
        void LogIn();
        void LogOut();
        TwitterKit.Unity.TwitterSession Session();
        void RequestEmail(TwitterKit.Unity.TwitterSession session);
        void Compose(TwitterKit.Unity.TwitterSession session, string imageUri, string text,
            string[] hashtags);
    }

    internal class AndroidTwitterImpl : ITwitter
    {
        private AndroidJavaClass twitter; // 0x10

        // RVA: 0x1457F70
        public AndroidTwitterImpl()
        {
            twitter = new AndroidJavaClass("com.twitter.sdk.android.core.Twitter");
        }

        // RVA: 0x1457950
        public void Init(string consumerKey, string consumerSecret)
        {
            if (twitter != null) twitter.CallStatic("init", consumerKey, consumerSecret);
        }

        // RVA: 0x1457A44
        public void LogIn()
        {
            if (twitter != null) twitter.CallStatic("logIn");
        }

        // RVA: 0x1457B38
        public void LogOut()
        {
            if (twitter != null) twitter.CallStatic("logOut");
        }

        // RVA: 0x1457C2C
        public TwitterKit.Unity.TwitterSession Session()
        {
            if (twitter == null) return null;
            string session = twitter.CallStatic<string>("getSession");
            return TwitterKit.Unity.TwitterSession.Deserialize(session);
        }

        // RVA: 0x1457D30
        public void RequestEmail(TwitterKit.Unity.TwitterSession session)
        {
            if (twitter != null)
                twitter.CallStatic("requestEmail",
                    TwitterKit.Unity.TwitterSession.Serialize(session));
        }

        // RVA: 0x1457E08
        public void Compose(TwitterKit.Unity.TwitterSession session, string imageUri,
            string text, string[] hashtags)
        {
            if (twitter != null)
                twitter.CallStatic("compose", TwitterKit.Unity.TwitterSession.Serialize(session),
                    imageUri, text, hashtags);
        }
    }

    internal class TwitterComponent : MonoBehaviour
    {
        // RVA: 0x1457FE4 / 0x1457FEC
        public Action<TwitterKit.Unity.TwitterSession> loginSuccessAction { get; set; } // 0x18
        // RVA: 0x1457FF4 / 0x1457FFC
        public Action<TwitterKit.Unity.ApiError> loginFailureAction { get; set; }      // 0x20
        // RVA: 0x1458004 / 0x145800C
        public Action<string> emailSuccessAction { get; set; }                         // 0x28
        // RVA: 0x1458014 / 0x145801C
        public Action<TwitterKit.Unity.ApiError> emailFailureAction { get; set; }      // 0x30
        // RVA: 0x1458024 / 0x145802C
        public Action<string> tweetSuccessAction { get; set; }                         // 0x38
        // RVA: 0x1458034 / 0x145803C
        public Action<TwitterKit.Unity.ApiError> tweetFailureAction { get; set; }      // 0x40
        // RVA: 0x1458044 / 0x145804C
        public Action tweetCancelAction { get; set; }                                 // 0x48

        // RVA: 0x1458054
        public void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        // RVA: 0x14580BC
        public void LoginComplete(string session)
        {
            TwitterKit.Unity.TwitterSession parsed =
                TwitterKit.Unity.TwitterSession.Deserialize(session);
            if (parsed != null) loginSuccessAction?.Invoke(parsed);
            else loginFailureAction?.Invoke(new TwitterKit.Unity.ApiError(0, "Invalid session"));
        }

        // RVA: 0x14581CC
        public void LoginFailed(string error)
        {
            loginFailureAction?.Invoke(TwitterKit.Unity.ApiError.Deserialize(error));
        }

        // RVA: 0x1458284
        public void RequestEmailComplete(string email)
        {
            emailSuccessAction?.Invoke(email);
        }

        // RVA: 0x145832C
        public void RequestEmailFailed(string error)
        {
            emailFailureAction?.Invoke(TwitterKit.Unity.ApiError.Deserialize(error));
        }

        // RVA: 0x14583E4
        public void TweetComplete(string tweetId)
        {
            tweetSuccessAction?.Invoke(tweetId);
        }

        // RVA: 0x145848C
        public void TweetFailed(string error)
        {
            tweetFailureAction?.Invoke(TwitterKit.Unity.ApiError.Deserialize(error));
        }

        // RVA: 0x1458544
        public void TweetCancelled()
        {
            tweetCancelAction?.Invoke();
        }

        // RVA: 0x14585D0
        public TwitterComponent() { }
    }

    public class TwitterInit : MonoBehaviour
    {
        private static TwitterInit instance; // 0x0

        // RVA: 0x14585D8
        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
            AwakeOnce();
        }

        // RVA: 0x1458728
        private void AwakeOnce()
        {
            TwitterKit.Unity.Twitter.Init();
        }

        // RVA: 0x1458730
        public TwitterInit() { }
    }

    public static class Utils
    {
        private const string TWITTER_KIT = "TwitterKit";

        // RVA: 0x19C548C
        public static void Log(string message) => Log(message, "Log");

        // RVA: 0x19C5604
        public static void LogError(string message) => Log(message, "Error");

        // RVA: 0x19C54DC
        private static void Log(string message, string logType)
        {
            string text = "[" + TWITTER_KIT + "] " + message;
            if (logType == "Error") Debug.LogError(text);
            else Debug.Log(text);
        }
    }
}
