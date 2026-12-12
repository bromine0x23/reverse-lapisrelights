// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkGameObjEnvironmentData（AkGameObj 的环境/AuxSend 状态，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 8 个方法 + 构造器。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class AkGameObjEnvironmentData
{
    private readonly List<AkEnvironment> activeEnvironments;            // 0x10
    private readonly List<AkEnvironment> activeEnvironmentsFromPortals; // 0x18
    private readonly List<AkEnvironmentPortal> activePortals;           // 0x20
    private readonly AkAuxSendArray auxSendValues;                      // 0x28
    private Vector3 lastPosition;                                       // 0x30
    private bool hasEnvironmentListChanged;                             // 0x3C
    private bool hasActivePortalListChanged;                            // 0x3D
    private bool hasSentZero;                                           // 0x3E

    // RVA: 0x1FD8F34
    public AkGameObjEnvironmentData()
    {
        activeEnvironments = new List<AkEnvironment>();             // 0x1FD8F90
        activeEnvironmentsFromPortals = new List<AkEnvironment>();  // 0x1FD8FA8
        activePortals = new List<AkEnvironmentPortal>();            // 0x1FD8FD0
        auxSendValues = new AkAuxSendArray();                       // 0x1FD8FEC
        lastPosition = Vector3.zero;                                // 0x1FD901C
        hasEnvironmentListChanged = true;                           // 0x1FD9024（0x3C）
        hasActivePortalListChanged = true;                          // 0x1FD9024（0x3D）
        hasSentZero = false;                                        // 0x3E
    }

    // RVA: 0x1FD9178
    public void UpdateAuxSend(GameObject gameObject, Vector3 position)
    {
        if (!hasEnvironmentListChanged && !hasActivePortalListChanged   // 0x1FD91CC
            && lastPosition == position)                                // 0x1FD9220
        {
            return;
        }

        auxSendValues.Reset();                                          // 0x1FD9240

        AddHighestPriorityEnvironmentsFromPortals(position);            // 0x1FD9244
        AddHighestPriorityEnvironments(position);                       // 0x1FD924C

        int count = auxSendValues.Count();                              // 0x1FD925C
        if (!hasSentZero || count != 0)                                 // 0x1FD9260 / 0x1FD9264
        {
            auxSendValues.SetValues(gameObject);                        // 0x1FD926C
        }

        lastPosition = position;                                        // 0x1FD9278
        hasSentZero = count == 0;                                       // 0x1FD9280
        hasEnvironmentListChanged = false;                              // 0x1FD9284
        hasActivePortalListChanged = false;
    }

    // RVA: 0x1FD9A90
    private void AddHighestPriorityEnvironmentsFromPortals(Vector3 position)
    {
        for (int i = 0; i < activePortals.Count; i++)          // 0x1FD9B18
        {
            AkEnvironmentPortal portal = activePortals[i];     // 0x1FD9B34

            if (portal.EnvironmentsShareAuxBus)                 // 0x1FD9B44
            {
                AkEnvironment env = portal.environments[0];     // 0x1FD9B5C
                if (env == null)                                // 0x1FD9B84
                {
                    continue;
                }

                if (activeEnvironmentsFromPortals.BinarySearch(
                        env, AkEnvironment.s_compareByPriority) > AkEnvironment.MAX_NB_ENVIRONMENTS - 1)   // 0x1FD9BC8
                {
                    continue;
                }

                uint auxBusId = env.data.Id;                    // 0x1FD9BDC
                if (!auxSendValues.Contains(auxBusId))          // 0x1FD9BF8
                {
                    auxSendValues.Add(auxBusId, 1.0f);          // 0x1FD9C0C
                    if (auxSendValues.isFull)                   // 0x1FD9C20
                    {
                        return;
                    }
                }
            }
            else
            {
                for (int j = 0; j < portal.environments.Length; j++)   // 0x1FD9C3C
                {
                    AkEnvironment env = portal.environments[j];         // 0x1FD9C48
                    if (env == null)                                    // 0x1FD9C70
                    {
                        continue;
                    }

                    if (activeEnvironmentsFromPortals.BinarySearch(
                            env, AkEnvironment.s_compareByPriority) > AkEnvironment.MAX_NB_ENVIRONMENTS - 1)   // 0x1FD9CB4
                    {
                        continue;
                    }

                    uint auxBusId = env.data.Id;                        // 0x1FD9CC8
                    if (auxSendValues.Contains(auxBusId))               // 0x1FD9CE4
                    {
                        continue;
                    }

                    auxSendValues.Add(auxBusId,
                        portal.GetAuxSendValueForPosition(position, j));   // 0x1FD9D10

                    if (auxSendValues.isFull)                           // 0x1FD9D20
                    {
                        return;
                    }
                }
            }
        }
    }

    // RVA: 0x1FD9D6C
    private void AddHighestPriorityEnvironments(Vector3 position)
    {
        if (auxSendValues.isFull)                                  // 0x1FD9DB4
        {
            return;
        }

        if (auxSendValues.Count() >= activeEnvironments.Count)     // 0x1FD9DD4
        {
            return;
        }

        for (int i = 0; i < activeEnvironments.Count; i++)         // 0x1FD9DDC
        {
            AkEnvironment env = activeEnvironments[i];             // 0x1FD9E00
            uint auxBusId = env.data.Id;                           // 0x1FD9E14

            if (i != 0 && env.isDefault)                           // 0x1FD9E24
            {
                continue;
            }

            if (auxSendValues.Contains(auxBusId))                  // 0x1FD9E38
            {
                continue;
            }

            auxSendValues.Add(auxBusId, 1.0f);                     // 0x1FD9E4C

            if (env.excludeOthers || auxSendValues.isFull)         // 0x1FD9E54 / 0x1FD9E64
            {
                return;
            }
        }
    }

    // RVA: 0x1FD9E98
    private void TryAddEnvironment(AkEnvironment env)
    {
        if (env == null)                                           // 0x1FD9F08
        {
            return;
        }

        int index = activeEnvironmentsFromPortals.BinarySearch(
            env, AkEnvironment.s_compareByPriority);               // 0x1FD9F54
        if (index < 0)                                             // 0x1FD9F58
        {
            activeEnvironmentsFromPortals.Insert(~index, env);     // 0x1FD9F7C
        }

        index = activeEnvironments.BinarySearch(
            env, AkEnvironment.s_compareBySelectionAlgorithm);     // 0x1FD9FB8
        if (index < 0)
        {
            activeEnvironments.Insert(~index, env);                // 0x1FD9FD8
        }

        hasEnvironmentListChanged = true;                          // 0x1FD9FE0
    }

    // RVA: 0x1FD9FFC
    private void RemoveEnvironment(AkEnvironment env)
    {
        activeEnvironmentsFromPortals.Remove(env);   // 0x1FDA050
        activeEnvironments.Remove(env);              // 0x1FDA064
        hasEnvironmentListChanged = true;            // 0x1FDA06C
    }

    // RVA: 0x1FD9040
    public void AddAkEnvironment(Collider environmentCollider, Collider gameObjectCollider)
    {
        AkEnvironmentPortal portal = environmentCollider.GetComponent<AkEnvironmentPortal>();   // 0x1FD9090

        if (portal == null)                                                          // 0x1FD90C8
        {
            TryAddEnvironment(environmentCollider.GetComponent<AkEnvironment>());   // 0x1FD90E0
        }
        else
        {
            activePortals.Add(portal);              // 0x1FD9114
            hasActivePortalListChanged = true;      // 0x1FD911C

            for (int i = 0; i < portal.environments.Length; i++)          // 0x1FD9138
            {
                TryAddEnvironment(portal.environments[i]);                // 0x1FD914C
            }
        }
    }

    // RVA: 0x1FDA084
    private bool AkEnvironmentBelongsToActivePortals(AkEnvironment env)
    {
        for (int i = 0; i < activePortals.Count; i++)          // 0x1FDA0E0
        {
            AkEnvironment[] environments = activePortals[i].environments;   // 0x1FDA118
            for (int j = 0; j < environments.Length; j++)      // 0x1FDA124
            {
                if (env == environments[j])                    // 0x1FDA158
                {
                    return true;                               // 0x1FDA184
                }
            }
        }

        return false;                                          // 0x1FDA1A0
    }

    // RVA: 0x1FD9788
    public void RemoveAkEnvironment(Collider environmentCollider, Collider gameObjectCollider)
    {
        AkEnvironmentPortal portal = environmentCollider.GetComponent<AkEnvironmentPortal>();   // 0x1FD97EC

        if (portal != null)                                             // 0x1FD9824
        {
            for (int i = 0; i < portal.environments.Length; i++)        // 0x1FD9844
            {
                AkEnvironment env = portal.environments[i];             // 0x1FD9854
                if (env == null)                                       // 0x1FD9878
                {
                    continue;
                }

                // 玩家仍在重叠区域内时不移除该环境。
                if (!gameObjectCollider.bounds.Intersects(env.Collider.bounds))   // 0x1FD98D8
                {
                    RemoveEnvironment(env);                            // 0x1FD98E8
                }
            }

            activePortals.Remove(portal);                              // 0x1FD990C
            hasActivePortalListChanged = true;                         // 0x1FD9914
        }
        else
        {
            AkEnvironment env = environmentCollider.GetComponent<AkEnvironment>();   // 0x1FD992C
            if (env != null                                              // 0x1FD995C
                && !AkEnvironmentBelongsToActivePortals(env))             // 0x1FD9970
            {
                RemoveEnvironment(env);                                  // 0x1FD997C
            }
        }
    }
}
