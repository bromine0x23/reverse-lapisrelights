// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  EnemyFactory
//  来源：Il2CppDumper 元数据（签名确认）+ libil2cpp.so 反汇编（方法体）
//  敌人模型/缩放/动画控制器资源加载、构建与清理。
// =============================================================================

using System.Collections.Generic;
using Oz.ActorModule;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;

public class EnemyFactory
{
    private string m_Name;
    private string m_ModelPrefabPath;
    private string m_ScaleSettingsPath;
    private string m_AnimationControllerPath;
    private List<OverrideInfo> m_OverrideInfos;

    // RVA: 0x174CF4C
    // RVA: 0x174CF54
    public AssetRef ModelPrefab { get; private set; }
    // RVA: 0x174CF5C
    // RVA: 0x174CF64
    public AssetRef ScaleSettings { get; private set; }
    // RVA: 0x174CF6C
    // RVA: 0x174CF74
    public AssetRef RuntimeAnimatorController { get; private set; }
    // RVA: 0x174CF7C
    // RVA: 0x174CF84
    public Dictionary<string, AssetRef> OverrideClips { get; private set; }

    // RVA: 0x174CF8C
    public EnemyFactory(
        string name,
        string skeletonPrefabPath,
        string scaleSettingsPath,
        string animationControllerPath)
    {
        m_Name = name;
        m_ModelPrefabPath = skeletonPrefabPath;
        m_ScaleSettingsPath = scaleSettingsPath;
        m_AnimationControllerPath = animationControllerPath;
        m_OverrideInfos = new List<OverrideInfo>();
        OverrideClips = new Dictionary<string, AssetRef>();
    }

    // RVA: 0x174D050
    public void ApplyOverride(string originalClip, string overrideClip)
    {
        m_OverrideInfos.Add(new OverrideInfo(originalClip, overrideClip));
    }

    // RVA: 0x174D0E4
    public void CacheSync()
    {
        ModelPrefab = ResourceManager.LoadSync(m_ModelPrefabPath, typeof(GameObject));
        ScaleSettings = ResourceManager.LoadSync(m_ScaleSettingsPath, typeof(ScaleSettings));
        RuntimeAnimatorController = ResourceManager.LoadSync(
            m_AnimationControllerPath,
            typeof(RuntimeAnimatorController));

        foreach (OverrideInfo info in m_OverrideInfos)
        {
            if (!string.IsNullOrEmpty(info.originClip) && !string.IsNullOrEmpty(info.overrideClip))
            {
                OverrideClips[info.originClip] = ResourceManager.LoadSync(
                    info.overrideClip,
                    typeof(AnimationClip));
            }
        }
    }

    // RVA: 0x174D330
    // 编译器生成的方法/显示类 RVA 记录：
    // RVA: 0x174D77C (<>c__DisplayClass24_0..ctor)
    // RVA: 0x174D8F4 (<>c__DisplayClass24_0.<Cache>b__3)
    // RVA: 0x174D8DC (<Cache>b__24_0)
    // RVA: 0x174D8E4 (<Cache>b__24_1)
    // RVA: 0x174D8EC (<Cache>b__24_2)
    public void Cache()
    {
        if (!string.IsNullOrEmpty(m_ModelPrefabPath))
        {
            ResourceManager.Request(
                m_ModelPrefabPath,
                typeof(GameObject),
                (groupHandle, nodeHandle, assetRef) => ModelPrefab = assetRef);
        }

        if (!string.IsNullOrEmpty(m_ScaleSettingsPath))
        {
            ResourceManager.Request(
                m_ScaleSettingsPath,
                typeof(ScaleSettings),
                (groupHandle, nodeHandle, assetRef) => ScaleSettings = assetRef);
        }

        if (!string.IsNullOrEmpty(m_AnimationControllerPath))
        {
            ResourceManager.Request(
                m_AnimationControllerPath,
                typeof(RuntimeAnimatorController),
                (groupHandle, nodeHandle, assetRef) => RuntimeAnimatorController = assetRef);
        }

        foreach (OverrideInfo info in m_OverrideInfos)
        {
            if (string.IsNullOrEmpty(info.originClip) || string.IsNullOrEmpty(info.overrideClip))
            {
                continue;
            }

            string originClipName = info.originClip;
            ResourceManager.Request(
                info.overrideClip,
                typeof(AnimationClip),
                (groupHandle, nodeHandle, assetRef) => OverrideClips.Add(originClipName, assetRef));
        }
    }

    // RVA: 0x174D784
    public Enemy Build()
    {
        RuntimeAnimatorController controllerAsset =
            RuntimeAnimatorController.Asset as RuntimeAnimatorController;
        MotionController controller = new MotionController(controllerAsset, OverrideClips);
        return Enemy.Build(
            m_Name,
            ModelPrefab.Asset as GameObject,
            ScaleSettings.Asset as ScaleSettings,
            controller);
    }

    // RVA: 0x174D8D0
    public void Purge()
    {
        m_OverrideInfos = null;
        ModelPrefab = null;
        ScaleSettings = null;
        RuntimeAnimatorController = null;
    }
}
