// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.GameServices
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using NativeServices = GooglePlayGames.Native.Cwrapper.GameServices;

namespace GooglePlayGames.Native.PInvoke
{
    internal class GameServices : BaseReferenceHolder
    {
        // RVA: 0x1C78178
        internal GameServices(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C781EC
        internal bool IsAuthenticated()
        {
            return NativeServices.GameServices_IsAuthorized(SelfPtr());
        }

        // RVA: 0x1C78204
        internal void SignOut()
        {
            NativeServices.GameServices_SignOut(SelfPtr());
        }

        // RVA: 0x1C7821C
        internal void StartAuthorizationUI()
        {
            NativeServices.GameServices_StartAuthorizationUI(SelfPtr());
        }

        // RVA: 0x1C78234
        public AchievementManager AchievementManager()
        {
            return new AchievementManager(this);
        }

        // RVA: 0x1C78294
        public LeaderboardManager LeaderboardManager()
        {
            return new LeaderboardManager(this);
        }

        // RVA: 0x1C78364
        public PlayerManager PlayerManager()
        {
            return new PlayerManager(this);
        }

        // RVA: 0x1C78434
        public StatsManager StatsManager()
        {
            return new StatsManager(this);
        }

        // RVA: 0x1C75044
        internal HandleRef AsHandle()
        {
            return SelfPtr();
        }

        // RVA: 0x1C78498
        protected override void CallDispose(HandleRef selfPointer)
        {
            NativeServices.GameServices_Dispose(selfPointer);
        }
    }
}
