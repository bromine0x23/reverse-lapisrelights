// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SupportMail
//  来源：dump_model.json + IDA ARM64（0x1ACBF54/0x1ACBFD0）
// =============================================================================

using System;
using UnityEngine;

public static class SupportMail
{
    // RVA: 0x1ACBF54
    public static string StrStorage
    {
        get { return string.Format("{0:#,0}", DeviceInfo.Storage); }
    }

    // RVA: 0x1ACBFD0
    public static void RunMail(string email, string subject, string body)
    {
        string uri = string.Format("mailto:{0}?subject={1}&body={2}", email, subject, body);
        Application.OpenURL(new Uri(uri).AbsoluteUri);
    }
}
