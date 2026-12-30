// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  BasePlatformSupport<T>
//  平台账号支持抽象基类：单例、AccessToken、生命周期虚方法。
//  来源：devx-DecompilerFi-ASM/BasePlatformSupport`1.cs 泛型共享 ARM64。
// =============================================================================

using System;
using UnityEngine;

public class BasePlatformSupport<T> where T : new()
{
    private static T _instance;

    public string AccessToken { get; set; }

    // Generic shared ARM64: 0x028CD678
    public static T GetInstance()
    {
        if (_instance == null)
        {
            _instance = Activator.CreateInstance<T>();
        }
        return _instance;
    }

    // Generic shared ARM64: 0x028CD784
    public virtual void Initialize()
    {
    }

    // Generic shared ARM64: 0x028CD788
    public void CallCSharpFromLua(Action act)
    {
        if (act != null)
        {
            act();
        }
    }

    // Generic shared ARM64: 0x028CD790
    public virtual void Abort()
    {
    }

    // Generic shared ARM64: 0x028CD794
    public virtual void Logout()
    {
    }

    // Generic shared ARM64: 0x028CD7A4
    public virtual void Reset()
    {
        Logout();
    }

    // Generic shared ARM64: 0x028CD7CC
    public virtual void ShareGameScreenShot(Action<string> callback, string text, string topic, Texture2D texture = null)
    {
    }

    // Generic shared ARM64: 0x028CD7D0
    public BasePlatformSupport()
    {
    }
}
