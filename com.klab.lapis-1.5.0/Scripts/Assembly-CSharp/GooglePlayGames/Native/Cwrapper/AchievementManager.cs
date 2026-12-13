// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class AchievementManager
{
	internal delegate void FetchAllCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void FetchCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void ShowAllUICallback(CommonErrorStatus.UIStatus arg0, IntPtr arg1);
// RVA: 0x193C7E0
	internal static extern void AchievementManager_FetchAll(HandleRef self, Types.DataSource data_source, FetchAllCallback callback, IntPtr callback_arg);
// RVA: 0x193C890
	internal static extern void AchievementManager_Reveal(HandleRef self, string achievement_id);
// RVA: 0x193C934
	internal static extern void AchievementManager_Unlock(HandleRef self, string achievement_id);
// RVA: 0x193C9D8
	internal static extern void AchievementManager_ShowAllUI(HandleRef self, ShowAllUICallback callback, IntPtr callback_arg);
// RVA: 0x193CA78
	internal static extern void AchievementManager_SetStepsAtLeast(HandleRef self, string achievement_id, uint steps);
// RVA: 0x193CB24
	internal static extern void AchievementManager_Increment(HandleRef self, string achievement_id, uint steps);
// RVA: 0x193CBD0
	internal static extern void AchievementManager_Fetch(HandleRef self, Types.DataSource data_source, string achievement_id, FetchCallback callback, IntPtr callback_arg);
// RVA: 0x193CC9C
	internal static extern void AchievementManager_FetchAllResponse_Dispose(HandleRef self);
// RVA: 0x193CD1C
	internal static extern CommonErrorStatus.ResponseStatus AchievementManager_FetchAllResponse_GetStatus(HandleRef self);
// RVA: 0x193CD9C
	internal static extern UIntPtr AchievementManager_FetchAllResponse_GetData_Length(HandleRef self);
// RVA: 0x193CE1C
	internal static extern IntPtr AchievementManager_FetchAllResponse_GetData_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x193CEAC
	internal static extern void AchievementManager_FetchResponse_Dispose(HandleRef self);
// RVA: 0x193CF2C
	internal static extern CommonErrorStatus.ResponseStatus AchievementManager_FetchResponse_GetStatus(HandleRef self);
// RVA: 0x193CFAC
	internal static extern IntPtr AchievementManager_FetchResponse_GetData(HandleRef self);
}

}
