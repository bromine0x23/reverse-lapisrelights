// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaProfiler
//  来源：dump_model.json + libil2cpp.so ARM64（离线 capstone 反汇编）
//        Clear 0x1F82F90 / GetID 0x1F8300C / BeginSample 0x1F8309C
//        EndSample 0x1F8312C / cctor 0x1F83130
// =============================================================================

using System.Collections.Generic;
public class LuaProfiler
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
        list.Add(name);
        return list.Count - 1;
    }

    // RVA: 0x1F8309C
    // [推断] 二进制中仅保留 list[id] 的越界检查；原 Profiler.BeginSample 调用应已被 [Conditional] 移除。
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
