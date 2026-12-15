// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  NofiticationInit
//  Firebase 初始化与 FCM Token/消息回调。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Threading.Tasks;
using Firebase;
using Firebase.Messaging;
using UnityEngine;

public class NofiticationInit : MonoBehaviour
{
    // RVA: 0x16A17C4
    private void Awake()
    {
        Debug.Log("NofiticationInit.Awake()");
        // RVA: 0x16A1AF0 (compiler-generated <Awake>b__0_0)
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            if (task.Result != DependencyStatus.Available)
            {
                Debug.LogError(string.Format(
                    "Could not resolve all Firebase dependencies: {0}", task.Result));
            }
            else
            {
                InitFireBaseMessaging();
            }
        });
    }

    // RVA: 0x16A18C0
    private void InitFireBaseMessaging()
    {
        FirebaseMessaging.TokenReceived += OnTokenReceived;
        FirebaseMessaging.MessageReceived += OnMessageReceived;
    }

    // RVA: 0x16A199C
    public void OnTokenReceived(object sender, TokenReceivedEventArgs token)
    {
        Debug.Log("Received Registration Token: " + token.Token);
        PlayerPrefs.SetString("PUSH_TOKEN", token.Token);
    }

    // RVA: 0x16A1A44
    public void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        Debug.Log("Received a new message from: " + e.Message.From);
    }

    // RVA: 0x16A1AE8
    public NofiticationInit()
    {
    }
}
