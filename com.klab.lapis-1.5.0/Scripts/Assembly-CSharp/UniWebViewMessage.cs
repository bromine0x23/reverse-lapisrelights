// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UniWebViewMessage
//  解析 UniWebView URL 消息为 Scheme / Path / Args。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine.Networking;

public struct UniWebViewMessage
{
    // RVA: 0x18A9854
    // RVA: 0x18A985C
    public string RawMessage { get; private set; }
    // RVA: 0x18A9864
    // RVA: 0x18A986C
    public string Scheme { get; private set; }
    // RVA: 0x18A9874
    // RVA: 0x18A987C
    public string Path { get; private set; }
    // RVA: 0x18A9884
    // RVA: 0x18A988C
    public Dictionary<string, string> Args { get; private set; }

    // RVA: 0x18A64B0
    public UniWebViewMessage(string rawMessage)
    {
        RawMessage = rawMessage;
        Scheme = null;
        Path = null;
        Args = null;

        UniWebViewLogger.Instance.Debug("Try to parse raw message: " + rawMessage);
        string[] parts = rawMessage.Split(new string[] { "://" }, StringSplitOptions.None);
        if (parts.Length < 2)
        {
            UniWebViewLogger.Instance.Critical(
                "Bad url scheme. Can not be parsed to UniWebViewMessage: " + rawMessage);
            return;
        }

        Scheme = parts[0];
        UniWebViewLogger.Instance.Debug("Get scheme: " + Scheme);

        string pathAndArgs = "";
        for (int i = 1; i < parts.Length; i++)
        {
            pathAndArgs += parts[i];
        }
        UniWebViewLogger.Instance.Verbose("Build path and args string: " + pathAndArgs);

        string[] pathParts = pathAndArgs.Split(new char[] { '?' });
        Path = UnityWebRequest.UnEscapeURL(pathParts[0].TrimEnd('/'));
        Args = new Dictionary<string, string>();
        if (pathParts.Length < 2)
        {
            return;
        }

        string[] pairs = pathParts[1].Split(new char[] { '&' });
        if (pairs.Length < 1)
        {
            return;
        }

        for (int i = 0; i < pairs.Length; i++)
        {
            string[] kv = pairs[i].Split(new char[] { '=' });
            if (kv.Length < 2)
            {
                continue;
            }

            string key = UnityWebRequest.UnEscapeURL(kv[0]);
            string value = UnityWebRequest.UnEscapeURL(kv[1]);
            if (Args.ContainsKey(key))
            {
                Args[key] = Args[key] + "," + value;
            }
            else
            {
                Args[key] = value;
            }
            UniWebViewLogger.Instance.Debug(
                "Get arg, key: " + key + " value: " + Args[key]);
        }
    }
}
