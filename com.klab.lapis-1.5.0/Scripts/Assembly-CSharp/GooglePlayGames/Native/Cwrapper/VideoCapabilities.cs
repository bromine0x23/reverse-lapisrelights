// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class VideoCapabilities
{
// RVA: 0x1CE1ACC
	internal static extern bool VideoCapabilities_IsCameraSupported(HandleRef self);
// RVA: 0x1CE1B54
	internal static extern bool VideoCapabilities_IsMicSupported(HandleRef self);
// RVA: 0x1CE1BDC
	internal static extern bool VideoCapabilities_IsWriteStorageSupported(HandleRef self);
// RVA: 0x1CE1C64
	internal static extern bool VideoCapabilities_SupportsCaptureMode(HandleRef self, Types.VideoCaptureMode capture_mode);
// RVA: 0x1CE1CFC
	internal static extern bool VideoCapabilities_SupportsQualityLevel(HandleRef self, Types.VideoQualityLevel quality_level);
// RVA: 0x1CE1D94
	internal static extern void VideoCapabilities_Dispose(HandleRef self);
// RVA: 0x1CE1E14
	internal static extern bool VideoCapabilities_Valid(HandleRef self);
}

}
