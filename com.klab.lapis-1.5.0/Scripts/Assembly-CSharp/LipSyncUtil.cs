// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LipSyncUtil
//  来源：dump_model.json + IDA ARM64（0x133998C / 0x1339A84）
// =============================================================================

using Oz.Framework.SoundModule;
using UnityEngine;

public class LipSyncUtil
{
    // RVA: 0x133998C
    public void PlayVoice(string eventName, GameObject gameObject, LipSync[] lips)
    {
        AkCallbackManager.EventCallback callback = new AkCallbackManager.EventCallback(OnEvent);
        uint playingId = SoundManager.PostEvent(eventName, gameObject, 5u, callback, lips);

        if (playingId != 0 && lips != null)
        {
            for (int i = 0; i < lips.Length; i++)
            {
                lips[i].LipSyncEnabled = true;
            }
        }
    }

    // RVA: 0x1339A84
    private void OnEvent(object in_cookie, AkCallbackType in_type, object in_info)
    {
        if (in_cookie == null || in_info == null)
        {
            return;
        }

        LipSync[] lips = in_cookie as LipSync[];
        if (lips == null)
        {
            return;
        }

        if ((in_type & AkCallbackType.AK_Marker) == 0)
        {
            return;
        }

        AkMarkerCallbackInfo marker = in_info as AkMarkerCallbackInfo;
        if (marker == null)
        {
            return;
        }

        string[] parts = marker.strLabel.Split('_');
        if (parts.Length <= 1)
        {
            return;
        }

        int volume;
        int.TryParse(parts[1], out volume);

        for (int i = 0; i < lips.Length; i++)
        {
            lips[i].OnLipMarker(parts[0], volume);
        }
    }

    // RVA: 0x1339CF0
    public LipSyncUtil() { }
}
