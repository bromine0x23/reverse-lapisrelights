using System;
using LuaInterface;

public static class LuaBinder
{
    // RVA: 0x13592D8
    public static void Bind(LuaState L)
    {
        float start = UnityEngine.Time.realtimeSinceStartup;
        L.BeginModule(null);
            LuaInterface_DebuggerWrap.Register(L);
            UnityEngine_StaticBatchingUtilityWrap.Register(L);
            LuaProfilerWrap.Register(L);
            Oz_Framework_LauncherWrap.Register(L);
            Oz_Framework_LuaModule_LuaClassMonitorWrap.Register(L);
            Oz_GameFramework_Runtime_Resource_ResourceManagerWrap.Register(L);
            Oz_Framework_EventListenerModule_EventListenerManagerWrap.Register(L);
            UnityEngine_EventSystems_ExecuteEventsWrap.Register(L);
            Oz_Framework_TimerModule_TimerManagerWrap.Register(L);
            Oz_Framework_SceneModule_SceneManagerWrap.Register(L);
            Oz_Framework_SoundModule_SoundManagerWrap.Register(L);
            Oz_Framework_UIModule_UIManagerWrap.Register(L);
            Oz_Framework_EffectModule_EffectManagerWrap.Register(L);
            Oz_Framework_NetworkModule_NetworkManagerWrap.Register(L);
            OzSDKManagerWrap.Register(L);
            ScenarioKitWrap.Register(L);
            ScenarioEventsWrap.Register(L);
            ScenarioUIWrap.Register(L);
            ScenarioVideoWrap.Register(L);
            UIDialogPannelWrap.Register(L);
            UIControllsWrap.Register(L);
            HistoryLineWrap.Register(L);
            BlueprintWrap.Register(L);
            ScenarioSaveLoadWrap.Register(L);
            ScenarioSaveLoadStringDataWrap.Register(L);
            ScenarioLanguageWrap.Register(L);
            UIHistoryWrap.Register(L);
            ScenarioSoundsWrap.Register(L);
            SceneTimelineRebinderWrap.Register(L);
            ActorFactoryWrap.Register(L);
            AvatarFactoryWrap.Register(L);
            EnemyFactoryWrap.Register(L);
            Oz_ActorModule_ActorWrap.Register(L);
            Oz_ActorModule_EnemyWrap.Register(L);
            Oz_ActorModule_ModelSystemWrap.Register(L);
            Oz_ActorModule_SkeletonSystemWrap.Register(L);
            Oz_ActorModule_AvatarSystemWrap.Register(L);
            Oz_ActorModule_MotionSystemWrap.Register(L);
            Oz_ActorModule_ExpressionSystemWrap.Register(L);
            Oz_ActorModule_ExpressionAnimatorWrap.Register(L);
            LipSyncWrap.Register(L);
            SmoothDampPointWrap.Register(L);
            ActorLipSyncWrap.Register(L);
            ScaleSettingsWrap.Register(L);
            Oz_ActorModule_IKHeadControllerWrap.Register(L);
            EyeDirectionWrap.Register(L);
            BehaviourDataWrap.Register(L);
            ExpressionEventWrap.Register(L);
            Oz_ActorModule_MotionControllerWrap.Register(L);
            MotionFactoryWrap.Register(L);
            Oz_ActorModule_AvatarPartWrap.Register(L);
            Oz_ActorModule_SkinningAvatarPartWrap.Register(L);
            Oz_ActorModule_AttachableAvatarPartWrap.Register(L);
            Oz_Framework_NetworkModule_DispatcherWrap.Register(L);
            CodeStage_AntiCheat_ObscuredTypes_ObscuredIntWrap.Register(L);
            CodeStage_AntiCheat_ObscuredTypes_ObscuredStringWrap.Register(L);
            CodeStage_AntiCheat_ObscuredTypes_ObscuredVector3Wrap.Register(L);
            CodeStage_AntiCheat_ObscuredTypes_ObscuredDoubleWrap.Register(L);
            Oz_Utility_ObscuredUtilsWrap.Register(L);
            Oz_Framework_Utility_EnumUtilWrap.Register(L);
            Oz_Framework_Utility_TypeUtilWrap.Register(L);
            Oz_GameFramework_Runtime_CryptoUtilityWrap.Register(L);
            Oz_Framework_Utility_SystemInfoUtilWrap.Register(L);
            Oz_Utility_ScreenUtilWrap.Register(L);
            Oz_Utility_QualitySettingUtilWrap.Register(L);
            Oz_Utility_GameObjectUtilWrap.Register(L);
            Oz_Utility_UIBehaviourUtilWrap.Register(L);
            Oz_Utility_AnimUtilWrap.Register(L);
            Oz_Utility_DateTimeUtilWrap.Register(L);
            Oz_Utility_FingerGesturesUtilWrap.Register(L);
            Oz_Utility_CinemachineUtilWrap.Register(L);
            Oz_Utility_MiscUtilWrap.Register(L);
            VelocityWrap.Register(L);
            ForceAtPositionWrap.Register(L);
            UIDragBaseWrap.Register(L);
            TouchButtonWrap.Register(L);
            TouchInputFieldWrap.Register(L);
            TouchToggleWrap.Register(L);
            LayoutGroupWrap.Register(L);
            VirtualCameraFollowAndLookAtSkillWrap.Register(L);
            MaterialAnimatorWrap.Register(L);
            ImageDownloaderWrap.Register(L);
            UI3DRenderControlWrap.Register(L);
            SwitchToggleWrap.Register(L);
            UITypewriterWrap.Register(L);
            UISpriteFontWrap.Register(L);
            UIScrollViewWrap.Register(L);
            UIScrollViewPageViewWrap.Register(L);
            UIDraggableObjectWrap.Register(L);
            UIDlgLongTipWrap.Register(L);
            UIDropObjectWrap.Register(L);
            UIRayIgnoreWrap.Register(L);
            UIParamComponentWrap.Register(L);
            UISelectorWrap.Register(L);
            UISelectorSpecialEditionWrap.Register(L);
            UISelectorObjectWrap.Register(L);
            UIEffectControllerWrap.Register(L);
            UINumberFlipWrap.Register(L);
            UIObjectInteractiveEffectWrap.Register(L);
            UIMoveByAxisWrap.Register(L);
            UIImageBlinkWrap.Register(L);
            UIScrollViewContentWrap.Register(L);
            UITextPreferredWidthCalculatorWrap.Register(L);
            HyperlinkTextWrap.Register(L);
            SpriteFeverControllerWrap.Register(L);
            UIHornWrap.Register(L);
            UILoopScrollViewItemWrap.Register(L);
            UILoopScrollViewWrap.Register(L);
            UIDragLoopScrollViewWrap.Register(L);
            UITimeDisplayWrap.Register(L);
            UIEffectMoveWrap.Register(L);
            UIEmpty4RaycastWrap.Register(L);
            UIScrollTestWrap.Register(L);
            UILongScrollItemWrap.Register(L);
            UIWalkingLanternWrap.Register(L);
            UIPointDiscoverWrap.Register(L);
            UIDragExchangeWrap.Register(L);
            UIDragExchangeObjectWrap.Register(L);
            RedDotNodeWrap.Register(L);
            RedDotManagerWrap.Register(L);
            UIRedDotWrap.Register(L);
            UIInputFieldCharLimitWrap.Register(L);
            UIScrollRectThroughWrap.Register(L);
            GestureWrap.Register(L);
            DiscreteGestureWrap.Register(L);
            TapGestureWrap.Register(L);
            DragGestureWrap.Register(L);
            FingerEventWrap.Register(L);
            FingerUpEventWrap.Register(L);
            FingerDownEventWrap.Register(L);
            FingerHoverEventWrap.Register(L);
            FingerMotionEventWrap.Register(L);
            Oz_Graphics_ShadowSettingsWrap.Register(L);
            Oz_GameFramework_Runtime_AppConstWrap.Register(L);
            Kc_Utility_CryptographyUtilWrap.Register(L);
            BackTraceKcSupportWrap.Register(L);
            SettingsProfileWrap.Register(L);
            VolumeMachineWrap.Register(L);
            LiveUtilityWrap.Register(L);
            MoveCurveWrap.Register(L);
            HeadAttributeWrap.Register(L);
            MoveSplineWrap.Register(L);
            OzBillingJackPotWrap.Register(L);
            SeanPostProcessSettingWrap.Register(L);
            BlurSettingWrap.Register(L);
            SceneReferenceWrap.Register(L);
            ReferenceRootWrap.Register(L);
            PiplineSettingWrap.Register(L);
            DeviceInfoWrap.Register(L);
            SupportMailWrap.Register(L);
            SystemUtilWrap.Register(L);
            AppsFlyerServiceWrap.Register(L);
            ARWebCameraWrap.Register(L);
            CheckeARSupportWrap.Register(L);
            GeneralLoopList_ToLuaWrap.Register(L);
            ActorAnimationStateWrap.Register(L);
            ARLiveDanceWrap.Register(L);
            TwitterSupportWrap.Register(L);
            LineSupportWrap.Register(L);
            GameServiceSupportWrap.Register(L);
            AppleIdSupportWrap.Register(L);
            KlabIDSupportWrap.Register(L);
            PlatfromLinkStateWrap.Register(L);
            LuaDebugSupportWrap.Register(L);
            SqlLiteSupportWrap.Register(L);
            PhoneBluePrintWrap.Register(L);
            UniWebViewWrap.Register(L);
            UniWebViewMessageWrap.Register(L);
            InteractSettingWrap.Register(L);
            BehaviourRandomTypeWrap.Register(L);
            BehaviourGroupWrap.Register(L);
            CMDInjectWrap.Register(L);
            OptionalDownloadWrap.Register(L);
            AssetHashCheckWrap.Register(L);
            UITweenUtilWrap.Register(L);
            CheckArrowWrap.Register(L);
            ClickBuffInfoWrap.Register(L);
            EmojiTextWrap.Register(L);
            AkEventCallbackInfoWrap.Register(L);
            AkDurationCallbackInfoWrap.Register(L);
            UIChapterPannelWrap.Register(L);
            SpineAspectRatioFitterWrap.Register(L);
            NoHeelWrap.Register(L);
            NotificationSenderWrap.Register(L);
            ModuleManagerWrap.Register(L);
            ModuleWrap.Register(L);
            UIViewWrap.Register(L);
            ClustersLayoutWrap.Register(L);
            ContinuousGestureWrap.Register(L);
            HermiteSplineWrap.Register(L);
            EffectSetting_BlurSettingWrap.Register(L);
            EffectSettingWrap.Register(L);
            EffectSetting_PiplineSettingWrap.Register(L);
            BasePlatformSupport_TwitterSupportWrap.Register(L);
            BasePlatformSupport_LineSupportWrap.Register(L);
            BasePlatformSupport_GameServiceSupportWrap.Register(L);
            BasePlatformSupport_AppleIdSupportWrap.Register(L);
            BasePlatformSupport_KlabIDSupportWrap.Register(L);
            AkCallbackInfoWrap.Register(L);
            L.BeginModule("LuaInterface");
                LuaInterface_LuaInjectionStationWrap.Register(L);
                LuaInterface_InjectTypeWrap.Register(L);
            L.EndModule();
            L.BeginModule("System");
                System_GCWrap.Register(L);
                System_UriWrap.Register(L);
                L.RegFunction("Action", System_Action);
                L.RegFunction("Predicate_int", System_Predicate_int);
                L.RegFunction("Action_int", System_Action_int);
                L.RegFunction("Action_string_int", System_Action_string_int);
                L.RegFunction("Comparison_int", System_Comparison_int);
                L.RegFunction("Func_int_int", System_Func_int_int);
                L.RegFunction("Predicate_string", System_Predicate_string);
                L.RegFunction("Action_string", System_Action_string);
                L.RegFunction("Comparison_string", System_Comparison_string);
                L.RegFunction("Predicate_UnityEngine_GameObject", System_Predicate_UnityEngine_GameObject);
                L.RegFunction("Action_UnityEngine_GameObject", System_Action_UnityEngine_GameObject);
                L.RegFunction("Comparison_UnityEngine_GameObject", System_Comparison_UnityEngine_GameObject);
                L.RegFunction("Predicate_UnityEngine_RectTransform", System_Predicate_UnityEngine_RectTransform);
                L.RegFunction("Action_UnityEngine_RectTransform", System_Action_UnityEngine_RectTransform);
                L.RegFunction("Comparison_UnityEngine_RectTransform", System_Comparison_UnityEngine_RectTransform);
                L.RegFunction("Action_bool", System_Action_bool);
                L.RegFunction("Func_bool", System_Func_bool);
                L.RegFunction("Action_UnityEngine_AsyncOperation", System_Action_UnityEngine_AsyncOperation);
                L.RegFunction("Action_UnityEngine_Font", System_Action_UnityEngine_Font);
                L.RegFunction("Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail", System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail);
                L.RegFunction("Action_Oz_Framework_NetworkModule_SerNotice", System_Action_Oz_Framework_NetworkModule_SerNotice);
                L.RegFunction("Action_Oz_Framework_NetworkModule_SerInfo", System_Action_Oz_Framework_NetworkModule_SerInfo);
                L.RegFunction("Predicate_Phone_SwitchController_LuaCase", System_Predicate_Phone_SwitchController_LuaCase);
                L.RegFunction("Action_Phone_SwitchController_LuaCase", System_Action_Phone_SwitchController_LuaCase);
                L.RegFunction("Comparison_Phone_SwitchController_LuaCase", System_Comparison_Phone_SwitchController_LuaCase);
                L.RegFunction("Action_object", System_Action_object);
                L.RegFunction("Action_Jigbox_Components_TextView", System_Action_Jigbox_Components_TextView);
                L.RegFunction("Predicate_HistoryLine_Data", System_Predicate_HistoryLine_Data);
                L.RegFunction("Action_HistoryLine_Data", System_Action_HistoryLine_Data);
                L.RegFunction("Comparison_HistoryLine_Data", System_Comparison_HistoryLine_Data);
                L.RegFunction("Predicate_UnityEngine_Renderer", System_Predicate_UnityEngine_Renderer);
                L.RegFunction("Action_int_string_string", System_Action_int_string_string);
                L.RegFunction("Action_UnityEngine_Texture2D", System_Action_UnityEngine_Texture2D);
                L.RegFunction("Action_TMPro_TMP_TextInfo", System_Action_TMPro_TMP_TextInfo);
                L.RegFunction("Action_UnityEngine_EventSystems_PointerEventData", System_Action_UnityEngine_EventSystems_PointerEventData);
                L.RegFunction("Action_UnityEngine_GameObject_UnityEngine_GameObject", System_Action_UnityEngine_GameObject_UnityEngine_GameObject);
                L.RegFunction("Action_int_int", System_Action_int_int);
                L.RegFunction("Action_RedDotNode", System_Action_RedDotNode);
                L.RegFunction("Predicate_Oz_Framework_NetworkModule_SerDistrict", System_Predicate_Oz_Framework_NetworkModule_SerDistrict);
                L.RegFunction("Action_Oz_Framework_NetworkModule_SerDistrict", System_Action_Oz_Framework_NetworkModule_SerDistrict);
                L.RegFunction("Comparison_Oz_Framework_NetworkModule_SerDistrict", System_Comparison_Oz_Framework_NetworkModule_SerDistrict);
                L.RegFunction("Predicate_Oz_Framework_NetworkModule_SerList", System_Predicate_Oz_Framework_NetworkModule_SerList);
                L.RegFunction("Action_Oz_Framework_NetworkModule_SerList", System_Action_Oz_Framework_NetworkModule_SerList);
                L.RegFunction("Comparison_Oz_Framework_NetworkModule_SerList", System_Comparison_Oz_Framework_NetworkModule_SerList);
                L.RegFunction("Predicate_Oz_Framework_NetworkModule_WebNoticeDetail", System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail);
                L.RegFunction("Action_Oz_Framework_NetworkModule_WebNoticeDetail", System_Action_Oz_Framework_NetworkModule_WebNoticeDetail);
                L.RegFunction("Comparison_Oz_Framework_NetworkModule_WebNoticeDetail", System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail);
                L.RegFunction("Action_System_Collections_Generic_Dictionary_string_string", System_Action_System_Collections_Generic_Dictionary_string_string);
                L.RegFunction("Action_Jackpot_Billing_QueryError", System_Action_Jackpot_Billing_QueryError);
                L.RegFunction("Action_string_string_string_string_System_Action_System_Action_string_int", System_Action_string_string_string_string_System_Action_System_Action_string_int);
                L.RegFunction("Action_Jackpot_Billing_PurchaseSuccessTypes", System_Action_Jackpot_Billing_PurchaseSuccessTypes);
                L.RegFunction("Action_Jackpot_Billing_PurchaseError", System_Action_Jackpot_Billing_PurchaseError);
                L.RegFunction("Action_Jackpot_Billing_PrePurchaseProduct", System_Action_Jackpot_Billing_PrePurchaseProduct);
                L.RegFunction("Action_SeanLib_PostProcessV2_SeanPostProcessLayer", System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer);
                L.RegFunction("Action_ReferenceObject_ReferenceObject", System_Action_ReferenceObject_ReferenceObject);
                L.RegFunction("Action_PlatfromLinkState", System_Action_PlatfromLinkState);
                L.RegFunction("Action_System_Action", System_Action_System_Action);
                L.RegFunction("Action_UniWebViewNativeResultPayload", System_Action_UniWebViewNativeResultPayload);
                L.RegFunction("Action_UnityEngine_Playables_PlayableDirector", System_Action_UnityEngine_Playables_PlayableDirector);
                L.RegFunction("Func_string_string_string_bool", System_Func_string_string_string_bool);
                L.RegFunction("Action_float_string", System_Action_float_string);
                L.RegFunction("Predicate_BehaviourData", System_Predicate_BehaviourData);
                L.RegFunction("Action_BehaviourData", System_Action_BehaviourData);
                L.RegFunction("Comparison_BehaviourData", System_Comparison_BehaviourData);
                L.RegFunction("Predicate_UnityEngine_Sprite", System_Predicate_UnityEngine_Sprite);
                L.RegFunction("Action_UnityEngine_Sprite", System_Action_UnityEngine_Sprite);
                L.RegFunction("Comparison_UnityEngine_Sprite", System_Comparison_UnityEngine_Sprite);
                L.RegFunction("Predicate_UnityEngine_UI_Dropdown_OptionData", System_Predicate_UnityEngine_UI_Dropdown_OptionData);
                L.RegFunction("Action_UnityEngine_UI_Dropdown_OptionData", System_Action_UnityEngine_UI_Dropdown_OptionData);
                L.RegFunction("Comparison_UnityEngine_UI_Dropdown_OptionData", System_Comparison_UnityEngine_UI_Dropdown_OptionData);
                L.BeginModule("Collections");
                    L.BeginModule("Generic");
                        System_Collections_Generic_List_intWrap.Register(L);
                        System_Collections_Generic_List_stringWrap.Register(L);
                        System_Collections_Generic_List_UnityEngine_GameObjectWrap.Register(L);
                        System_Collections_Generic_List_UnityEngine_RectTransformWrap.Register(L);
                        System_Collections_Generic_Dictionary_string_stringWrap.Register(L);
                        System_Collections_Generic_KeyValuePair_string_stringWrap.Register(L);
                        System_Collections_Generic_List_Phone_SwitchController_LuaCaseWrap.Register(L);
                        System_Collections_Generic_List_HistoryLine_DataWrap.Register(L);
                        System_Collections_Generic_List_Oz_Framework_NetworkModule_SerDistrictWrap.Register(L);
                        System_Collections_Generic_List_Oz_Framework_NetworkModule_SerListWrap.Register(L);
                        System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetailWrap.Register(L);
                        System_Collections_Generic_List_BehaviourDataWrap.Register(L);
                        System_Collections_Generic_List_UnityEngine_SpriteWrap.Register(L);
                        System_Collections_Generic_List_UnityEngine_UI_Dropdown_OptionDataWrap.Register(L);
                    L.EndModule();
                L.EndModule();
            L.EndModule();
            L.BeginModule("UnityEngine");
                UnityEngine_RectWrap.Register(L);
                UnityEngine_ComponentWrap.Register(L);
                UnityEngine_TransformWrap.Register(L);
                UnityEngine_LightWrap.Register(L);
                UnityEngine_MaterialWrap.Register(L);
                UnityEngine_CameraWrap.Register(L);
                UnityEngine_AudioSourceWrap.Register(L);
                UnityEngine_RectTransformWrap.Register(L);
                UnityEngine_BehaviourWrap.Register(L);
                UnityEngine_MonoBehaviourWrap.Register(L);
                UnityEngine_GameObjectWrap.Register(L);
                UnityEngine_TrackedReferenceWrap.Register(L);
                UnityEngine_ApplicationWrap.Register(L);
                UnityEngine_PhysicsWrap.Register(L);
                UnityEngine_ColliderWrap.Register(L);
                UnityEngine_TimeWrap.Register(L);
                UnityEngine_TextureWrap.Register(L);
                UnityEngine_Texture2DWrap.Register(L);
                UnityEngine_SpriteWrap.Register(L);
                UnityEngine_ShaderWrap.Register(L);
                UnityEngine_RendererWrap.Register(L);
                UnityEngine_ScreenWrap.Register(L);
                UnityEngine_CameraClearFlagsWrap.Register(L);
                UnityEngine_AudioClipWrap.Register(L);
                UnityEngine_AssetBundleWrap.Register(L);
                UnityEngine_ParticleSystemWrap.Register(L);
                UnityEngine_AsyncOperationWrap.Register(L);
                UnityEngine_LightTypeWrap.Register(L);
                UnityEngine_SleepTimeoutWrap.Register(L);
                UnityEngine_CanvasWrap.Register(L);
                UnityEngine_FontWrap.Register(L);
                UnityEngine_AnimatorWrap.Register(L);
                UnityEngine_AnimatorStateInfoWrap.Register(L);
                UnityEngine_InputWrap.Register(L);
                UnityEngine_KeyCodeWrap.Register(L);
                UnityEngine_SkinnedMeshRendererWrap.Register(L);
                UnityEngine_AnimationBlendModeWrap.Register(L);
                UnityEngine_QueueModeWrap.Register(L);
                UnityEngine_PlayModeWrap.Register(L);
                UnityEngine_WrapModeWrap.Register(L);
                UnityEngine_QualitySettingsWrap.Register(L);
                UnityEngine_RenderSettingsWrap.Register(L);
                UnityEngine_ResourcesWrap.Register(L);
                UnityEngine_CanvasGroupWrap.Register(L);
                UnityEngine_TextAnchorWrap.Register(L);
                UnityEngine_RectOffsetWrap.Register(L);
                UnityEngine_PlayerPrefsWrap.Register(L);
                UnityEngine_RectTransformUtilityWrap.Register(L);
                UnityEngine_AnimatorOverrideControllerWrap.Register(L);
                UnityEngine_RuntimeAnimatorControllerWrap.Register(L);
                UnityEngine_DepthTextureModeWrap.Register(L);
                UnityEngine_ScreenOrientationWrap.Register(L);
                UnityEngine_ResolutionWrap.Register(L);
                UnityEngine_WebCamTextureWrap.Register(L);
                UnityEngine_TextAssetWrap.Register(L);
                UnityEngine_HorizontalWrapModeWrap.Register(L);
                UnityEngine_VerticalWrapModeWrap.Register(L);
                UnityEngine_AudioBehaviourWrap.Register(L);
                UnityEngine_ScriptableObjectWrap.Register(L);
                L.BeginModule("UI");
                    UnityEngine_UI_GraphicRaycasterWrap.Register(L);
                    UnityEngine_UI_BaseMeshEffectWrap.Register(L);
                    UnityEngine_UI_ShadowWrap.Register(L);
                    UnityEngine_UI_OutlineWrap.Register(L);
                    UnityEngine_UI_GraphicWrap.Register(L);
                    UnityEngine_UI_MaskableGraphicWrap.Register(L);
                    UnityEngine_UI_ImageWrap.Register(L);
                    UnityEngine_UI_TextWrap.Register(L);
                    UnityEngine_UI_RawImageWrap.Register(L);
                    UnityEngine_UI_SelectableWrap.Register(L);
                    UnityEngine_UI_ScrollbarWrap.Register(L);
                    UnityEngine_UI_ScrollRectWrap.Register(L);
                    UnityEngine_UI_ButtonWrap.Register(L);
                    UnityEngine_UI_InputFieldWrap.Register(L);
                    UnityEngine_UI_SliderWrap.Register(L);
                    UnityEngine_UI_ToggleWrap.Register(L);
                    UnityEngine_UI_DropdownWrap.Register(L);
                    UnityEngine_UI_CanvasScalerWrap.Register(L);
                    UnityEngine_UI_HorizontalOrVerticalLayoutGroupWrap.Register(L);
                    UnityEngine_UI_HorizontalLayoutGroupWrap.Register(L);
                    UnityEngine_UI_VerticalLayoutGroupWrap.Register(L);
                    UnityEngine_UI_GridLayoutGroupWrap.Register(L);
                    UnityEngine_UI_ToggleGroupWrap.Register(L);
                    UnityEngine_UI_LayoutRebuilderWrap.Register(L);
                    UnityEngine_UI_LayoutGroupWrap.Register(L);
                    L.BeginModule("Image");
                        UnityEngine_UI_Image_TypeWrap.Register(L);
                    L.EndModule();
                    L.BeginModule("ScrollRect");
                        UnityEngine_UI_ScrollRect_ScrollRectEventWrap.Register(L);
                    L.EndModule();
                    L.BeginModule("InputField");
                        UnityEngine_UI_InputField_OnChangeEventWrap.Register(L);
                        UnityEngine_UI_InputField_SubmitEventWrap.Register(L);
                        L.RegFunction("OnValidateInput", UnityEngine_UI_InputField_OnValidateInput);
                    L.EndModule();
                    L.BeginModule("Slider");
                        UnityEngine_UI_Slider_SliderEventWrap.Register(L);
                    L.EndModule();
                    L.BeginModule("Toggle");
                        UnityEngine_UI_Toggle_ToggleEventWrap.Register(L);
                    L.EndModule();
                    L.BeginModule("Dropdown");
                        UnityEngine_UI_Dropdown_OptionDataWrap.Register(L);
                        UnityEngine_UI_Dropdown_DropdownEventWrap.Register(L);
                    L.EndModule();
                    L.BeginModule("GridLayoutGroup");
                        UnityEngine_UI_GridLayoutGroup_ConstraintWrap.Register(L);
                    L.EndModule();
                    L.BeginModule("Button");
                        UnityEngine_UI_Button_ButtonClickedEventWrap.Register(L);
                    L.EndModule();
                L.EndModule();
                L.BeginModule("Profiling");
                    UnityEngine_Profiling_ProfilerWrap.Register(L);
                L.EndModule();
                L.BeginModule("Playables");
                    UnityEngine_Playables_PlayStateWrap.Register(L);
                    UnityEngine_Playables_DirectorUpdateModeWrap.Register(L);
                    UnityEngine_Playables_DirectorWrapModeWrap.Register(L);
                    UnityEngine_Playables_PlayableDirectorWrap.Register(L);
                    UnityEngine_Playables_PlayableWrap.Register(L);
                L.EndModule();
                L.BeginModule("Events");
                    UnityEngine_Events_UnityEventBaseWrap.Register(L);
                    UnityEngine_Events_UnityEventWrap.Register(L);
                    UnityEngine_Events_UnityEvent_System_Collections_Generic_List_int_boolWrap.Register(L);
                    UnityEngine_Events_UnityEvent_UnityEngine_Vector2Wrap.Register(L);
                    UnityEngine_Events_UnityEvent_stringWrap.Register(L);
                    UnityEngine_Events_UnityEvent_boolWrap.Register(L);
                    UnityEngine_Events_UnityEvent_intWrap.Register(L);
                    UnityEngine_Events_UnityEvent_floatWrap.Register(L);
                    L.RegFunction("UnityAction", UnityEngine_Events_UnityAction);
                    L.RegFunction("UnityAction_int", UnityEngine_Events_UnityAction_int);
                    L.RegFunction("UnityAction_int_float", UnityEngine_Events_UnityAction_int_float);
                    L.RegFunction("UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef", UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef);
                    L.RegFunction("UnityAction_UnityEngine_EventSystems_BaseEventData", UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData);
                    L.RegFunction("UnityAction_bool", UnityEngine_Events_UnityAction_bool);
                    L.RegFunction("UnityAction_Gesture", UnityEngine_Events_UnityAction_Gesture);
                    L.RegFunction("UnityAction_FingerEvent", UnityEngine_Events_UnityAction_FingerEvent);
                    L.RegFunction("UnityAction_UnityEngine_Playables_PlayableDirector", UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector);
                    L.RegFunction("UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData", UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData);
                    L.RegFunction("UnityAction_UnityEngine_Vector2", UnityEngine_Events_UnityAction_UnityEngine_Vector2);
                    L.RegFunction("UnityAction_string", UnityEngine_Events_UnityAction_string);
                    L.RegFunction("UnityAction_float", UnityEngine_Events_UnityAction_float);
                    L.RegFunction("UnityAction_UILoopScrollViewItem_bool", UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool);
                    L.RegFunction("UnityAction_UILoopScrollViewItem", UnityEngine_Events_UnityAction_UILoopScrollViewItem);
                    L.RegFunction("UnityAction_System_Collections_Generic_List_int_bool", UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool);
                L.EndModule();
                L.BeginModule("EventSystems");
                    UnityEngine_EventSystems_EventSystemWrap.Register(L);
                    UnityEngine_EventSystems_StandaloneInputModuleWrap.Register(L);
                    UnityEngine_EventSystems_EventTriggerWrap.Register(L);
                    UnityEngine_EventSystems_RaycastResultWrap.Register(L);
                    UnityEngine_EventSystems_AbstractEventDataWrap.Register(L);
                    UnityEngine_EventSystems_BaseEventDataWrap.Register(L);
                    UnityEngine_EventSystems_PointerEventDataWrap.Register(L);
                    UnityEngine_EventSystems_BaseRaycasterWrap.Register(L);
                    UnityEngine_EventSystems_UIBehaviourWrap.Register(L);
                    UnityEngine_EventSystems_PointerInputModuleWrap.Register(L);
                    UnityEngine_EventSystems_BaseInputModuleWrap.Register(L);
                    L.BeginModule("ExecuteEvents");
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IPointerEnterHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IPointerExitHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IPointerDownHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IPointerUpHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IPointerClickHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IBeginDragHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IDragHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IEndDragHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IDropHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IScrollHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_ISelectHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IDeselectHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_IMoveHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_ISubmitHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler);
                        L.RegFunction("EventFunction_UnityEngine_EventSystems_ICancelHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler);
                    L.EndModule();
                L.EndModule();
                L.BeginModule("XR");
                    L.BeginModule("ARFoundation");
                        UnityEngine_XR_ARFoundation_ARSessionOriginWrap.Register(L);
                    L.EndModule();
                L.EndModule();
                L.BeginModule("Video");
                    UnityEngine_Video_VideoPlayerWrap.Register(L);
                    UnityEngine_Video_VideoClipWrap.Register(L);
                    L.BeginModule("VideoPlayer");
                        L.RegFunction("EventHandler", UnityEngine_Video_VideoPlayer_EventHandler);
                        L.RegFunction("ErrorEventHandler", UnityEngine_Video_VideoPlayer_ErrorEventHandler);
                        L.RegFunction("TimeEventHandler", UnityEngine_Video_VideoPlayer_TimeEventHandler);
                        L.RegFunction("FrameReadyEventHandler", UnityEngine_Video_VideoPlayer_FrameReadyEventHandler);
                    L.EndModule();
                L.EndModule();
                L.BeginModule("Camera");
                    L.RegFunction("CameraCallback", UnityEngine_Camera_CameraCallback);
                L.EndModule();
                L.BeginModule("RectTransform");
                    L.RegFunction("ReapplyDrivenProperties", UnityEngine_RectTransform_ReapplyDrivenProperties);
                L.EndModule();
                L.BeginModule("Application");
                    L.RegFunction("AdvertisingIdentifierCallback", UnityEngine_Application_AdvertisingIdentifierCallback);
                    L.RegFunction("LowMemoryCallback", UnityEngine_Application_LowMemoryCallback);
                    L.RegFunction("LogCallback", UnityEngine_Application_LogCallback);
                L.EndModule();
                L.BeginModule("AudioClip");
                    L.RegFunction("PCMReaderCallback", UnityEngine_AudioClip_PCMReaderCallback);
                    L.RegFunction("PCMSetPositionCallback", UnityEngine_AudioClip_PCMSetPositionCallback);
                L.EndModule();
                L.BeginModule("Canvas");
                    L.RegFunction("WillRenderCanvases", UnityEngine_Canvas_WillRenderCanvases);
                L.EndModule();
                L.BeginModule("Font");
                    L.RegFunction("FontTextureRebuildCallback", UnityEngine_Font_FontTextureRebuildCallback);
                L.EndModule();
            L.EndModule();
            L.BeginModule("DG");
                L.BeginModule("Tweening");
                    DG_Tweening_DOTweenWrap.Register(L);
                    DG_Tweening_TweenWrap.Register(L);
                    DG_Tweening_SequenceWrap.Register(L);
                    DG_Tweening_TweenerWrap.Register(L);
                    DG_Tweening_LoopTypeWrap.Register(L);
                    DG_Tweening_PathModeWrap.Register(L);
                    DG_Tweening_PathTypeWrap.Register(L);
                    DG_Tweening_RotateModeWrap.Register(L);
                    DG_Tweening_EaseWrap.Register(L);
                    L.RegFunction("TweenCallback", DG_Tweening_TweenCallback);
                    L.RegFunction("TweenCallback_int", DG_Tweening_TweenCallback_int);
                    L.BeginModule("Core");
                        DG_Tweening_Core_TweenerCore_UnityEngine_Quaternion_UnityEngine_Quaternion_DG_Tweening_Plugins_Options_NoOptionsWrap.Register(L);
                        DG_Tweening_Core_TweenerCore_UnityEngine_Vector3_UnityEngine_Vector3_DG_Tweening_Plugins_Options_VectorOptionsWrap.Register(L);
                        DG_Tweening_Core_TweenerCore_UnityEngine_Quaternion_UnityEngine_Vector3_DG_Tweening_Plugins_Options_QuaternionOptionsWrap.Register(L);
                        DG_Tweening_Core_TweenerCore_string_string_DG_Tweening_Plugins_Options_StringOptionsWrap.Register(L);
                        DG_Tweening_Core_TweenerCore_float_float_DG_Tweening_Plugins_Options_FloatOptionsWrap.Register(L);
                        L.RegFunction("DOGetter_float", DG_Tweening_Core_DOGetter_float);
                        L.RegFunction("DOSetter_float", DG_Tweening_Core_DOSetter_float);
                        L.RegFunction("DOGetter_double", DG_Tweening_Core_DOGetter_double);
                        L.RegFunction("DOSetter_double", DG_Tweening_Core_DOSetter_double);
                        L.RegFunction("DOGetter_int", DG_Tweening_Core_DOGetter_int);
                        L.RegFunction("DOSetter_int", DG_Tweening_Core_DOSetter_int);
                        L.RegFunction("DOGetter_uint", DG_Tweening_Core_DOGetter_uint);
                        L.RegFunction("DOSetter_uint", DG_Tweening_Core_DOSetter_uint);
                        L.RegFunction("DOGetter_long", DG_Tweening_Core_DOGetter_long);
                        L.RegFunction("DOSetter_long", DG_Tweening_Core_DOSetter_long);
                        L.RegFunction("DOGetter_ulong", DG_Tweening_Core_DOGetter_ulong);
                        L.RegFunction("DOSetter_ulong", DG_Tweening_Core_DOSetter_ulong);
                        L.RegFunction("DOGetter_string", DG_Tweening_Core_DOGetter_string);
                        L.RegFunction("DOSetter_string", DG_Tweening_Core_DOSetter_string);
                        L.RegFunction("DOGetter_UnityEngine_Vector2", DG_Tweening_Core_DOGetter_UnityEngine_Vector2);
                        L.RegFunction("DOSetter_UnityEngine_Vector2", DG_Tweening_Core_DOSetter_UnityEngine_Vector2);
                        L.RegFunction("DOGetter_UnityEngine_Vector3", DG_Tweening_Core_DOGetter_UnityEngine_Vector3);
                        L.RegFunction("DOSetter_UnityEngine_Vector3", DG_Tweening_Core_DOSetter_UnityEngine_Vector3);
                        L.RegFunction("DOGetter_UnityEngine_Vector4", DG_Tweening_Core_DOGetter_UnityEngine_Vector4);
                        L.RegFunction("DOSetter_UnityEngine_Vector4", DG_Tweening_Core_DOSetter_UnityEngine_Vector4);
                        L.RegFunction("DOGetter_UnityEngine_Quaternion", DG_Tweening_Core_DOGetter_UnityEngine_Quaternion);
                        L.RegFunction("DOSetter_UnityEngine_Quaternion", DG_Tweening_Core_DOSetter_UnityEngine_Quaternion);
                        L.RegFunction("DOGetter_UnityEngine_Color", DG_Tweening_Core_DOGetter_UnityEngine_Color);
                        L.RegFunction("DOSetter_UnityEngine_Color", DG_Tweening_Core_DOSetter_UnityEngine_Color);
                        L.RegFunction("DOGetter_UnityEngine_Rect", DG_Tweening_Core_DOGetter_UnityEngine_Rect);
                        L.RegFunction("DOSetter_UnityEngine_Rect", DG_Tweening_Core_DOSetter_UnityEngine_Rect);
                        L.RegFunction("DOGetter_UnityEngine_RectOffset", DG_Tweening_Core_DOGetter_UnityEngine_RectOffset);
                        L.RegFunction("DOSetter_UnityEngine_RectOffset", DG_Tweening_Core_DOSetter_UnityEngine_RectOffset);
                    L.EndModule();
                L.EndModule();
            L.EndModule();
            L.BeginModule("Oz");
                L.BeginModule("GameFramework");
                    L.BeginModule("Runtime");
                        L.BeginModule("Resource");
                            Oz_GameFramework_Runtime_Resource_ObjectRefWrap.Register(L);
                            Oz_GameFramework_Runtime_Resource_AssetRefWrap.Register(L);
                        L.EndModule();
                    L.EndModule();
                L.EndModule();
                L.BeginModule("Timeline");
                    Oz_Timeline_TimelineWrap.Register(L);
                    Oz_Timeline_EventDataWrap.Register(L);
                L.EndModule();
                L.BeginModule("Framework");
                    Oz_Framework_ConnectableWrap.Register(L);
                    L.BeginModule("NetworkModule");
                        Oz_Framework_NetworkModule_ProtocolWrap.Register(L);
                        Oz_Framework_NetworkModule_ProtocolFixedHeaderWrap.Register(L);
                        Oz_Framework_NetworkModule_GrpcConnectorWrap.Register(L);
                        Oz_Framework_NetworkModule_ChannelWrap.Register(L);
                        Oz_Framework_NetworkModule_SerInfoWrap.Register(L);
                        Oz_Framework_NetworkModule_SerDataWrap.Register(L);
                        Oz_Framework_NetworkModule_SerDistrictWrap.Register(L);
                        Oz_Framework_NetworkModule_SerListWrap.Register(L);
                        Oz_Framework_NetworkModule_SerNoticeWrap.Register(L);
                        Oz_Framework_NetworkModule_WebNoticeDetailWrap.Register(L);
                        L.BeginModule("Dispatcher");
                            Oz_Framework_NetworkModule_Dispatcher_NodeMsgWrap.Register(L);
                            L.RegFunction("DgtConnect", Oz_Framework_NetworkModule_Dispatcher_DgtConnect);
                            L.RegFunction("DgtDisconnect", Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect);
                            L.RegFunction("DgtServerError", Oz_Framework_NetworkModule_Dispatcher_DgtServerError);
                            L.RegFunction("DgtMessage", Oz_Framework_NetworkModule_Dispatcher_DgtMessage);
                            L.RegFunction("CshapreMessage", Oz_Framework_NetworkModule_Dispatcher_CshapreMessage);
                        L.EndModule();
                    L.EndModule();
                L.EndModule();
                L.BeginModule("Utility");
                    Oz_Utility_RNGUtilWrap.Register(L);
                L.EndModule();
                L.BeginModule("UI");
                    Oz_UI_MaskableImageWrap.Register(L);
                    Oz_UI_GradientImageWrap.Register(L);
                L.EndModule();
                L.BeginModule("Graphics");
                    Oz_Graphics_SceneEnvironmentWrap.Register(L);
                L.EndModule();
                L.BeginModule("ActorModule");
                    Oz_ActorModule_HeelUpdateWrap.Register(L);
                L.EndModule();
            L.EndModule();
            L.BeginModule("Phone_SwitchController");
                Phone_SwitchController_LuaCaseWrap.Register(L);
            L.EndModule();
            L.BeginModule("SeanLib");
                L.BeginModule("Core");
                    L.BeginModule("Event");
                        SeanLib_Core_Event_Signal_Phone_SwitchController_LuaCaseWrap.Register(L);
                        SeanLib_Core_Event_Signal_objectWrap.Register(L);
                        SeanLib_Core_Event_Signal_boolWrap.Register(L);
                    L.EndModule();
                L.EndModule();
                L.BeginModule("PostProcessV2");
                    SeanLib_PostProcessV2_SeanPostProcessLayerWrap.Register(L);
                    SeanLib_PostProcessV2_GlobleSettingWrap.Register(L);
                L.EndModule();
            L.EndModule();
            L.BeginModule("HistoryLine");
                HistoryLine_DataWrap.Register(L);
            L.EndModule();
            L.BeginModule("Jigbox");
                L.BeginModule("Components");
                    Jigbox_Components_TextViewWrap.Register(L);
                L.EndModule();
                L.BeginModule("Delegatable");
                    L.BeginModule("EventDelegate<Jigbox");
                        L.BeginModule("Components");
                            L.BeginModule("TextViewOverflow>");
                                L.RegFunction("Callback", Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback);
                            L.EndModule();
                        L.EndModule();
                    L.EndModule();
                    L.BeginModule("EventDelegate<string>");
                        L.RegFunction("Callback", Jigbox_Delegatable_EventDelegate_string_Callback);
                    L.EndModule();
                L.EndModule();
            L.EndModule();
            L.BeginModule("TMPro");
                TMPro_TextMeshProUGUIWrap.Register(L);
                TMPro_TMP_TextWrap.Register(L);
            L.EndModule();
            L.BeginModule("Cinemachine");
                Cinemachine_CinemachineBrainWrap.Register(L);
                Cinemachine_CinemachineImpulseSourceWrap.Register(L);
            L.EndModule();
            L.BeginModule("UIMoveByAxis");
                UIMoveByAxis_MoveAxisWrap.Register(L);
            L.EndModule();
            L.BeginModule("UIScrollView");
                UIScrollView_ScrollViewChangedEventWrap.Register(L);
                UIScrollView_ScrollViewEventWrap.Register(L);
            L.EndModule();
            L.BeginModule("UIScrollViewPageView");
                UIScrollViewPageView_ScrollViewEventWrap.Register(L);
            L.EndModule();
            L.BeginModule("UIScrollTest");
                UIScrollTest_ScrollChangeEventWrap.Register(L);
                L.RegFunction("OnChanged", UIScrollTest_OnChanged);
            L.EndModule();
            L.BeginModule("Kc");
                L.BeginModule("Config");
                    Kc_Config_KcAppSettingWrap.Register(L);
                L.EndModule();
            L.EndModule();
            L.BeginModule("Jackpot");
                Jackpot_PlatformWrap.Register(L);
                L.BeginModule("Billing");
                    Jackpot_Billing_QueryErrorWrap.Register(L);
                    Jackpot_Billing_PurchaseErrorWrap.Register(L);
                    Jackpot_Billing_PrePurchaseProductWrap.Register(L);
                    Jackpot_Billing_PurchasedResponseKindWrap.Register(L);
                    Jackpot_Billing_PurchaseSuccessTypesWrap.Register(L);
                L.EndModule();
            L.EndModule();
            L.BeginModule("AR");
                AR_ARUIWrap.Register(L);
                AR_ARRootWrap.Register(L);
            L.EndModule();
            L.BeginModule("Spine");
                L.BeginModule("Unity");
                    Spine_Unity_SkeletonDataAssetWrap.Register(L);
                    Spine_Unity_SkeletonGraphicWrap.Register(L);
                    L.RegFunction("UpdateBonesDelegate", Spine_Unity_UpdateBonesDelegate);
                    L.RegFunction("MeshGeneratorDelegate", Spine_Unity_MeshGeneratorDelegate);
                    L.BeginModule("SkeletonGraphic");
                        L.RegFunction("SkeletonRendererDelegate", Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate);
                    L.EndModule();
                L.EndModule();
            L.EndModule();
            L.BeginModule("AkCallbackManager");
                L.RegFunction("BankCallback", AkCallbackManager_BankCallback);
                L.RegFunction("EventCallback", AkCallbackManager_EventCallback);
            L.EndModule();
            L.BeginModule("UISelector");
                L.RegFunction("OnChanged", UISelector_OnChanged);
            L.EndModule();
            L.BeginModule("UISelectorSpecialEdition");
                L.RegFunction("OnChanged", UISelectorSpecialEdition_OnChanged);
            L.EndModule();
            L.BeginModule("UISelectorObject");
                L.RegFunction("RefreshDelegate", UISelectorObject_RefreshDelegate);
            L.EndModule();
            L.BeginModule("UIPointDiscover");
                L.RegFunction("OnDiscover", UIPointDiscover_OnDiscover);
            L.EndModule();
            L.BeginModule("Gesture");
                L.RegFunction("EventHandler", Gesture_EventHandler);
            L.EndModule();
            L.BeginModule("UniWebView");
                L.RegFunction("PageStartedDelegate", UniWebView_PageStartedDelegate);
                L.RegFunction("PageFinishedDelegate", UniWebView_PageFinishedDelegate);
                L.RegFunction("PageErrorReceivedDelegate", UniWebView_PageErrorReceivedDelegate);
                L.RegFunction("PageProgressChangedDelegate", UniWebView_PageProgressChangedDelegate);
                L.RegFunction("MessageReceivedDelegate", UniWebView_MessageReceivedDelegate);
                L.RegFunction("ShouldCloseDelegate", UniWebView_ShouldCloseDelegate);
                L.RegFunction("OrientationChangedDelegate", UniWebView_OrientationChangedDelegate);
                L.RegFunction("OnWebContentProcessTerminatedDelegate", UniWebView_OnWebContentProcessTerminatedDelegate);
                L.RegFunction("MultipleWindowOpenedDelegate", UniWebView_MultipleWindowOpenedDelegate);
                L.RegFunction("MultipleWindowClosedDelegate", UniWebView_MultipleWindowClosedDelegate);
            L.EndModule();
        L.EndModule();
        L.BeginPreLoad();
        L.AddPreLoad("UnityEngine.MeshRenderer", LuaOpen_UnityEngine_MeshRenderer, typeof(UnityEngine.MeshRenderer));
        L.AddPreLoad("UnityEngine.BoxCollider", LuaOpen_UnityEngine_BoxCollider, typeof(UnityEngine.BoxCollider));
        L.AddPreLoad("UnityEngine.MeshCollider", LuaOpen_UnityEngine_MeshCollider, typeof(UnityEngine.MeshCollider));
        L.AddPreLoad("UnityEngine.SphereCollider", LuaOpen_UnityEngine_SphereCollider, typeof(UnityEngine.SphereCollider));
        L.AddPreLoad("UnityEngine.CharacterController", LuaOpen_UnityEngine_CharacterController, typeof(UnityEngine.CharacterController));
        L.AddPreLoad("UnityEngine.CapsuleCollider", LuaOpen_UnityEngine_CapsuleCollider, typeof(UnityEngine.CapsuleCollider));
        L.AddPreLoad("UnityEngine.Animation", LuaOpen_UnityEngine_Animation, typeof(UnityEngine.Animation));
        L.AddPreLoad("UnityEngine.AnimationClip", LuaOpen_UnityEngine_AnimationClip, typeof(UnityEngine.AnimationClip));
        L.AddPreLoad("UnityEngine.AnimationState", LuaOpen_UnityEngine_AnimationState, typeof(UnityEngine.AnimationState));
        L.AddPreLoad("UnityEngine.SkinWeights", LuaOpen_UnityEngine_SkinWeights, typeof(UnityEngine.SkinWeights));
        L.AddPreLoad("UnityEngine.RenderTexture", LuaOpen_UnityEngine_RenderTexture, typeof(UnityEngine.RenderTexture));
        L.AddPreLoad("UnityEngine.Rigidbody", LuaOpen_UnityEngine_Rigidbody, typeof(UnityEngine.Rigidbody));
        L.EndPreLoad();
        Debugger.Log("Register lua type cost time: {0}", UnityEngine.Time.realtimeSinceStartup - start);
    }

    // RVA: 0x133D5C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action>.Create(func)
                : DelegateTraits<System.Action>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133D828
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<int>>.Create(func)
                : DelegateTraits<System.Predicate<int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133DA90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<int>>.Create(func)
                : DelegateTraits<System.Action<int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133DCF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_string_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<string, int>>.Create(func)
                : DelegateTraits<System.Action<string, int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133DF60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<int>>.Create(func)
                : DelegateTraits<System.Comparison<int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133E1C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Func_int_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Func<int, int>>.Create(func)
                : DelegateTraits<System.Func<int, int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133E430
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<string>>.Create(func)
                : DelegateTraits<System.Predicate<string>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133E698
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<string>>.Create(func)
                : DelegateTraits<System.Action<string>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133E900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<string>>.Create(func)
                : DelegateTraits<System.Comparison<string>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133EB68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_UnityEngine_GameObject(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<UnityEngine.GameObject>>.Create(func)
                : DelegateTraits<System.Predicate<UnityEngine.GameObject>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133EDD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_GameObject(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.GameObject>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.GameObject>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133F038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_UnityEngine_GameObject(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<UnityEngine.GameObject>>.Create(func)
                : DelegateTraits<System.Comparison<UnityEngine.GameObject>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133F2A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_UnityEngine_RectTransform(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<UnityEngine.RectTransform>>.Create(func)
                : DelegateTraits<System.Predicate<UnityEngine.RectTransform>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133F508
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_RectTransform(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.RectTransform>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.RectTransform>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133F770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_UnityEngine_RectTransform(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<UnityEngine.RectTransform>>.Create(func)
                : DelegateTraits<System.Comparison<UnityEngine.RectTransform>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133F9D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_bool(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<bool>>.Create(func)
                : DelegateTraits<System.Action<bool>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133FC40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Func_bool(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Func<bool>>.Create(func)
                : DelegateTraits<System.Func<bool>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133FEA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_AsyncOperation(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.AsyncOperation>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.AsyncOperation>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1340110
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_Font(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.Font>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.Font>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1340378
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>>>.Create(func)
                : DelegateTraits<System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13405E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Oz_Framework_NetworkModule_SerNotice(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerNotice>>.Create(func)
                : DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerNotice>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1340848
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Oz_Framework_NetworkModule_SerInfo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerInfo>>.Create(func)
                : DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerInfo>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1340AB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_Phone_SwitchController_LuaCase(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<Phone_SwitchController.LuaCase>>.Create(func)
                : DelegateTraits<System.Predicate<Phone_SwitchController.LuaCase>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1340D18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Phone_SwitchController_LuaCase(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Phone_SwitchController.LuaCase>>.Create(func)
                : DelegateTraits<System.Action<Phone_SwitchController.LuaCase>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1340F80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_Phone_SwitchController_LuaCase(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<Phone_SwitchController.LuaCase>>.Create(func)
                : DelegateTraits<System.Comparison<Phone_SwitchController.LuaCase>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13411E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_object(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<object>>.Create(func)
                : DelegateTraits<System.Action<object>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1341450
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Jigbox_Components_TextView(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Jigbox.Components.TextView>>.Create(func)
                : DelegateTraits<System.Action<Jigbox.Components.TextView>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13416B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_HistoryLine_Data(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<HistoryLine.Data>>.Create(func)
                : DelegateTraits<System.Predicate<HistoryLine.Data>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1341920
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_HistoryLine_Data(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<HistoryLine.Data>>.Create(func)
                : DelegateTraits<System.Action<HistoryLine.Data>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1341B88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_HistoryLine_Data(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<HistoryLine.Data>>.Create(func)
                : DelegateTraits<System.Comparison<HistoryLine.Data>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1341DF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_UnityEngine_Renderer(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<UnityEngine.Renderer>>.Create(func)
                : DelegateTraits<System.Predicate<UnityEngine.Renderer>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1342058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_int_string_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<int, string, string>>.Create(func)
                : DelegateTraits<System.Action<int, string, string>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13422C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_Texture2D(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.Texture2D>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.Texture2D>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1342528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_TMPro_TMP_TextInfo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<TMPro.TMP_TextInfo>>.Create(func)
                : DelegateTraits<System.Action<TMPro.TMP_TextInfo>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1342790
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_EventSystems_PointerEventData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.EventSystems.PointerEventData>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.EventSystems.PointerEventData>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13429F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_GameObject_UnityEngine_GameObject(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.GameObject, UnityEngine.GameObject>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.GameObject, UnityEngine.GameObject>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1342C60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_int_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<int, int>>.Create(func)
                : DelegateTraits<System.Action<int, int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1342EC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_RedDotNode(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<RedDotNode>>.Create(func)
                : DelegateTraits<System.Action<RedDotNode>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1343130
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_Oz_Framework_NetworkModule_SerDistrict(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<Oz.Framework.NetworkModule.SerDistrict>>.Create(func)
                : DelegateTraits<System.Predicate<Oz.Framework.NetworkModule.SerDistrict>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1343398
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Oz_Framework_NetworkModule_SerDistrict(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerDistrict>>.Create(func)
                : DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerDistrict>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1343600
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_Oz_Framework_NetworkModule_SerDistrict(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<Oz.Framework.NetworkModule.SerDistrict>>.Create(func)
                : DelegateTraits<System.Comparison<Oz.Framework.NetworkModule.SerDistrict>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1343868
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_Oz_Framework_NetworkModule_SerList(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<Oz.Framework.NetworkModule.SerList>>.Create(func)
                : DelegateTraits<System.Predicate<Oz.Framework.NetworkModule.SerList>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1343AD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Oz_Framework_NetworkModule_SerList(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerList>>.Create(func)
                : DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerList>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1343D38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_Oz_Framework_NetworkModule_SerList(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<Oz.Framework.NetworkModule.SerList>>.Create(func)
                : DelegateTraits<System.Comparison<Oz.Framework.NetworkModule.SerList>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1343FA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail>>.Create(func)
                : DelegateTraits<System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1344208
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Oz.Framework.NetworkModule.WebNoticeDetail>>.Create(func)
                : DelegateTraits<System.Action<Oz.Framework.NetworkModule.WebNoticeDetail>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1344470
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail>>.Create(func)
                : DelegateTraits<System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13446D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_System_Collections_Generic_Dictionary_string_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<System.Collections.Generic.Dictionary<string, string>>>.Create(func)
                : DelegateTraits<System.Action<System.Collections.Generic.Dictionary<string, string>>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1344940
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Jackpot_Billing_QueryError(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Jackpot.Billing.QueryError>>.Create(func)
                : DelegateTraits<System.Action<Jackpot.Billing.QueryError>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1344BA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_string_string_string_string_System_Action_System_Action_string_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<string, string, string, string, System.Action, System.Action<string, int>>>.Create(func)
                : DelegateTraits<System.Action<string, string, string, string, System.Action, System.Action<string, int>>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1344E10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Jackpot_Billing_PurchaseSuccessTypes(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Jackpot.Billing.PurchaseSuccessTypes>>.Create(func)
                : DelegateTraits<System.Action<Jackpot.Billing.PurchaseSuccessTypes>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1345078
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Jackpot_Billing_PurchaseError(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Jackpot.Billing.PurchaseError>>.Create(func)
                : DelegateTraits<System.Action<Jackpot.Billing.PurchaseError>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13452E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_Jackpot_Billing_PrePurchaseProduct(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<Jackpot.Billing.PrePurchaseProduct>>.Create(func)
                : DelegateTraits<System.Action<Jackpot.Billing.PrePurchaseProduct>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1345548
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer>>.Create(func)
                : DelegateTraits<System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13457B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_ReferenceObject_ReferenceObject(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<ReferenceObject, ReferenceObject>>.Create(func)
                : DelegateTraits<System.Action<ReferenceObject, ReferenceObject>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1345A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_PlatfromLinkState(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<PlatfromLinkState>>.Create(func)
                : DelegateTraits<System.Action<PlatfromLinkState>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1345C80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_System_Action(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<System.Action>>.Create(func)
                : DelegateTraits<System.Action<System.Action>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1345EE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UniWebViewNativeResultPayload(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UniWebViewNativeResultPayload>>.Create(func)
                : DelegateTraits<System.Action<UniWebViewNativeResultPayload>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1346150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_Playables_PlayableDirector(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.Playables.PlayableDirector>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.Playables.PlayableDirector>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13463B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Func_string_string_string_bool(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Func<string, string, string, bool>>.Create(func)
                : DelegateTraits<System.Func<string, string, string, bool>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1346620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_float_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<float, string>>.Create(func)
                : DelegateTraits<System.Action<float, string>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1346888
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_BehaviourData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<BehaviourData>>.Create(func)
                : DelegateTraits<System.Predicate<BehaviourData>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1346AF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_BehaviourData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<BehaviourData>>.Create(func)
                : DelegateTraits<System.Action<BehaviourData>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1346D58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_BehaviourData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<BehaviourData>>.Create(func)
                : DelegateTraits<System.Comparison<BehaviourData>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1346FC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_UnityEngine_Sprite(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<UnityEngine.Sprite>>.Create(func)
                : DelegateTraits<System.Predicate<UnityEngine.Sprite>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1347228
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_Sprite(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.Sprite>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.Sprite>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1347490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_UnityEngine_Sprite(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<UnityEngine.Sprite>>.Create(func)
                : DelegateTraits<System.Comparison<UnityEngine.Sprite>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13476F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Predicate_UnityEngine_UI_Dropdown_OptionData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Predicate<UnityEngine.UI.Dropdown.OptionData>>.Create(func)
                : DelegateTraits<System.Predicate<UnityEngine.UI.Dropdown.OptionData>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1347960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Action_UnityEngine_UI_Dropdown_OptionData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Action<UnityEngine.UI.Dropdown.OptionData>>.Create(func)
                : DelegateTraits<System.Action<UnityEngine.UI.Dropdown.OptionData>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1347BC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int System_Comparison_UnityEngine_UI_Dropdown_OptionData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<System.Comparison<UnityEngine.UI.Dropdown.OptionData>>.Create(func)
                : DelegateTraits<System.Comparison<UnityEngine.UI.Dropdown.OptionData>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1347E30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_UI_InputField_OnValidateInput(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.UI.InputField.OnValidateInput>.Create(func)
                : DelegateTraits<UnityEngine.UI.InputField.OnValidateInput>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1348098
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1348300
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<int>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1348568
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_int_float(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<int, float>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<int, float>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13487D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1348A38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1348CA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_bool(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<bool>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<bool>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1348F08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_Gesture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<Gesture>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<Gesture>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1349170
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_FingerEvent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<FingerEvent>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<FingerEvent>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13493D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1349640
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13498A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_UnityEngine_Vector2(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.Vector2>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.Vector2>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1349B10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<string>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<string>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1349D78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_float(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<float>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<float>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1349FE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134A248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_UILoopScrollViewItem(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134A4B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool>>.Create(func)
                : DelegateTraits<UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134A718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134A980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134ABE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134AE50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134B0B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134B320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134B588
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134B7F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134BA58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134BCC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134BF28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134C190
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134C3F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134C660
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134C8C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134CB30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134CD98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler>>.Create(func)
                : DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134D000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Video_VideoPlayer_EventHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Video.VideoPlayer.EventHandler>.Create(func)
                : DelegateTraits<UnityEngine.Video.VideoPlayer.EventHandler>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134D268
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Video_VideoPlayer_ErrorEventHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Video.VideoPlayer.ErrorEventHandler>.Create(func)
                : DelegateTraits<UnityEngine.Video.VideoPlayer.ErrorEventHandler>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134D4D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Video_VideoPlayer_TimeEventHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Video.VideoPlayer.TimeEventHandler>.Create(func)
                : DelegateTraits<UnityEngine.Video.VideoPlayer.TimeEventHandler>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134D738
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Video_VideoPlayer_FrameReadyEventHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Video.VideoPlayer.FrameReadyEventHandler>.Create(func)
                : DelegateTraits<UnityEngine.Video.VideoPlayer.FrameReadyEventHandler>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134D9A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Camera_CameraCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Camera.CameraCallback>.Create(func)
                : DelegateTraits<UnityEngine.Camera.CameraCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134DC08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_RectTransform_ReapplyDrivenProperties(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.RectTransform.ReapplyDrivenProperties>.Create(func)
                : DelegateTraits<UnityEngine.RectTransform.ReapplyDrivenProperties>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134DE70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Application_AdvertisingIdentifierCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Application.AdvertisingIdentifierCallback>.Create(func)
                : DelegateTraits<UnityEngine.Application.AdvertisingIdentifierCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134E0D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Application_LowMemoryCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Application.LowMemoryCallback>.Create(func)
                : DelegateTraits<UnityEngine.Application.LowMemoryCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134E340
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Application_LogCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Application.LogCallback>.Create(func)
                : DelegateTraits<UnityEngine.Application.LogCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134E5A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_AudioClip_PCMReaderCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.AudioClip.PCMReaderCallback>.Create(func)
                : DelegateTraits<UnityEngine.AudioClip.PCMReaderCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134E810
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_AudioClip_PCMSetPositionCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.AudioClip.PCMSetPositionCallback>.Create(func)
                : DelegateTraits<UnityEngine.AudioClip.PCMSetPositionCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134EA78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Canvas_WillRenderCanvases(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Canvas.WillRenderCanvases>.Create(func)
                : DelegateTraits<UnityEngine.Canvas.WillRenderCanvases>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134ECE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Font_FontTextureRebuildCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UnityEngine.Font.FontTextureRebuildCallback>.Create(func)
                : DelegateTraits<UnityEngine.Font.FontTextureRebuildCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134EF48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_TweenCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.TweenCallback>.Create(func)
                : DelegateTraits<DG.Tweening.TweenCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134F1B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_TweenCallback_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.TweenCallback<int>>.Create(func)
                : DelegateTraits<DG.Tweening.TweenCallback<int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134F418
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_float(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<float>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<float>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134F680
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_float(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<float>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<float>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134F8E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_double(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<double>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<double>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134FB50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_double(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<double>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<double>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x134FDB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<int>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1350020
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_int(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<int>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<int>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1350288
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_uint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<uint>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<uint>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13504F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_uint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<uint>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<uint>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1350758
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_long(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<long>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<long>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13509C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_long(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<long>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<long>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1350C28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_ulong(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<ulong>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<ulong>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1350E90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_ulong(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<ulong>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<ulong>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13510F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<string>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<string>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1351360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_string(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<string>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<string>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13515C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_UnityEngine_Vector2(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector2>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector2>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1351830
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_UnityEngine_Vector2(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector2>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector2>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1351A98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_UnityEngine_Vector3(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector3>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector3>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1351D00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_UnityEngine_Vector3(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector3>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector3>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1351F68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_UnityEngine_Vector4(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector4>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector4>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13521D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_UnityEngine_Vector4(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector4>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector4>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1352438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_UnityEngine_Quaternion(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Quaternion>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Quaternion>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13526A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_UnityEngine_Quaternion(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Quaternion>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Quaternion>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1352908
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_UnityEngine_Color(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Color>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Color>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1352B70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_UnityEngine_Color(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Color>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Color>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1352DD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_UnityEngine_Rect(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Rect>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Rect>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1353040
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_UnityEngine_Rect(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Rect>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Rect>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13532A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOGetter_UnityEngine_RectOffset(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.RectOffset>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.RectOffset>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1353510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DG_Tweening_Core_DOSetter_UnityEngine_RectOffset(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.RectOffset>>.Create(func)
                : DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.RectOffset>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1353778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_DgtConnect(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtConnect>.Create(func)
                : DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtConnect>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13539E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect>.Create(func)
                : DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1353C48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_DgtServerError(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtServerError>.Create(func)
                : DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtServerError>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1353EB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_DgtMessage(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtMessage>.Create(func)
                : DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtMessage>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1354118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_CshapreMessage(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.CshapreMessage>.Create(func)
                : DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.CshapreMessage>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1354380
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Jigbox.Delegatable.EventDelegate.Callback<Jigbox.Components.TextViewOverflow>>.Create(func)
                : DelegateTraits<Jigbox.Delegatable.EventDelegate.Callback<Jigbox.Components.TextViewOverflow>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13545E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Jigbox_Delegatable_EventDelegate_string_Callback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Jigbox.Delegatable.EventDelegate.Callback<string>>.Create(func)
                : DelegateTraits<Jigbox.Delegatable.EventDelegate.Callback<string>>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1354850
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UIScrollTest_OnChanged(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UIScrollTest.OnChanged>.Create(func)
                : DelegateTraits<UIScrollTest.OnChanged>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1354AB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Spine_Unity_UpdateBonesDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Spine.Unity.UpdateBonesDelegate>.Create(func)
                : DelegateTraits<Spine.Unity.UpdateBonesDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1354D20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Spine_Unity_MeshGeneratorDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Spine.Unity.MeshGeneratorDelegate>.Create(func)
                : DelegateTraits<Spine.Unity.MeshGeneratorDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1354F88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate>.Create(func)
                : DelegateTraits<Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13551F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AkCallbackManager_BankCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<AkCallbackManager.BankCallback>.Create(func)
                : DelegateTraits<AkCallbackManager.BankCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1355458
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AkCallbackManager_EventCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<AkCallbackManager.EventCallback>.Create(func)
                : DelegateTraits<AkCallbackManager.EventCallback>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13556C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UISelector_OnChanged(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UISelector.OnChanged>.Create(func)
                : DelegateTraits<UISelector.OnChanged>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1355928
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UISelectorSpecialEdition_OnChanged(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UISelectorSpecialEdition.OnChanged>.Create(func)
                : DelegateTraits<UISelectorSpecialEdition.OnChanged>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1355B90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UISelectorObject_RefreshDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UISelectorObject.RefreshDelegate>.Create(func)
                : DelegateTraits<UISelectorObject.RefreshDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1355DF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UIPointDiscover_OnDiscover(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UIPointDiscover.OnDiscover>.Create(func)
                : DelegateTraits<UIPointDiscover.OnDiscover>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1356060
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Gesture_EventHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<Gesture.EventHandler>.Create(func)
                : DelegateTraits<Gesture.EventHandler>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13562C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_PageStartedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.PageStartedDelegate>.Create(func)
                : DelegateTraits<UniWebView.PageStartedDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1356530
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_PageFinishedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.PageFinishedDelegate>.Create(func)
                : DelegateTraits<UniWebView.PageFinishedDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1356798
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_PageErrorReceivedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.PageErrorReceivedDelegate>.Create(func)
                : DelegateTraits<UniWebView.PageErrorReceivedDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1356A00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_PageProgressChangedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.PageProgressChangedDelegate>.Create(func)
                : DelegateTraits<UniWebView.PageProgressChangedDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1356C68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_MessageReceivedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.MessageReceivedDelegate>.Create(func)
                : DelegateTraits<UniWebView.MessageReceivedDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1356ED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_ShouldCloseDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.ShouldCloseDelegate>.Create(func)
                : DelegateTraits<UniWebView.ShouldCloseDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1357138
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_OrientationChangedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.OrientationChangedDelegate>.Create(func)
                : DelegateTraits<UniWebView.OrientationChangedDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13573A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_OnWebContentProcessTerminatedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.OnWebContentProcessTerminatedDelegate>.Create(func)
                : DelegateTraits<UniWebView.OnWebContentProcessTerminatedDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1357608
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_MultipleWindowOpenedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.MultipleWindowOpenedDelegate>.Create(func)
                : DelegateTraits<UniWebView.MultipleWindowOpenedDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1357870
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UniWebView_MultipleWindowClosedDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UniWebView.MultipleWindowClosedDelegate>.Create(func)
                : DelegateTraits<UniWebView.MultipleWindowClosedDelegate>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1357AD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_MeshRenderer(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_MeshRendererWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.MeshRenderer));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1357CD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_BoxCollider(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_BoxColliderWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.BoxCollider));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1357ED8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_MeshCollider(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_MeshColliderWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.MeshCollider));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13580D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_SphereCollider(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_SphereColliderWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.SphereCollider));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13582D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_CharacterController(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_CharacterControllerWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.CharacterController));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13584D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_CapsuleCollider(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_CapsuleColliderWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.CapsuleCollider));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13586D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_Animation(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_AnimationWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.Animation));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13588D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_AnimationClip(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_AnimationClipWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.AnimationClip));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1358AD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_AnimationState(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_AnimationStateWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.AnimationState));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1358CD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_SkinWeights(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_SkinWeightsWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.SkinWeights));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1358ED8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_RenderTexture(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_RenderTextureWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.RenderTexture));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13590D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_UnityEngine_Rigidbody(IntPtr L)
    {
        try
        {
            LuaState state = LuaState.Get(L);
            state.BeginPreModule("UnityEngine");
            UnityEngine_RigidbodyWrap.Register(state);
            int reference = state.GetMetaReference(typeof(UnityEngine.Rigidbody));
            state.EndPreModule(L, reference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
