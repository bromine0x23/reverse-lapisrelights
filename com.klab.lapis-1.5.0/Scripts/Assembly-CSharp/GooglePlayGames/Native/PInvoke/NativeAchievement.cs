// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.NativeAchievement
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi;
using Achievement = GooglePlayGames.BasicApi.Achievement;
using NativeAchievementC = GooglePlayGames.Native.Cwrapper.Achievement;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
    // lambdas: 0x1C7C7D0 Description / 0x1C7C800 Id / 0x1C7C830 Name / 0x1C7C860 RevealedIconUrl / 0x1C7C890 UnlockedIconUrl
    internal class NativeAchievement : BaseReferenceHolder
    {
        private const ulong MinusOne = ulong.MaxValue;

        // RVA: 0x1C75AA4
        internal NativeAchievement(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C7C268
        internal uint CurrentSteps()
        {
            return NativeAchievementC.Achievement_CurrentSteps(SelfPtr());
        }

        // RVA: 0x1C7C280
        internal string Description()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeAchievementC.Achievement_Description(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7C310
        internal string Id()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeAchievementC.Achievement_Id(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7C3A0
        internal string Name()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeAchievementC.Achievement_Name(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7C430
        internal Types.AchievementState State()
        {
            return NativeAchievementC.Achievement_State(SelfPtr());
        }

        // RVA: 0x1C7C448
        internal uint TotalSteps()
        {
            return NativeAchievementC.Achievement_TotalSteps(SelfPtr());
        }

        // RVA: 0x1C7C460
        internal Types.AchievementType Type()
        {
            return NativeAchievementC.Achievement_Type(SelfPtr());
        }

        // RVA: 0x1C7C478
        internal ulong LastModifiedTime()
        {
            return NativeAchievementC.Achievement_LastModifiedTime(SelfPtr());
        }

        // RVA: 0x1C7C4C0
        internal ulong getXP()
        {
            return NativeAchievementC.Achievement_XP(SelfPtr());
        }

        // RVA: 0x1C7C4D8
        internal string getRevealedImageUrl()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeAchievementC.Achievement_RevealedIconUrl(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7C568
        internal string getUnlockedImageUrl()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeAchievementC.Achievement_UnlockedIconUrl(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7C5F8
        protected override void CallDispose(HandleRef selfPointer)
        {
            NativeAchievementC.Achievement_Dispose(selfPointer);
        }

        // RVA: 0x1C7C608
        internal Achievement AsAchievement()
        {
            ulong points = getXP();
            if (points == MinusOne) points = 0;

            Types.AchievementState state = State();
            return new Achievement
            {
                Id = Id(),
                Name = Name(),
                Description = Description(),
                IsIncremental = Type() == Types.AchievementType.INCREMENTAL,
                CurrentSteps = (int)CurrentSteps(),
                TotalSteps = (int)TotalSteps(),
                IsRevealed = state != Types.AchievementState.HIDDEN,
                IsUnlocked = state == Types.AchievementState.UNLOCKED,
                LastModifiedTime = PInvokeUtilities.FromMillisSinceUnixEpoch((long)LastModifiedTime()),
                Points = points,
                RevealedImageUrl = getRevealedImageUrl(),
                UnlockedImageUrl = getUnlockedImageUrl()
            };
        }
    }
}
