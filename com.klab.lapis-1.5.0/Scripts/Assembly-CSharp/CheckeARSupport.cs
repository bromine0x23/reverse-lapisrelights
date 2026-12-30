// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  CheckeARSupport
//  来源：dump_model.json + IDA ARM64
//        0x19A4574 / 0x19A4668 / 0x19A4818 / 0x19A46E0
// =============================================================================

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class CheckeARSupport : MonoBehaviour
{
    public bool FoundationSupport;   // 0x18
    public bool FreeSupport;         // 0x19
    public bool MarkSupport;         // 0x1A
    public GameObject ModePannel;    // 0x20
    public GameObject FreeMode;      // 0x28
    public GameObject FoundationMode;// 0x30
    public GameObject MarkMode;      // 0x38

    // RVA: 0x19A4574
    public void StartCheck(Action denyCallback = null)
    {
        UnityEngine.Android.Permission.RequestUserPermission("android.permission.CAMERA");
        StartCoroutine(CheckARSupport(denyCallback));
    }

    // RVA: 0x19A4668
    public static bool HasCameraPermission()
    {
        return UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.CAMERA");
    }

    // RVA: 0x19A45EC / MoveNext 0x19A4818
    private IEnumerator CheckARSupport(Action denyCallback = null)
    {
        for (int i = 0; i < 12; i++)
        {
            yield return new WaitForEndOfFrame();
        }

        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.CAMERA"))
        {
            if (denyCallback != null)
            {
                denyCallback();
            }
        }

        FreeSupport = Application.HasUserAuthorization(UserAuthorization.WebCam);

        ModePannel.SetActive(true);
        MarkMode.SetActive(MarkSupport);
        FoundationMode.SetActive(FoundationSupport);
        FreeMode.SetActive(true);

        if (CheckBlacklist())
        {
            FoundationSupport = false;
            FoundationMode.SetActive(false);
            yield break;
        }

        yield return ARSession.CheckAvailability();
        FoundationSupport = ARSession.state >= ARSessionState.Ready;
        FoundationMode.SetActive(FoundationSupport);
    }

    // RVA: 0x19A46E0
    private bool CheckBlacklist()
    {
        LuaInterface.LuaTable table = Oz.Framework.Launcher.Instance.LuaMgr.luaState
            .GetTable("UIMgr", true);
        LuaInterface.LuaFunction function = table.GetLuaFunction("CheckBlacklist");
        bool result = function.Invoke<string, bool>(SystemInfo.deviceModel);
        function.Dispose();
        return result;
    }

    // RVA: 0x19A480C
    public CheckeARSupport() : base() { }
}
