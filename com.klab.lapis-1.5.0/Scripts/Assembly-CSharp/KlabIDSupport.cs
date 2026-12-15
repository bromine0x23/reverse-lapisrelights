// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  KlabIDSupport
//  KLab ID 账号授权支持：初始化平台消息接收器、启动授权并将授权码加密存入 AccessToken。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Text;
using Kc.Utility;
using UnityEngine;

public class KlabIDSupport : BasePlatformSupport<KlabIDSupport>
{
    private bool isInitialized;

    // RVA: 0x132FD94
    public override void Initialize()
    {
        if (!isInitialized)
        {
            Jackpot.PlatformMessage.PlatformMessageSetting
                .Init<Jackpot.Social.KlabId.PlatformMessageReceiver>();
            Jackpot.Social.KlabId.Config.Set(
                Kc.Config.KcAppSetting.KlabIdEndpointUrl,
                Kc.Config.KcAppSetting.KlabIdClientId,
                Kc.Config.KcAppSetting.KLabIdUrlScheme);
            isInitialized = true;
        }
    }

    // RVA: 0x132FE4C
    public void GetKlabIdAccount(Action<bool> callback)
    {
        Jackpot.Social.KlabId.Authorization.Start(authCode =>
        {
            if (string.IsNullOrEmpty(authCode))
            {
                callback(true);
                return;
            }

            AccessToken = Convert.ToBase64String(
                CryptographyUtil.PublicEncrypt(Encoding.UTF8.GetBytes(authCode)));
            callback(false);
        }, UnityEngine.Random.value.ToString());
    }

    // RVA: 0x132FF50
    public override void Abort()
    {
        Jackpot.Social.KlabId.Authorization.Abort();
    }

    // RVA: 0x132FFB0
    public void GetState(Action<PlatfromLinkState> callback, Action showAccountLogin)
    {
        showAccountLogin();
        GetKlabIdAccount(isNotConnected =>
        {
            callback(isNotConnected
                ? PlatfromLinkState.NotConnected
                : PlatfromLinkState.UnKnown);
        });
    }

    // RVA: 0x133007C
    public KlabIDSupport()
    {
    }
}
