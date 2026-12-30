// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  PlaySound
//  来源：dump_model.json + IDA ARM64（smallbatch7.json）
// =============================================================================

using System.Collections.Generic;
using Oz.Framework.SoundModule;
using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public List<string> Banks;   // 0x18

    // RVA: 0x1535E0C
    private void Start()
    {
        LoadBanks();
    }

    // RVA: 0x1535E10
    public void LoadBanks()
    {
        foreach (string bank in Banks)
            SoundManager.LoadBank(bank, false, false);
    }

    // RVA: 0x1535F04
    public void PostEvent(string EventName)
    {
        SoundManager.PostEvent(EventName, gameObject);
    }

    // RVA: 0x1535F34
    public PlaySound()
    {
        Banks = new List<string>();
    }
}
