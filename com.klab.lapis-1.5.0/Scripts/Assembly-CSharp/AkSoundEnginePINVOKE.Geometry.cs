// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSoundEnginePINVOKE（Wwise 几何 SWIG 边界，全局命名空间）
//  来源：Il2CppDumper 元数据（extern 名称与签名）
// =============================================================================

using System;
using System.Runtime.InteropServices;

internal static partial class AkSoundEnginePINVOKE
{
    // ---- AkTriangle ----
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkTriangle__SWIG_0();
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkTriangle__SWIG_1(ushort jarg1, ushort jarg2, ushort jarg3, ushort jarg4);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkTriangle(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkTriangle_point0_set(IntPtr jarg1, ushort jarg2);
    [DllImport("AkSoundEngine")] internal static extern ushort CSharp_AkTriangle_point0_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkTriangle_point1_set(IntPtr jarg1, ushort jarg2);
    [DllImport("AkSoundEngine")] internal static extern ushort CSharp_AkTriangle_point1_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkTriangle_point2_set(IntPtr jarg1, ushort jarg2);
    [DllImport("AkSoundEngine")] internal static extern ushort CSharp_AkTriangle_point2_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkTriangle_surface_set(IntPtr jarg1, ushort jarg2);
    [DllImport("AkSoundEngine")] internal static extern ushort CSharp_AkTriangle_surface_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkTriangle_Clear(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkTriangle_GetSizeOf();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkTriangle_Clone(IntPtr jarg1, IntPtr jarg2);

    // ---- AkAcousticSurface ----
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkAcousticSurface();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkAcousticSurface(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAcousticSurface_textureID_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkAcousticSurface_textureID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAcousticSurface_occlusion_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkAcousticSurface_occlusion_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAcousticSurface_strName_set(IntPtr jarg1, string jarg2);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_AkAcousticSurface_strName_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAcousticSurface_Clear(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAcousticSurface_DeleteName(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkAcousticSurface_GetSizeOf();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAcousticSurface_Clone(IntPtr jarg1, IntPtr jarg2);
}
