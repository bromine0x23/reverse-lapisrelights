// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterSupport
//  使用 TwitterKit 登录、加密保存会话凭据并调用 Compose 分享截图。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Text;
using Kc.Utility;
using UnityEngine;
using TwitterKit.Unity;

public class TwitterSupport : BasePlatformSupport<TwitterSupport>
{
    private bool isInitialized;

    // RVA: 0x19C8958
    // RVA: 0x19C8960
    public string EncryptedTwitterId { get; private set; }

    // RVA: 0x19C8968
    // RVA: 0x19C8970
    public string EncryptedTwitterSecret { get; private set; }

    // RVA: 0x19C8978
    public override void Initialize()
    {
        if (!isInitialized)
        {
            Twitter.AwakeInit();
            Twitter.Init();
            isInitialized = true;
        }
    }

    // RVA: 0x19C89B0
    public override void Logout()
    {
        Twitter.LogOut();
    }

    // RVA: 0x19C89B4
    public void GetState(Action<PlatfromLinkState> callback)
    {
        GetTwitterAccount(isNotConnected =>
        {
            callback(isNotConnected
                ? PlatfromLinkState.NotConnected
                : PlatfromLinkState.UnKnown);
        });
    }

    // RVA: 0x19C8A6C
    private void GetTwitterAccount(Action<bool> callback)
    {
        TwitterSession session = Twitter.Session;
        if (session != null)
        {
            OnTwitterLoginComplete(session, () => callback(false));
            return;
        }

        Twitter.LogIn(
            twitterSession => OnTwitterLoginComplete(twitterSession, () => callback(false)),
            error => callback(true));
    }

    // RVA: 0x19C8BA4
    public override void Reset()
    {
        base.Reset();
        EncryptedTwitterId = null;
        EncryptedTwitterSecret = null;
    }

    // RVA: 0x19C8BFC
    public override void ShareGameScreenShot(
        Action<string> callback, string text, string topic, Texture2D texture = null)
    {
        if (!LineSupport.IsAppInstalled("com.twitter.android"))
        {
            callback("not_installed_twitter");
            return;
        }

        TwitterSession session = Twitter.Session;
        if (session != null)
        {
            OnTwitterLoginWithComposeComplete(session, callback, text, topic, texture);
            return;
        }

        Twitter.LogIn(
            twitterSession => OnTwitterLoginWithComposeComplete(
                twitterSession, callback, text, topic, texture),
            error =>
            {
                Debug.LogWarningFormat(
                    "Twitter Error code {0}, msg {1}", error.code, error.message);
                callback("successed");
            });
    }

    // RVA: 0x19C8D98
    private void OnTwitterLoginWithComposeComplete(
        TwitterSession session, Action<string> callback, string text, string topic, Texture2D texture = null)
    {
        string imageUri = LineSupport.saveTextureToPath(texture);
        string[] hashtags = new string[1];
        hashtags[0] = topic;
        Twitter.Compose(
            session,
            imageUri,
            text,
            hashtags,
            tweetId => callback("successed"),
            error =>
            {
                if (error != null)
                {
                    Debug.Log("Tweet Failed " + error.message);
                }
                callback("successed");
            },
            () => callback("successed"));
    }

    // RVA: 0x19C8F6C
    private void OnTwitterLoginComplete(TwitterSession session, Action callback)
    {
        EncryptedTwitterId = Convert.ToBase64String(
            CryptographyUtil.PublicEncrypt(
                Encoding.UTF8.GetBytes(session.id.ToString())));
        AccessToken = Convert.ToBase64String(
            CryptographyUtil.PublicEncrypt(
                Encoding.UTF8.GetBytes(session.authToken.token)));
        EncryptedTwitterSecret = Convert.ToBase64String(
            CryptographyUtil.PublicEncrypt(
                Encoding.UTF8.GetBytes(session.authToken.secret)));
        callback();
    }

    // RVA: 0x19C9108
    public TwitterSupport()
    {
    }
}
