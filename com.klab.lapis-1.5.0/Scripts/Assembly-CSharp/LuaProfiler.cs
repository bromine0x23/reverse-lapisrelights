// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaProfiler
//  来源：dump_model.json + libil2cpp.so ARM64（离线 capstone 反汇编）
//        Clear 0x1F82F90 / GetID 0x1F8300C / BeginSample 0x1F8309C
//        EndSample 0x1F8312C / cctor 0x1F83130
// =============================================================================

using System.Collections.Generic;
public static class LuaProfiler
{
    public static List<string> list;   // 0x0

    // RVA: 0x1F82F90
    public static void Clear()
    {
        list.Clear();
    }

    // RVA: 0x1F8300C
    public static int GetID(string name)
    {
        int count = list.Count;
        list.Add(name);
        return count;
    }

    // RVA: 0x1F8309C
    // 0x1F830D0–0x1F83124 仅保留 List<string> 索引器的越界检查；无其他取样调用残留。
    public static void BeginSample(int id)
    {
        _ = list[id];
    }

    // RVA: 0x1F8312C
    // 二进制中仅为 RET，对应被 [Conditional] 移除的 Profiler.EndSample()。
    public static void EndSample()
    {
    }

    // RVA: 0x1F83130
    static LuaProfiler()
    {
        list = new List<string>();
    }
}
