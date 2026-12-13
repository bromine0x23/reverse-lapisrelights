// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UniWebViewAndroidStaticListener
//  来源：dump_model.json + IDA ARM64（0x18A851C / 0x18A8598）
// =============================================================================

using System.Reflection;
using UnityEngine;

public class UniWebViewAndroidStaticListener : MonoBehaviour
{
    // RVA: 0x18A851C
    private void Awake()
    {
        Object.DontDestroyOnLoad(gameObject);
    }

    // RVA: 0x18A8598
    private void OnJavaMessage(string message)
    {
        char[] separator = new char[] { '@' };
        string[] parts = message.Split(separator);

        if (parts.Length <= 2)
        {
            Debug.Log("Not enough parts for receiving a message.");
            return;
        }

        UniWebViewNativeListener listener = UniWebViewNativeListener.GetListener(parts[0]);
        if (listener == null)
        {
            return;
        }

        MethodInfo method = typeof(UniWebViewNativeListener).GetMethod(parts[1]);
        if (method == null)
        {
            Debug.Log("Cannot find correct method to invoke: " + parts[1]);
        }

        string[] args = new string[parts.Length - 2];
        for (int i = 0; i < args.Length; i++)
        {
            args[i] = parts[i + 2];
        }

        method.Invoke(listener, new object[] { string.Join("@", args) });
    }

    // RVA: 0x18A89BC
    public UniWebViewAndroidStaticListener() : base() { }
}
