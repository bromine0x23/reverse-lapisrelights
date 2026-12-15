// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GameServiceSupport
//  Google Play Game Services 支持：初始化、登录、平台 Token、成就与状态回调。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Text;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using Jackpot.Social.GameService;
using Kc.Utility;
using UnityEngine;

public class GameServiceSupport : BasePlatformSupport<GameServiceSupport>
{
    private bool isInitialized;

    // RVA: 0x192AB6C
    public override void Initialize()
    {
        if (isInitialized)
        {
            return;
        }
        if (!Kc.Config.KcAppSetting.EnablePlatformGameService)
        {
            return;
        }

        PlatformGameService.Instance.Initialize(null, null, true, false);
        isInitialized = true;
    }

    // RVA: 0x192AC14
    public void SignIn(Action onSuccess, Action onFailure)
    {
        if (!Kc.Config.KcAppSetting.EnablePlatformGameService)
        {
            onFailure?.Invoke();
            return;
        }

        if (IsSignedIn())
        {
            onSuccess?.Invoke();
            return;
        }

        PlatformGameService.Instance.Authenticate(
            () =>
            {
                Kc.Config.KcAppSetting.IsAutoGPGSSignIn = true;
                onSuccess?.Invoke();
            },
            error =>
            {
                Kc.Config.KcAppSetting.IsAutoGPGSSignIn = false;
                onFailure?.Invoke();
            });
    }

    // RVA: 0x192AD78
    public bool IsSignedIn()
    {
        if (!Kc.Config.KcAppSetting.EnablePlatformGameService)
        {
            return false;
        }

        return PlatformGameService.Instance.IsSignedIn();
    }

    // RVA: 0x192AE08
    public void GetPlatformToken(Action<string> callback, bool skipAuthenticate)
    {
        if (!Kc.Config.KcAppSetting.EnablePlatformGameService)
        {
            callback(null);
            return;
        }

        if (IsSignedIn())
        {
            EncryptReceiveToken(callback);
            return;
        }

        if (skipAuthenticate)
        {
            callback(null);
            return;
        }

        PlatformGameService.Instance.Authenticate(
            () => EncryptReceiveToken(callback),
            error =>
            {
                Debug.Log(" On Google Error");
                if (error != null)
                {
                    Debug.Log(error.ToString());
                }
                callback(null);
            });
    }

    // RVA: 0x192AF80
    private void EncryptReceiveToken(Action<string> callback)
    {
        string identifier = PlatformGameService.Instance.PlayerIdentifier();
        if (identifier != null)
        {
            AccessToken = Convert.ToBase64String(
                CryptographyUtil.PublicEncrypt(Encoding.UTF8.GetBytes(identifier)));
        }
        callback(identifier);
    }

    // RVA: 0x192B090
    public void GetState(
        Action<PlatfromLinkState> callback, Action<Action> showAccountLogin, bool skipAuthenticate)
    {
        if (showAccountLogin != null)
        {
            showAccountLogin(() => callback(PlatfromLinkState.NotConnected));
        }

        GetPlatformToken(platformToken =>
        {
            Debug.LogWarning("[Get Token From GS] " + platformToken);
            if (string.IsNullOrEmpty(platformToken) ||
                platformToken == "Unavailable Player Identification" ||
                platformToken == "UnknownID")
            {
                callback(PlatfromLinkState.NotConnected);
            }
            else
            {
                callback(PlatfromLinkState.UnKnown);
            }
        }, skipAuthenticate);
    }

    // RVA: 0x192B1A4
    public void ReportScore(string[] clearedPlatformAchievementIds)
    {
        if (!Kc.Config.KcAppSetting.EnablePlatformGameService)
        {
            return;
        }
        if (clearedPlatformAchievementIds.Length < 1)
        {
            return;
        }

        for (int i = 0; i < clearedPlatformAchievementIds.Length; i++)
        {
            ReportAchievementContext context =
                ReportAchievementContext.CreateUnlockContext(clearedPlatformAchievementIds[i]);
            context = context.OnSuccessReport(() => { });
            context = context.OnFailureReport(error => { });
            context.Execute();
        }
    }

    // RVA: 0x192B3DC
    public static bool IsAutoGPGSSignIn()
    {
        return Kc.Config.KcAppSetting.IsAutoGPGSSignIn.HasValue
            ? Kc.Config.KcAppSetting.IsAutoGPGSSignIn.Value
            : true;
    }

    // RVA: 0x192B498
    public void ShowAchievements(Action actShowPlzGCSignDlg)
    {
        if (!Kc.Config.KcAppSetting.EnablePlatformGameService)
        {
            return;
        }

        if (IsSignedIn())
        {
            PlayGamesPlatform.Instance.ShowAchievementsUI(status =>
            {
                if (status == UIStatus.NotAuthorized)
                {
                    Kc.Config.KcAppSetting.IsAutoGPGSSignIn = false;
                }
            });
            return;
        }

        // RVA: 0x192B698
        SignIn(() => ShowAchievements(null), null);
    }

    // RVA: 0x192B648
    public GameServiceSupport()
    {
    }
}
