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
            twitter = new AndroidJavaClass("com.twitter.sdk.android.unity.TwitterKit");
        }

        // RVA: 0x1457950
        public void Init(string consumerKey, string consumerSecret)
        {
            twitter.CallStatic("init", consumerKey, consumerSecret);
        }

        // RVA: 0x1457A44
        public void LogIn()
        {
            twitter.CallStatic("login");
        }

        // RVA: 0x1457B38
        public void LogOut()
        {
            twitter.CallStatic("logout");
        }

        // RVA: 0x1457C2C
        public TwitterKit.Unity.TwitterSession Session()
        {
            string session = twitter.CallStatic<string>("session");
            return TwitterKit.Unity.TwitterSession.Deserialize(session);
        }

        // RVA: 0x1457D30
        public void RequestEmail(TwitterKit.Unity.TwitterSession session)
        {
            twitter.CallStatic("requestEmail", TwitterKit.Unity.TwitterSession.Serialize(session));
        }

        // RVA: 0x1457E08
        public void Compose(TwitterKit.Unity.TwitterSession session, string imageUri,
            string text, string[] hashtags)
        {
            string serialized = TwitterKit.Unity.TwitterSession.Serialize(session);
            twitter.CallStatic("compose", serialized, imageUri, text, hashtags);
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
            DontDestroyOnLoad(this);
        }

        // RVA: 0x14580BC
        public void LoginComplete(string session)
        {
            Debug.Log("Login request completed");
            if (loginSuccessAction != null)
            {
                Debug.Log("calling login success action");
                loginSuccessAction(TwitterKit.Unity.TwitterSession.Deserialize(session));
            }
            else Debug.Log("FAILED calling login success action");
        }

        // RVA: 0x14581CC
        public void LoginFailed(string error)
        {
            Debug.Log("Login request failed");
            loginFailureAction?.Invoke(TwitterKit.Unity.ApiError.Deserialize(error));
        }

        // RVA: 0x1458284
        public void RequestEmailComplete(string email)
        {
            Debug.Log("Email request completed");
            emailSuccessAction?.Invoke(email);
        }

        // RVA: 0x145832C
        public void RequestEmailFailed(string error)
        {
            Debug.Log("Email request failed");
            emailFailureAction?.Invoke(TwitterKit.Unity.ApiError.Deserialize(error));
        }

        // RVA: 0x14583E4
        public void TweetComplete(string tweetId)
        {
            Debug.Log("Tweet completed");
            tweetSuccessAction?.Invoke(tweetId);
        }

        // RVA: 0x145848C
        public void TweetFailed(string error)
        {
            Debug.Log("Tweet failed");
            tweetFailureAction?.Invoke(TwitterKit.Unity.ApiError.Deserialize(error));
        }

        // RVA: 0x1458544
        public void TweetCancelled()
        {
            Debug.Log("Tweet cancelled");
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
            if (instance == null)
            {
                AwakeOnce();
                instance = this;
                DontDestroyOnLoad(this);
            }
            if (instance != this) Destroy(gameObject);
        }

        // RVA: 0x1458728
        private void AwakeOnce()
        {
            TwitterKit.Unity.Twitter.AwakeInit();
        }

        // RVA: 0x1458730
        public TwitterInit() { }
    }

    public static class Utils
    {
        private const string TWITTER_KIT = "TwitterKit";

        // RVA: 0x19C548C
        public static void Log(string message) => Log(message, "d");

        // RVA: 0x19C5604
        public static void LogError(string message) => Log(message, "e");

        // RVA: 0x19C54DC
        private static void Log(string message, string logType)
        {
            var log = new AndroidJavaClass("android.util.Log");
            log.CallStatic<int>(logType, TWITTER_KIT, message);
        }
    }
}
