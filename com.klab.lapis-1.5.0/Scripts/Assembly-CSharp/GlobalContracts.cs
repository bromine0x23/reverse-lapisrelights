using System;
using UnityEngine;

public interface IScenarioEvent
{
    void RegistEvent();
    void UnRegistEvent();
    void HandleEvent(object obj = null);
}

public interface IModuleManager
{
    T InitModule<T>(T managerRef) where T : Module;
    T GetModule<T>() where T : Module;
}

public interface VisibleCache
{
    Array GetVisible(bool[] visibility);
    Type CacheType();
}

public interface IClusterObject
{
    int Index { get; set; }
    Vector3 LocalPostion { get; set; }
    Vector3 LocalRotation { get; set; }
    Vector3 LocalScale { get; set; }
    float BoundScale { get; }
    Vector3 BoundOffset { get; }
}

public interface ISplineCurve
{
    void SetControlPoint(int index, Transform position);
    void InsertControlPoint(int index, Transform position);
    void RemoveControlPoint(int index);
    Vector3 Interpolate(float t);
}

// 1.5.0 元数据中无字段或方法。
public static class PrefabTools { }
