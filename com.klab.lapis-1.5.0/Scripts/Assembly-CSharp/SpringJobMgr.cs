// Lapis Re:Lights 1.5.0 | Assembly-CSharp.dll | IDA ARM64: spring-jobs.json
using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine.Jobs;

public class SpringJobMgr
{
    private static HashSet<int> mgrHolder;
    private static Dictionary<int, SpringBoneJob> startJobDic;
    private static Dictionary<int, ApplySpringBoneResultJob> endJobDic;
    private static Dictionary<int, TransformAccessArray> endJobAccessArray;
    private static Dictionary<int, JobHandle> jobhandlerDic;
    private static int currentMgrCount;
    private static int currentJobCount;

    // RVA: 0x1D6EFC8
    public static void AddJobAndSchedule(SpringBoneJob jobStart, ApplySpringBoneResultJob jobEnd,
        TransformAccessArray transAcc, int index)
    {
        if (index == -1) return;
        startJobDic[index] = jobStart;
        endJobDic[index] = jobEnd;
        endJobAccessArray[index] = transAcc;
        JobHandle dependency = jobStart.Schedule();
        jobhandlerDic[index] = endJobDic[index].Schedule(endJobAccessArray[index], dependency);
        JobHandle.ScheduleBatchedJobs();
    }

    // RVA: 0x1D6F1FC
    public static void AddJobAndSchedule(SpringBoneJob jobStart, ApplySpringBoneEditorJob jobEnd,
        TransformAccessArray transAcc, int index)
    {
        if (index == -1) return;
        JobHandle dependency = jobStart.Schedule();
        jobhandlerDic[index] = jobEnd.Schedule(transAcc, dependency);
        JobHandle.ScheduleBatchedJobs();
    }

    // RVA: 0x1D6F33C
    public static void AddJobAndSchedule(SpringBoneJob jobBones, int index)
    {
        if (index == -1) return;
        jobhandlerDic[index] = jobBones.Schedule();
        JobHandle.ScheduleBatchedJobs();
    }

    // RVA: 0x1D6F434
    public static void AddSpingMgr(int idx)
    {
        if (idx == -1 || mgrHolder.Contains(idx)) return;
        mgrHolder.Add(idx);
        currentMgrCount++;
    }

    // RVA: 0x1D6F518
    public static void RemoveSpingMgr(int idx)
    {
        if (idx == -1) return;
        startJobDic.Remove(idx);
        endJobDic.Remove(idx);
        endJobAccessArray.Remove(idx);
        JobHandle? handle = GetHandlerByIndex(idx);
        if (handle.HasValue) handle.Value.Complete();
        jobhandlerDic.Remove(idx);
        if (!mgrHolder.Contains(idx)) return;
        mgrHolder.Remove(idx);
        currentMgrCount--;
    }

    // RVA: 0x1D6F700
    public static JobHandle? GetHandlerByIndex(int index)
    {
        if (jobhandlerDic.ContainsKey(index)) return jobhandlerDic[index];
        return null;
    }

    // RVA: 0x1D6F814
    public SpringJobMgr() : base() { }

    // RVA: 0x1D6F81C
    static SpringJobMgr()
    {
        mgrHolder = new HashSet<int>();
        startJobDic = new Dictionary<int, SpringBoneJob>();
        endJobDic = new Dictionary<int, ApplySpringBoneResultJob>();
        endJobAccessArray = new Dictionary<int, TransformAccessArray>();
        jobhandlerDic = new Dictionary<int, JobHandle>();
    }
}
