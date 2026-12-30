// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UnityEngine.SignInWithApple
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using UnityEngine.Events;

namespace UnityEngine.SignInWithApple
{
    public enum UserDetectionStatus
    {
        LikelyReal = 0,
        Unknown = 1,
        Unsupported = 2,
    }

    public enum UserCredentialState
    {
        Revoked = 0,
        Authorized = 1,
        NotFound = 2,
    }

    public struct UserInfo
    {
        public string userId;
        public string email;
        public string displayName;
        public string idToken;
        public string error;
        public UserDetectionStatus userDetectionStatus;
    }

    [System.Serializable] public class SignInWithAppleEvent : UnityEvent<SignInWithApple.CallbackArgs>
    {
        // RVA: 0x1EE5BE4
        public SignInWithAppleEvent() { }
    }

    public class SignInWithApple
    {
        public struct CallbackArgs
        {
            public UserCredentialState credentialState;
            public UserInfo userInfo;
            public string error;
        }

        // ctor 0x1EE53F4 / Invoke 0x1EE4F44 / BeginInvoke 0x1EE5404 / EndInvoke 0x1EE5498
        public delegate void Callback(CallbackArgs args);

        // ctor 0x1EE57BC / Invoke 0x1EE57CC / BeginInvoke 0x1EE5B24 / EndInvoke 0x1EE5BD8
        private delegate void LoginCompleted(int result, UserInfo info);

        // ctor 0x1EE54A4 / Invoke 0x1EE54B4 / BeginInvoke 0x1EE5724 / EndInvoke 0x1EE57B0
        private delegate void GetCredentialStateCompleted(UserCredentialState state);

        private static Callback s_LoginCompletedCallback;      // 0x0
        private static Callback s_CredentialStateCallback;     // 0x8

        // RVA: 0x1EE4DD8
        private static void LoginCompletedCallback(int result, UserInfo info)
        {
            Callback callback = s_LoginCompletedCallback;
            s_LoginCompletedCallback = null;
            if (callback == null) return;

            callback(new CallbackArgs
            {
                credentialState = UserCredentialState.NotFound,
                userInfo = info,
                error = result == 0 ? null : (string.IsNullOrEmpty(info.error) ? "Login failed" : info.error)
            });
        }

        // RVA: 0x1EE4E98
        private static void GetCredentialStateCallback(UserCredentialState state)
        {
            Callback callback = s_CredentialStateCallback;
            s_CredentialStateCallback = null;
            callback?.Invoke(new CallbackArgs { credentialState = state });
        }

        // RVA: 0x1EE5264
        public static void GetCredentialState(string userID, Callback callback)
        {
            if (s_CredentialStateCallback != null)
                throw new InvalidOperationException("GetCredentialState already in progress.");

            s_CredentialStateCallback = callback;
            GetCredentialStateInternal(userID);
        }

        // RVA: 0x1EE52FC
        private static void GetCredentialStateInternal(string userID)
        {
            // Native credential-state query; callback is delivered via GetCredentialStateCallback.
        }

        // RVA: 0x1EE5300
        public static void Login(Callback callback)
        {
            if (s_LoginCompletedCallback != null)
                throw new InvalidOperationException("Login already in progress.");

            s_LoginCompletedCallback = callback;
            LoginInternal();
        }

        // RVA: 0x1EE539C
        public static void Abort()
        {
            s_LoginCompletedCallback = null;
        }

        // RVA: 0x1EE5398
        private static void LoginInternal()
        {
            // Native login; callback is delivered via LoginCompletedCallback.
        }

        // RVA: 0x1EE53EC
        public SignInWithApple() { }
    }
}
