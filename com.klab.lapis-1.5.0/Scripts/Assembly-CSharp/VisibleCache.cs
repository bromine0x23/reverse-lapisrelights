// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  VisibleCache<T>
//  通用可见元素缓存，维护全部数据与按可见性过滤后的数组。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;

public class VisibleCache<T> : VisibleCache
{
    public T[] All;
    public T[] Visible;

    public VisibleCache(T[] data)
    {
        All = new T[data.Length];
        Visible = new T[data.Length];
        Array.Copy(data, All, data.Length);
        Array.Copy(data, Visible, data.Length);
    }

    public VisibleCache(int count)
    {
        All = new T[count];
        Visible = new T[count];
    }

    public Type CacheType()
    {
        return typeof(T);
    }

    public T[] GetVisible(bool[] visibility)
    {
        if (visibility.Length >= 1)
        {
            int visibleIndex = 0;
            for (int i = 0; i < visibility.Length; i++)
            {
                if (visibility[i])
                {
                    Visible[visibleIndex] = All[i];
                    visibleIndex++;
                }
            }
        }
        return Visible;
    }

    Array VisibleCache.GetVisible(bool[] visibility)
    {
        return GetVisible(visibility);
    }
}
