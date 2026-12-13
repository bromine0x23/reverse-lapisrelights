// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClockRecorder
//  来源：dump_model.json + IDA ARM64
//        StartRecord 0x20F8B8C / StartRecordTotal 0x20F8C40 / GetRecordTotal 0x20F8CF4
//        SetRecord 0x20F8EA8 / OutputTime 0x20F90EC / cctor 0x20F9300
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public class ClockRecorder
{
    private static Dictionary<string, long> dic;   // 0x0
    private static long currentTime;               // 0x8
    private static long currentTimeTotal;          // 0x10

    // RVA: 0x20F8B8C
    public static void StartRecord()
    {
        currentTime = DateTime.Now.Ticks;
    }

    // RVA: 0x20F8C40
    public static void StartRecordTotal()
    {
        currentTimeTotal = DateTime.Now.Ticks;
    }

    // RVA: 0x20F8CF4
    public static void GetRecordTotal()
    {
        object[] args = new object[1];
        args[0] = (DateTime.Now.Ticks - currentTimeTotal) / 10000L;
        Debug.LogFormat("[RecordTotal] Total Used Time : {0} ms", args);
        currentTimeTotal = DateTime.Now.Ticks;
    }

    // RVA: 0x20F8EA8
    public static void SetRecord(string key)
    {
        if (!dic.ContainsKey(key))
        {
            long elapsed = (DateTime.Now.Ticks - currentTime) / 10000L;
            dic.Add(key, elapsed);
            Debug.LogFormat("[Record]{0} Used Time : {1} ms", new object[] { key, dic[key] });
        }
    }

    // RVA: 0x20F90EC
    public static void OutputTime()
    {
        long total = 0L;
        foreach (long value in dic.Values)
        {
            total += value;
        }

        Debug.LogFormat("[Record]Total Used Time : {0} ms", new object[] { total });
        dic.Clear();
    }

    // RVA: 0x20F92F8
    public ClockRecorder() { }

    // RVA: 0x20F9300
    static ClockRecorder()
    {
        dic = new Dictionary<string, long>();
    }
}
