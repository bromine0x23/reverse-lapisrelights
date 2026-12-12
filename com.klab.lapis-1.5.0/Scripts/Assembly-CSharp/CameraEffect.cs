// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  CameraEffect（全屏材质后处理，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

// dump 中另有 [ExecuteInEditMode]，无参数。
[ExecuteInEditMode]
public class CameraEffect : MonoBehaviour
{
    public Material EffectMaterial;   // 0x18

    // RVA: 0x19A3C1C
    public void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (EffectMaterial)   // 0x19A3C88（Object.op_Implicit）
        {
            Graphics.Blit(source, destination, EffectMaterial);   // 0x19A3CD0
        }
        else
        {
            Graphics.Blit(source, destination);                   // 0x19A3D04
        }
    }

    // RVA: 0x19A3D08
    public CameraEffect()
    {
    }
}
