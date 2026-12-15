// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppleIdSupport
//  使用 Sign in with Apple 登录并通过主线程回调 PlatfromLinkState。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.SignInWithApple;

public class AppleIdSupport : BasePlatformSupport<AppleIdSupport>
{
    private Action<PlatfromLinkState> _cb;

    // RVA: 0x1CC09AC
    public override void Initialize()
    {
    }

    // RVA: 0x1CC09B0
    public void Login(Action<PlatfromLinkState> callback)
    {
        _cb = callback;
        SignInWithApple.Login(new SignInWithApple.Callback(OnLogin));
    }

    // RVA: 0x1CC0A34
    public void AttRequest()
    {
        Jackpot.Platform.RequestAtt();
    }

    // RVA: 0x1CC0A3C
    public override void Abort()
    {
        SignInWithApple.Abort();
    }

    // RVA: 0x1CC0A44
    private void OnLogin(SignInWithApple.CallbackArgs args)
    {
        if (!string.IsNullOrEmpty(args.error))
        {
            Jackpot.MainThreadDispatcher.Post(() =>
            {
                Debug.LogError("[apple id error]:" + args.error);
                _cb(PlatfromLinkState.ApiError);
            });
        }
        else
        {
            Jackpot.MainThreadDispatcher.Post(() =>
            {
                Debug.LogFormat(
                    "Apple Id {0} display name {1}, userid {2}, email {3}, status {4}",
                    args.userInfo.idToken,
                    args.userInfo.displayName,
                    args.userInfo.userId,
                    args.userInfo.email,
                    args.userInfo.userDetectionStatus);
                AccessToken = args.userInfo.idToken;
                _cb(PlatfromLinkState.UnKnown);
            });
        }
    }

    // RVA: 0x1CC0B64
    public AppleIdSupport()
    {
    }
}
