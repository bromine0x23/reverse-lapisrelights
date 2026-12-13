// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.GameServicesBuilder
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
    internal class GameServicesBuilder : BaseReferenceHolder
    {
        internal delegate void AuthFinishedCallback(Types.AuthOperation operation,
            CommonErrorStatus.AuthStatus status);
        internal delegate void AuthStartedCallback(Types.AuthOperation operation);

        // RVA: 0x1C78BC0
        private GameServicesBuilder(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C78C50
        internal void SetOnAuthFinishedCallback(AuthFinishedCallback callback)
        {
            Builder.GameServices_Builder_SetOnAuthActionFinished(SelfPtr(), InternalAuthFinishedCallback,
                Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x1C78D14
        internal void EnableSnapshots()
        {
            Builder.GameServices_Builder_EnableSnapshots(SelfPtr());
        }

        // RVA: 0x1C78D2C
        internal void AddOauthScope(string scope)
        {
            Builder.GameServices_Builder_AddOauthScope(SelfPtr(), scope);
        }

        // RVA: 0x1C784A8
        private static void InternalAuthFinishedCallback(Types.AuthOperation op,
            CommonErrorStatus.AuthStatus status, IntPtr data)
        {
            AuthFinishedCallback callback = Callbacks.IntPtrToTempCallback<AuthFinishedCallback>(data);
            callback?.Invoke(op, status);
        }

        // RVA: 0x1C78FE4
        internal void SetOnAuthStartedCallback(AuthStartedCallback callback)
        {
            Builder.GameServices_Builder_SetOnAuthActionStarted(SelfPtr(), InternalAuthStartedCallback,
                Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x1C78600
        private static void InternalAuthStartedCallback(Types.AuthOperation op, IntPtr data)
        {
            AuthStartedCallback callback = Callbacks.IntPtrToTempCallback<AuthStartedCallback>(data);
            callback?.Invoke(op);
        }

        // RVA: 0x1C79318
        internal void SetShowConnectingPopup(bool flag)
        {
            Builder.GameServices_Builder_SetShowConnectingPopup(SelfPtr(), flag);
        }

        // RVA: 0x1C79340
        protected override void CallDispose(HandleRef selfPointer)
        {
            Builder.GameServices_Builder_Dispose(selfPointer);
        }

        // RVA: 0x1C78750
        private static void InternalOnTurnBasedMatchEventCallback(Types.MultiplayerEvent eventType,
            string matchId, IntPtr match, IntPtr userData)
        {
            Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch> callback =
                Callbacks.IntPtrToTempCallback<Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch>>(userData);
            if (callback == null) return;

            using (var matchObj = new NativeTurnBasedMatch(match))
            {
                callback(eventType, matchId, matchObj);
            }
        }

        // RVA: 0x1C793E4
        internal void SetOnTurnBasedMatchEventCallback(
            Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch> callback)
        {
            Builder.GameServices_Builder_SetOnTurnBasedMatchEvent(SelfPtr(),
                InternalOnTurnBasedMatchEventCallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x1C78988
        private static void InternalOnMultiplayerInvitationEventCallback(Types.MultiplayerEvent eventType,
            string matchId, IntPtr match, IntPtr userData)
        {
            Action<Types.MultiplayerEvent, string, MultiplayerInvitation> callback =
                Callbacks.IntPtrToTempCallback<Action<Types.MultiplayerEvent, string, MultiplayerInvitation>>(userData);
            if (callback == null) return;

            using (var invitation = new MultiplayerInvitation(match))
            {
                callback(eventType, matchId, invitation);
            }
        }

        // RVA: 0x1C79540
        internal void SetOnMultiplayerInvitationEventCallback(
            Action<Types.MultiplayerEvent, string, MultiplayerInvitation> callback)
        {
            Builder.GameServices_Builder_SetOnMultiplayerInvitationEvent(SelfPtr(),
                InternalOnMultiplayerInvitationEventCallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x1C79608
        internal GameServices Build(PlatformConfiguration configRef)
        {
            IntPtr pointer = Builder.GameServices_Builder_Create(SelfPtr(), configRef.AsHandle().Handle);
            return new GameServices(pointer);
        }

        // RVA: 0x1C7972C
        internal static GameServicesBuilder Create()
        {
            return new GameServicesBuilder(Builder.GameServices_Builder_Construct());
        }
    }
}
