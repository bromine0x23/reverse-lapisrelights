// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  DelegateFactory（含 DelegateCreate 与 175 个 *_Event 嵌套类）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  说明：回调体用同签名 lambda 表达原始 <>c 缓存（编译器会生成等效缓存），175 条已逐条核对。
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;

public class DelegateFactory
{
    public delegate Delegate DelegateCreate(LuaFunction func, LuaTable self, bool flag);

    public static Dictionary<Type, DelegateCreate> dict; // 0x0
    private static DelegateFactory factory; // 0x8

    // RVA: 0x12D4080
    public static void Init()
    {
        Register();
    }

    // RVA: 0x12D40DC
    public static void Register()
    {
        dict.Clear();

        dict.Add(typeof(System.Action), factory.System_Action);
        dict.Add(typeof(UnityEngine.Events.UnityAction), factory.UnityEngine_Events_UnityAction);
        dict.Add(typeof(System.Predicate<int>), factory.System_Predicate_int);
        dict.Add(typeof(System.Action<int>), factory.System_Action_int);
        dict.Add(typeof(System.Action<string, int>), factory.System_Action_string_int);
        dict.Add(typeof(System.Comparison<int>), factory.System_Comparison_int);
        dict.Add(typeof(System.Func<int, int>), factory.System_Func_int_int);
        dict.Add(typeof(System.Predicate<string>), factory.System_Predicate_string);
        dict.Add(typeof(System.Action<string>), factory.System_Action_string);
        dict.Add(typeof(System.Comparison<string>), factory.System_Comparison_string);
        dict.Add(typeof(System.Predicate<UnityEngine.GameObject>), factory.System_Predicate_UnityEngine_GameObject);
        dict.Add(typeof(System.Action<UnityEngine.GameObject>), factory.System_Action_UnityEngine_GameObject);
        dict.Add(typeof(System.Comparison<UnityEngine.GameObject>), factory.System_Comparison_UnityEngine_GameObject);
        dict.Add(typeof(System.Predicate<UnityEngine.RectTransform>), factory.System_Predicate_UnityEngine_RectTransform);
        dict.Add(typeof(System.Action<UnityEngine.RectTransform>), factory.System_Action_UnityEngine_RectTransform);
        dict.Add(typeof(System.Comparison<UnityEngine.RectTransform>), factory.System_Comparison_UnityEngine_RectTransform);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<float>), factory.DG_Tweening_Core_DOGetter_float);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<float>), factory.DG_Tweening_Core_DOSetter_float);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<double>), factory.DG_Tweening_Core_DOGetter_double);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<double>), factory.DG_Tweening_Core_DOSetter_double);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<int>), factory.DG_Tweening_Core_DOGetter_int);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<int>), factory.DG_Tweening_Core_DOSetter_int);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<uint>), factory.DG_Tweening_Core_DOGetter_uint);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<uint>), factory.DG_Tweening_Core_DOSetter_uint);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<long>), factory.DG_Tweening_Core_DOGetter_long);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<long>), factory.DG_Tweening_Core_DOSetter_long);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<ulong>), factory.DG_Tweening_Core_DOGetter_ulong);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<ulong>), factory.DG_Tweening_Core_DOSetter_ulong);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<string>), factory.DG_Tweening_Core_DOGetter_string);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<string>), factory.DG_Tweening_Core_DOSetter_string);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Vector2>), factory.DG_Tweening_Core_DOGetter_UnityEngine_Vector2);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Vector2>), factory.DG_Tweening_Core_DOSetter_UnityEngine_Vector2);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Vector3>), factory.DG_Tweening_Core_DOGetter_UnityEngine_Vector3);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Vector3>), factory.DG_Tweening_Core_DOSetter_UnityEngine_Vector3);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Vector4>), factory.DG_Tweening_Core_DOGetter_UnityEngine_Vector4);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Vector4>), factory.DG_Tweening_Core_DOSetter_UnityEngine_Vector4);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Quaternion>), factory.DG_Tweening_Core_DOGetter_UnityEngine_Quaternion);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Quaternion>), factory.DG_Tweening_Core_DOSetter_UnityEngine_Quaternion);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Color>), factory.DG_Tweening_Core_DOGetter_UnityEngine_Color);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Color>), factory.DG_Tweening_Core_DOSetter_UnityEngine_Color);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Rect>), factory.DG_Tweening_Core_DOGetter_UnityEngine_Rect);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Rect>), factory.DG_Tweening_Core_DOSetter_UnityEngine_Rect);
        dict.Add(typeof(DG.Tweening.Core.DOGetter<UnityEngine.RectOffset>), factory.DG_Tweening_Core_DOGetter_UnityEngine_RectOffset);
        dict.Add(typeof(DG.Tweening.Core.DOSetter<UnityEngine.RectOffset>), factory.DG_Tweening_Core_DOSetter_UnityEngine_RectOffset);
        dict.Add(typeof(DG.Tweening.TweenCallback), factory.DG_Tweening_TweenCallback);
        dict.Add(typeof(DG.Tweening.TweenCallback<int>), factory.DG_Tweening_TweenCallback_int);
        dict.Add(typeof(UnityEngine.Camera.CameraCallback), factory.UnityEngine_Camera_CameraCallback);
        dict.Add(typeof(UnityEngine.RectTransform.ReapplyDrivenProperties), factory.UnityEngine_RectTransform_ReapplyDrivenProperties);
        dict.Add(typeof(UnityEngine.Application.AdvertisingIdentifierCallback), factory.UnityEngine_Application_AdvertisingIdentifierCallback);
        dict.Add(typeof(UnityEngine.Application.LowMemoryCallback), factory.UnityEngine_Application_LowMemoryCallback);
        dict.Add(typeof(UnityEngine.Application.LogCallback), factory.UnityEngine_Application_LogCallback);
        dict.Add(typeof(System.Action<bool>), factory.System_Action_bool);
        dict.Add(typeof(System.Func<bool>), factory.System_Func_bool);
        dict.Add(typeof(UnityEngine.AudioClip.PCMReaderCallback), factory.UnityEngine_AudioClip_PCMReaderCallback);
        dict.Add(typeof(UnityEngine.AudioClip.PCMSetPositionCallback), factory.UnityEngine_AudioClip_PCMSetPositionCallback);
        dict.Add(typeof(System.Action<UnityEngine.AsyncOperation>), factory.System_Action_UnityEngine_AsyncOperation);
        dict.Add(typeof(UnityEngine.Canvas.WillRenderCanvases), factory.UnityEngine_Canvas_WillRenderCanvases);
        dict.Add(typeof(UnityEngine.Font.FontTextureRebuildCallback), factory.UnityEngine_Font_FontTextureRebuildCallback);
        dict.Add(typeof(System.Action<UnityEngine.Font>), factory.System_Action_UnityEngine_Font);
        dict.Add(typeof(UnityEngine.Events.UnityAction<int>), factory.UnityEngine_Events_UnityAction_int);
        dict.Add(typeof(UnityEngine.Events.UnityAction<int, float>), factory.UnityEngine_Events_UnityAction_int_float);
        dict.Add(typeof(UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef>), factory.UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef);
        dict.Add(typeof(UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData>), factory.UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData);
        dict.Add(typeof(UnityEngine.Events.UnityAction<bool>), factory.UnityEngine_Events_UnityAction_bool);
        dict.Add(typeof(UnityEngine.Events.UnityAction<Gesture>), factory.UnityEngine_Events_UnityAction_Gesture);
        dict.Add(typeof(UnityEngine.Events.UnityAction<FingerEvent>), factory.UnityEngine_Events_UnityAction_FingerEvent);
        dict.Add(typeof(UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector>), factory.UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector);
        dict.Add(typeof(UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData>), factory.UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler);
        dict.Add(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler>), factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler);
        dict.Add(typeof(AkCallbackManager.BankCallback), factory.AkCallbackManager_BankCallback);
        dict.Add(typeof(AkCallbackManager.EventCallback), factory.AkCallbackManager_EventCallback);
        dict.Add(typeof(System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>>), factory.System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail);
        dict.Add(typeof(System.Action<Oz.Framework.NetworkModule.SerNotice>), factory.System_Action_Oz_Framework_NetworkModule_SerNotice);
        dict.Add(typeof(System.Action<Oz.Framework.NetworkModule.SerInfo>), factory.System_Action_Oz_Framework_NetworkModule_SerInfo);
        dict.Add(typeof(System.Predicate<Phone_SwitchController.LuaCase>), factory.System_Predicate_Phone_SwitchController_LuaCase);
        dict.Add(typeof(System.Action<Phone_SwitchController.LuaCase>), factory.System_Action_Phone_SwitchController_LuaCase);
        dict.Add(typeof(System.Comparison<Phone_SwitchController.LuaCase>), factory.System_Comparison_Phone_SwitchController_LuaCase);
        dict.Add(typeof(System.Action<object>), factory.System_Action_object);
        dict.Add(typeof(Jigbox.Delegatable.EventDelegate<Jigbox.Components.TextViewOverflow>.Callback), factory.Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback);
        dict.Add(typeof(Jigbox.Delegatable.EventDelegate<string>.Callback), factory.Jigbox_Delegatable_EventDelegate_string_Callback);
        dict.Add(typeof(System.Action<Jigbox.Components.TextView>), factory.System_Action_Jigbox_Components_TextView);
        dict.Add(typeof(System.Predicate<HistoryLine.Data>), factory.System_Predicate_HistoryLine_Data);
        dict.Add(typeof(System.Action<HistoryLine.Data>), factory.System_Action_HistoryLine_Data);
        dict.Add(typeof(System.Comparison<HistoryLine.Data>), factory.System_Comparison_HistoryLine_Data);
        dict.Add(typeof(System.Predicate<UnityEngine.Renderer>), factory.System_Predicate_UnityEngine_Renderer);
        dict.Add(typeof(Oz.Framework.NetworkModule.Dispatcher.DgtConnect), factory.Oz_Framework_NetworkModule_Dispatcher_DgtConnect);
        dict.Add(typeof(Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect), factory.Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect);
        dict.Add(typeof(Oz.Framework.NetworkModule.Dispatcher.DgtServerError), factory.Oz_Framework_NetworkModule_Dispatcher_DgtServerError);
        dict.Add(typeof(Oz.Framework.NetworkModule.Dispatcher.DgtMessage), factory.Oz_Framework_NetworkModule_Dispatcher_DgtMessage);
        dict.Add(typeof(Oz.Framework.NetworkModule.Dispatcher.CshapreMessage), factory.Oz_Framework_NetworkModule_Dispatcher_CshapreMessage);
        dict.Add(typeof(System.Action<int, string, string>), factory.System_Action_int_string_string);
        dict.Add(typeof(System.Action<UnityEngine.Texture2D>), factory.System_Action_UnityEngine_Texture2D);
        dict.Add(typeof(UnityEngine.Events.UnityAction<UnityEngine.Vector2>), factory.UnityEngine_Events_UnityAction_UnityEngine_Vector2);
        dict.Add(typeof(UnityEngine.UI.InputField.OnValidateInput), factory.UnityEngine_UI_InputField_OnValidateInput);
        dict.Add(typeof(UnityEngine.Events.UnityAction<string>), factory.UnityEngine_Events_UnityAction_string);
        dict.Add(typeof(UnityEngine.Events.UnityAction<float>), factory.UnityEngine_Events_UnityAction_float);
        dict.Add(typeof(System.Action<TMPro.TMP_TextInfo>), factory.System_Action_TMPro_TMP_TextInfo);
        dict.Add(typeof(System.Action<UnityEngine.EventSystems.PointerEventData>), factory.System_Action_UnityEngine_EventSystems_PointerEventData);
        dict.Add(typeof(System.Action<UnityEngine.GameObject, UnityEngine.GameObject>), factory.System_Action_UnityEngine_GameObject_UnityEngine_GameObject);
        dict.Add(typeof(UISelector.OnChanged), factory.UISelector_OnChanged);
        dict.Add(typeof(UISelectorSpecialEdition.OnChanged), factory.UISelectorSpecialEdition_OnChanged);
        dict.Add(typeof(UISelectorObject.RefreshDelegate), factory.UISelectorObject_RefreshDelegate);
        dict.Add(typeof(UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool>), factory.UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool);
        dict.Add(typeof(UnityEngine.Events.UnityAction<UILoopScrollViewItem>), factory.UnityEngine_Events_UnityAction_UILoopScrollViewItem);
        dict.Add(typeof(UIScrollTest.OnChanged), factory.UIScrollTest_OnChanged);
        dict.Add(typeof(UIPointDiscover.OnDiscover), factory.UIPointDiscover_OnDiscover);
        dict.Add(typeof(System.Action<int, int>), factory.System_Action_int_int);
        dict.Add(typeof(System.Action<RedDotNode>), factory.System_Action_RedDotNode);
        dict.Add(typeof(System.Predicate<Oz.Framework.NetworkModule.SerDistrict>), factory.System_Predicate_Oz_Framework_NetworkModule_SerDistrict);
        dict.Add(typeof(System.Action<Oz.Framework.NetworkModule.SerDistrict>), factory.System_Action_Oz_Framework_NetworkModule_SerDistrict);
        dict.Add(typeof(System.Comparison<Oz.Framework.NetworkModule.SerDistrict>), factory.System_Comparison_Oz_Framework_NetworkModule_SerDistrict);
        dict.Add(typeof(System.Predicate<Oz.Framework.NetworkModule.SerList>), factory.System_Predicate_Oz_Framework_NetworkModule_SerList);
        dict.Add(typeof(System.Action<Oz.Framework.NetworkModule.SerList>), factory.System_Action_Oz_Framework_NetworkModule_SerList);
        dict.Add(typeof(System.Comparison<Oz.Framework.NetworkModule.SerList>), factory.System_Comparison_Oz_Framework_NetworkModule_SerList);
        dict.Add(typeof(System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail>), factory.System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail);
        dict.Add(typeof(System.Action<Oz.Framework.NetworkModule.WebNoticeDetail>), factory.System_Action_Oz_Framework_NetworkModule_WebNoticeDetail);
        dict.Add(typeof(System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail>), factory.System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail);
        dict.Add(typeof(UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool>), factory.UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool);
        dict.Add(typeof(Gesture.EventHandler), factory.Gesture_EventHandler);
        dict.Add(typeof(System.Action<System.Collections.Generic.Dictionary<string, string>>), factory.System_Action_System_Collections_Generic_Dictionary_string_string);
        dict.Add(typeof(System.Action<Jackpot.Billing.QueryError>), factory.System_Action_Jackpot_Billing_QueryError);
        dict.Add(typeof(System.Action<string, string, string, string, System.Action, System.Action<string, int>>), factory.System_Action_string_string_string_string_System_Action_System_Action_string_int);
        dict.Add(typeof(System.Action<Jackpot.Billing.PurchaseSuccessTypes>), factory.System_Action_Jackpot_Billing_PurchaseSuccessTypes);
        dict.Add(typeof(System.Action<Jackpot.Billing.PurchaseError>), factory.System_Action_Jackpot_Billing_PurchaseError);
        dict.Add(typeof(System.Action<Jackpot.Billing.PrePurchaseProduct>), factory.System_Action_Jackpot_Billing_PrePurchaseProduct);
        dict.Add(typeof(System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer>), factory.System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer);
        dict.Add(typeof(System.Action<ReferenceObject, ReferenceObject>), factory.System_Action_ReferenceObject_ReferenceObject);
        dict.Add(typeof(System.Action<PlatfromLinkState>), factory.System_Action_PlatfromLinkState);
        dict.Add(typeof(System.Action<System.Action>), factory.System_Action_System_Action);
        dict.Add(typeof(UnityEngine.Video.VideoPlayer.EventHandler), factory.UnityEngine_Video_VideoPlayer_EventHandler);
        dict.Add(typeof(UnityEngine.Video.VideoPlayer.ErrorEventHandler), factory.UnityEngine_Video_VideoPlayer_ErrorEventHandler);
        dict.Add(typeof(UnityEngine.Video.VideoPlayer.TimeEventHandler), factory.UnityEngine_Video_VideoPlayer_TimeEventHandler);
        dict.Add(typeof(UnityEngine.Video.VideoPlayer.FrameReadyEventHandler), factory.UnityEngine_Video_VideoPlayer_FrameReadyEventHandler);
        dict.Add(typeof(UniWebView.PageStartedDelegate), factory.UniWebView_PageStartedDelegate);
        dict.Add(typeof(UniWebView.PageFinishedDelegate), factory.UniWebView_PageFinishedDelegate);
        dict.Add(typeof(UniWebView.PageErrorReceivedDelegate), factory.UniWebView_PageErrorReceivedDelegate);
        dict.Add(typeof(UniWebView.PageProgressChangedDelegate), factory.UniWebView_PageProgressChangedDelegate);
        dict.Add(typeof(UniWebView.MessageReceivedDelegate), factory.UniWebView_MessageReceivedDelegate);
        dict.Add(typeof(UniWebView.ShouldCloseDelegate), factory.UniWebView_ShouldCloseDelegate);
        dict.Add(typeof(UniWebView.OrientationChangedDelegate), factory.UniWebView_OrientationChangedDelegate);
        dict.Add(typeof(UniWebView.OnWebContentProcessTerminatedDelegate), factory.UniWebView_OnWebContentProcessTerminatedDelegate);
        dict.Add(typeof(UniWebView.MultipleWindowOpenedDelegate), factory.UniWebView_MultipleWindowOpenedDelegate);
        dict.Add(typeof(UniWebView.MultipleWindowClosedDelegate), factory.UniWebView_MultipleWindowClosedDelegate);
        dict.Add(typeof(System.Action<UniWebViewNativeResultPayload>), factory.System_Action_UniWebViewNativeResultPayload);
        dict.Add(typeof(System.Action<UnityEngine.Playables.PlayableDirector>), factory.System_Action_UnityEngine_Playables_PlayableDirector);
        dict.Add(typeof(System.Func<string, string, string, bool>), factory.System_Func_string_string_string_bool);
        dict.Add(typeof(System.Action<float, string>), factory.System_Action_float_string);
        dict.Add(typeof(System.Predicate<BehaviourData>), factory.System_Predicate_BehaviourData);
        dict.Add(typeof(System.Action<BehaviourData>), factory.System_Action_BehaviourData);
        dict.Add(typeof(System.Comparison<BehaviourData>), factory.System_Comparison_BehaviourData);
        dict.Add(typeof(System.Predicate<UnityEngine.Sprite>), factory.System_Predicate_UnityEngine_Sprite);
        dict.Add(typeof(System.Action<UnityEngine.Sprite>), factory.System_Action_UnityEngine_Sprite);
        dict.Add(typeof(System.Comparison<UnityEngine.Sprite>), factory.System_Comparison_UnityEngine_Sprite);
        dict.Add(typeof(System.Predicate<UnityEngine.UI.Dropdown.OptionData>), factory.System_Predicate_UnityEngine_UI_Dropdown_OptionData);
        dict.Add(typeof(System.Action<UnityEngine.UI.Dropdown.OptionData>), factory.System_Action_UnityEngine_UI_Dropdown_OptionData);
        dict.Add(typeof(System.Comparison<UnityEngine.UI.Dropdown.OptionData>), factory.System_Comparison_UnityEngine_UI_Dropdown_OptionData);
        dict.Add(typeof(Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate), factory.Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate);
        dict.Add(typeof(Spine.Unity.UpdateBonesDelegate), factory.Spine_Unity_UpdateBonesDelegate);
        dict.Add(typeof(Spine.Unity.MeshGeneratorDelegate), factory.Spine_Unity_MeshGeneratorDelegate);

        DelegateTraits<System.Action>.Init(factory.System_Action);
        DelegateTraits<UnityEngine.Events.UnityAction>.Init(factory.UnityEngine_Events_UnityAction);
        DelegateTraits<System.Predicate<int>>.Init(factory.System_Predicate_int);
        DelegateTraits<System.Action<int>>.Init(factory.System_Action_int);
        DelegateTraits<System.Action<string, int>>.Init(factory.System_Action_string_int);
        DelegateTraits<System.Comparison<int>>.Init(factory.System_Comparison_int);
        DelegateTraits<System.Func<int, int>>.Init(factory.System_Func_int_int);
        DelegateTraits<System.Predicate<string>>.Init(factory.System_Predicate_string);
        DelegateTraits<System.Action<string>>.Init(factory.System_Action_string);
        DelegateTraits<System.Comparison<string>>.Init(factory.System_Comparison_string);
        DelegateTraits<System.Predicate<UnityEngine.GameObject>>.Init(factory.System_Predicate_UnityEngine_GameObject);
        DelegateTraits<System.Action<UnityEngine.GameObject>>.Init(factory.System_Action_UnityEngine_GameObject);
        DelegateTraits<System.Comparison<UnityEngine.GameObject>>.Init(factory.System_Comparison_UnityEngine_GameObject);
        DelegateTraits<System.Predicate<UnityEngine.RectTransform>>.Init(factory.System_Predicate_UnityEngine_RectTransform);
        DelegateTraits<System.Action<UnityEngine.RectTransform>>.Init(factory.System_Action_UnityEngine_RectTransform);
        DelegateTraits<System.Comparison<UnityEngine.RectTransform>>.Init(factory.System_Comparison_UnityEngine_RectTransform);
        DelegateTraits<DG.Tweening.Core.DOGetter<float>>.Init(factory.DG_Tweening_Core_DOGetter_float);
        DelegateTraits<DG.Tweening.Core.DOSetter<float>>.Init(factory.DG_Tweening_Core_DOSetter_float);
        DelegateTraits<DG.Tweening.Core.DOGetter<double>>.Init(factory.DG_Tweening_Core_DOGetter_double);
        DelegateTraits<DG.Tweening.Core.DOSetter<double>>.Init(factory.DG_Tweening_Core_DOSetter_double);
        DelegateTraits<DG.Tweening.Core.DOGetter<int>>.Init(factory.DG_Tweening_Core_DOGetter_int);
        DelegateTraits<DG.Tweening.Core.DOSetter<int>>.Init(factory.DG_Tweening_Core_DOSetter_int);
        DelegateTraits<DG.Tweening.Core.DOGetter<uint>>.Init(factory.DG_Tweening_Core_DOGetter_uint);
        DelegateTraits<DG.Tweening.Core.DOSetter<uint>>.Init(factory.DG_Tweening_Core_DOSetter_uint);
        DelegateTraits<DG.Tweening.Core.DOGetter<long>>.Init(factory.DG_Tweening_Core_DOGetter_long);
        DelegateTraits<DG.Tweening.Core.DOSetter<long>>.Init(factory.DG_Tweening_Core_DOSetter_long);
        DelegateTraits<DG.Tweening.Core.DOGetter<ulong>>.Init(factory.DG_Tweening_Core_DOGetter_ulong);
        DelegateTraits<DG.Tweening.Core.DOSetter<ulong>>.Init(factory.DG_Tweening_Core_DOSetter_ulong);
        DelegateTraits<DG.Tweening.Core.DOGetter<string>>.Init(factory.DG_Tweening_Core_DOGetter_string);
        DelegateTraits<DG.Tweening.Core.DOSetter<string>>.Init(factory.DG_Tweening_Core_DOSetter_string);
        DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector2>>.Init(factory.DG_Tweening_Core_DOGetter_UnityEngine_Vector2);
        DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector2>>.Init(factory.DG_Tweening_Core_DOSetter_UnityEngine_Vector2);
        DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector3>>.Init(factory.DG_Tweening_Core_DOGetter_UnityEngine_Vector3);
        DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector3>>.Init(factory.DG_Tweening_Core_DOSetter_UnityEngine_Vector3);
        DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector4>>.Init(factory.DG_Tweening_Core_DOGetter_UnityEngine_Vector4);
        DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector4>>.Init(factory.DG_Tweening_Core_DOSetter_UnityEngine_Vector4);
        DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Quaternion>>.Init(factory.DG_Tweening_Core_DOGetter_UnityEngine_Quaternion);
        DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Quaternion>>.Init(factory.DG_Tweening_Core_DOSetter_UnityEngine_Quaternion);
        DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Color>>.Init(factory.DG_Tweening_Core_DOGetter_UnityEngine_Color);
        DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Color>>.Init(factory.DG_Tweening_Core_DOSetter_UnityEngine_Color);
        DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.Rect>>.Init(factory.DG_Tweening_Core_DOGetter_UnityEngine_Rect);
        DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.Rect>>.Init(factory.DG_Tweening_Core_DOSetter_UnityEngine_Rect);
        DelegateTraits<DG.Tweening.Core.DOGetter<UnityEngine.RectOffset>>.Init(factory.DG_Tweening_Core_DOGetter_UnityEngine_RectOffset);
        DelegateTraits<DG.Tweening.Core.DOSetter<UnityEngine.RectOffset>>.Init(factory.DG_Tweening_Core_DOSetter_UnityEngine_RectOffset);
        DelegateTraits<DG.Tweening.TweenCallback>.Init(factory.DG_Tweening_TweenCallback);
        DelegateTraits<DG.Tweening.TweenCallback<int>>.Init(factory.DG_Tweening_TweenCallback_int);
        DelegateTraits<UnityEngine.Camera.CameraCallback>.Init(factory.UnityEngine_Camera_CameraCallback);
        DelegateTraits<UnityEngine.RectTransform.ReapplyDrivenProperties>.Init(factory.UnityEngine_RectTransform_ReapplyDrivenProperties);
        DelegateTraits<UnityEngine.Application.AdvertisingIdentifierCallback>.Init(factory.UnityEngine_Application_AdvertisingIdentifierCallback);
        DelegateTraits<UnityEngine.Application.LowMemoryCallback>.Init(factory.UnityEngine_Application_LowMemoryCallback);
        DelegateTraits<UnityEngine.Application.LogCallback>.Init(factory.UnityEngine_Application_LogCallback);
        DelegateTraits<System.Action<bool>>.Init(factory.System_Action_bool);
        DelegateTraits<System.Func<bool>>.Init(factory.System_Func_bool);
        DelegateTraits<UnityEngine.AudioClip.PCMReaderCallback>.Init(factory.UnityEngine_AudioClip_PCMReaderCallback);
        DelegateTraits<UnityEngine.AudioClip.PCMSetPositionCallback>.Init(factory.UnityEngine_AudioClip_PCMSetPositionCallback);
        DelegateTraits<System.Action<UnityEngine.AsyncOperation>>.Init(factory.System_Action_UnityEngine_AsyncOperation);
        DelegateTraits<UnityEngine.Canvas.WillRenderCanvases>.Init(factory.UnityEngine_Canvas_WillRenderCanvases);
        DelegateTraits<UnityEngine.Font.FontTextureRebuildCallback>.Init(factory.UnityEngine_Font_FontTextureRebuildCallback);
        DelegateTraits<System.Action<UnityEngine.Font>>.Init(factory.System_Action_UnityEngine_Font);
        DelegateTraits<UnityEngine.Events.UnityAction<int>>.Init(factory.UnityEngine_Events_UnityAction_int);
        DelegateTraits<UnityEngine.Events.UnityAction<int, float>>.Init(factory.UnityEngine_Events_UnityAction_int_float);
        DelegateTraits<UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef>>.Init(factory.UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef);
        DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData>>.Init(factory.UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData);
        DelegateTraits<UnityEngine.Events.UnityAction<bool>>.Init(factory.UnityEngine_Events_UnityAction_bool);
        DelegateTraits<UnityEngine.Events.UnityAction<Gesture>>.Init(factory.UnityEngine_Events_UnityAction_Gesture);
        DelegateTraits<UnityEngine.Events.UnityAction<FingerEvent>>.Init(factory.UnityEngine_Events_UnityAction_FingerEvent);
        DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector>>.Init(factory.UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector);
        DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData>>.Init(factory.UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler);
        DelegateTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler>>.Init(factory.UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler);
        DelegateTraits<AkCallbackManager.BankCallback>.Init(factory.AkCallbackManager_BankCallback);
        DelegateTraits<AkCallbackManager.EventCallback>.Init(factory.AkCallbackManager_EventCallback);
        DelegateTraits<System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>>>.Init(factory.System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail);
        DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerNotice>>.Init(factory.System_Action_Oz_Framework_NetworkModule_SerNotice);
        DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerInfo>>.Init(factory.System_Action_Oz_Framework_NetworkModule_SerInfo);
        DelegateTraits<System.Predicate<Phone_SwitchController.LuaCase>>.Init(factory.System_Predicate_Phone_SwitchController_LuaCase);
        DelegateTraits<System.Action<Phone_SwitchController.LuaCase>>.Init(factory.System_Action_Phone_SwitchController_LuaCase);
        DelegateTraits<System.Comparison<Phone_SwitchController.LuaCase>>.Init(factory.System_Comparison_Phone_SwitchController_LuaCase);
        DelegateTraits<System.Action<object>>.Init(factory.System_Action_object);
        DelegateTraits<Jigbox.Delegatable.EventDelegate<Jigbox.Components.TextViewOverflow>.Callback>.Init(factory.Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback);
        DelegateTraits<Jigbox.Delegatable.EventDelegate<string>.Callback>.Init(factory.Jigbox_Delegatable_EventDelegate_string_Callback);
        DelegateTraits<System.Action<Jigbox.Components.TextView>>.Init(factory.System_Action_Jigbox_Components_TextView);
        DelegateTraits<System.Predicate<HistoryLine.Data>>.Init(factory.System_Predicate_HistoryLine_Data);
        DelegateTraits<System.Action<HistoryLine.Data>>.Init(factory.System_Action_HistoryLine_Data);
        DelegateTraits<System.Comparison<HistoryLine.Data>>.Init(factory.System_Comparison_HistoryLine_Data);
        DelegateTraits<System.Predicate<UnityEngine.Renderer>>.Init(factory.System_Predicate_UnityEngine_Renderer);
        DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtConnect>.Init(factory.Oz_Framework_NetworkModule_Dispatcher_DgtConnect);
        DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect>.Init(factory.Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect);
        DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtServerError>.Init(factory.Oz_Framework_NetworkModule_Dispatcher_DgtServerError);
        DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.DgtMessage>.Init(factory.Oz_Framework_NetworkModule_Dispatcher_DgtMessage);
        DelegateTraits<Oz.Framework.NetworkModule.Dispatcher.CshapreMessage>.Init(factory.Oz_Framework_NetworkModule_Dispatcher_CshapreMessage);
        DelegateTraits<System.Action<int, string, string>>.Init(factory.System_Action_int_string_string);
        DelegateTraits<System.Action<UnityEngine.Texture2D>>.Init(factory.System_Action_UnityEngine_Texture2D);
        DelegateTraits<UnityEngine.Events.UnityAction<UnityEngine.Vector2>>.Init(factory.UnityEngine_Events_UnityAction_UnityEngine_Vector2);
        DelegateTraits<UnityEngine.UI.InputField.OnValidateInput>.Init(factory.UnityEngine_UI_InputField_OnValidateInput);
        DelegateTraits<UnityEngine.Events.UnityAction<string>>.Init(factory.UnityEngine_Events_UnityAction_string);
        DelegateTraits<UnityEngine.Events.UnityAction<float>>.Init(factory.UnityEngine_Events_UnityAction_float);
        DelegateTraits<System.Action<TMPro.TMP_TextInfo>>.Init(factory.System_Action_TMPro_TMP_TextInfo);
        DelegateTraits<System.Action<UnityEngine.EventSystems.PointerEventData>>.Init(factory.System_Action_UnityEngine_EventSystems_PointerEventData);
        DelegateTraits<System.Action<UnityEngine.GameObject, UnityEngine.GameObject>>.Init(factory.System_Action_UnityEngine_GameObject_UnityEngine_GameObject);
        DelegateTraits<UISelector.OnChanged>.Init(factory.UISelector_OnChanged);
        DelegateTraits<UISelectorSpecialEdition.OnChanged>.Init(factory.UISelectorSpecialEdition_OnChanged);
        DelegateTraits<UISelectorObject.RefreshDelegate>.Init(factory.UISelectorObject_RefreshDelegate);
        DelegateTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool>>.Init(factory.UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool);
        DelegateTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem>>.Init(factory.UnityEngine_Events_UnityAction_UILoopScrollViewItem);
        DelegateTraits<UIScrollTest.OnChanged>.Init(factory.UIScrollTest_OnChanged);
        DelegateTraits<UIPointDiscover.OnDiscover>.Init(factory.UIPointDiscover_OnDiscover);
        DelegateTraits<System.Action<int, int>>.Init(factory.System_Action_int_int);
        DelegateTraits<System.Action<RedDotNode>>.Init(factory.System_Action_RedDotNode);
        DelegateTraits<System.Predicate<Oz.Framework.NetworkModule.SerDistrict>>.Init(factory.System_Predicate_Oz_Framework_NetworkModule_SerDistrict);
        DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerDistrict>>.Init(factory.System_Action_Oz_Framework_NetworkModule_SerDistrict);
        DelegateTraits<System.Comparison<Oz.Framework.NetworkModule.SerDistrict>>.Init(factory.System_Comparison_Oz_Framework_NetworkModule_SerDistrict);
        DelegateTraits<System.Predicate<Oz.Framework.NetworkModule.SerList>>.Init(factory.System_Predicate_Oz_Framework_NetworkModule_SerList);
        DelegateTraits<System.Action<Oz.Framework.NetworkModule.SerList>>.Init(factory.System_Action_Oz_Framework_NetworkModule_SerList);
        DelegateTraits<System.Comparison<Oz.Framework.NetworkModule.SerList>>.Init(factory.System_Comparison_Oz_Framework_NetworkModule_SerList);
        DelegateTraits<System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail>>.Init(factory.System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail);
        DelegateTraits<System.Action<Oz.Framework.NetworkModule.WebNoticeDetail>>.Init(factory.System_Action_Oz_Framework_NetworkModule_WebNoticeDetail);
        DelegateTraits<System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail>>.Init(factory.System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail);
        DelegateTraits<UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool>>.Init(factory.UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool);
        DelegateTraits<Gesture.EventHandler>.Init(factory.Gesture_EventHandler);
        DelegateTraits<System.Action<System.Collections.Generic.Dictionary<string, string>>>.Init(factory.System_Action_System_Collections_Generic_Dictionary_string_string);
        DelegateTraits<System.Action<Jackpot.Billing.QueryError>>.Init(factory.System_Action_Jackpot_Billing_QueryError);
        DelegateTraits<System.Action<string, string, string, string, System.Action, System.Action<string, int>>>.Init(factory.System_Action_string_string_string_string_System_Action_System_Action_string_int);
        DelegateTraits<System.Action<Jackpot.Billing.PurchaseSuccessTypes>>.Init(factory.System_Action_Jackpot_Billing_PurchaseSuccessTypes);
        DelegateTraits<System.Action<Jackpot.Billing.PurchaseError>>.Init(factory.System_Action_Jackpot_Billing_PurchaseError);
        DelegateTraits<System.Action<Jackpot.Billing.PrePurchaseProduct>>.Init(factory.System_Action_Jackpot_Billing_PrePurchaseProduct);
        DelegateTraits<System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer>>.Init(factory.System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer);
        DelegateTraits<System.Action<ReferenceObject, ReferenceObject>>.Init(factory.System_Action_ReferenceObject_ReferenceObject);
        DelegateTraits<System.Action<PlatfromLinkState>>.Init(factory.System_Action_PlatfromLinkState);
        DelegateTraits<System.Action<System.Action>>.Init(factory.System_Action_System_Action);
        DelegateTraits<UnityEngine.Video.VideoPlayer.EventHandler>.Init(factory.UnityEngine_Video_VideoPlayer_EventHandler);
        DelegateTraits<UnityEngine.Video.VideoPlayer.ErrorEventHandler>.Init(factory.UnityEngine_Video_VideoPlayer_ErrorEventHandler);
        DelegateTraits<UnityEngine.Video.VideoPlayer.TimeEventHandler>.Init(factory.UnityEngine_Video_VideoPlayer_TimeEventHandler);
        DelegateTraits<UnityEngine.Video.VideoPlayer.FrameReadyEventHandler>.Init(factory.UnityEngine_Video_VideoPlayer_FrameReadyEventHandler);
        DelegateTraits<UniWebView.PageStartedDelegate>.Init(factory.UniWebView_PageStartedDelegate);
        DelegateTraits<UniWebView.PageFinishedDelegate>.Init(factory.UniWebView_PageFinishedDelegate);
        DelegateTraits<UniWebView.PageErrorReceivedDelegate>.Init(factory.UniWebView_PageErrorReceivedDelegate);
        DelegateTraits<UniWebView.PageProgressChangedDelegate>.Init(factory.UniWebView_PageProgressChangedDelegate);
        DelegateTraits<UniWebView.MessageReceivedDelegate>.Init(factory.UniWebView_MessageReceivedDelegate);
        DelegateTraits<UniWebView.ShouldCloseDelegate>.Init(factory.UniWebView_ShouldCloseDelegate);
        DelegateTraits<UniWebView.OrientationChangedDelegate>.Init(factory.UniWebView_OrientationChangedDelegate);
        DelegateTraits<UniWebView.OnWebContentProcessTerminatedDelegate>.Init(factory.UniWebView_OnWebContentProcessTerminatedDelegate);
        DelegateTraits<UniWebView.MultipleWindowOpenedDelegate>.Init(factory.UniWebView_MultipleWindowOpenedDelegate);
        DelegateTraits<UniWebView.MultipleWindowClosedDelegate>.Init(factory.UniWebView_MultipleWindowClosedDelegate);
        DelegateTraits<System.Action<UniWebViewNativeResultPayload>>.Init(factory.System_Action_UniWebViewNativeResultPayload);
        DelegateTraits<System.Action<UnityEngine.Playables.PlayableDirector>>.Init(factory.System_Action_UnityEngine_Playables_PlayableDirector);
        DelegateTraits<System.Func<string, string, string, bool>>.Init(factory.System_Func_string_string_string_bool);
        DelegateTraits<System.Action<float, string>>.Init(factory.System_Action_float_string);
        DelegateTraits<System.Predicate<BehaviourData>>.Init(factory.System_Predicate_BehaviourData);
        DelegateTraits<System.Action<BehaviourData>>.Init(factory.System_Action_BehaviourData);
        DelegateTraits<System.Comparison<BehaviourData>>.Init(factory.System_Comparison_BehaviourData);
        DelegateTraits<System.Predicate<UnityEngine.Sprite>>.Init(factory.System_Predicate_UnityEngine_Sprite);
        DelegateTraits<System.Action<UnityEngine.Sprite>>.Init(factory.System_Action_UnityEngine_Sprite);
        DelegateTraits<System.Comparison<UnityEngine.Sprite>>.Init(factory.System_Comparison_UnityEngine_Sprite);
        DelegateTraits<System.Predicate<UnityEngine.UI.Dropdown.OptionData>>.Init(factory.System_Predicate_UnityEngine_UI_Dropdown_OptionData);
        DelegateTraits<System.Action<UnityEngine.UI.Dropdown.OptionData>>.Init(factory.System_Action_UnityEngine_UI_Dropdown_OptionData);
        DelegateTraits<System.Comparison<UnityEngine.UI.Dropdown.OptionData>>.Init(factory.System_Comparison_UnityEngine_UI_Dropdown_OptionData);
        DelegateTraits<Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate>.Init(factory.Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate);
        DelegateTraits<Spine.Unity.UpdateBonesDelegate>.Init(factory.Spine_Unity_UpdateBonesDelegate);
        DelegateTraits<Spine.Unity.MeshGeneratorDelegate>.Init(factory.Spine_Unity_MeshGeneratorDelegate);

        TypeTraits<System.Action>.Init(factory.Check_System_Action);
        TypeTraits<UnityEngine.Events.UnityAction>.Init(factory.Check_UnityEngine_Events_UnityAction);
        TypeTraits<System.Predicate<int>>.Init(factory.Check_System_Predicate_int);
        TypeTraits<System.Action<int>>.Init(factory.Check_System_Action_int);
        TypeTraits<System.Action<string, int>>.Init(factory.Check_System_Action_string_int);
        TypeTraits<System.Comparison<int>>.Init(factory.Check_System_Comparison_int);
        TypeTraits<System.Func<int, int>>.Init(factory.Check_System_Func_int_int);
        TypeTraits<System.Predicate<string>>.Init(factory.Check_System_Predicate_string);
        TypeTraits<System.Action<string>>.Init(factory.Check_System_Action_string);
        TypeTraits<System.Comparison<string>>.Init(factory.Check_System_Comparison_string);
        TypeTraits<System.Predicate<UnityEngine.GameObject>>.Init(factory.Check_System_Predicate_UnityEngine_GameObject);
        TypeTraits<System.Action<UnityEngine.GameObject>>.Init(factory.Check_System_Action_UnityEngine_GameObject);
        TypeTraits<System.Comparison<UnityEngine.GameObject>>.Init(factory.Check_System_Comparison_UnityEngine_GameObject);
        TypeTraits<System.Predicate<UnityEngine.RectTransform>>.Init(factory.Check_System_Predicate_UnityEngine_RectTransform);
        TypeTraits<System.Action<UnityEngine.RectTransform>>.Init(factory.Check_System_Action_UnityEngine_RectTransform);
        TypeTraits<System.Comparison<UnityEngine.RectTransform>>.Init(factory.Check_System_Comparison_UnityEngine_RectTransform);
        TypeTraits<DG.Tweening.Core.DOGetter<float>>.Init(factory.Check_DG_Tweening_Core_DOGetter_float);
        TypeTraits<DG.Tweening.Core.DOSetter<float>>.Init(factory.Check_DG_Tweening_Core_DOSetter_float);
        TypeTraits<DG.Tweening.Core.DOGetter<double>>.Init(factory.Check_DG_Tweening_Core_DOGetter_double);
        TypeTraits<DG.Tweening.Core.DOSetter<double>>.Init(factory.Check_DG_Tweening_Core_DOSetter_double);
        TypeTraits<DG.Tweening.Core.DOGetter<int>>.Init(factory.Check_DG_Tweening_Core_DOGetter_int);
        TypeTraits<DG.Tweening.Core.DOSetter<int>>.Init(factory.Check_DG_Tweening_Core_DOSetter_int);
        TypeTraits<DG.Tweening.Core.DOGetter<uint>>.Init(factory.Check_DG_Tweening_Core_DOGetter_uint);
        TypeTraits<DG.Tweening.Core.DOSetter<uint>>.Init(factory.Check_DG_Tweening_Core_DOSetter_uint);
        TypeTraits<DG.Tweening.Core.DOGetter<long>>.Init(factory.Check_DG_Tweening_Core_DOGetter_long);
        TypeTraits<DG.Tweening.Core.DOSetter<long>>.Init(factory.Check_DG_Tweening_Core_DOSetter_long);
        TypeTraits<DG.Tweening.Core.DOGetter<ulong>>.Init(factory.Check_DG_Tweening_Core_DOGetter_ulong);
        TypeTraits<DG.Tweening.Core.DOSetter<ulong>>.Init(factory.Check_DG_Tweening_Core_DOSetter_ulong);
        TypeTraits<DG.Tweening.Core.DOGetter<string>>.Init(factory.Check_DG_Tweening_Core_DOGetter_string);
        TypeTraits<DG.Tweening.Core.DOSetter<string>>.Init(factory.Check_DG_Tweening_Core_DOSetter_string);
        TypeTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector2>>.Init(factory.Check_DG_Tweening_Core_DOGetter_UnityEngine_Vector2);
        TypeTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector2>>.Init(factory.Check_DG_Tweening_Core_DOSetter_UnityEngine_Vector2);
        TypeTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector3>>.Init(factory.Check_DG_Tweening_Core_DOGetter_UnityEngine_Vector3);
        TypeTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector3>>.Init(factory.Check_DG_Tweening_Core_DOSetter_UnityEngine_Vector3);
        TypeTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector4>>.Init(factory.Check_DG_Tweening_Core_DOGetter_UnityEngine_Vector4);
        TypeTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector4>>.Init(factory.Check_DG_Tweening_Core_DOSetter_UnityEngine_Vector4);
        TypeTraits<DG.Tweening.Core.DOGetter<UnityEngine.Quaternion>>.Init(factory.Check_DG_Tweening_Core_DOGetter_UnityEngine_Quaternion);
        TypeTraits<DG.Tweening.Core.DOSetter<UnityEngine.Quaternion>>.Init(factory.Check_DG_Tweening_Core_DOSetter_UnityEngine_Quaternion);
        TypeTraits<DG.Tweening.Core.DOGetter<UnityEngine.Color>>.Init(factory.Check_DG_Tweening_Core_DOGetter_UnityEngine_Color);
        TypeTraits<DG.Tweening.Core.DOSetter<UnityEngine.Color>>.Init(factory.Check_DG_Tweening_Core_DOSetter_UnityEngine_Color);
        TypeTraits<DG.Tweening.Core.DOGetter<UnityEngine.Rect>>.Init(factory.Check_DG_Tweening_Core_DOGetter_UnityEngine_Rect);
        TypeTraits<DG.Tweening.Core.DOSetter<UnityEngine.Rect>>.Init(factory.Check_DG_Tweening_Core_DOSetter_UnityEngine_Rect);
        TypeTraits<DG.Tweening.Core.DOGetter<UnityEngine.RectOffset>>.Init(factory.Check_DG_Tweening_Core_DOGetter_UnityEngine_RectOffset);
        TypeTraits<DG.Tweening.Core.DOSetter<UnityEngine.RectOffset>>.Init(factory.Check_DG_Tweening_Core_DOSetter_UnityEngine_RectOffset);
        TypeTraits<DG.Tweening.TweenCallback>.Init(factory.Check_DG_Tweening_TweenCallback);
        TypeTraits<DG.Tweening.TweenCallback<int>>.Init(factory.Check_DG_Tweening_TweenCallback_int);
        TypeTraits<UnityEngine.Camera.CameraCallback>.Init(factory.Check_UnityEngine_Camera_CameraCallback);
        TypeTraits<UnityEngine.RectTransform.ReapplyDrivenProperties>.Init(factory.Check_UnityEngine_RectTransform_ReapplyDrivenProperties);
        TypeTraits<UnityEngine.Application.AdvertisingIdentifierCallback>.Init(factory.Check_UnityEngine_Application_AdvertisingIdentifierCallback);
        TypeTraits<UnityEngine.Application.LowMemoryCallback>.Init(factory.Check_UnityEngine_Application_LowMemoryCallback);
        TypeTraits<UnityEngine.Application.LogCallback>.Init(factory.Check_UnityEngine_Application_LogCallback);
        TypeTraits<System.Action<bool>>.Init(factory.Check_System_Action_bool);
        TypeTraits<System.Func<bool>>.Init(factory.Check_System_Func_bool);
        TypeTraits<UnityEngine.AudioClip.PCMReaderCallback>.Init(factory.Check_UnityEngine_AudioClip_PCMReaderCallback);
        TypeTraits<UnityEngine.AudioClip.PCMSetPositionCallback>.Init(factory.Check_UnityEngine_AudioClip_PCMSetPositionCallback);
        TypeTraits<System.Action<UnityEngine.AsyncOperation>>.Init(factory.Check_System_Action_UnityEngine_AsyncOperation);
        TypeTraits<UnityEngine.Canvas.WillRenderCanvases>.Init(factory.Check_UnityEngine_Canvas_WillRenderCanvases);
        TypeTraits<UnityEngine.Font.FontTextureRebuildCallback>.Init(factory.Check_UnityEngine_Font_FontTextureRebuildCallback);
        TypeTraits<System.Action<UnityEngine.Font>>.Init(factory.Check_System_Action_UnityEngine_Font);
        TypeTraits<UnityEngine.Events.UnityAction<int>>.Init(factory.Check_UnityEngine_Events_UnityAction_int);
        TypeTraits<UnityEngine.Events.UnityAction<int, float>>.Init(factory.Check_UnityEngine_Events_UnityAction_int_float);
        TypeTraits<UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef>>.Init(factory.Check_UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef);
        TypeTraits<UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData>>.Init(factory.Check_UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData);
        TypeTraits<UnityEngine.Events.UnityAction<bool>>.Init(factory.Check_UnityEngine_Events_UnityAction_bool);
        TypeTraits<UnityEngine.Events.UnityAction<Gesture>>.Init(factory.Check_UnityEngine_Events_UnityAction_Gesture);
        TypeTraits<UnityEngine.Events.UnityAction<FingerEvent>>.Init(factory.Check_UnityEngine_Events_UnityAction_FingerEvent);
        TypeTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector>>.Init(factory.Check_UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector);
        TypeTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData>>.Init(factory.Check_UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler);
        TypeTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler>>.Init(factory.Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler);
        TypeTraits<AkCallbackManager.BankCallback>.Init(factory.Check_AkCallbackManager_BankCallback);
        TypeTraits<AkCallbackManager.EventCallback>.Init(factory.Check_AkCallbackManager_EventCallback);
        TypeTraits<System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>>>.Init(factory.Check_System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail);
        TypeTraits<System.Action<Oz.Framework.NetworkModule.SerNotice>>.Init(factory.Check_System_Action_Oz_Framework_NetworkModule_SerNotice);
        TypeTraits<System.Action<Oz.Framework.NetworkModule.SerInfo>>.Init(factory.Check_System_Action_Oz_Framework_NetworkModule_SerInfo);
        TypeTraits<System.Predicate<Phone_SwitchController.LuaCase>>.Init(factory.Check_System_Predicate_Phone_SwitchController_LuaCase);
        TypeTraits<System.Action<Phone_SwitchController.LuaCase>>.Init(factory.Check_System_Action_Phone_SwitchController_LuaCase);
        TypeTraits<System.Comparison<Phone_SwitchController.LuaCase>>.Init(factory.Check_System_Comparison_Phone_SwitchController_LuaCase);
        TypeTraits<System.Action<object>>.Init(factory.Check_System_Action_object);
        TypeTraits<Jigbox.Delegatable.EventDelegate<Jigbox.Components.TextViewOverflow>.Callback>.Init(factory.Check_Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback);
        TypeTraits<Jigbox.Delegatable.EventDelegate<string>.Callback>.Init(factory.Check_Jigbox_Delegatable_EventDelegate_string_Callback);
        TypeTraits<System.Action<Jigbox.Components.TextView>>.Init(factory.Check_System_Action_Jigbox_Components_TextView);
        TypeTraits<System.Predicate<HistoryLine.Data>>.Init(factory.Check_System_Predicate_HistoryLine_Data);
        TypeTraits<System.Action<HistoryLine.Data>>.Init(factory.Check_System_Action_HistoryLine_Data);
        TypeTraits<System.Comparison<HistoryLine.Data>>.Init(factory.Check_System_Comparison_HistoryLine_Data);
        TypeTraits<System.Predicate<UnityEngine.Renderer>>.Init(factory.Check_System_Predicate_UnityEngine_Renderer);
        TypeTraits<Oz.Framework.NetworkModule.Dispatcher.DgtConnect>.Init(factory.Check_Oz_Framework_NetworkModule_Dispatcher_DgtConnect);
        TypeTraits<Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect>.Init(factory.Check_Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect);
        TypeTraits<Oz.Framework.NetworkModule.Dispatcher.DgtServerError>.Init(factory.Check_Oz_Framework_NetworkModule_Dispatcher_DgtServerError);
        TypeTraits<Oz.Framework.NetworkModule.Dispatcher.DgtMessage>.Init(factory.Check_Oz_Framework_NetworkModule_Dispatcher_DgtMessage);
        TypeTraits<Oz.Framework.NetworkModule.Dispatcher.CshapreMessage>.Init(factory.Check_Oz_Framework_NetworkModule_Dispatcher_CshapreMessage);
        TypeTraits<System.Action<int, string, string>>.Init(factory.Check_System_Action_int_string_string);
        TypeTraits<System.Action<UnityEngine.Texture2D>>.Init(factory.Check_System_Action_UnityEngine_Texture2D);
        TypeTraits<UnityEngine.Events.UnityAction<UnityEngine.Vector2>>.Init(factory.Check_UnityEngine_Events_UnityAction_UnityEngine_Vector2);
        TypeTraits<UnityEngine.UI.InputField.OnValidateInput>.Init(factory.Check_UnityEngine_UI_InputField_OnValidateInput);
        TypeTraits<UnityEngine.Events.UnityAction<string>>.Init(factory.Check_UnityEngine_Events_UnityAction_string);
        TypeTraits<UnityEngine.Events.UnityAction<float>>.Init(factory.Check_UnityEngine_Events_UnityAction_float);
        TypeTraits<System.Action<TMPro.TMP_TextInfo>>.Init(factory.Check_System_Action_TMPro_TMP_TextInfo);
        TypeTraits<System.Action<UnityEngine.EventSystems.PointerEventData>>.Init(factory.Check_System_Action_UnityEngine_EventSystems_PointerEventData);
        TypeTraits<System.Action<UnityEngine.GameObject, UnityEngine.GameObject>>.Init(factory.Check_System_Action_UnityEngine_GameObject_UnityEngine_GameObject);
        TypeTraits<UISelector.OnChanged>.Init(factory.Check_UISelector_OnChanged);
        TypeTraits<UISelectorSpecialEdition.OnChanged>.Init(factory.Check_UISelectorSpecialEdition_OnChanged);
        TypeTraits<UISelectorObject.RefreshDelegate>.Init(factory.Check_UISelectorObject_RefreshDelegate);
        TypeTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool>>.Init(factory.Check_UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool);
        TypeTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem>>.Init(factory.Check_UnityEngine_Events_UnityAction_UILoopScrollViewItem);
        TypeTraits<UIScrollTest.OnChanged>.Init(factory.Check_UIScrollTest_OnChanged);
        TypeTraits<UIPointDiscover.OnDiscover>.Init(factory.Check_UIPointDiscover_OnDiscover);
        TypeTraits<System.Action<int, int>>.Init(factory.Check_System_Action_int_int);
        TypeTraits<System.Action<RedDotNode>>.Init(factory.Check_System_Action_RedDotNode);
        TypeTraits<System.Predicate<Oz.Framework.NetworkModule.SerDistrict>>.Init(factory.Check_System_Predicate_Oz_Framework_NetworkModule_SerDistrict);
        TypeTraits<System.Action<Oz.Framework.NetworkModule.SerDistrict>>.Init(factory.Check_System_Action_Oz_Framework_NetworkModule_SerDistrict);
        TypeTraits<System.Comparison<Oz.Framework.NetworkModule.SerDistrict>>.Init(factory.Check_System_Comparison_Oz_Framework_NetworkModule_SerDistrict);
        TypeTraits<System.Predicate<Oz.Framework.NetworkModule.SerList>>.Init(factory.Check_System_Predicate_Oz_Framework_NetworkModule_SerList);
        TypeTraits<System.Action<Oz.Framework.NetworkModule.SerList>>.Init(factory.Check_System_Action_Oz_Framework_NetworkModule_SerList);
        TypeTraits<System.Comparison<Oz.Framework.NetworkModule.SerList>>.Init(factory.Check_System_Comparison_Oz_Framework_NetworkModule_SerList);
        TypeTraits<System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail>>.Init(factory.Check_System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail);
        TypeTraits<System.Action<Oz.Framework.NetworkModule.WebNoticeDetail>>.Init(factory.Check_System_Action_Oz_Framework_NetworkModule_WebNoticeDetail);
        TypeTraits<System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail>>.Init(factory.Check_System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail);
        TypeTraits<UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool>>.Init(factory.Check_UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool);
        TypeTraits<Gesture.EventHandler>.Init(factory.Check_Gesture_EventHandler);
        TypeTraits<System.Action<System.Collections.Generic.Dictionary<string, string>>>.Init(factory.Check_System_Action_System_Collections_Generic_Dictionary_string_string);
        TypeTraits<System.Action<Jackpot.Billing.QueryError>>.Init(factory.Check_System_Action_Jackpot_Billing_QueryError);
        TypeTraits<System.Action<string, string, string, string, System.Action, System.Action<string, int>>>.Init(factory.Check_System_Action_string_string_string_string_System_Action_System_Action_string_int);
        TypeTraits<System.Action<Jackpot.Billing.PurchaseSuccessTypes>>.Init(factory.Check_System_Action_Jackpot_Billing_PurchaseSuccessTypes);
        TypeTraits<System.Action<Jackpot.Billing.PurchaseError>>.Init(factory.Check_System_Action_Jackpot_Billing_PurchaseError);
        TypeTraits<System.Action<Jackpot.Billing.PrePurchaseProduct>>.Init(factory.Check_System_Action_Jackpot_Billing_PrePurchaseProduct);
        TypeTraits<System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer>>.Init(factory.Check_System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer);
        TypeTraits<System.Action<ReferenceObject, ReferenceObject>>.Init(factory.Check_System_Action_ReferenceObject_ReferenceObject);
        TypeTraits<System.Action<PlatfromLinkState>>.Init(factory.Check_System_Action_PlatfromLinkState);
        TypeTraits<System.Action<System.Action>>.Init(factory.Check_System_Action_System_Action);
        TypeTraits<UnityEngine.Video.VideoPlayer.EventHandler>.Init(factory.Check_UnityEngine_Video_VideoPlayer_EventHandler);
        TypeTraits<UnityEngine.Video.VideoPlayer.ErrorEventHandler>.Init(factory.Check_UnityEngine_Video_VideoPlayer_ErrorEventHandler);
        TypeTraits<UnityEngine.Video.VideoPlayer.TimeEventHandler>.Init(factory.Check_UnityEngine_Video_VideoPlayer_TimeEventHandler);
        TypeTraits<UnityEngine.Video.VideoPlayer.FrameReadyEventHandler>.Init(factory.Check_UnityEngine_Video_VideoPlayer_FrameReadyEventHandler);
        TypeTraits<UniWebView.PageStartedDelegate>.Init(factory.Check_UniWebView_PageStartedDelegate);
        TypeTraits<UniWebView.PageFinishedDelegate>.Init(factory.Check_UniWebView_PageFinishedDelegate);
        TypeTraits<UniWebView.PageErrorReceivedDelegate>.Init(factory.Check_UniWebView_PageErrorReceivedDelegate);
        TypeTraits<UniWebView.PageProgressChangedDelegate>.Init(factory.Check_UniWebView_PageProgressChangedDelegate);
        TypeTraits<UniWebView.MessageReceivedDelegate>.Init(factory.Check_UniWebView_MessageReceivedDelegate);
        TypeTraits<UniWebView.ShouldCloseDelegate>.Init(factory.Check_UniWebView_ShouldCloseDelegate);
        TypeTraits<UniWebView.OrientationChangedDelegate>.Init(factory.Check_UniWebView_OrientationChangedDelegate);
        TypeTraits<UniWebView.OnWebContentProcessTerminatedDelegate>.Init(factory.Check_UniWebView_OnWebContentProcessTerminatedDelegate);
        TypeTraits<UniWebView.MultipleWindowOpenedDelegate>.Init(factory.Check_UniWebView_MultipleWindowOpenedDelegate);
        TypeTraits<UniWebView.MultipleWindowClosedDelegate>.Init(factory.Check_UniWebView_MultipleWindowClosedDelegate);
        TypeTraits<System.Action<UniWebViewNativeResultPayload>>.Init(factory.Check_System_Action_UniWebViewNativeResultPayload);
        TypeTraits<System.Action<UnityEngine.Playables.PlayableDirector>>.Init(factory.Check_System_Action_UnityEngine_Playables_PlayableDirector);
        TypeTraits<System.Func<string, string, string, bool>>.Init(factory.Check_System_Func_string_string_string_bool);
        TypeTraits<System.Action<float, string>>.Init(factory.Check_System_Action_float_string);
        TypeTraits<System.Predicate<BehaviourData>>.Init(factory.Check_System_Predicate_BehaviourData);
        TypeTraits<System.Action<BehaviourData>>.Init(factory.Check_System_Action_BehaviourData);
        TypeTraits<System.Comparison<BehaviourData>>.Init(factory.Check_System_Comparison_BehaviourData);
        TypeTraits<System.Predicate<UnityEngine.Sprite>>.Init(factory.Check_System_Predicate_UnityEngine_Sprite);
        TypeTraits<System.Action<UnityEngine.Sprite>>.Init(factory.Check_System_Action_UnityEngine_Sprite);
        TypeTraits<System.Comparison<UnityEngine.Sprite>>.Init(factory.Check_System_Comparison_UnityEngine_Sprite);
        TypeTraits<System.Predicate<UnityEngine.UI.Dropdown.OptionData>>.Init(factory.Check_System_Predicate_UnityEngine_UI_Dropdown_OptionData);
        TypeTraits<System.Action<UnityEngine.UI.Dropdown.OptionData>>.Init(factory.Check_System_Action_UnityEngine_UI_Dropdown_OptionData);
        TypeTraits<System.Comparison<UnityEngine.UI.Dropdown.OptionData>>.Init(factory.Check_System_Comparison_UnityEngine_UI_Dropdown_OptionData);
        TypeTraits<Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate>.Init(factory.Check_Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate);
        TypeTraits<Spine.Unity.UpdateBonesDelegate>.Init(factory.Check_Spine_Unity_UpdateBonesDelegate);
        TypeTraits<Spine.Unity.MeshGeneratorDelegate>.Init(factory.Check_Spine_Unity_MeshGeneratorDelegate);

        StackTraits<System.Action>.Push = factory.Push_System_Action;
        StackTraits<UnityEngine.Events.UnityAction>.Push = factory.Push_UnityEngine_Events_UnityAction;
        StackTraits<System.Predicate<int>>.Push = factory.Push_System_Predicate_int;
        StackTraits<System.Action<int>>.Push = factory.Push_System_Action_int;
        StackTraits<System.Action<string, int>>.Push = factory.Push_System_Action_string_int;
        StackTraits<System.Comparison<int>>.Push = factory.Push_System_Comparison_int;
        StackTraits<System.Func<int, int>>.Push = factory.Push_System_Func_int_int;
        StackTraits<System.Predicate<string>>.Push = factory.Push_System_Predicate_string;
        StackTraits<System.Action<string>>.Push = factory.Push_System_Action_string;
        StackTraits<System.Comparison<string>>.Push = factory.Push_System_Comparison_string;
        StackTraits<System.Predicate<UnityEngine.GameObject>>.Push = factory.Push_System_Predicate_UnityEngine_GameObject;
        StackTraits<System.Action<UnityEngine.GameObject>>.Push = factory.Push_System_Action_UnityEngine_GameObject;
        StackTraits<System.Comparison<UnityEngine.GameObject>>.Push = factory.Push_System_Comparison_UnityEngine_GameObject;
        StackTraits<System.Predicate<UnityEngine.RectTransform>>.Push = factory.Push_System_Predicate_UnityEngine_RectTransform;
        StackTraits<System.Action<UnityEngine.RectTransform>>.Push = factory.Push_System_Action_UnityEngine_RectTransform;
        StackTraits<System.Comparison<UnityEngine.RectTransform>>.Push = factory.Push_System_Comparison_UnityEngine_RectTransform;
        StackTraits<DG.Tweening.Core.DOGetter<float>>.Push = factory.Push_DG_Tweening_Core_DOGetter_float;
        StackTraits<DG.Tweening.Core.DOSetter<float>>.Push = factory.Push_DG_Tweening_Core_DOSetter_float;
        StackTraits<DG.Tweening.Core.DOGetter<double>>.Push = factory.Push_DG_Tweening_Core_DOGetter_double;
        StackTraits<DG.Tweening.Core.DOSetter<double>>.Push = factory.Push_DG_Tweening_Core_DOSetter_double;
        StackTraits<DG.Tweening.Core.DOGetter<int>>.Push = factory.Push_DG_Tweening_Core_DOGetter_int;
        StackTraits<DG.Tweening.Core.DOSetter<int>>.Push = factory.Push_DG_Tweening_Core_DOSetter_int;
        StackTraits<DG.Tweening.Core.DOGetter<uint>>.Push = factory.Push_DG_Tweening_Core_DOGetter_uint;
        StackTraits<DG.Tweening.Core.DOSetter<uint>>.Push = factory.Push_DG_Tweening_Core_DOSetter_uint;
        StackTraits<DG.Tweening.Core.DOGetter<long>>.Push = factory.Push_DG_Tweening_Core_DOGetter_long;
        StackTraits<DG.Tweening.Core.DOSetter<long>>.Push = factory.Push_DG_Tweening_Core_DOSetter_long;
        StackTraits<DG.Tweening.Core.DOGetter<ulong>>.Push = factory.Push_DG_Tweening_Core_DOGetter_ulong;
        StackTraits<DG.Tweening.Core.DOSetter<ulong>>.Push = factory.Push_DG_Tweening_Core_DOSetter_ulong;
        StackTraits<DG.Tweening.Core.DOGetter<string>>.Push = factory.Push_DG_Tweening_Core_DOGetter_string;
        StackTraits<DG.Tweening.Core.DOSetter<string>>.Push = factory.Push_DG_Tweening_Core_DOSetter_string;
        StackTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector2>>.Push = factory.Push_DG_Tweening_Core_DOGetter_UnityEngine_Vector2;
        StackTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector2>>.Push = factory.Push_DG_Tweening_Core_DOSetter_UnityEngine_Vector2;
        StackTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector3>>.Push = factory.Push_DG_Tweening_Core_DOGetter_UnityEngine_Vector3;
        StackTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector3>>.Push = factory.Push_DG_Tweening_Core_DOSetter_UnityEngine_Vector3;
        StackTraits<DG.Tweening.Core.DOGetter<UnityEngine.Vector4>>.Push = factory.Push_DG_Tweening_Core_DOGetter_UnityEngine_Vector4;
        StackTraits<DG.Tweening.Core.DOSetter<UnityEngine.Vector4>>.Push = factory.Push_DG_Tweening_Core_DOSetter_UnityEngine_Vector4;
        StackTraits<DG.Tweening.Core.DOGetter<UnityEngine.Quaternion>>.Push = factory.Push_DG_Tweening_Core_DOGetter_UnityEngine_Quaternion;
        StackTraits<DG.Tweening.Core.DOSetter<UnityEngine.Quaternion>>.Push = factory.Push_DG_Tweening_Core_DOSetter_UnityEngine_Quaternion;
        StackTraits<DG.Tweening.Core.DOGetter<UnityEngine.Color>>.Push = factory.Push_DG_Tweening_Core_DOGetter_UnityEngine_Color;
        StackTraits<DG.Tweening.Core.DOSetter<UnityEngine.Color>>.Push = factory.Push_DG_Tweening_Core_DOSetter_UnityEngine_Color;
        StackTraits<DG.Tweening.Core.DOGetter<UnityEngine.Rect>>.Push = factory.Push_DG_Tweening_Core_DOGetter_UnityEngine_Rect;
        StackTraits<DG.Tweening.Core.DOSetter<UnityEngine.Rect>>.Push = factory.Push_DG_Tweening_Core_DOSetter_UnityEngine_Rect;
        StackTraits<DG.Tweening.Core.DOGetter<UnityEngine.RectOffset>>.Push = factory.Push_DG_Tweening_Core_DOGetter_UnityEngine_RectOffset;
        StackTraits<DG.Tweening.Core.DOSetter<UnityEngine.RectOffset>>.Push = factory.Push_DG_Tweening_Core_DOSetter_UnityEngine_RectOffset;
        StackTraits<DG.Tweening.TweenCallback>.Push = factory.Push_DG_Tweening_TweenCallback;
        StackTraits<DG.Tweening.TweenCallback<int>>.Push = factory.Push_DG_Tweening_TweenCallback_int;
        StackTraits<UnityEngine.Camera.CameraCallback>.Push = factory.Push_UnityEngine_Camera_CameraCallback;
        StackTraits<UnityEngine.RectTransform.ReapplyDrivenProperties>.Push = factory.Push_UnityEngine_RectTransform_ReapplyDrivenProperties;
        StackTraits<UnityEngine.Application.AdvertisingIdentifierCallback>.Push = factory.Push_UnityEngine_Application_AdvertisingIdentifierCallback;
        StackTraits<UnityEngine.Application.LowMemoryCallback>.Push = factory.Push_UnityEngine_Application_LowMemoryCallback;
        StackTraits<UnityEngine.Application.LogCallback>.Push = factory.Push_UnityEngine_Application_LogCallback;
        StackTraits<System.Action<bool>>.Push = factory.Push_System_Action_bool;
        StackTraits<System.Func<bool>>.Push = factory.Push_System_Func_bool;
        StackTraits<UnityEngine.AudioClip.PCMReaderCallback>.Push = factory.Push_UnityEngine_AudioClip_PCMReaderCallback;
        StackTraits<UnityEngine.AudioClip.PCMSetPositionCallback>.Push = factory.Push_UnityEngine_AudioClip_PCMSetPositionCallback;
        StackTraits<System.Action<UnityEngine.AsyncOperation>>.Push = factory.Push_System_Action_UnityEngine_AsyncOperation;
        StackTraits<UnityEngine.Canvas.WillRenderCanvases>.Push = factory.Push_UnityEngine_Canvas_WillRenderCanvases;
        StackTraits<UnityEngine.Font.FontTextureRebuildCallback>.Push = factory.Push_UnityEngine_Font_FontTextureRebuildCallback;
        StackTraits<System.Action<UnityEngine.Font>>.Push = factory.Push_System_Action_UnityEngine_Font;
        StackTraits<UnityEngine.Events.UnityAction<int>>.Push = factory.Push_UnityEngine_Events_UnityAction_int;
        StackTraits<UnityEngine.Events.UnityAction<int, float>>.Push = factory.Push_UnityEngine_Events_UnityAction_int_float;
        StackTraits<UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef>>.Push = factory.Push_UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef;
        StackTraits<UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData>>.Push = factory.Push_UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData;
        StackTraits<UnityEngine.Events.UnityAction<bool>>.Push = factory.Push_UnityEngine_Events_UnityAction_bool;
        StackTraits<UnityEngine.Events.UnityAction<Gesture>>.Push = factory.Push_UnityEngine_Events_UnityAction_Gesture;
        StackTraits<UnityEngine.Events.UnityAction<FingerEvent>>.Push = factory.Push_UnityEngine_Events_UnityAction_FingerEvent;
        StackTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector>>.Push = factory.Push_UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector;
        StackTraits<UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData>>.Push = factory.Push_UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler;
        StackTraits<UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler>>.Push = factory.Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler;
        StackTraits<AkCallbackManager.BankCallback>.Push = factory.Push_AkCallbackManager_BankCallback;
        StackTraits<AkCallbackManager.EventCallback>.Push = factory.Push_AkCallbackManager_EventCallback;
        StackTraits<System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>>>.Push = factory.Push_System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail;
        StackTraits<System.Action<Oz.Framework.NetworkModule.SerNotice>>.Push = factory.Push_System_Action_Oz_Framework_NetworkModule_SerNotice;
        StackTraits<System.Action<Oz.Framework.NetworkModule.SerInfo>>.Push = factory.Push_System_Action_Oz_Framework_NetworkModule_SerInfo;
        StackTraits<System.Predicate<Phone_SwitchController.LuaCase>>.Push = factory.Push_System_Predicate_Phone_SwitchController_LuaCase;
        StackTraits<System.Action<Phone_SwitchController.LuaCase>>.Push = factory.Push_System_Action_Phone_SwitchController_LuaCase;
        StackTraits<System.Comparison<Phone_SwitchController.LuaCase>>.Push = factory.Push_System_Comparison_Phone_SwitchController_LuaCase;
        StackTraits<System.Action<object>>.Push = factory.Push_System_Action_object;
        StackTraits<Jigbox.Delegatable.EventDelegate<Jigbox.Components.TextViewOverflow>.Callback>.Push = factory.Push_Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback;
        StackTraits<Jigbox.Delegatable.EventDelegate<string>.Callback>.Push = factory.Push_Jigbox_Delegatable_EventDelegate_string_Callback;
        StackTraits<System.Action<Jigbox.Components.TextView>>.Push = factory.Push_System_Action_Jigbox_Components_TextView;
        StackTraits<System.Predicate<HistoryLine.Data>>.Push = factory.Push_System_Predicate_HistoryLine_Data;
        StackTraits<System.Action<HistoryLine.Data>>.Push = factory.Push_System_Action_HistoryLine_Data;
        StackTraits<System.Comparison<HistoryLine.Data>>.Push = factory.Push_System_Comparison_HistoryLine_Data;
        StackTraits<System.Predicate<UnityEngine.Renderer>>.Push = factory.Push_System_Predicate_UnityEngine_Renderer;
        StackTraits<Oz.Framework.NetworkModule.Dispatcher.DgtConnect>.Push = factory.Push_Oz_Framework_NetworkModule_Dispatcher_DgtConnect;
        StackTraits<Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect>.Push = factory.Push_Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect;
        StackTraits<Oz.Framework.NetworkModule.Dispatcher.DgtServerError>.Push = factory.Push_Oz_Framework_NetworkModule_Dispatcher_DgtServerError;
        StackTraits<Oz.Framework.NetworkModule.Dispatcher.DgtMessage>.Push = factory.Push_Oz_Framework_NetworkModule_Dispatcher_DgtMessage;
        StackTraits<Oz.Framework.NetworkModule.Dispatcher.CshapreMessage>.Push = factory.Push_Oz_Framework_NetworkModule_Dispatcher_CshapreMessage;
        StackTraits<System.Action<int, string, string>>.Push = factory.Push_System_Action_int_string_string;
        StackTraits<System.Action<UnityEngine.Texture2D>>.Push = factory.Push_System_Action_UnityEngine_Texture2D;
        StackTraits<UnityEngine.Events.UnityAction<UnityEngine.Vector2>>.Push = factory.Push_UnityEngine_Events_UnityAction_UnityEngine_Vector2;
        StackTraits<UnityEngine.UI.InputField.OnValidateInput>.Push = factory.Push_UnityEngine_UI_InputField_OnValidateInput;
        StackTraits<UnityEngine.Events.UnityAction<string>>.Push = factory.Push_UnityEngine_Events_UnityAction_string;
        StackTraits<UnityEngine.Events.UnityAction<float>>.Push = factory.Push_UnityEngine_Events_UnityAction_float;
        StackTraits<System.Action<TMPro.TMP_TextInfo>>.Push = factory.Push_System_Action_TMPro_TMP_TextInfo;
        StackTraits<System.Action<UnityEngine.EventSystems.PointerEventData>>.Push = factory.Push_System_Action_UnityEngine_EventSystems_PointerEventData;
        StackTraits<System.Action<UnityEngine.GameObject, UnityEngine.GameObject>>.Push = factory.Push_System_Action_UnityEngine_GameObject_UnityEngine_GameObject;
        StackTraits<UISelector.OnChanged>.Push = factory.Push_UISelector_OnChanged;
        StackTraits<UISelectorSpecialEdition.OnChanged>.Push = factory.Push_UISelectorSpecialEdition_OnChanged;
        StackTraits<UISelectorObject.RefreshDelegate>.Push = factory.Push_UISelectorObject_RefreshDelegate;
        StackTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool>>.Push = factory.Push_UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool;
        StackTraits<UnityEngine.Events.UnityAction<UILoopScrollViewItem>>.Push = factory.Push_UnityEngine_Events_UnityAction_UILoopScrollViewItem;
        StackTraits<UIScrollTest.OnChanged>.Push = factory.Push_UIScrollTest_OnChanged;
        StackTraits<UIPointDiscover.OnDiscover>.Push = factory.Push_UIPointDiscover_OnDiscover;
        StackTraits<System.Action<int, int>>.Push = factory.Push_System_Action_int_int;
        StackTraits<System.Action<RedDotNode>>.Push = factory.Push_System_Action_RedDotNode;
        StackTraits<System.Predicate<Oz.Framework.NetworkModule.SerDistrict>>.Push = factory.Push_System_Predicate_Oz_Framework_NetworkModule_SerDistrict;
        StackTraits<System.Action<Oz.Framework.NetworkModule.SerDistrict>>.Push = factory.Push_System_Action_Oz_Framework_NetworkModule_SerDistrict;
        StackTraits<System.Comparison<Oz.Framework.NetworkModule.SerDistrict>>.Push = factory.Push_System_Comparison_Oz_Framework_NetworkModule_SerDistrict;
        StackTraits<System.Predicate<Oz.Framework.NetworkModule.SerList>>.Push = factory.Push_System_Predicate_Oz_Framework_NetworkModule_SerList;
        StackTraits<System.Action<Oz.Framework.NetworkModule.SerList>>.Push = factory.Push_System_Action_Oz_Framework_NetworkModule_SerList;
        StackTraits<System.Comparison<Oz.Framework.NetworkModule.SerList>>.Push = factory.Push_System_Comparison_Oz_Framework_NetworkModule_SerList;
        StackTraits<System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail>>.Push = factory.Push_System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail;
        StackTraits<System.Action<Oz.Framework.NetworkModule.WebNoticeDetail>>.Push = factory.Push_System_Action_Oz_Framework_NetworkModule_WebNoticeDetail;
        StackTraits<System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail>>.Push = factory.Push_System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail;
        StackTraits<UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool>>.Push = factory.Push_UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool;
        StackTraits<Gesture.EventHandler>.Push = factory.Push_Gesture_EventHandler;
        StackTraits<System.Action<System.Collections.Generic.Dictionary<string, string>>>.Push = factory.Push_System_Action_System_Collections_Generic_Dictionary_string_string;
        StackTraits<System.Action<Jackpot.Billing.QueryError>>.Push = factory.Push_System_Action_Jackpot_Billing_QueryError;
        StackTraits<System.Action<string, string, string, string, System.Action, System.Action<string, int>>>.Push = factory.Push_System_Action_string_string_string_string_System_Action_System_Action_string_int;
        StackTraits<System.Action<Jackpot.Billing.PurchaseSuccessTypes>>.Push = factory.Push_System_Action_Jackpot_Billing_PurchaseSuccessTypes;
        StackTraits<System.Action<Jackpot.Billing.PurchaseError>>.Push = factory.Push_System_Action_Jackpot_Billing_PurchaseError;
        StackTraits<System.Action<Jackpot.Billing.PrePurchaseProduct>>.Push = factory.Push_System_Action_Jackpot_Billing_PrePurchaseProduct;
        StackTraits<System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer>>.Push = factory.Push_System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer;
        StackTraits<System.Action<ReferenceObject, ReferenceObject>>.Push = factory.Push_System_Action_ReferenceObject_ReferenceObject;
        StackTraits<System.Action<PlatfromLinkState>>.Push = factory.Push_System_Action_PlatfromLinkState;
        StackTraits<System.Action<System.Action>>.Push = factory.Push_System_Action_System_Action;
        StackTraits<UnityEngine.Video.VideoPlayer.EventHandler>.Push = factory.Push_UnityEngine_Video_VideoPlayer_EventHandler;
        StackTraits<UnityEngine.Video.VideoPlayer.ErrorEventHandler>.Push = factory.Push_UnityEngine_Video_VideoPlayer_ErrorEventHandler;
        StackTraits<UnityEngine.Video.VideoPlayer.TimeEventHandler>.Push = factory.Push_UnityEngine_Video_VideoPlayer_TimeEventHandler;
        StackTraits<UnityEngine.Video.VideoPlayer.FrameReadyEventHandler>.Push = factory.Push_UnityEngine_Video_VideoPlayer_FrameReadyEventHandler;
        StackTraits<UniWebView.PageStartedDelegate>.Push = factory.Push_UniWebView_PageStartedDelegate;
        StackTraits<UniWebView.PageFinishedDelegate>.Push = factory.Push_UniWebView_PageFinishedDelegate;
        StackTraits<UniWebView.PageErrorReceivedDelegate>.Push = factory.Push_UniWebView_PageErrorReceivedDelegate;
        StackTraits<UniWebView.PageProgressChangedDelegate>.Push = factory.Push_UniWebView_PageProgressChangedDelegate;
        StackTraits<UniWebView.MessageReceivedDelegate>.Push = factory.Push_UniWebView_MessageReceivedDelegate;
        StackTraits<UniWebView.ShouldCloseDelegate>.Push = factory.Push_UniWebView_ShouldCloseDelegate;
        StackTraits<UniWebView.OrientationChangedDelegate>.Push = factory.Push_UniWebView_OrientationChangedDelegate;
        StackTraits<UniWebView.OnWebContentProcessTerminatedDelegate>.Push = factory.Push_UniWebView_OnWebContentProcessTerminatedDelegate;
        StackTraits<UniWebView.MultipleWindowOpenedDelegate>.Push = factory.Push_UniWebView_MultipleWindowOpenedDelegate;
        StackTraits<UniWebView.MultipleWindowClosedDelegate>.Push = factory.Push_UniWebView_MultipleWindowClosedDelegate;
        StackTraits<System.Action<UniWebViewNativeResultPayload>>.Push = factory.Push_System_Action_UniWebViewNativeResultPayload;
        StackTraits<System.Action<UnityEngine.Playables.PlayableDirector>>.Push = factory.Push_System_Action_UnityEngine_Playables_PlayableDirector;
        StackTraits<System.Func<string, string, string, bool>>.Push = factory.Push_System_Func_string_string_string_bool;
        StackTraits<System.Action<float, string>>.Push = factory.Push_System_Action_float_string;
        StackTraits<System.Predicate<BehaviourData>>.Push = factory.Push_System_Predicate_BehaviourData;
        StackTraits<System.Action<BehaviourData>>.Push = factory.Push_System_Action_BehaviourData;
        StackTraits<System.Comparison<BehaviourData>>.Push = factory.Push_System_Comparison_BehaviourData;
        StackTraits<System.Predicate<UnityEngine.Sprite>>.Push = factory.Push_System_Predicate_UnityEngine_Sprite;
        StackTraits<System.Action<UnityEngine.Sprite>>.Push = factory.Push_System_Action_UnityEngine_Sprite;
        StackTraits<System.Comparison<UnityEngine.Sprite>>.Push = factory.Push_System_Comparison_UnityEngine_Sprite;
        StackTraits<System.Predicate<UnityEngine.UI.Dropdown.OptionData>>.Push = factory.Push_System_Predicate_UnityEngine_UI_Dropdown_OptionData;
        StackTraits<System.Action<UnityEngine.UI.Dropdown.OptionData>>.Push = factory.Push_System_Action_UnityEngine_UI_Dropdown_OptionData;
        StackTraits<System.Comparison<UnityEngine.UI.Dropdown.OptionData>>.Push = factory.Push_System_Comparison_UnityEngine_UI_Dropdown_OptionData;
        StackTraits<Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate>.Push = factory.Push_Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate;
        StackTraits<Spine.Unity.UpdateBonesDelegate>.Push = factory.Push_Spine_Unity_UpdateBonesDelegate;
        StackTraits<Spine.Unity.MeshGeneratorDelegate>.Push = factory.Push_Spine_Unity_MeshGeneratorDelegate;
    }

    // RVA: 0x12E60C8
    public static Delegate CreateDelegate(Type t, LuaFunction func = null)
    {
        DelegateCreate create = null;

        if (!dict.TryGetValue(t, out create))
        {
            string name = LuaMisc.GetTypeName(t);
            throw new LuaException(string.Format("Delegate {0} not register", name), null, 1);
        }

        if (func != null)
        {
            LuaState state = func.GetLuaState();
            LuaDelegate ld = state.GetLuaDelegate(func);
            if (ld != null)
            {
                return Delegate.CreateDelegate(t, ld, ld.method);
            }

            Delegate d = create(func, null, false);
            LuaDelegate target = d.Target as LuaDelegate;
            state.AddLuaDelegate(target, func);
            return d;
        }

        return create(null, null, false);
    }

    // RVA: 0x12E62DC
    public static Delegate CreateDelegate(Type t, LuaFunction func, LuaTable self)
    {
        DelegateCreate create = null;

        if (!dict.TryGetValue(t, out create))
        {
            string name = LuaMisc.GetTypeName(t);
            throw new LuaException(string.Format("Delegate {0} not register", name), null, 1);
        }

        if (func != null)
        {
            LuaState state = func.GetLuaState();
            LuaDelegate ld = state.GetLuaDelegate(func, self);
            if (ld != null)
            {
                return Delegate.CreateDelegate(t, ld, ld.method);
            }

            Delegate d = create(func, self, true);
            LuaDelegate target = d.Target as LuaDelegate;
            state.AddLuaDelegate(target, func, self);
            return d;
        }

        return create(null, null, true);
    }

    // RVA: 0x12E64FC
    public static Delegate RemoveDelegate(Delegate obj, LuaFunction func)
    {
        LuaState state = func.GetLuaState();
        Delegate[] ds = obj.GetInvocationList();

        for (int i = 0; i < ds.Length; i++)
        {
            LuaDelegate ld = ds[i].Target as LuaDelegate;

            if (ld != null && ld.func == func)
            {
                obj = Delegate.Remove(obj, ds[i]);
                state.DelayDispose(ld.func);
                break;
            }
        }

        return obj;
    }

    // RVA: 0x12E666C
    public static Delegate RemoveDelegate(Delegate obj, Delegate dg)
    {
        LuaDelegate remove = dg.Target as LuaDelegate;

        if (remove == null)
        {
            return Delegate.Remove(obj, dg);
        }

        Delegate[] ds = obj.GetInvocationList();

        for (int i = 0; i < ds.Length; i++)
        {
            LuaDelegate ld = ds[i].Target as LuaDelegate;

            if (ld != null && ld == remove)
            {
                obj = Delegate.Remove(obj, ds[i]);
                remove.func.GetLuaState().DelayDispose(ld.func);
                remove.func.GetLuaState().DelayDispose(ld.self);
                break;
            }
        }

        return obj;
    }

    // RVA: 0x12E686C (null callback: 0x23EEE3C)
    public System.Action System_Action(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => { };
        }

        if (flag)
        {
            System_Action_Event e = new System_Action_Event(func, self);
            System.Action d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Event e = new System_Action_Event(func);
            System.Action d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E69F4
    private bool Check_System_Action(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action), L, pos);
    }

    // RVA: 0x12E6AB0
    private void Push_System_Action(IntPtr L, System.Action o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E6B28 (null callback: 0x23EEE40)
    public UnityEngine.Events.UnityAction UnityEngine_Events_UnityAction(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_Event e = new UnityEngine_Events_UnityAction_Event(func, self);
            UnityEngine.Events.UnityAction d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_Event e = new UnityEngine_Events_UnityAction_Event(func);
            UnityEngine.Events.UnityAction d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E6CB0
    private bool Check_UnityEngine_Events_UnityAction(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction), L, pos);
    }

    // RVA: 0x12E6D6C
    private void Push_UnityEngine_Events_UnityAction(IntPtr L, UnityEngine.Events.UnityAction o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E6DE4 (null callback: 0x23EEE44)
    public System.Predicate<int> System_Predicate_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_int_Event e = new System_Predicate_int_Event(func, self);
            System.Predicate<int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_int_Event e = new System_Predicate_int_Event(func);
            System.Predicate<int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E6F7C
    private bool Check_System_Predicate_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<int>), L, pos);
    }

    // RVA: 0x12E7038
    private void Push_System_Predicate_int(IntPtr L, System.Predicate<int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E70B0 (null callback: 0x23EEE4C)
    public System.Action<int> System_Action_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_int_Event e = new System_Action_int_Event(func, self);
            System.Action<int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_int_Event e = new System_Action_int_Event(func);
            System.Action<int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E7248
    private bool Check_System_Action_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<int>), L, pos);
    }

    // RVA: 0x12E7304
    private void Push_System_Action_int(IntPtr L, System.Action<int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E737C (null callback: 0x23EEE50)
    public System.Action<string, int> System_Action_string_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            System_Action_string_int_Event e = new System_Action_string_int_Event(func, self);
            System.Action<string, int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_string_int_Event e = new System_Action_string_int_Event(func);
            System.Action<string, int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E7514
    private bool Check_System_Action_string_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<string, int>), L, pos);
    }

    // RVA: 0x12E75D0
    private void Push_System_Action_string_int(IntPtr L, System.Action<string, int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E7648 (null callback: 0x23EEE54)
    public System.Comparison<int> System_Comparison_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_int_Event e = new System_Comparison_int_Event(func, self);
            System.Comparison<int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_int_Event e = new System_Comparison_int_Event(func);
            System.Comparison<int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E77E0
    private bool Check_System_Comparison_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<int>), L, pos);
    }

    // RVA: 0x12E789C
    private void Push_System_Comparison_int(IntPtr L, System.Comparison<int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E7914 (null callback: 0x23EEE5C)
    public System.Func<int, int> System_Func_int_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Func_int_int_Event e = new System_Func_int_int_Event(func, self);
            System.Func<int, int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Func_int_int_Event e = new System_Func_int_int_Event(func);
            System.Func<int, int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E7AAC
    private bool Check_System_Func_int_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Func<int, int>), L, pos);
    }

    // RVA: 0x12E7B68
    private void Push_System_Func_int_int(IntPtr L, System.Func<int, int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E7BE0 (null callback: 0x23EEE64)
    public System.Predicate<string> System_Predicate_string(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_string_Event e = new System_Predicate_string_Event(func, self);
            System.Predicate<string> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_string_Event e = new System_Predicate_string_Event(func);
            System.Predicate<string> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E7D78
    private bool Check_System_Predicate_string(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<string>), L, pos);
    }

    // RVA: 0x12E7E34
    private void Push_System_Predicate_string(IntPtr L, System.Predicate<string> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E7EAC (null callback: 0x23EEE6C)
    public System.Action<string> System_Action_string(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_string_Event e = new System_Action_string_Event(func, self);
            System.Action<string> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_string_Event e = new System_Action_string_Event(func);
            System.Action<string> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E8044
    private bool Check_System_Action_string(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<string>), L, pos);
    }

    // RVA: 0x12E8100
    private void Push_System_Action_string(IntPtr L, System.Action<string> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E8178 (null callback: 0x23EEE70)
    public System.Comparison<string> System_Comparison_string(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_string_Event e = new System_Comparison_string_Event(func, self);
            System.Comparison<string> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_string_Event e = new System_Comparison_string_Event(func);
            System.Comparison<string> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E8310
    private bool Check_System_Comparison_string(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<string>), L, pos);
    }

    // RVA: 0x12E83CC
    private void Push_System_Comparison_string(IntPtr L, System.Comparison<string> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E8444 (null callback: 0x23EEE78)
    public System.Predicate<UnityEngine.GameObject> System_Predicate_UnityEngine_GameObject(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_UnityEngine_GameObject_Event e = new System_Predicate_UnityEngine_GameObject_Event(func, self);
            System.Predicate<UnityEngine.GameObject> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_UnityEngine_GameObject_Event e = new System_Predicate_UnityEngine_GameObject_Event(func);
            System.Predicate<UnityEngine.GameObject> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E85DC
    private bool Check_System_Predicate_UnityEngine_GameObject(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<UnityEngine.GameObject>), L, pos);
    }

    // RVA: 0x12E8698
    private void Push_System_Predicate_UnityEngine_GameObject(IntPtr L, System.Predicate<UnityEngine.GameObject> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E8710 (null callback: 0x23EEE80)
    public System.Action<UnityEngine.GameObject> System_Action_UnityEngine_GameObject(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_GameObject_Event e = new System_Action_UnityEngine_GameObject_Event(func, self);
            System.Action<UnityEngine.GameObject> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_GameObject_Event e = new System_Action_UnityEngine_GameObject_Event(func);
            System.Action<UnityEngine.GameObject> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E88A8
    private bool Check_System_Action_UnityEngine_GameObject(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.GameObject>), L, pos);
    }

    // RVA: 0x12E8964
    private void Push_System_Action_UnityEngine_GameObject(IntPtr L, System.Action<UnityEngine.GameObject> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E89DC (null callback: 0x23EEE84)
    public System.Comparison<UnityEngine.GameObject> System_Comparison_UnityEngine_GameObject(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_UnityEngine_GameObject_Event e = new System_Comparison_UnityEngine_GameObject_Event(func, self);
            System.Comparison<UnityEngine.GameObject> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_UnityEngine_GameObject_Event e = new System_Comparison_UnityEngine_GameObject_Event(func);
            System.Comparison<UnityEngine.GameObject> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E8B74
    private bool Check_System_Comparison_UnityEngine_GameObject(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<UnityEngine.GameObject>), L, pos);
    }

    // RVA: 0x12E8C30
    private void Push_System_Comparison_UnityEngine_GameObject(IntPtr L, System.Comparison<UnityEngine.GameObject> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E8CA8 (null callback: 0x23EEE8C)
    public System.Predicate<UnityEngine.RectTransform> System_Predicate_UnityEngine_RectTransform(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_UnityEngine_RectTransform_Event e = new System_Predicate_UnityEngine_RectTransform_Event(func, self);
            System.Predicate<UnityEngine.RectTransform> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_UnityEngine_RectTransform_Event e = new System_Predicate_UnityEngine_RectTransform_Event(func);
            System.Predicate<UnityEngine.RectTransform> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E8E40
    private bool Check_System_Predicate_UnityEngine_RectTransform(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<UnityEngine.RectTransform>), L, pos);
    }

    // RVA: 0x12E8EFC
    private void Push_System_Predicate_UnityEngine_RectTransform(IntPtr L, System.Predicate<UnityEngine.RectTransform> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E8F74 (null callback: 0x23EEE94)
    public System.Action<UnityEngine.RectTransform> System_Action_UnityEngine_RectTransform(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_RectTransform_Event e = new System_Action_UnityEngine_RectTransform_Event(func, self);
            System.Action<UnityEngine.RectTransform> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_RectTransform_Event e = new System_Action_UnityEngine_RectTransform_Event(func);
            System.Action<UnityEngine.RectTransform> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E910C
    private bool Check_System_Action_UnityEngine_RectTransform(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.RectTransform>), L, pos);
    }

    // RVA: 0x12E91C8
    private void Push_System_Action_UnityEngine_RectTransform(IntPtr L, System.Action<UnityEngine.RectTransform> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E9240 (null callback: 0x23EEE98)
    public System.Comparison<UnityEngine.RectTransform> System_Comparison_UnityEngine_RectTransform(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_UnityEngine_RectTransform_Event e = new System_Comparison_UnityEngine_RectTransform_Event(func, self);
            System.Comparison<UnityEngine.RectTransform> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_UnityEngine_RectTransform_Event e = new System_Comparison_UnityEngine_RectTransform_Event(func);
            System.Comparison<UnityEngine.RectTransform> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E93D8
    private bool Check_System_Comparison_UnityEngine_RectTransform(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<UnityEngine.RectTransform>), L, pos);
    }

    // RVA: 0x12E9494
    private void Push_System_Comparison_UnityEngine_RectTransform(IntPtr L, System.Comparison<UnityEngine.RectTransform> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E950C (null callback: 0x23EEEA0)
    public DG.Tweening.Core.DOGetter<float> DG_Tweening_Core_DOGetter_float(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_float_Event e = new DG_Tweening_Core_DOGetter_float_Event(func, self);
            DG.Tweening.Core.DOGetter<float> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_float_Event e = new DG_Tweening_Core_DOGetter_float_Event(func);
            DG.Tweening.Core.DOGetter<float> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E96A4
    private bool Check_DG_Tweening_Core_DOGetter_float(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<float>), L, pos);
    }

    // RVA: 0x12E9760
    private void Push_DG_Tweening_Core_DOGetter_float(IntPtr L, DG.Tweening.Core.DOGetter<float> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E97D8 (null callback: 0x23EEEA8)
    public DG.Tweening.Core.DOSetter<float> DG_Tweening_Core_DOSetter_float(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_float_Event e = new DG_Tweening_Core_DOSetter_float_Event(func, self);
            DG.Tweening.Core.DOSetter<float> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_float_Event e = new DG_Tweening_Core_DOSetter_float_Event(func);
            DG.Tweening.Core.DOSetter<float> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E9970
    private bool Check_DG_Tweening_Core_DOSetter_float(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<float>), L, pos);
    }

    // RVA: 0x12E9A2C
    private void Push_DG_Tweening_Core_DOSetter_float(IntPtr L, DG.Tweening.Core.DOSetter<float> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E9AA4 (null callback: 0x23EEEAC)
    public DG.Tweening.Core.DOGetter<double> DG_Tweening_Core_DOGetter_double(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_double_Event e = new DG_Tweening_Core_DOGetter_double_Event(func, self);
            DG.Tweening.Core.DOGetter<double> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_double_Event e = new DG_Tweening_Core_DOGetter_double_Event(func);
            DG.Tweening.Core.DOGetter<double> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E9C3C
    private bool Check_DG_Tweening_Core_DOGetter_double(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<double>), L, pos);
    }

    // RVA: 0x12E9CF8
    private void Push_DG_Tweening_Core_DOGetter_double(IntPtr L, DG.Tweening.Core.DOGetter<double> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12E9D70 (null callback: 0x23EEEB4)
    public DG.Tweening.Core.DOSetter<double> DG_Tweening_Core_DOSetter_double(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_double_Event e = new DG_Tweening_Core_DOSetter_double_Event(func, self);
            DG.Tweening.Core.DOSetter<double> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_double_Event e = new DG_Tweening_Core_DOSetter_double_Event(func);
            DG.Tweening.Core.DOSetter<double> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12E9F08
    private bool Check_DG_Tweening_Core_DOSetter_double(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<double>), L, pos);
    }

    // RVA: 0x12E9FC4
    private void Push_DG_Tweening_Core_DOSetter_double(IntPtr L, DG.Tweening.Core.DOSetter<double> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EA03C (null callback: 0x23EEEB8)
    public DG.Tweening.Core.DOGetter<int> DG_Tweening_Core_DOGetter_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_int_Event e = new DG_Tweening_Core_DOGetter_int_Event(func, self);
            DG.Tweening.Core.DOGetter<int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_int_Event e = new DG_Tweening_Core_DOGetter_int_Event(func);
            DG.Tweening.Core.DOGetter<int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EA1D4
    private bool Check_DG_Tweening_Core_DOGetter_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<int>), L, pos);
    }

    // RVA: 0x12EA290
    private void Push_DG_Tweening_Core_DOGetter_int(IntPtr L, DG.Tweening.Core.DOGetter<int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EA308 (null callback: 0x23EEEC0)
    public DG.Tweening.Core.DOSetter<int> DG_Tweening_Core_DOSetter_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_int_Event e = new DG_Tweening_Core_DOSetter_int_Event(func, self);
            DG.Tweening.Core.DOSetter<int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_int_Event e = new DG_Tweening_Core_DOSetter_int_Event(func);
            DG.Tweening.Core.DOSetter<int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EA4A0
    private bool Check_DG_Tweening_Core_DOSetter_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<int>), L, pos);
    }

    // RVA: 0x12EA55C
    private void Push_DG_Tweening_Core_DOSetter_int(IntPtr L, DG.Tweening.Core.DOSetter<int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EA5D4 (null callback: 0x23EEEC4)
    public DG.Tweening.Core.DOGetter<uint> DG_Tweening_Core_DOGetter_uint(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_uint_Event e = new DG_Tweening_Core_DOGetter_uint_Event(func, self);
            DG.Tweening.Core.DOGetter<uint> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_uint_Event e = new DG_Tweening_Core_DOGetter_uint_Event(func);
            DG.Tweening.Core.DOGetter<uint> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EA76C
    private bool Check_DG_Tweening_Core_DOGetter_uint(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<uint>), L, pos);
    }

    // RVA: 0x12EA828
    private void Push_DG_Tweening_Core_DOGetter_uint(IntPtr L, DG.Tweening.Core.DOGetter<uint> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EA8A0 (null callback: 0x23EEECC)
    public DG.Tweening.Core.DOSetter<uint> DG_Tweening_Core_DOSetter_uint(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_uint_Event e = new DG_Tweening_Core_DOSetter_uint_Event(func, self);
            DG.Tweening.Core.DOSetter<uint> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_uint_Event e = new DG_Tweening_Core_DOSetter_uint_Event(func);
            DG.Tweening.Core.DOSetter<uint> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EAA38
    private bool Check_DG_Tweening_Core_DOSetter_uint(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<uint>), L, pos);
    }

    // RVA: 0x12EAAF4
    private void Push_DG_Tweening_Core_DOSetter_uint(IntPtr L, DG.Tweening.Core.DOSetter<uint> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EAB6C (null callback: 0x23EEED0)
    public DG.Tweening.Core.DOGetter<long> DG_Tweening_Core_DOGetter_long(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_long_Event e = new DG_Tweening_Core_DOGetter_long_Event(func, self);
            DG.Tweening.Core.DOGetter<long> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_long_Event e = new DG_Tweening_Core_DOGetter_long_Event(func);
            DG.Tweening.Core.DOGetter<long> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EAD04
    private bool Check_DG_Tweening_Core_DOGetter_long(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<long>), L, pos);
    }

    // RVA: 0x12EADC0
    private void Push_DG_Tweening_Core_DOGetter_long(IntPtr L, DG.Tweening.Core.DOGetter<long> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EAE38 (null callback: 0x23EEED8)
    public DG.Tweening.Core.DOSetter<long> DG_Tweening_Core_DOSetter_long(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_long_Event e = new DG_Tweening_Core_DOSetter_long_Event(func, self);
            DG.Tweening.Core.DOSetter<long> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_long_Event e = new DG_Tweening_Core_DOSetter_long_Event(func);
            DG.Tweening.Core.DOSetter<long> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EAFD0
    private bool Check_DG_Tweening_Core_DOSetter_long(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<long>), L, pos);
    }

    // RVA: 0x12EB08C
    private void Push_DG_Tweening_Core_DOSetter_long(IntPtr L, DG.Tweening.Core.DOSetter<long> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EB104 (null callback: 0x23EEEDC)
    public DG.Tweening.Core.DOGetter<ulong> DG_Tweening_Core_DOGetter_ulong(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_ulong_Event e = new DG_Tweening_Core_DOGetter_ulong_Event(func, self);
            DG.Tweening.Core.DOGetter<ulong> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_ulong_Event e = new DG_Tweening_Core_DOGetter_ulong_Event(func);
            DG.Tweening.Core.DOGetter<ulong> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EB29C
    private bool Check_DG_Tweening_Core_DOGetter_ulong(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<ulong>), L, pos);
    }

    // RVA: 0x12EB358
    private void Push_DG_Tweening_Core_DOGetter_ulong(IntPtr L, DG.Tweening.Core.DOGetter<ulong> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EB3D0 (null callback: 0x23EEEE4)
    public DG.Tweening.Core.DOSetter<ulong> DG_Tweening_Core_DOSetter_ulong(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_ulong_Event e = new DG_Tweening_Core_DOSetter_ulong_Event(func, self);
            DG.Tweening.Core.DOSetter<ulong> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_ulong_Event e = new DG_Tweening_Core_DOSetter_ulong_Event(func);
            DG.Tweening.Core.DOSetter<ulong> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EB568
    private bool Check_DG_Tweening_Core_DOSetter_ulong(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<ulong>), L, pos);
    }

    // RVA: 0x12EB624
    private void Push_DG_Tweening_Core_DOSetter_ulong(IntPtr L, DG.Tweening.Core.DOSetter<ulong> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EB69C (null callback: 0x23EEEE8)
    public DG.Tweening.Core.DOGetter<string> DG_Tweening_Core_DOGetter_string(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_string_Event e = new DG_Tweening_Core_DOGetter_string_Event(func, self);
            DG.Tweening.Core.DOGetter<string> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_string_Event e = new DG_Tweening_Core_DOGetter_string_Event(func);
            DG.Tweening.Core.DOGetter<string> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EB834
    private bool Check_DG_Tweening_Core_DOGetter_string(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<string>), L, pos);
    }

    // RVA: 0x12EB8F0
    private void Push_DG_Tweening_Core_DOGetter_string(IntPtr L, DG.Tweening.Core.DOGetter<string> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EB968 (null callback: 0x23EEEF0)
    public DG.Tweening.Core.DOSetter<string> DG_Tweening_Core_DOSetter_string(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_string_Event e = new DG_Tweening_Core_DOSetter_string_Event(func, self);
            DG.Tweening.Core.DOSetter<string> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_string_Event e = new DG_Tweening_Core_DOSetter_string_Event(func);
            DG.Tweening.Core.DOSetter<string> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EBB00
    private bool Check_DG_Tweening_Core_DOSetter_string(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<string>), L, pos);
    }

    // RVA: 0x12EBBBC
    private void Push_DG_Tweening_Core_DOSetter_string(IntPtr L, DG.Tweening.Core.DOSetter<string> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EBC34 (null callback: 0x23EEEF4)
    public DG.Tweening.Core.DOGetter<UnityEngine.Vector2> DG_Tweening_Core_DOGetter_UnityEngine_Vector2(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Vector2_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Vector2_Event(func, self);
            DG.Tweening.Core.DOGetter<UnityEngine.Vector2> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Vector2_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Vector2_Event(func);
            DG.Tweening.Core.DOGetter<UnityEngine.Vector2> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EBDCC
    private bool Check_DG_Tweening_Core_DOGetter_UnityEngine_Vector2(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Vector2>), L, pos);
    }

    // RVA: 0x12EBE88
    private void Push_DG_Tweening_Core_DOGetter_UnityEngine_Vector2(IntPtr L, DG.Tweening.Core.DOGetter<UnityEngine.Vector2> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EBF00 (null callback: 0x23EEF00)
    public DG.Tweening.Core.DOSetter<UnityEngine.Vector2> DG_Tweening_Core_DOSetter_UnityEngine_Vector2(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Vector2_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Vector2_Event(func, self);
            DG.Tweening.Core.DOSetter<UnityEngine.Vector2> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Vector2_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Vector2_Event(func);
            DG.Tweening.Core.DOSetter<UnityEngine.Vector2> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EC098
    private bool Check_DG_Tweening_Core_DOSetter_UnityEngine_Vector2(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Vector2>), L, pos);
    }

    // RVA: 0x12EC154
    private void Push_DG_Tweening_Core_DOSetter_UnityEngine_Vector2(IntPtr L, DG.Tweening.Core.DOSetter<UnityEngine.Vector2> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EC1CC (null callback: 0x23EEF04)
    public DG.Tweening.Core.DOGetter<UnityEngine.Vector3> DG_Tweening_Core_DOGetter_UnityEngine_Vector3(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Vector3_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Vector3_Event(func, self);
            DG.Tweening.Core.DOGetter<UnityEngine.Vector3> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Vector3_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Vector3_Event(func);
            DG.Tweening.Core.DOGetter<UnityEngine.Vector3> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EC364
    private bool Check_DG_Tweening_Core_DOGetter_UnityEngine_Vector3(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Vector3>), L, pos);
    }

    // RVA: 0x12EC420
    private void Push_DG_Tweening_Core_DOGetter_UnityEngine_Vector3(IntPtr L, DG.Tweening.Core.DOGetter<UnityEngine.Vector3> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EC498 (null callback: 0x23EEF14)
    public DG.Tweening.Core.DOSetter<UnityEngine.Vector3> DG_Tweening_Core_DOSetter_UnityEngine_Vector3(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Vector3_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Vector3_Event(func, self);
            DG.Tweening.Core.DOSetter<UnityEngine.Vector3> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Vector3_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Vector3_Event(func);
            DG.Tweening.Core.DOSetter<UnityEngine.Vector3> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EC630
    private bool Check_DG_Tweening_Core_DOSetter_UnityEngine_Vector3(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Vector3>), L, pos);
    }

    // RVA: 0x12EC6EC
    private void Push_DG_Tweening_Core_DOSetter_UnityEngine_Vector3(IntPtr L, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EC764 (null callback: 0x23EEF18)
    public DG.Tweening.Core.DOGetter<UnityEngine.Vector4> DG_Tweening_Core_DOGetter_UnityEngine_Vector4(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Vector4_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Vector4_Event(func, self);
            DG.Tweening.Core.DOGetter<UnityEngine.Vector4> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Vector4_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Vector4_Event(func);
            DG.Tweening.Core.DOGetter<UnityEngine.Vector4> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EC8FC
    private bool Check_DG_Tweening_Core_DOGetter_UnityEngine_Vector4(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Vector4>), L, pos);
    }

    // RVA: 0x12EC9B8
    private void Push_DG_Tweening_Core_DOGetter_UnityEngine_Vector4(IntPtr L, DG.Tweening.Core.DOGetter<UnityEngine.Vector4> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12ECA30 (null callback: 0x23EEF2C)
    public DG.Tweening.Core.DOSetter<UnityEngine.Vector4> DG_Tweening_Core_DOSetter_UnityEngine_Vector4(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Vector4_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Vector4_Event(func, self);
            DG.Tweening.Core.DOSetter<UnityEngine.Vector4> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Vector4_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Vector4_Event(func);
            DG.Tweening.Core.DOSetter<UnityEngine.Vector4> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12ECBC8
    private bool Check_DG_Tweening_Core_DOSetter_UnityEngine_Vector4(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Vector4>), L, pos);
    }

    // RVA: 0x12ECC84
    private void Push_DG_Tweening_Core_DOSetter_UnityEngine_Vector4(IntPtr L, DG.Tweening.Core.DOSetter<UnityEngine.Vector4> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12ECCFC (null callback: 0x23EEF30)
    public DG.Tweening.Core.DOGetter<UnityEngine.Quaternion> DG_Tweening_Core_DOGetter_UnityEngine_Quaternion(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Quaternion_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Quaternion_Event(func, self);
            DG.Tweening.Core.DOGetter<UnityEngine.Quaternion> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Quaternion_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Quaternion_Event(func);
            DG.Tweening.Core.DOGetter<UnityEngine.Quaternion> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12ECE94
    private bool Check_DG_Tweening_Core_DOGetter_UnityEngine_Quaternion(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Quaternion>), L, pos);
    }

    // RVA: 0x12ECF50
    private void Push_DG_Tweening_Core_DOGetter_UnityEngine_Quaternion(IntPtr L, DG.Tweening.Core.DOGetter<UnityEngine.Quaternion> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12ECFC8 (null callback: 0x23EEF44)
    public DG.Tweening.Core.DOSetter<UnityEngine.Quaternion> DG_Tweening_Core_DOSetter_UnityEngine_Quaternion(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Quaternion_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Quaternion_Event(func, self);
            DG.Tweening.Core.DOSetter<UnityEngine.Quaternion> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Quaternion_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Quaternion_Event(func);
            DG.Tweening.Core.DOSetter<UnityEngine.Quaternion> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12ED160
    private bool Check_DG_Tweening_Core_DOSetter_UnityEngine_Quaternion(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Quaternion>), L, pos);
    }

    // RVA: 0x12ED21C
    private void Push_DG_Tweening_Core_DOSetter_UnityEngine_Quaternion(IntPtr L, DG.Tweening.Core.DOSetter<UnityEngine.Quaternion> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12ED294 (null callback: 0x23EEF48)
    public DG.Tweening.Core.DOGetter<UnityEngine.Color> DG_Tweening_Core_DOGetter_UnityEngine_Color(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Color_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Color_Event(func, self);
            DG.Tweening.Core.DOGetter<UnityEngine.Color> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Color_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Color_Event(func);
            DG.Tweening.Core.DOGetter<UnityEngine.Color> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12ED42C
    private bool Check_DG_Tweening_Core_DOGetter_UnityEngine_Color(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Color>), L, pos);
    }

    // RVA: 0x12ED4E8
    private void Push_DG_Tweening_Core_DOGetter_UnityEngine_Color(IntPtr L, DG.Tweening.Core.DOGetter<UnityEngine.Color> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12ED560 (null callback: 0x23EEF5C)
    public DG.Tweening.Core.DOSetter<UnityEngine.Color> DG_Tweening_Core_DOSetter_UnityEngine_Color(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Color_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Color_Event(func, self);
            DG.Tweening.Core.DOSetter<UnityEngine.Color> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Color_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Color_Event(func);
            DG.Tweening.Core.DOSetter<UnityEngine.Color> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12ED6F8
    private bool Check_DG_Tweening_Core_DOSetter_UnityEngine_Color(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Color>), L, pos);
    }

    // RVA: 0x12ED7B4
    private void Push_DG_Tweening_Core_DOSetter_UnityEngine_Color(IntPtr L, DG.Tweening.Core.DOSetter<UnityEngine.Color> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12ED82C (null callback: 0x23EEF60)
    public DG.Tweening.Core.DOGetter<UnityEngine.Rect> DG_Tweening_Core_DOGetter_UnityEngine_Rect(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Rect_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Rect_Event(func, self);
            DG.Tweening.Core.DOGetter<UnityEngine.Rect> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_UnityEngine_Rect_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_Rect_Event(func);
            DG.Tweening.Core.DOGetter<UnityEngine.Rect> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12ED9C4
    private bool Check_DG_Tweening_Core_DOGetter_UnityEngine_Rect(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<UnityEngine.Rect>), L, pos);
    }

    // RVA: 0x12EDA80
    private void Push_DG_Tweening_Core_DOGetter_UnityEngine_Rect(IntPtr L, DG.Tweening.Core.DOGetter<UnityEngine.Rect> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EDAF8 (null callback: 0x23EEF74)
    public DG.Tweening.Core.DOSetter<UnityEngine.Rect> DG_Tweening_Core_DOSetter_UnityEngine_Rect(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Rect_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Rect_Event(func, self);
            DG.Tweening.Core.DOSetter<UnityEngine.Rect> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_UnityEngine_Rect_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_Rect_Event(func);
            DG.Tweening.Core.DOSetter<UnityEngine.Rect> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EDC90
    private bool Check_DG_Tweening_Core_DOSetter_UnityEngine_Rect(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<UnityEngine.Rect>), L, pos);
    }

    // RVA: 0x12EDD4C
    private void Push_DG_Tweening_Core_DOSetter_UnityEngine_Rect(IntPtr L, DG.Tweening.Core.DOSetter<UnityEngine.Rect> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EDDC4 (null callback: 0x23EEF78)
    public DG.Tweening.Core.DOGetter<UnityEngine.RectOffset> DG_Tweening_Core_DOGetter_UnityEngine_RectOffset(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            DG_Tweening_Core_DOGetter_UnityEngine_RectOffset_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_RectOffset_Event(func, self);
            DG.Tweening.Core.DOGetter<UnityEngine.RectOffset> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOGetter_UnityEngine_RectOffset_Event e = new DG_Tweening_Core_DOGetter_UnityEngine_RectOffset_Event(func);
            DG.Tweening.Core.DOGetter<UnityEngine.RectOffset> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EDF5C
    private bool Check_DG_Tweening_Core_DOGetter_UnityEngine_RectOffset(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOGetter<UnityEngine.RectOffset>), L, pos);
    }

    // RVA: 0x12EE018
    private void Push_DG_Tweening_Core_DOGetter_UnityEngine_RectOffset(IntPtr L, DG.Tweening.Core.DOGetter<UnityEngine.RectOffset> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EE090 (null callback: 0x23EEF80)
    public DG.Tweening.Core.DOSetter<UnityEngine.RectOffset> DG_Tweening_Core_DOSetter_UnityEngine_RectOffset(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_Core_DOSetter_UnityEngine_RectOffset_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_RectOffset_Event(func, self);
            DG.Tweening.Core.DOSetter<UnityEngine.RectOffset> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_Core_DOSetter_UnityEngine_RectOffset_Event e = new DG_Tweening_Core_DOSetter_UnityEngine_RectOffset_Event(func);
            DG.Tweening.Core.DOSetter<UnityEngine.RectOffset> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EE228
    private bool Check_DG_Tweening_Core_DOSetter_UnityEngine_RectOffset(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.Core.DOSetter<UnityEngine.RectOffset>), L, pos);
    }

    // RVA: 0x12EE2E4
    private void Push_DG_Tweening_Core_DOSetter_UnityEngine_RectOffset(IntPtr L, DG.Tweening.Core.DOSetter<UnityEngine.RectOffset> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EE35C (null callback: 0x23EEF84)
    public DG.Tweening.TweenCallback DG_Tweening_TweenCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => { };
        }

        if (flag)
        {
            DG_Tweening_TweenCallback_Event e = new DG_Tweening_TweenCallback_Event(func, self);
            DG.Tweening.TweenCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_TweenCallback_Event e = new DG_Tweening_TweenCallback_Event(func);
            DG.Tweening.TweenCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EE4E4
    private bool Check_DG_Tweening_TweenCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.TweenCallback), L, pos);
    }

    // RVA: 0x12EE5A0
    private void Push_DG_Tweening_TweenCallback(IntPtr L, DG.Tweening.TweenCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EE618 (null callback: 0x23EEF88)
    public DG.Tweening.TweenCallback<int> DG_Tweening_TweenCallback_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            DG_Tweening_TweenCallback_int_Event e = new DG_Tweening_TweenCallback_int_Event(func, self);
            DG.Tweening.TweenCallback<int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            DG_Tweening_TweenCallback_int_Event e = new DG_Tweening_TweenCallback_int_Event(func);
            DG.Tweening.TweenCallback<int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EE7B0
    private bool Check_DG_Tweening_TweenCallback_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(DG.Tweening.TweenCallback<int>), L, pos);
    }

    // RVA: 0x12EE86C
    private void Push_DG_Tweening_TweenCallback_int(IntPtr L, DG.Tweening.TweenCallback<int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EE8E4 (null callback: 0x23EEF8C)
    public UnityEngine.Camera.CameraCallback UnityEngine_Camera_CameraCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Camera_CameraCallback_Event e = new UnityEngine_Camera_CameraCallback_Event(func, self);
            UnityEngine.Camera.CameraCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Camera_CameraCallback_Event e = new UnityEngine_Camera_CameraCallback_Event(func);
            UnityEngine.Camera.CameraCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EEA6C
    private bool Check_UnityEngine_Camera_CameraCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Camera.CameraCallback), L, pos);
    }

    // RVA: 0x12EEB28
    private void Push_UnityEngine_Camera_CameraCallback(IntPtr L, UnityEngine.Camera.CameraCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EEBA0 (null callback: 0x23EEF90)
    public UnityEngine.RectTransform.ReapplyDrivenProperties UnityEngine_RectTransform_ReapplyDrivenProperties(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_RectTransform_ReapplyDrivenProperties_Event e = new UnityEngine_RectTransform_ReapplyDrivenProperties_Event(func, self);
            UnityEngine.RectTransform.ReapplyDrivenProperties d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_RectTransform_ReapplyDrivenProperties_Event e = new UnityEngine_RectTransform_ReapplyDrivenProperties_Event(func);
            UnityEngine.RectTransform.ReapplyDrivenProperties d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EED28
    private bool Check_UnityEngine_RectTransform_ReapplyDrivenProperties(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.RectTransform.ReapplyDrivenProperties), L, pos);
    }

    // RVA: 0x12EEDE4
    private void Push_UnityEngine_RectTransform_ReapplyDrivenProperties(IntPtr L, UnityEngine.RectTransform.ReapplyDrivenProperties o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EEE5C (null callback: 0x23EEF94)
    public UnityEngine.Application.AdvertisingIdentifierCallback UnityEngine_Application_AdvertisingIdentifierCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => { };
        }

        if (flag)
        {
            UnityEngine_Application_AdvertisingIdentifierCallback_Event e = new UnityEngine_Application_AdvertisingIdentifierCallback_Event(func, self);
            UnityEngine.Application.AdvertisingIdentifierCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Application_AdvertisingIdentifierCallback_Event e = new UnityEngine_Application_AdvertisingIdentifierCallback_Event(func);
            UnityEngine.Application.AdvertisingIdentifierCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EEFE4
    private bool Check_UnityEngine_Application_AdvertisingIdentifierCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Application.AdvertisingIdentifierCallback), L, pos);
    }

    // RVA: 0x12EF0A0
    private void Push_UnityEngine_Application_AdvertisingIdentifierCallback(IntPtr L, UnityEngine.Application.AdvertisingIdentifierCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EF118 (null callback: 0x23EEF98)
    public UnityEngine.Application.LowMemoryCallback UnityEngine_Application_LowMemoryCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => { };
        }

        if (flag)
        {
            UnityEngine_Application_LowMemoryCallback_Event e = new UnityEngine_Application_LowMemoryCallback_Event(func, self);
            UnityEngine.Application.LowMemoryCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Application_LowMemoryCallback_Event e = new UnityEngine_Application_LowMemoryCallback_Event(func);
            UnityEngine.Application.LowMemoryCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EF2A0
    private bool Check_UnityEngine_Application_LowMemoryCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Application.LowMemoryCallback), L, pos);
    }

    // RVA: 0x12EF35C
    private void Push_UnityEngine_Application_LowMemoryCallback(IntPtr L, UnityEngine.Application.LowMemoryCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EF3D4 (null callback: 0x23EEF9C)
    public UnityEngine.Application.LogCallback UnityEngine_Application_LogCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => { };
        }

        if (flag)
        {
            UnityEngine_Application_LogCallback_Event e = new UnityEngine_Application_LogCallback_Event(func, self);
            UnityEngine.Application.LogCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Application_LogCallback_Event e = new UnityEngine_Application_LogCallback_Event(func);
            UnityEngine.Application.LogCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EF55C
    private bool Check_UnityEngine_Application_LogCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Application.LogCallback), L, pos);
    }

    // RVA: 0x12EF618
    private void Push_UnityEngine_Application_LogCallback(IntPtr L, UnityEngine.Application.LogCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EF690 (null callback: 0x23EEFA0)
    public System.Action<bool> System_Action_bool(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_bool_Event e = new System_Action_bool_Event(func, self);
            System.Action<bool> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_bool_Event e = new System_Action_bool_Event(func);
            System.Action<bool> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EF828
    private bool Check_System_Action_bool(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<bool>), L, pos);
    }

    // RVA: 0x12EF8E4
    private void Push_System_Action_bool(IntPtr L, System.Action<bool> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EF95C (null callback: 0x23EEFA4)
    public System.Func<bool> System_Func_bool(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => default;
        }

        if (flag)
        {
            System_Func_bool_Event e = new System_Func_bool_Event(func, self);
            System.Func<bool> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Func_bool_Event e = new System_Func_bool_Event(func);
            System.Func<bool> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EFAF4
    private bool Check_System_Func_bool(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Func<bool>), L, pos);
    }

    // RVA: 0x12EFBB0
    private void Push_System_Func_bool(IntPtr L, System.Func<bool> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EFC28 (null callback: 0x23EEFAC)
    public UnityEngine.AudioClip.PCMReaderCallback UnityEngine_AudioClip_PCMReaderCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_AudioClip_PCMReaderCallback_Event e = new UnityEngine_AudioClip_PCMReaderCallback_Event(func, self);
            UnityEngine.AudioClip.PCMReaderCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_AudioClip_PCMReaderCallback_Event e = new UnityEngine_AudioClip_PCMReaderCallback_Event(func);
            UnityEngine.AudioClip.PCMReaderCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12EFDB0
    private bool Check_UnityEngine_AudioClip_PCMReaderCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.AudioClip.PCMReaderCallback), L, pos);
    }

    // RVA: 0x12EFE6C
    private void Push_UnityEngine_AudioClip_PCMReaderCallback(IntPtr L, UnityEngine.AudioClip.PCMReaderCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12EFEE4 (null callback: 0x23EEFB0)
    public UnityEngine.AudioClip.PCMSetPositionCallback UnityEngine_AudioClip_PCMSetPositionCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_AudioClip_PCMSetPositionCallback_Event e = new UnityEngine_AudioClip_PCMSetPositionCallback_Event(func, self);
            UnityEngine.AudioClip.PCMSetPositionCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_AudioClip_PCMSetPositionCallback_Event e = new UnityEngine_AudioClip_PCMSetPositionCallback_Event(func);
            UnityEngine.AudioClip.PCMSetPositionCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F006C
    private bool Check_UnityEngine_AudioClip_PCMSetPositionCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.AudioClip.PCMSetPositionCallback), L, pos);
    }

    // RVA: 0x12F0128
    private void Push_UnityEngine_AudioClip_PCMSetPositionCallback(IntPtr L, UnityEngine.AudioClip.PCMSetPositionCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F01A0 (null callback: 0x23EEFB4)
    public System.Action<UnityEngine.AsyncOperation> System_Action_UnityEngine_AsyncOperation(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_AsyncOperation_Event e = new System_Action_UnityEngine_AsyncOperation_Event(func, self);
            System.Action<UnityEngine.AsyncOperation> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_AsyncOperation_Event e = new System_Action_UnityEngine_AsyncOperation_Event(func);
            System.Action<UnityEngine.AsyncOperation> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F0338
    private bool Check_System_Action_UnityEngine_AsyncOperation(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.AsyncOperation>), L, pos);
    }

    // RVA: 0x12F03F4
    private void Push_System_Action_UnityEngine_AsyncOperation(IntPtr L, System.Action<UnityEngine.AsyncOperation> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F046C (null callback: 0x23EEFB8)
    public UnityEngine.Canvas.WillRenderCanvases UnityEngine_Canvas_WillRenderCanvases(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => { };
        }

        if (flag)
        {
            UnityEngine_Canvas_WillRenderCanvases_Event e = new UnityEngine_Canvas_WillRenderCanvases_Event(func, self);
            UnityEngine.Canvas.WillRenderCanvases d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Canvas_WillRenderCanvases_Event e = new UnityEngine_Canvas_WillRenderCanvases_Event(func);
            UnityEngine.Canvas.WillRenderCanvases d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F05F4
    private bool Check_UnityEngine_Canvas_WillRenderCanvases(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Canvas.WillRenderCanvases), L, pos);
    }

    // RVA: 0x12F06B0
    private void Push_UnityEngine_Canvas_WillRenderCanvases(IntPtr L, UnityEngine.Canvas.WillRenderCanvases o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F0728 (null callback: 0x23EEFBC)
    public UnityEngine.Font.FontTextureRebuildCallback UnityEngine_Font_FontTextureRebuildCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => { };
        }

        if (flag)
        {
            UnityEngine_Font_FontTextureRebuildCallback_Event e = new UnityEngine_Font_FontTextureRebuildCallback_Event(func, self);
            UnityEngine.Font.FontTextureRebuildCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Font_FontTextureRebuildCallback_Event e = new UnityEngine_Font_FontTextureRebuildCallback_Event(func);
            UnityEngine.Font.FontTextureRebuildCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F08B0
    private bool Check_UnityEngine_Font_FontTextureRebuildCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Font.FontTextureRebuildCallback), L, pos);
    }

    // RVA: 0x12F096C
    private void Push_UnityEngine_Font_FontTextureRebuildCallback(IntPtr L, UnityEngine.Font.FontTextureRebuildCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F09E4 (null callback: 0x23EEFC0)
    public System.Action<UnityEngine.Font> System_Action_UnityEngine_Font(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_Font_Event e = new System_Action_UnityEngine_Font_Event(func, self);
            System.Action<UnityEngine.Font> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_Font_Event e = new System_Action_UnityEngine_Font_Event(func);
            System.Action<UnityEngine.Font> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F0B7C
    private bool Check_System_Action_UnityEngine_Font(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.Font>), L, pos);
    }

    // RVA: 0x12F0C38
    private void Push_System_Action_UnityEngine_Font(IntPtr L, System.Action<UnityEngine.Font> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F0CB0 (null callback: 0x23EEFC4)
    public UnityEngine.Events.UnityAction<int> UnityEngine_Events_UnityAction_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_int_Event e = new UnityEngine_Events_UnityAction_int_Event(func, self);
            UnityEngine.Events.UnityAction<int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_int_Event e = new UnityEngine_Events_UnityAction_int_Event(func);
            UnityEngine.Events.UnityAction<int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F0E48
    private bool Check_UnityEngine_Events_UnityAction_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<int>), L, pos);
    }

    // RVA: 0x12F0F04
    private void Push_UnityEngine_Events_UnityAction_int(IntPtr L, UnityEngine.Events.UnityAction<int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F0F7C (null callback: 0x23EEFC8)
    public UnityEngine.Events.UnityAction<int, float> UnityEngine_Events_UnityAction_int_float(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_int_float_Event e = new UnityEngine_Events_UnityAction_int_float_Event(func, self);
            UnityEngine.Events.UnityAction<int, float> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_int_float_Event e = new UnityEngine_Events_UnityAction_int_float_Event(func);
            UnityEngine.Events.UnityAction<int, float> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F1114
    private bool Check_UnityEngine_Events_UnityAction_int_float(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<int, float>), L, pos);
    }

    // RVA: 0x12F11D0
    private void Push_UnityEngine_Events_UnityAction_int_float(IntPtr L, UnityEngine.Events.UnityAction<int, float> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F1248 (null callback: 0x23EEFCC)
    public UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef> UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef_Event e = new UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef_Event(func, self);
            UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef_Event e = new UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef_Event(func);
            UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F13E0
    private bool Check_UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef>), L, pos);
    }

    // RVA: 0x12F149C
    private void Push_UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef(IntPtr L, UnityEngine.Events.UnityAction<int, int, Oz.GameFramework.Runtime.Resource.AssetRef> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F1514 (null callback: 0x23EEFD0)
    public UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData> UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData_Event e = new UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData_Event(func, self);
            UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData_Event e = new UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData_Event(func);
            UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F16AC
    private bool Check_UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData>), L, pos);
    }

    // RVA: 0x12F1768
    private void Push_UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData(IntPtr L, UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F17E0 (null callback: 0x23EEFD4)
    public UnityEngine.Events.UnityAction<bool> UnityEngine_Events_UnityAction_bool(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_bool_Event e = new UnityEngine_Events_UnityAction_bool_Event(func, self);
            UnityEngine.Events.UnityAction<bool> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_bool_Event e = new UnityEngine_Events_UnityAction_bool_Event(func);
            UnityEngine.Events.UnityAction<bool> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F1978
    private bool Check_UnityEngine_Events_UnityAction_bool(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<bool>), L, pos);
    }

    // RVA: 0x12F1A34
    private void Push_UnityEngine_Events_UnityAction_bool(IntPtr L, UnityEngine.Events.UnityAction<bool> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F1AAC (null callback: 0x23EEFD8)
    public UnityEngine.Events.UnityAction<Gesture> UnityEngine_Events_UnityAction_Gesture(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_Gesture_Event e = new UnityEngine_Events_UnityAction_Gesture_Event(func, self);
            UnityEngine.Events.UnityAction<Gesture> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_Gesture_Event e = new UnityEngine_Events_UnityAction_Gesture_Event(func);
            UnityEngine.Events.UnityAction<Gesture> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F1C44
    private bool Check_UnityEngine_Events_UnityAction_Gesture(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<Gesture>), L, pos);
    }

    // RVA: 0x12F1D00
    private void Push_UnityEngine_Events_UnityAction_Gesture(IntPtr L, UnityEngine.Events.UnityAction<Gesture> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F1D78 (null callback: 0x23EEFDC)
    public UnityEngine.Events.UnityAction<FingerEvent> UnityEngine_Events_UnityAction_FingerEvent(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_FingerEvent_Event e = new UnityEngine_Events_UnityAction_FingerEvent_Event(func, self);
            UnityEngine.Events.UnityAction<FingerEvent> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_FingerEvent_Event e = new UnityEngine_Events_UnityAction_FingerEvent_Event(func);
            UnityEngine.Events.UnityAction<FingerEvent> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F1F10
    private bool Check_UnityEngine_Events_UnityAction_FingerEvent(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<FingerEvent>), L, pos);
    }

    // RVA: 0x12F1FCC
    private void Push_UnityEngine_Events_UnityAction_FingerEvent(IntPtr L, UnityEngine.Events.UnityAction<FingerEvent> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F2044 (null callback: 0x23EEFE0)
    public UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector> UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector_Event e = new UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector_Event(func, self);
            UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector_Event e = new UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector_Event(func);
            UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F21DC
    private bool Check_UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector>), L, pos);
    }

    // RVA: 0x12F2298
    private void Push_UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector(IntPtr L, UnityEngine.Events.UnityAction<UnityEngine.Playables.PlayableDirector> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F2310 (null callback: 0x23EEFE4)
    public UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData> UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData_Event e = new UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData_Event(func, self);
            UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData_Event e = new UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData_Event(func);
            UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F24A8
    private bool Check_UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData>), L, pos);
    }

    // RVA: 0x12F2564
    private void Push_UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData(IntPtr L, UnityEngine.Events.UnityAction<UnityEngine.Playables.Playable, Oz.Timeline.EventData> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F25DC (null callback: 0x23EEFE8)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F2774
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler>), L, pos);
    }

    // RVA: 0x12F2830
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerEnterHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F28A8 (null callback: 0x23EEFEC)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F2A40
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler>), L, pos);
    }

    // RVA: 0x12F2AFC
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerExitHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F2B74 (null callback: 0x23EEFF0)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F2D0C
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler>), L, pos);
    }

    // RVA: 0x12F2DC8
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerDownHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F2E40 (null callback: 0x23EEFF4)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F2FD8
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler>), L, pos);
    }

    // RVA: 0x12F3094
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerUpHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F310C (null callback: 0x23EEFF8)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F32A4
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler>), L, pos);
    }

    // RVA: 0x12F3360
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IPointerClickHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F33D8 (null callback: 0x23EEFFC)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F3570
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler>), L, pos);
    }

    // RVA: 0x12F362C
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F36A4 (null callback: 0x23EF000)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F383C
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler>), L, pos);
    }

    // RVA: 0x12F38F8
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IBeginDragHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F3970 (null callback: 0x23EF004)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F3B08
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler>), L, pos);
    }

    // RVA: 0x12F3BC4
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDragHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F3C3C (null callback: 0x23EF008)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F3DD4
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler>), L, pos);
    }

    // RVA: 0x12F3E90
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IEndDragHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F3F08 (null callback: 0x23EF00C)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F40A0
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler>), L, pos);
    }

    // RVA: 0x12F415C
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDropHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F41D4 (null callback: 0x23EF010)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F436C
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler>), L, pos);
    }

    // RVA: 0x12F4428
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IScrollHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F44A0 (null callback: 0x23EF014)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F4638
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler>), L, pos);
    }

    // RVA: 0x12F46F4
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F476C (null callback: 0x23EF018)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F4904
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler>), L, pos);
    }

    // RVA: 0x12F49C0
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISelectHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F4A38 (null callback: 0x23EF01C)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F4BD0
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler>), L, pos);
    }

    // RVA: 0x12F4C8C
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IDeselectHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F4D04 (null callback: 0x23EF020)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F4E9C
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler>), L, pos);
    }

    // RVA: 0x12F4F58
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.IMoveHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F4FD0 (null callback: 0x23EF024)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F5168
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler>), L, pos);
    }

    // RVA: 0x12F5224
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ISubmitHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F529C (null callback: 0x23EF028)
    public UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler> UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler_Event(func, self);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler_Event e = new UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler_Event(func);
            UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F5434
    private bool Check_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler>), L, pos);
    }

    // RVA: 0x12F54F0
    private void Push_UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler(IntPtr L, UnityEngine.EventSystems.ExecuteEvents.EventFunction<UnityEngine.EventSystems.ICancelHandler> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F5568 (null callback: 0x23EF02C)
    public AkCallbackManager.BankCallback AkCallbackManager_BankCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2, param3) => { };
        }

        if (flag)
        {
            AkCallbackManager_BankCallback_Event e = new AkCallbackManager_BankCallback_Event(func, self);
            AkCallbackManager.BankCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            AkCallbackManager_BankCallback_Event e = new AkCallbackManager_BankCallback_Event(func);
            AkCallbackManager.BankCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F56F0
    private bool Check_AkCallbackManager_BankCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(AkCallbackManager.BankCallback), L, pos);
    }

    // RVA: 0x12F57AC
    private void Push_AkCallbackManager_BankCallback(IntPtr L, AkCallbackManager.BankCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F5824 (null callback: 0x23EF030)
    public AkCallbackManager.EventCallback AkCallbackManager_EventCallback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => { };
        }

        if (flag)
        {
            AkCallbackManager_EventCallback_Event e = new AkCallbackManager_EventCallback_Event(func, self);
            AkCallbackManager.EventCallback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            AkCallbackManager_EventCallback_Event e = new AkCallbackManager_EventCallback_Event(func);
            AkCallbackManager.EventCallback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F59AC
    private bool Check_AkCallbackManager_EventCallback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(AkCallbackManager.EventCallback), L, pos);
    }

    // RVA: 0x12F5A68
    private void Push_AkCallbackManager_EventCallback(IntPtr L, AkCallbackManager.EventCallback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F5AE0 (null callback: 0x23EF034)
    public System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>> System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail_Event e = new System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail_Event(func, self);
            System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail_Event e = new System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail_Event(func);
            System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F5C78
    private bool Check_System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>>), L, pos);
    }

    // RVA: 0x12F5D34
    private void Push_System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L, System.Action<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F5DAC (null callback: 0x23EF038)
    public System.Action<Oz.Framework.NetworkModule.SerNotice> System_Action_Oz_Framework_NetworkModule_SerNotice(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Oz_Framework_NetworkModule_SerNotice_Event e = new System_Action_Oz_Framework_NetworkModule_SerNotice_Event(func, self);
            System.Action<Oz.Framework.NetworkModule.SerNotice> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Oz_Framework_NetworkModule_SerNotice_Event e = new System_Action_Oz_Framework_NetworkModule_SerNotice_Event(func);
            System.Action<Oz.Framework.NetworkModule.SerNotice> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F5F44
    private bool Check_System_Action_Oz_Framework_NetworkModule_SerNotice(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Oz.Framework.NetworkModule.SerNotice>), L, pos);
    }

    // RVA: 0x12F6000
    private void Push_System_Action_Oz_Framework_NetworkModule_SerNotice(IntPtr L, System.Action<Oz.Framework.NetworkModule.SerNotice> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F6078 (null callback: 0x23EF03C)
    public System.Action<Oz.Framework.NetworkModule.SerInfo> System_Action_Oz_Framework_NetworkModule_SerInfo(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Oz_Framework_NetworkModule_SerInfo_Event e = new System_Action_Oz_Framework_NetworkModule_SerInfo_Event(func, self);
            System.Action<Oz.Framework.NetworkModule.SerInfo> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Oz_Framework_NetworkModule_SerInfo_Event e = new System_Action_Oz_Framework_NetworkModule_SerInfo_Event(func);
            System.Action<Oz.Framework.NetworkModule.SerInfo> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F6210
    private bool Check_System_Action_Oz_Framework_NetworkModule_SerInfo(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Oz.Framework.NetworkModule.SerInfo>), L, pos);
    }

    // RVA: 0x12F62CC
    private void Push_System_Action_Oz_Framework_NetworkModule_SerInfo(IntPtr L, System.Action<Oz.Framework.NetworkModule.SerInfo> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F6344 (null callback: 0x23EF040)
    public System.Predicate<Phone_SwitchController.LuaCase> System_Predicate_Phone_SwitchController_LuaCase(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_Phone_SwitchController_LuaCase_Event e = new System_Predicate_Phone_SwitchController_LuaCase_Event(func, self);
            System.Predicate<Phone_SwitchController.LuaCase> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_Phone_SwitchController_LuaCase_Event e = new System_Predicate_Phone_SwitchController_LuaCase_Event(func);
            System.Predicate<Phone_SwitchController.LuaCase> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F64DC
    private bool Check_System_Predicate_Phone_SwitchController_LuaCase(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<Phone_SwitchController.LuaCase>), L, pos);
    }

    // RVA: 0x12F6598
    private void Push_System_Predicate_Phone_SwitchController_LuaCase(IntPtr L, System.Predicate<Phone_SwitchController.LuaCase> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F6610 (null callback: 0x23EF048)
    public System.Action<Phone_SwitchController.LuaCase> System_Action_Phone_SwitchController_LuaCase(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Phone_SwitchController_LuaCase_Event e = new System_Action_Phone_SwitchController_LuaCase_Event(func, self);
            System.Action<Phone_SwitchController.LuaCase> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Phone_SwitchController_LuaCase_Event e = new System_Action_Phone_SwitchController_LuaCase_Event(func);
            System.Action<Phone_SwitchController.LuaCase> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F67A8
    private bool Check_System_Action_Phone_SwitchController_LuaCase(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Phone_SwitchController.LuaCase>), L, pos);
    }

    // RVA: 0x12F6864
    private void Push_System_Action_Phone_SwitchController_LuaCase(IntPtr L, System.Action<Phone_SwitchController.LuaCase> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F68DC (null callback: 0x23EF04C)
    public System.Comparison<Phone_SwitchController.LuaCase> System_Comparison_Phone_SwitchController_LuaCase(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_Phone_SwitchController_LuaCase_Event e = new System_Comparison_Phone_SwitchController_LuaCase_Event(func, self);
            System.Comparison<Phone_SwitchController.LuaCase> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_Phone_SwitchController_LuaCase_Event e = new System_Comparison_Phone_SwitchController_LuaCase_Event(func);
            System.Comparison<Phone_SwitchController.LuaCase> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F6A74
    private bool Check_System_Comparison_Phone_SwitchController_LuaCase(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<Phone_SwitchController.LuaCase>), L, pos);
    }

    // RVA: 0x12F6B30
    private void Push_System_Comparison_Phone_SwitchController_LuaCase(IntPtr L, System.Comparison<Phone_SwitchController.LuaCase> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F6BA8 (null callback: 0x23EF054)
    public System.Action<object> System_Action_object(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_object_Event e = new System_Action_object_Event(func, self);
            System.Action<object> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_object_Event e = new System_Action_object_Event(func);
            System.Action<object> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F6D40
    private bool Check_System_Action_object(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<object>), L, pos);
    }

    // RVA: 0x12F6DFC
    private void Push_System_Action_object(IntPtr L, System.Action<object> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F6E74 (null callback: 0x23EF058)
    public Jigbox.Delegatable.EventDelegate<Jigbox.Components.TextViewOverflow>.Callback Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback_Event e = new Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback_Event(func, self);
            Jigbox.Delegatable.EventDelegate<Jigbox.Components.TextViewOverflow>.Callback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback_Event e = new Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback_Event(func);
            Jigbox.Delegatable.EventDelegate<Jigbox.Components.TextViewOverflow>.Callback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F700C
    private bool Check_Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Jigbox.Delegatable.EventDelegate<Jigbox.Components.TextViewOverflow>.Callback), L, pos);
    }

    // RVA: 0x12F70C8
    private void Push_Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback(IntPtr L, Jigbox.Delegatable.EventDelegate<Jigbox.Components.TextViewOverflow>.Callback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F7140 (null callback: 0x23EF05C)
    public Jigbox.Delegatable.EventDelegate<string>.Callback Jigbox_Delegatable_EventDelegate_string_Callback(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            Jigbox_Delegatable_EventDelegate_string_Callback_Event e = new Jigbox_Delegatable_EventDelegate_string_Callback_Event(func, self);
            Jigbox.Delegatable.EventDelegate<string>.Callback d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Jigbox_Delegatable_EventDelegate_string_Callback_Event e = new Jigbox_Delegatable_EventDelegate_string_Callback_Event(func);
            Jigbox.Delegatable.EventDelegate<string>.Callback d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F72D8
    private bool Check_Jigbox_Delegatable_EventDelegate_string_Callback(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Jigbox.Delegatable.EventDelegate<string>.Callback), L, pos);
    }

    // RVA: 0x12F7394
    private void Push_Jigbox_Delegatable_EventDelegate_string_Callback(IntPtr L, Jigbox.Delegatable.EventDelegate<string>.Callback o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F740C (null callback: 0x23EF060)
    public System.Action<Jigbox.Components.TextView> System_Action_Jigbox_Components_TextView(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Jigbox_Components_TextView_Event e = new System_Action_Jigbox_Components_TextView_Event(func, self);
            System.Action<Jigbox.Components.TextView> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Jigbox_Components_TextView_Event e = new System_Action_Jigbox_Components_TextView_Event(func);
            System.Action<Jigbox.Components.TextView> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F75A4
    private bool Check_System_Action_Jigbox_Components_TextView(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Jigbox.Components.TextView>), L, pos);
    }

    // RVA: 0x12F7660
    private void Push_System_Action_Jigbox_Components_TextView(IntPtr L, System.Action<Jigbox.Components.TextView> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F76D8 (null callback: 0x23EF064)
    public System.Predicate<HistoryLine.Data> System_Predicate_HistoryLine_Data(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_HistoryLine_Data_Event e = new System_Predicate_HistoryLine_Data_Event(func, self);
            System.Predicate<HistoryLine.Data> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_HistoryLine_Data_Event e = new System_Predicate_HistoryLine_Data_Event(func);
            System.Predicate<HistoryLine.Data> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F7870
    private bool Check_System_Predicate_HistoryLine_Data(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<HistoryLine.Data>), L, pos);
    }

    // RVA: 0x12F792C
    private void Push_System_Predicate_HistoryLine_Data(IntPtr L, System.Predicate<HistoryLine.Data> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F79A4 (null callback: 0x23EF06C)
    public System.Action<HistoryLine.Data> System_Action_HistoryLine_Data(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_HistoryLine_Data_Event e = new System_Action_HistoryLine_Data_Event(func, self);
            System.Action<HistoryLine.Data> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_HistoryLine_Data_Event e = new System_Action_HistoryLine_Data_Event(func);
            System.Action<HistoryLine.Data> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F7B3C
    private bool Check_System_Action_HistoryLine_Data(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<HistoryLine.Data>), L, pos);
    }

    // RVA: 0x12F7BF8
    private void Push_System_Action_HistoryLine_Data(IntPtr L, System.Action<HistoryLine.Data> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F7C70 (null callback: 0x23EF070)
    public System.Comparison<HistoryLine.Data> System_Comparison_HistoryLine_Data(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_HistoryLine_Data_Event e = new System_Comparison_HistoryLine_Data_Event(func, self);
            System.Comparison<HistoryLine.Data> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_HistoryLine_Data_Event e = new System_Comparison_HistoryLine_Data_Event(func);
            System.Comparison<HistoryLine.Data> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F7E08
    private bool Check_System_Comparison_HistoryLine_Data(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<HistoryLine.Data>), L, pos);
    }

    // RVA: 0x12F7EC4
    private void Push_System_Comparison_HistoryLine_Data(IntPtr L, System.Comparison<HistoryLine.Data> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F7F3C (null callback: 0x23EF078)
    public System.Predicate<UnityEngine.Renderer> System_Predicate_UnityEngine_Renderer(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_UnityEngine_Renderer_Event e = new System_Predicate_UnityEngine_Renderer_Event(func, self);
            System.Predicate<UnityEngine.Renderer> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_UnityEngine_Renderer_Event e = new System_Predicate_UnityEngine_Renderer_Event(func);
            System.Predicate<UnityEngine.Renderer> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F80D4
    private bool Check_System_Predicate_UnityEngine_Renderer(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<UnityEngine.Renderer>), L, pos);
    }

    // RVA: 0x12F8190
    private void Push_System_Predicate_UnityEngine_Renderer(IntPtr L, System.Predicate<UnityEngine.Renderer> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F8208 (null callback: 0x23EF080)
    public Oz.Framework.NetworkModule.Dispatcher.DgtConnect Oz_Framework_NetworkModule_Dispatcher_DgtConnect(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => { };
        }

        if (flag)
        {
            Oz_Framework_NetworkModule_Dispatcher_DgtConnect_Event e = new Oz_Framework_NetworkModule_Dispatcher_DgtConnect_Event(func, self);
            Oz.Framework.NetworkModule.Dispatcher.DgtConnect d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Oz_Framework_NetworkModule_Dispatcher_DgtConnect_Event e = new Oz_Framework_NetworkModule_Dispatcher_DgtConnect_Event(func);
            Oz.Framework.NetworkModule.Dispatcher.DgtConnect d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F8390
    private bool Check_Oz_Framework_NetworkModule_Dispatcher_DgtConnect(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Oz.Framework.NetworkModule.Dispatcher.DgtConnect), L, pos);
    }

    // RVA: 0x12F844C
    private void Push_Oz_Framework_NetworkModule_Dispatcher_DgtConnect(IntPtr L, Oz.Framework.NetworkModule.Dispatcher.DgtConnect o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F84C4 (null callback: 0x23EF084)
    public Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => { };
        }

        if (flag)
        {
            Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect_Event e = new Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect_Event(func, self);
            Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect_Event e = new Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect_Event(func);
            Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F864C
    private bool Check_Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect), L, pos);
    }

    // RVA: 0x12F8708
    private void Push_Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect(IntPtr L, Oz.Framework.NetworkModule.Dispatcher.DgtDisconnect o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F8780 (null callback: 0x23EF088)
    public Oz.Framework.NetworkModule.Dispatcher.DgtServerError Oz_Framework_NetworkModule_Dispatcher_DgtServerError(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            Oz_Framework_NetworkModule_Dispatcher_DgtServerError_Event e = new Oz_Framework_NetworkModule_Dispatcher_DgtServerError_Event(func, self);
            Oz.Framework.NetworkModule.Dispatcher.DgtServerError d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Oz_Framework_NetworkModule_Dispatcher_DgtServerError_Event e = new Oz_Framework_NetworkModule_Dispatcher_DgtServerError_Event(func);
            Oz.Framework.NetworkModule.Dispatcher.DgtServerError d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F8908
    private bool Check_Oz_Framework_NetworkModule_Dispatcher_DgtServerError(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Oz.Framework.NetworkModule.Dispatcher.DgtServerError), L, pos);
    }

    // RVA: 0x12F89C4
    private void Push_Oz_Framework_NetworkModule_Dispatcher_DgtServerError(IntPtr L, Oz.Framework.NetworkModule.Dispatcher.DgtServerError o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F8A3C (null callback: 0x23EF08C)
    public Oz.Framework.NetworkModule.Dispatcher.DgtMessage Oz_Framework_NetworkModule_Dispatcher_DgtMessage(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            Oz_Framework_NetworkModule_Dispatcher_DgtMessage_Event e = new Oz_Framework_NetworkModule_Dispatcher_DgtMessage_Event(func, self);
            Oz.Framework.NetworkModule.Dispatcher.DgtMessage d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Oz_Framework_NetworkModule_Dispatcher_DgtMessage_Event e = new Oz_Framework_NetworkModule_Dispatcher_DgtMessage_Event(func);
            Oz.Framework.NetworkModule.Dispatcher.DgtMessage d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F8BC4
    private bool Check_Oz_Framework_NetworkModule_Dispatcher_DgtMessage(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Oz.Framework.NetworkModule.Dispatcher.DgtMessage), L, pos);
    }

    // RVA: 0x12F8C80
    private void Push_Oz_Framework_NetworkModule_Dispatcher_DgtMessage(IntPtr L, Oz.Framework.NetworkModule.Dispatcher.DgtMessage o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F8CF8 (null callback: 0x23EF090)
    public Oz.Framework.NetworkModule.Dispatcher.CshapreMessage Oz_Framework_NetworkModule_Dispatcher_CshapreMessage(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            Oz_Framework_NetworkModule_Dispatcher_CshapreMessage_Event e = new Oz_Framework_NetworkModule_Dispatcher_CshapreMessage_Event(func, self);
            Oz.Framework.NetworkModule.Dispatcher.CshapreMessage d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Oz_Framework_NetworkModule_Dispatcher_CshapreMessage_Event e = new Oz_Framework_NetworkModule_Dispatcher_CshapreMessage_Event(func);
            Oz.Framework.NetworkModule.Dispatcher.CshapreMessage d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F8E80
    private bool Check_Oz_Framework_NetworkModule_Dispatcher_CshapreMessage(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Oz.Framework.NetworkModule.Dispatcher.CshapreMessage), L, pos);
    }

    // RVA: 0x12F8F3C
    private void Push_Oz_Framework_NetworkModule_Dispatcher_CshapreMessage(IntPtr L, Oz.Framework.NetworkModule.Dispatcher.CshapreMessage o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F8FB4 (null callback: 0x23EF094)
    public System.Action<int, string, string> System_Action_int_string_string(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => { };
        }

        if (flag)
        {
            System_Action_int_string_string_Event e = new System_Action_int_string_string_Event(func, self);
            System.Action<int, string, string> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_int_string_string_Event e = new System_Action_int_string_string_Event(func);
            System.Action<int, string, string> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F914C
    private bool Check_System_Action_int_string_string(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<int, string, string>), L, pos);
    }

    // RVA: 0x12F9208
    private void Push_System_Action_int_string_string(IntPtr L, System.Action<int, string, string> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F9280 (null callback: 0x23EF098)
    public System.Action<UnityEngine.Texture2D> System_Action_UnityEngine_Texture2D(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_Texture2D_Event e = new System_Action_UnityEngine_Texture2D_Event(func, self);
            System.Action<UnityEngine.Texture2D> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_Texture2D_Event e = new System_Action_UnityEngine_Texture2D_Event(func);
            System.Action<UnityEngine.Texture2D> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F9418
    private bool Check_System_Action_UnityEngine_Texture2D(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.Texture2D>), L, pos);
    }

    // RVA: 0x12F94D4
    private void Push_System_Action_UnityEngine_Texture2D(IntPtr L, System.Action<UnityEngine.Texture2D> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F954C (null callback: 0x23EF09C)
    public UnityEngine.Events.UnityAction<UnityEngine.Vector2> UnityEngine_Events_UnityAction_UnityEngine_Vector2(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_UnityEngine_Vector2_Event e = new UnityEngine_Events_UnityAction_UnityEngine_Vector2_Event(func, self);
            UnityEngine.Events.UnityAction<UnityEngine.Vector2> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_UnityEngine_Vector2_Event e = new UnityEngine_Events_UnityAction_UnityEngine_Vector2_Event(func);
            UnityEngine.Events.UnityAction<UnityEngine.Vector2> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F96E4
    private bool Check_UnityEngine_Events_UnityAction_UnityEngine_Vector2(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<UnityEngine.Vector2>), L, pos);
    }

    // RVA: 0x12F97A0
    private void Push_UnityEngine_Events_UnityAction_UnityEngine_Vector2(IntPtr L, UnityEngine.Events.UnityAction<UnityEngine.Vector2> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F9818 (null callback: 0x23EF0A0)
    public UnityEngine.UI.InputField.OnValidateInput UnityEngine_UI_InputField_OnValidateInput(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => default;
        }

        if (flag)
        {
            UnityEngine_UI_InputField_OnValidateInput_Event e = new UnityEngine_UI_InputField_OnValidateInput_Event(func, self);
            UnityEngine.UI.InputField.OnValidateInput d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_UI_InputField_OnValidateInput_Event e = new UnityEngine_UI_InputField_OnValidateInput_Event(func);
            UnityEngine.UI.InputField.OnValidateInput d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F99A0
    private bool Check_UnityEngine_UI_InputField_OnValidateInput(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.UI.InputField.OnValidateInput), L, pos);
    }

    // RVA: 0x12F9A5C
    private void Push_UnityEngine_UI_InputField_OnValidateInput(IntPtr L, UnityEngine.UI.InputField.OnValidateInput o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F9AD4 (null callback: 0x23EF0A8)
    public UnityEngine.Events.UnityAction<string> UnityEngine_Events_UnityAction_string(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_string_Event e = new UnityEngine_Events_UnityAction_string_Event(func, self);
            UnityEngine.Events.UnityAction<string> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_string_Event e = new UnityEngine_Events_UnityAction_string_Event(func);
            UnityEngine.Events.UnityAction<string> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F9C6C
    private bool Check_UnityEngine_Events_UnityAction_string(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<string>), L, pos);
    }

    // RVA: 0x12F9D28
    private void Push_UnityEngine_Events_UnityAction_string(IntPtr L, UnityEngine.Events.UnityAction<string> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12F9DA0 (null callback: 0x23EF0AC)
    public UnityEngine.Events.UnityAction<float> UnityEngine_Events_UnityAction_float(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_float_Event e = new UnityEngine_Events_UnityAction_float_Event(func, self);
            UnityEngine.Events.UnityAction<float> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_float_Event e = new UnityEngine_Events_UnityAction_float_Event(func);
            UnityEngine.Events.UnityAction<float> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12F9F38
    private bool Check_UnityEngine_Events_UnityAction_float(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<float>), L, pos);
    }

    // RVA: 0x12F9FF4
    private void Push_UnityEngine_Events_UnityAction_float(IntPtr L, UnityEngine.Events.UnityAction<float> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FA06C (null callback: 0x23EF0B0)
    public System.Action<TMPro.TMP_TextInfo> System_Action_TMPro_TMP_TextInfo(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_TMPro_TMP_TextInfo_Event e = new System_Action_TMPro_TMP_TextInfo_Event(func, self);
            System.Action<TMPro.TMP_TextInfo> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_TMPro_TMP_TextInfo_Event e = new System_Action_TMPro_TMP_TextInfo_Event(func);
            System.Action<TMPro.TMP_TextInfo> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FA204
    private bool Check_System_Action_TMPro_TMP_TextInfo(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<TMPro.TMP_TextInfo>), L, pos);
    }

    // RVA: 0x12FA2C0
    private void Push_System_Action_TMPro_TMP_TextInfo(IntPtr L, System.Action<TMPro.TMP_TextInfo> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FA338 (null callback: 0x23EF0B4)
    public System.Action<UnityEngine.EventSystems.PointerEventData> System_Action_UnityEngine_EventSystems_PointerEventData(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_EventSystems_PointerEventData_Event e = new System_Action_UnityEngine_EventSystems_PointerEventData_Event(func, self);
            System.Action<UnityEngine.EventSystems.PointerEventData> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_EventSystems_PointerEventData_Event e = new System_Action_UnityEngine_EventSystems_PointerEventData_Event(func);
            System.Action<UnityEngine.EventSystems.PointerEventData> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FA4D0
    private bool Check_System_Action_UnityEngine_EventSystems_PointerEventData(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.EventSystems.PointerEventData>), L, pos);
    }

    // RVA: 0x12FA58C
    private void Push_System_Action_UnityEngine_EventSystems_PointerEventData(IntPtr L, System.Action<UnityEngine.EventSystems.PointerEventData> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FA604 (null callback: 0x23EF0B8)
    public System.Action<UnityEngine.GameObject, UnityEngine.GameObject> System_Action_UnityEngine_GameObject_UnityEngine_GameObject(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_GameObject_UnityEngine_GameObject_Event e = new System_Action_UnityEngine_GameObject_UnityEngine_GameObject_Event(func, self);
            System.Action<UnityEngine.GameObject, UnityEngine.GameObject> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_GameObject_UnityEngine_GameObject_Event e = new System_Action_UnityEngine_GameObject_UnityEngine_GameObject_Event(func);
            System.Action<UnityEngine.GameObject, UnityEngine.GameObject> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FA79C
    private bool Check_System_Action_UnityEngine_GameObject_UnityEngine_GameObject(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.GameObject, UnityEngine.GameObject>), L, pos);
    }

    // RVA: 0x12FA858
    private void Push_System_Action_UnityEngine_GameObject_UnityEngine_GameObject(IntPtr L, System.Action<UnityEngine.GameObject, UnityEngine.GameObject> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FA8D0 (null callback: 0x23EF0BC)
    public UISelector.OnChanged UISelector_OnChanged(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UISelector_OnChanged_Event e = new UISelector_OnChanged_Event(func, self);
            UISelector.OnChanged d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UISelector_OnChanged_Event e = new UISelector_OnChanged_Event(func);
            UISelector.OnChanged d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FAA58
    private bool Check_UISelector_OnChanged(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UISelector.OnChanged), L, pos);
    }

    // RVA: 0x12FAB14
    private void Push_UISelector_OnChanged(IntPtr L, UISelector.OnChanged o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FAB8C (null callback: 0x23EF0C0)
    public UISelectorSpecialEdition.OnChanged UISelectorSpecialEdition_OnChanged(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UISelectorSpecialEdition_OnChanged_Event e = new UISelectorSpecialEdition_OnChanged_Event(func, self);
            UISelectorSpecialEdition.OnChanged d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UISelectorSpecialEdition_OnChanged_Event e = new UISelectorSpecialEdition_OnChanged_Event(func);
            UISelectorSpecialEdition.OnChanged d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FAD14
    private bool Check_UISelectorSpecialEdition_OnChanged(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UISelectorSpecialEdition.OnChanged), L, pos);
    }

    // RVA: 0x12FADD0
    private void Push_UISelectorSpecialEdition_OnChanged(IntPtr L, UISelectorSpecialEdition.OnChanged o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FAE48 (null callback: 0x23EF0C4)
    public UISelectorObject.RefreshDelegate UISelectorObject_RefreshDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UISelectorObject_RefreshDelegate_Event e = new UISelectorObject_RefreshDelegate_Event(func, self);
            UISelectorObject.RefreshDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UISelectorObject_RefreshDelegate_Event e = new UISelectorObject_RefreshDelegate_Event(func);
            UISelectorObject.RefreshDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FAFD0
    private bool Check_UISelectorObject_RefreshDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UISelectorObject.RefreshDelegate), L, pos);
    }

    // RVA: 0x12FB08C
    private void Push_UISelectorObject_RefreshDelegate(IntPtr L, UISelectorObject.RefreshDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FB104 (null callback: 0x23EF0C8)
    public UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool> UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool_Event e = new UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool_Event(func, self);
            UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool_Event e = new UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool_Event(func);
            UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FB29C
    private bool Check_UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool>), L, pos);
    }

    // RVA: 0x12FB358
    private void Push_UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool(IntPtr L, UnityEngine.Events.UnityAction<UILoopScrollViewItem, bool> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FB3D0 (null callback: 0x23EF0CC)
    public UnityEngine.Events.UnityAction<UILoopScrollViewItem> UnityEngine_Events_UnityAction_UILoopScrollViewItem(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_UILoopScrollViewItem_Event e = new UnityEngine_Events_UnityAction_UILoopScrollViewItem_Event(func, self);
            UnityEngine.Events.UnityAction<UILoopScrollViewItem> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_UILoopScrollViewItem_Event e = new UnityEngine_Events_UnityAction_UILoopScrollViewItem_Event(func);
            UnityEngine.Events.UnityAction<UILoopScrollViewItem> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FB568
    private bool Check_UnityEngine_Events_UnityAction_UILoopScrollViewItem(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<UILoopScrollViewItem>), L, pos);
    }

    // RVA: 0x12FB624
    private void Push_UnityEngine_Events_UnityAction_UILoopScrollViewItem(IntPtr L, UnityEngine.Events.UnityAction<UILoopScrollViewItem> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FB69C (null callback: 0x23EF0D0)
    public UIScrollTest.OnChanged UIScrollTest_OnChanged(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UIScrollTest_OnChanged_Event e = new UIScrollTest_OnChanged_Event(func, self);
            UIScrollTest.OnChanged d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UIScrollTest_OnChanged_Event e = new UIScrollTest_OnChanged_Event(func);
            UIScrollTest.OnChanged d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FB824
    private bool Check_UIScrollTest_OnChanged(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UIScrollTest.OnChanged), L, pos);
    }

    // RVA: 0x12FB8E0
    private void Push_UIScrollTest_OnChanged(IntPtr L, UIScrollTest.OnChanged o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FB958 (null callback: 0x23EF0D4)
    public UIPointDiscover.OnDiscover UIPointDiscover_OnDiscover(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return () => { };
        }

        if (flag)
        {
            UIPointDiscover_OnDiscover_Event e = new UIPointDiscover_OnDiscover_Event(func, self);
            UIPointDiscover.OnDiscover d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UIPointDiscover_OnDiscover_Event e = new UIPointDiscover_OnDiscover_Event(func);
            UIPointDiscover.OnDiscover d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FBAE0
    private bool Check_UIPointDiscover_OnDiscover(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UIPointDiscover.OnDiscover), L, pos);
    }

    // RVA: 0x12FBB9C
    private void Push_UIPointDiscover_OnDiscover(IntPtr L, UIPointDiscover.OnDiscover o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FBC14 (null callback: 0x23EF0D8)
    public System.Action<int, int> System_Action_int_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            System_Action_int_int_Event e = new System_Action_int_int_Event(func, self);
            System.Action<int, int> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_int_int_Event e = new System_Action_int_int_Event(func);
            System.Action<int, int> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FBDAC
    private bool Check_System_Action_int_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<int, int>), L, pos);
    }

    // RVA: 0x12FBE68
    private void Push_System_Action_int_int(IntPtr L, System.Action<int, int> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FBEE0 (null callback: 0x23EF0DC)
    public System.Action<RedDotNode> System_Action_RedDotNode(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_RedDotNode_Event e = new System_Action_RedDotNode_Event(func, self);
            System.Action<RedDotNode> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_RedDotNode_Event e = new System_Action_RedDotNode_Event(func);
            System.Action<RedDotNode> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FC078
    private bool Check_System_Action_RedDotNode(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<RedDotNode>), L, pos);
    }

    // RVA: 0x12FC134
    private void Push_System_Action_RedDotNode(IntPtr L, System.Action<RedDotNode> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FC1AC (null callback: 0x23EF0E0)
    public System.Predicate<Oz.Framework.NetworkModule.SerDistrict> System_Predicate_Oz_Framework_NetworkModule_SerDistrict(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_Oz_Framework_NetworkModule_SerDistrict_Event e = new System_Predicate_Oz_Framework_NetworkModule_SerDistrict_Event(func, self);
            System.Predicate<Oz.Framework.NetworkModule.SerDistrict> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_Oz_Framework_NetworkModule_SerDistrict_Event e = new System_Predicate_Oz_Framework_NetworkModule_SerDistrict_Event(func);
            System.Predicate<Oz.Framework.NetworkModule.SerDistrict> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FC344
    private bool Check_System_Predicate_Oz_Framework_NetworkModule_SerDistrict(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<Oz.Framework.NetworkModule.SerDistrict>), L, pos);
    }

    // RVA: 0x12FC400
    private void Push_System_Predicate_Oz_Framework_NetworkModule_SerDistrict(IntPtr L, System.Predicate<Oz.Framework.NetworkModule.SerDistrict> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FC478 (null callback: 0x23EF0E8)
    public System.Action<Oz.Framework.NetworkModule.SerDistrict> System_Action_Oz_Framework_NetworkModule_SerDistrict(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Oz_Framework_NetworkModule_SerDistrict_Event e = new System_Action_Oz_Framework_NetworkModule_SerDistrict_Event(func, self);
            System.Action<Oz.Framework.NetworkModule.SerDistrict> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Oz_Framework_NetworkModule_SerDistrict_Event e = new System_Action_Oz_Framework_NetworkModule_SerDistrict_Event(func);
            System.Action<Oz.Framework.NetworkModule.SerDistrict> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FC610
    private bool Check_System_Action_Oz_Framework_NetworkModule_SerDistrict(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Oz.Framework.NetworkModule.SerDistrict>), L, pos);
    }

    // RVA: 0x12FC6CC
    private void Push_System_Action_Oz_Framework_NetworkModule_SerDistrict(IntPtr L, System.Action<Oz.Framework.NetworkModule.SerDistrict> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FC744 (null callback: 0x23EF0EC)
    public System.Comparison<Oz.Framework.NetworkModule.SerDistrict> System_Comparison_Oz_Framework_NetworkModule_SerDistrict(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_Oz_Framework_NetworkModule_SerDistrict_Event e = new System_Comparison_Oz_Framework_NetworkModule_SerDistrict_Event(func, self);
            System.Comparison<Oz.Framework.NetworkModule.SerDistrict> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_Oz_Framework_NetworkModule_SerDistrict_Event e = new System_Comparison_Oz_Framework_NetworkModule_SerDistrict_Event(func);
            System.Comparison<Oz.Framework.NetworkModule.SerDistrict> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FC8DC
    private bool Check_System_Comparison_Oz_Framework_NetworkModule_SerDistrict(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<Oz.Framework.NetworkModule.SerDistrict>), L, pos);
    }

    // RVA: 0x12FC998
    private void Push_System_Comparison_Oz_Framework_NetworkModule_SerDistrict(IntPtr L, System.Comparison<Oz.Framework.NetworkModule.SerDistrict> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FCA10 (null callback: 0x23EF0F4)
    public System.Predicate<Oz.Framework.NetworkModule.SerList> System_Predicate_Oz_Framework_NetworkModule_SerList(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_Oz_Framework_NetworkModule_SerList_Event e = new System_Predicate_Oz_Framework_NetworkModule_SerList_Event(func, self);
            System.Predicate<Oz.Framework.NetworkModule.SerList> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_Oz_Framework_NetworkModule_SerList_Event e = new System_Predicate_Oz_Framework_NetworkModule_SerList_Event(func);
            System.Predicate<Oz.Framework.NetworkModule.SerList> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FCBA8
    private bool Check_System_Predicate_Oz_Framework_NetworkModule_SerList(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<Oz.Framework.NetworkModule.SerList>), L, pos);
    }

    // RVA: 0x12FCC64
    private void Push_System_Predicate_Oz_Framework_NetworkModule_SerList(IntPtr L, System.Predicate<Oz.Framework.NetworkModule.SerList> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FCCDC (null callback: 0x23EF0FC)
    public System.Action<Oz.Framework.NetworkModule.SerList> System_Action_Oz_Framework_NetworkModule_SerList(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Oz_Framework_NetworkModule_SerList_Event e = new System_Action_Oz_Framework_NetworkModule_SerList_Event(func, self);
            System.Action<Oz.Framework.NetworkModule.SerList> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Oz_Framework_NetworkModule_SerList_Event e = new System_Action_Oz_Framework_NetworkModule_SerList_Event(func);
            System.Action<Oz.Framework.NetworkModule.SerList> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FCE74
    private bool Check_System_Action_Oz_Framework_NetworkModule_SerList(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Oz.Framework.NetworkModule.SerList>), L, pos);
    }

    // RVA: 0x12FCF30
    private void Push_System_Action_Oz_Framework_NetworkModule_SerList(IntPtr L, System.Action<Oz.Framework.NetworkModule.SerList> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FCFA8 (null callback: 0x23EF100)
    public System.Comparison<Oz.Framework.NetworkModule.SerList> System_Comparison_Oz_Framework_NetworkModule_SerList(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_Oz_Framework_NetworkModule_SerList_Event e = new System_Comparison_Oz_Framework_NetworkModule_SerList_Event(func, self);
            System.Comparison<Oz.Framework.NetworkModule.SerList> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_Oz_Framework_NetworkModule_SerList_Event e = new System_Comparison_Oz_Framework_NetworkModule_SerList_Event(func);
            System.Comparison<Oz.Framework.NetworkModule.SerList> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FD140
    private bool Check_System_Comparison_Oz_Framework_NetworkModule_SerList(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<Oz.Framework.NetworkModule.SerList>), L, pos);
    }

    // RVA: 0x12FD1FC
    private void Push_System_Comparison_Oz_Framework_NetworkModule_SerList(IntPtr L, System.Comparison<Oz.Framework.NetworkModule.SerList> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FD274 (null callback: 0x23EF108)
    public System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail> System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail_Event e = new System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail_Event(func, self);
            System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail_Event e = new System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail_Event(func);
            System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FD40C
    private bool Check_System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail>), L, pos);
    }

    // RVA: 0x12FD4C8
    private void Push_System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L, System.Predicate<Oz.Framework.NetworkModule.WebNoticeDetail> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FD540 (null callback: 0x23EF110)
    public System.Action<Oz.Framework.NetworkModule.WebNoticeDetail> System_Action_Oz_Framework_NetworkModule_WebNoticeDetail(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Oz_Framework_NetworkModule_WebNoticeDetail_Event e = new System_Action_Oz_Framework_NetworkModule_WebNoticeDetail_Event(func, self);
            System.Action<Oz.Framework.NetworkModule.WebNoticeDetail> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Oz_Framework_NetworkModule_WebNoticeDetail_Event e = new System_Action_Oz_Framework_NetworkModule_WebNoticeDetail_Event(func);
            System.Action<Oz.Framework.NetworkModule.WebNoticeDetail> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FD6D8
    private bool Check_System_Action_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Oz.Framework.NetworkModule.WebNoticeDetail>), L, pos);
    }

    // RVA: 0x12FD794
    private void Push_System_Action_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L, System.Action<Oz.Framework.NetworkModule.WebNoticeDetail> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FD80C (null callback: 0x23EF114)
    public System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail> System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail_Event e = new System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail_Event(func, self);
            System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail_Event e = new System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail_Event(func);
            System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FD9A4
    private bool Check_System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail>), L, pos);
    }

    // RVA: 0x12FDA60
    private void Push_System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail(IntPtr L, System.Comparison<Oz.Framework.NetworkModule.WebNoticeDetail> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FDAD8 (null callback: 0x23EF11C)
    public UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool> UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool_Event e = new UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool_Event(func, self);
            UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool_Event e = new UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool_Event(func);
            UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FDC70
    private bool Check_UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool>), L, pos);
    }

    // RVA: 0x12FDD2C
    private void Push_UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool(IntPtr L, UnityEngine.Events.UnityAction<System.Collections.Generic.List<int>, bool> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FDDA4 (null callback: 0x23EF120)
    public Gesture.EventHandler Gesture_EventHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            Gesture_EventHandler_Event e = new Gesture_EventHandler_Event(func, self);
            Gesture.EventHandler d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Gesture_EventHandler_Event e = new Gesture_EventHandler_Event(func);
            Gesture.EventHandler d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FDF2C
    private bool Check_Gesture_EventHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Gesture.EventHandler), L, pos);
    }

    // RVA: 0x12FDFE8
    private void Push_Gesture_EventHandler(IntPtr L, Gesture.EventHandler o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FE060 (null callback: 0x23EF124)
    public System.Action<System.Collections.Generic.Dictionary<string, string>> System_Action_System_Collections_Generic_Dictionary_string_string(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_System_Collections_Generic_Dictionary_string_string_Event e = new System_Action_System_Collections_Generic_Dictionary_string_string_Event(func, self);
            System.Action<System.Collections.Generic.Dictionary<string, string>> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_System_Collections_Generic_Dictionary_string_string_Event e = new System_Action_System_Collections_Generic_Dictionary_string_string_Event(func);
            System.Action<System.Collections.Generic.Dictionary<string, string>> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FE1F8
    private bool Check_System_Action_System_Collections_Generic_Dictionary_string_string(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<System.Collections.Generic.Dictionary<string, string>>), L, pos);
    }

    // RVA: 0x12FE2B4
    private void Push_System_Action_System_Collections_Generic_Dictionary_string_string(IntPtr L, System.Action<System.Collections.Generic.Dictionary<string, string>> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FE32C (null callback: 0x23EF128)
    public System.Action<Jackpot.Billing.QueryError> System_Action_Jackpot_Billing_QueryError(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Jackpot_Billing_QueryError_Event e = new System_Action_Jackpot_Billing_QueryError_Event(func, self);
            System.Action<Jackpot.Billing.QueryError> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Jackpot_Billing_QueryError_Event e = new System_Action_Jackpot_Billing_QueryError_Event(func);
            System.Action<Jackpot.Billing.QueryError> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FE4C4
    private bool Check_System_Action_Jackpot_Billing_QueryError(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Jackpot.Billing.QueryError>), L, pos);
    }

    // RVA: 0x12FE580
    private void Push_System_Action_Jackpot_Billing_QueryError(IntPtr L, System.Action<Jackpot.Billing.QueryError> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FE5F8 (null callback: 0x23EF12C)
    public System.Action<string, string, string, string, System.Action, System.Action<string, int>> System_Action_string_string_string_string_System_Action_System_Action_string_int(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2, param3, param4, param5) => { };
        }

        if (flag)
        {
            System_Action_string_string_string_string_System_Action_System_Action_string_int_Event e = new System_Action_string_string_string_string_System_Action_System_Action_string_int_Event(func, self);
            System.Action<string, string, string, string, System.Action, System.Action<string, int>> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_string_string_string_string_System_Action_System_Action_string_int_Event e = new System_Action_string_string_string_string_System_Action_System_Action_string_int_Event(func);
            System.Action<string, string, string, string, System.Action, System.Action<string, int>> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FE790
    private bool Check_System_Action_string_string_string_string_System_Action_System_Action_string_int(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<string, string, string, string, System.Action, System.Action<string, int>>), L, pos);
    }

    // RVA: 0x12FE84C
    private void Push_System_Action_string_string_string_string_System_Action_System_Action_string_int(IntPtr L, System.Action<string, string, string, string, System.Action, System.Action<string, int>> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FE8C4 (null callback: 0x23EF130)
    public System.Action<Jackpot.Billing.PurchaseSuccessTypes> System_Action_Jackpot_Billing_PurchaseSuccessTypes(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Jackpot_Billing_PurchaseSuccessTypes_Event e = new System_Action_Jackpot_Billing_PurchaseSuccessTypes_Event(func, self);
            System.Action<Jackpot.Billing.PurchaseSuccessTypes> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Jackpot_Billing_PurchaseSuccessTypes_Event e = new System_Action_Jackpot_Billing_PurchaseSuccessTypes_Event(func);
            System.Action<Jackpot.Billing.PurchaseSuccessTypes> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FEA5C
    private bool Check_System_Action_Jackpot_Billing_PurchaseSuccessTypes(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Jackpot.Billing.PurchaseSuccessTypes>), L, pos);
    }

    // RVA: 0x12FEB18
    private void Push_System_Action_Jackpot_Billing_PurchaseSuccessTypes(IntPtr L, System.Action<Jackpot.Billing.PurchaseSuccessTypes> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FEB90 (null callback: 0x23EF134)
    public System.Action<Jackpot.Billing.PurchaseError> System_Action_Jackpot_Billing_PurchaseError(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Jackpot_Billing_PurchaseError_Event e = new System_Action_Jackpot_Billing_PurchaseError_Event(func, self);
            System.Action<Jackpot.Billing.PurchaseError> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Jackpot_Billing_PurchaseError_Event e = new System_Action_Jackpot_Billing_PurchaseError_Event(func);
            System.Action<Jackpot.Billing.PurchaseError> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FED28
    private bool Check_System_Action_Jackpot_Billing_PurchaseError(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Jackpot.Billing.PurchaseError>), L, pos);
    }

    // RVA: 0x12FEDE4
    private void Push_System_Action_Jackpot_Billing_PurchaseError(IntPtr L, System.Action<Jackpot.Billing.PurchaseError> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FEE5C (null callback: 0x23EF138)
    public System.Action<Jackpot.Billing.PrePurchaseProduct> System_Action_Jackpot_Billing_PrePurchaseProduct(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_Jackpot_Billing_PrePurchaseProduct_Event e = new System_Action_Jackpot_Billing_PrePurchaseProduct_Event(func, self);
            System.Action<Jackpot.Billing.PrePurchaseProduct> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_Jackpot_Billing_PrePurchaseProduct_Event e = new System_Action_Jackpot_Billing_PrePurchaseProduct_Event(func);
            System.Action<Jackpot.Billing.PrePurchaseProduct> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FEFF4
    private bool Check_System_Action_Jackpot_Billing_PrePurchaseProduct(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<Jackpot.Billing.PrePurchaseProduct>), L, pos);
    }

    // RVA: 0x12FF0B0
    private void Push_System_Action_Jackpot_Billing_PrePurchaseProduct(IntPtr L, System.Action<Jackpot.Billing.PrePurchaseProduct> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FF128 (null callback: 0x23EF13C)
    public System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer> System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer_Event e = new System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer_Event(func, self);
            System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer_Event e = new System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer_Event(func);
            System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FF2C0
    private bool Check_System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer>), L, pos);
    }

    // RVA: 0x12FF37C
    private void Push_System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer(IntPtr L, System.Action<SeanLib.PostProcessV2.SeanPostProcessLayer> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FF3F4 (null callback: 0x23EF140)
    public System.Action<ReferenceObject, ReferenceObject> System_Action_ReferenceObject_ReferenceObject(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            System_Action_ReferenceObject_ReferenceObject_Event e = new System_Action_ReferenceObject_ReferenceObject_Event(func, self);
            System.Action<ReferenceObject, ReferenceObject> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_ReferenceObject_ReferenceObject_Event e = new System_Action_ReferenceObject_ReferenceObject_Event(func);
            System.Action<ReferenceObject, ReferenceObject> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FF58C
    private bool Check_System_Action_ReferenceObject_ReferenceObject(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<ReferenceObject, ReferenceObject>), L, pos);
    }

    // RVA: 0x12FF648
    private void Push_System_Action_ReferenceObject_ReferenceObject(IntPtr L, System.Action<ReferenceObject, ReferenceObject> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FF6C0 (null callback: 0x23EF144)
    public System.Action<PlatfromLinkState> System_Action_PlatfromLinkState(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_PlatfromLinkState_Event e = new System_Action_PlatfromLinkState_Event(func, self);
            System.Action<PlatfromLinkState> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_PlatfromLinkState_Event e = new System_Action_PlatfromLinkState_Event(func);
            System.Action<PlatfromLinkState> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FF858
    private bool Check_System_Action_PlatfromLinkState(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<PlatfromLinkState>), L, pos);
    }

    // RVA: 0x12FF914
    private void Push_System_Action_PlatfromLinkState(IntPtr L, System.Action<PlatfromLinkState> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FF98C (null callback: 0x23EF148)
    public System.Action<System.Action> System_Action_System_Action(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_System_Action_Event e = new System_Action_System_Action_Event(func, self);
            System.Action<System.Action> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_System_Action_Event e = new System_Action_System_Action_Event(func);
            System.Action<System.Action> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FFB24
    private bool Check_System_Action_System_Action(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<System.Action>), L, pos);
    }

    // RVA: 0x12FFBE0
    private void Push_System_Action_System_Action(IntPtr L, System.Action<System.Action> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FFC58 (null callback: 0x23EF14C)
    public UnityEngine.Video.VideoPlayer.EventHandler UnityEngine_Video_VideoPlayer_EventHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UnityEngine_Video_VideoPlayer_EventHandler_Event e = new UnityEngine_Video_VideoPlayer_EventHandler_Event(func, self);
            UnityEngine.Video.VideoPlayer.EventHandler d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Video_VideoPlayer_EventHandler_Event e = new UnityEngine_Video_VideoPlayer_EventHandler_Event(func);
            UnityEngine.Video.VideoPlayer.EventHandler d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x12FFDE0
    private bool Check_UnityEngine_Video_VideoPlayer_EventHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Video.VideoPlayer.EventHandler), L, pos);
    }

    // RVA: 0x12FFE9C
    private void Push_UnityEngine_Video_VideoPlayer_EventHandler(IntPtr L, UnityEngine.Video.VideoPlayer.EventHandler o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x12FFF14 (null callback: 0x23EF150)
    public UnityEngine.Video.VideoPlayer.ErrorEventHandler UnityEngine_Video_VideoPlayer_ErrorEventHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_Video_VideoPlayer_ErrorEventHandler_Event e = new UnityEngine_Video_VideoPlayer_ErrorEventHandler_Event(func, self);
            UnityEngine.Video.VideoPlayer.ErrorEventHandler d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Video_VideoPlayer_ErrorEventHandler_Event e = new UnityEngine_Video_VideoPlayer_ErrorEventHandler_Event(func);
            UnityEngine.Video.VideoPlayer.ErrorEventHandler d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x130009C
    private bool Check_UnityEngine_Video_VideoPlayer_ErrorEventHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Video.VideoPlayer.ErrorEventHandler), L, pos);
    }

    // RVA: 0x1300158
    private void Push_UnityEngine_Video_VideoPlayer_ErrorEventHandler(IntPtr L, UnityEngine.Video.VideoPlayer.ErrorEventHandler o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x13001D0 (null callback: 0x23EF154)
    public UnityEngine.Video.VideoPlayer.TimeEventHandler UnityEngine_Video_VideoPlayer_TimeEventHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_Video_VideoPlayer_TimeEventHandler_Event e = new UnityEngine_Video_VideoPlayer_TimeEventHandler_Event(func, self);
            UnityEngine.Video.VideoPlayer.TimeEventHandler d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Video_VideoPlayer_TimeEventHandler_Event e = new UnityEngine_Video_VideoPlayer_TimeEventHandler_Event(func);
            UnityEngine.Video.VideoPlayer.TimeEventHandler d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1300358
    private bool Check_UnityEngine_Video_VideoPlayer_TimeEventHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Video.VideoPlayer.TimeEventHandler), L, pos);
    }

    // RVA: 0x1300414
    private void Push_UnityEngine_Video_VideoPlayer_TimeEventHandler(IntPtr L, UnityEngine.Video.VideoPlayer.TimeEventHandler o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x130048C (null callback: 0x23EF158)
    public UnityEngine.Video.VideoPlayer.FrameReadyEventHandler UnityEngine_Video_VideoPlayer_FrameReadyEventHandler(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UnityEngine_Video_VideoPlayer_FrameReadyEventHandler_Event e = new UnityEngine_Video_VideoPlayer_FrameReadyEventHandler_Event(func, self);
            UnityEngine.Video.VideoPlayer.FrameReadyEventHandler d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UnityEngine_Video_VideoPlayer_FrameReadyEventHandler_Event e = new UnityEngine_Video_VideoPlayer_FrameReadyEventHandler_Event(func);
            UnityEngine.Video.VideoPlayer.FrameReadyEventHandler d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1300614
    private bool Check_UnityEngine_Video_VideoPlayer_FrameReadyEventHandler(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UnityEngine.Video.VideoPlayer.FrameReadyEventHandler), L, pos);
    }

    // RVA: 0x13006D0
    private void Push_UnityEngine_Video_VideoPlayer_FrameReadyEventHandler(IntPtr L, UnityEngine.Video.VideoPlayer.FrameReadyEventHandler o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1300748 (null callback: 0x23EF15C)
    public UniWebView.PageStartedDelegate UniWebView_PageStartedDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UniWebView_PageStartedDelegate_Event e = new UniWebView_PageStartedDelegate_Event(func, self);
            UniWebView.PageStartedDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_PageStartedDelegate_Event e = new UniWebView_PageStartedDelegate_Event(func);
            UniWebView.PageStartedDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x13008D0
    private bool Check_UniWebView_PageStartedDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.PageStartedDelegate), L, pos);
    }

    // RVA: 0x130098C
    private void Push_UniWebView_PageStartedDelegate(IntPtr L, UniWebView.PageStartedDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1300A04 (null callback: 0x23EF160)
    public UniWebView.PageFinishedDelegate UniWebView_PageFinishedDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => { };
        }

        if (flag)
        {
            UniWebView_PageFinishedDelegate_Event e = new UniWebView_PageFinishedDelegate_Event(func, self);
            UniWebView.PageFinishedDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_PageFinishedDelegate_Event e = new UniWebView_PageFinishedDelegate_Event(func);
            UniWebView.PageFinishedDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1300B8C
    private bool Check_UniWebView_PageFinishedDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.PageFinishedDelegate), L, pos);
    }

    // RVA: 0x1300C48
    private void Push_UniWebView_PageFinishedDelegate(IntPtr L, UniWebView.PageFinishedDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1300CC0 (null callback: 0x23EF164)
    public UniWebView.PageErrorReceivedDelegate UniWebView_PageErrorReceivedDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => { };
        }

        if (flag)
        {
            UniWebView_PageErrorReceivedDelegate_Event e = new UniWebView_PageErrorReceivedDelegate_Event(func, self);
            UniWebView.PageErrorReceivedDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_PageErrorReceivedDelegate_Event e = new UniWebView_PageErrorReceivedDelegate_Event(func);
            UniWebView.PageErrorReceivedDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1300E48
    private bool Check_UniWebView_PageErrorReceivedDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.PageErrorReceivedDelegate), L, pos);
    }

    // RVA: 0x1300F04
    private void Push_UniWebView_PageErrorReceivedDelegate(IntPtr L, UniWebView.PageErrorReceivedDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1300F7C (null callback: 0x23EF168)
    public UniWebView.PageProgressChangedDelegate UniWebView_PageProgressChangedDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UniWebView_PageProgressChangedDelegate_Event e = new UniWebView_PageProgressChangedDelegate_Event(func, self);
            UniWebView.PageProgressChangedDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_PageProgressChangedDelegate_Event e = new UniWebView_PageProgressChangedDelegate_Event(func);
            UniWebView.PageProgressChangedDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1301104
    private bool Check_UniWebView_PageProgressChangedDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.PageProgressChangedDelegate), L, pos);
    }

    // RVA: 0x13011C0
    private void Push_UniWebView_PageProgressChangedDelegate(IntPtr L, UniWebView.PageProgressChangedDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1301238 (null callback: 0x23EF16C)
    public UniWebView.MessageReceivedDelegate UniWebView_MessageReceivedDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UniWebView_MessageReceivedDelegate_Event e = new UniWebView_MessageReceivedDelegate_Event(func, self);
            UniWebView.MessageReceivedDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_MessageReceivedDelegate_Event e = new UniWebView_MessageReceivedDelegate_Event(func);
            UniWebView.MessageReceivedDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x13013C0
    private bool Check_UniWebView_MessageReceivedDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.MessageReceivedDelegate), L, pos);
    }

    // RVA: 0x130147C
    private void Push_UniWebView_MessageReceivedDelegate(IntPtr L, UniWebView.MessageReceivedDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x13014F4 (null callback: 0x23EF170)
    public UniWebView.ShouldCloseDelegate UniWebView_ShouldCloseDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            UniWebView_ShouldCloseDelegate_Event e = new UniWebView_ShouldCloseDelegate_Event(func, self);
            UniWebView.ShouldCloseDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_ShouldCloseDelegate_Event e = new UniWebView_ShouldCloseDelegate_Event(func);
            UniWebView.ShouldCloseDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x130167C
    private bool Check_UniWebView_ShouldCloseDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.ShouldCloseDelegate), L, pos);
    }

    // RVA: 0x1301738
    private void Push_UniWebView_ShouldCloseDelegate(IntPtr L, UniWebView.ShouldCloseDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x13017B0 (null callback: 0x23EF178)
    public UniWebView.OrientationChangedDelegate UniWebView_OrientationChangedDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UniWebView_OrientationChangedDelegate_Event e = new UniWebView_OrientationChangedDelegate_Event(func, self);
            UniWebView.OrientationChangedDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_OrientationChangedDelegate_Event e = new UniWebView_OrientationChangedDelegate_Event(func);
            UniWebView.OrientationChangedDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1301938
    private bool Check_UniWebView_OrientationChangedDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.OrientationChangedDelegate), L, pos);
    }

    // RVA: 0x13019F4
    private void Push_UniWebView_OrientationChangedDelegate(IntPtr L, UniWebView.OrientationChangedDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1301A6C (null callback: 0x23EF17C)
    public UniWebView.OnWebContentProcessTerminatedDelegate UniWebView_OnWebContentProcessTerminatedDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            UniWebView_OnWebContentProcessTerminatedDelegate_Event e = new UniWebView_OnWebContentProcessTerminatedDelegate_Event(func, self);
            UniWebView.OnWebContentProcessTerminatedDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_OnWebContentProcessTerminatedDelegate_Event e = new UniWebView_OnWebContentProcessTerminatedDelegate_Event(func);
            UniWebView.OnWebContentProcessTerminatedDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1301BF4
    private bool Check_UniWebView_OnWebContentProcessTerminatedDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.OnWebContentProcessTerminatedDelegate), L, pos);
    }

    // RVA: 0x1301CB0
    private void Push_UniWebView_OnWebContentProcessTerminatedDelegate(IntPtr L, UniWebView.OnWebContentProcessTerminatedDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1301D28 (null callback: 0x23EF180)
    public UniWebView.MultipleWindowOpenedDelegate UniWebView_MultipleWindowOpenedDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UniWebView_MultipleWindowOpenedDelegate_Event e = new UniWebView_MultipleWindowOpenedDelegate_Event(func, self);
            UniWebView.MultipleWindowOpenedDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_MultipleWindowOpenedDelegate_Event e = new UniWebView_MultipleWindowOpenedDelegate_Event(func);
            UniWebView.MultipleWindowOpenedDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1301EB0
    private bool Check_UniWebView_MultipleWindowOpenedDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.MultipleWindowOpenedDelegate), L, pos);
    }

    // RVA: 0x1301F6C
    private void Push_UniWebView_MultipleWindowOpenedDelegate(IntPtr L, UniWebView.MultipleWindowOpenedDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1301FE4 (null callback: 0x23EF184)
    public UniWebView.MultipleWindowClosedDelegate UniWebView_MultipleWindowClosedDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            UniWebView_MultipleWindowClosedDelegate_Event e = new UniWebView_MultipleWindowClosedDelegate_Event(func, self);
            UniWebView.MultipleWindowClosedDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            UniWebView_MultipleWindowClosedDelegate_Event e = new UniWebView_MultipleWindowClosedDelegate_Event(func);
            UniWebView.MultipleWindowClosedDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x130216C
    private bool Check_UniWebView_MultipleWindowClosedDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(UniWebView.MultipleWindowClosedDelegate), L, pos);
    }

    // RVA: 0x1302228
    private void Push_UniWebView_MultipleWindowClosedDelegate(IntPtr L, UniWebView.MultipleWindowClosedDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x13022A0 (null callback: 0x23EF188)
    public System.Action<UniWebViewNativeResultPayload> System_Action_UniWebViewNativeResultPayload(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UniWebViewNativeResultPayload_Event e = new System_Action_UniWebViewNativeResultPayload_Event(func, self);
            System.Action<UniWebViewNativeResultPayload> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UniWebViewNativeResultPayload_Event e = new System_Action_UniWebViewNativeResultPayload_Event(func);
            System.Action<UniWebViewNativeResultPayload> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1302438
    private bool Check_System_Action_UniWebViewNativeResultPayload(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UniWebViewNativeResultPayload>), L, pos);
    }

    // RVA: 0x13024F4
    private void Push_System_Action_UniWebViewNativeResultPayload(IntPtr L, System.Action<UniWebViewNativeResultPayload> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x130256C (null callback: 0x23EF18C)
    public System.Action<UnityEngine.Playables.PlayableDirector> System_Action_UnityEngine_Playables_PlayableDirector(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_Playables_PlayableDirector_Event e = new System_Action_UnityEngine_Playables_PlayableDirector_Event(func, self);
            System.Action<UnityEngine.Playables.PlayableDirector> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_Playables_PlayableDirector_Event e = new System_Action_UnityEngine_Playables_PlayableDirector_Event(func);
            System.Action<UnityEngine.Playables.PlayableDirector> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1302704
    private bool Check_System_Action_UnityEngine_Playables_PlayableDirector(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.Playables.PlayableDirector>), L, pos);
    }

    // RVA: 0x13027C0
    private void Push_System_Action_UnityEngine_Playables_PlayableDirector(IntPtr L, System.Action<UnityEngine.Playables.PlayableDirector> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1302838 (null callback: 0x23EF190)
    public System.Func<string, string, string, bool> System_Func_string_string_string_bool(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1, param2) => default;
        }

        if (flag)
        {
            System_Func_string_string_string_bool_Event e = new System_Func_string_string_string_bool_Event(func, self);
            System.Func<string, string, string, bool> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Func_string_string_string_bool_Event e = new System_Func_string_string_string_bool_Event(func);
            System.Func<string, string, string, bool> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x13029D0
    private bool Check_System_Func_string_string_string_bool(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Func<string, string, string, bool>), L, pos);
    }

    // RVA: 0x1302A8C
    private void Push_System_Func_string_string_string_bool(IntPtr L, System.Func<string, string, string, bool> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1302B04 (null callback: 0x23EF198)
    public System.Action<float, string> System_Action_float_string(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => { };
        }

        if (flag)
        {
            System_Action_float_string_Event e = new System_Action_float_string_Event(func, self);
            System.Action<float, string> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_float_string_Event e = new System_Action_float_string_Event(func);
            System.Action<float, string> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1302C9C
    private bool Check_System_Action_float_string(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<float, string>), L, pos);
    }

    // RVA: 0x1302D58
    private void Push_System_Action_float_string(IntPtr L, System.Action<float, string> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1302DD0 (null callback: 0x23EF19C)
    public System.Predicate<BehaviourData> System_Predicate_BehaviourData(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_BehaviourData_Event e = new System_Predicate_BehaviourData_Event(func, self);
            System.Predicate<BehaviourData> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_BehaviourData_Event e = new System_Predicate_BehaviourData_Event(func);
            System.Predicate<BehaviourData> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1302F68
    private bool Check_System_Predicate_BehaviourData(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<BehaviourData>), L, pos);
    }

    // RVA: 0x1303024
    private void Push_System_Predicate_BehaviourData(IntPtr L, System.Predicate<BehaviourData> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x130309C (null callback: 0x23EF1A4)
    public System.Action<BehaviourData> System_Action_BehaviourData(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_BehaviourData_Event e = new System_Action_BehaviourData_Event(func, self);
            System.Action<BehaviourData> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_BehaviourData_Event e = new System_Action_BehaviourData_Event(func);
            System.Action<BehaviourData> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1303234
    private bool Check_System_Action_BehaviourData(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<BehaviourData>), L, pos);
    }

    // RVA: 0x13032F0
    private void Push_System_Action_BehaviourData(IntPtr L, System.Action<BehaviourData> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1303368 (null callback: 0x23EF1A8)
    public System.Comparison<BehaviourData> System_Comparison_BehaviourData(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_BehaviourData_Event e = new System_Comparison_BehaviourData_Event(func, self);
            System.Comparison<BehaviourData> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_BehaviourData_Event e = new System_Comparison_BehaviourData_Event(func);
            System.Comparison<BehaviourData> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1303500
    private bool Check_System_Comparison_BehaviourData(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<BehaviourData>), L, pos);
    }

    // RVA: 0x13035BC
    private void Push_System_Comparison_BehaviourData(IntPtr L, System.Comparison<BehaviourData> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1303634 (null callback: 0x23EF1B0)
    public System.Predicate<UnityEngine.Sprite> System_Predicate_UnityEngine_Sprite(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_UnityEngine_Sprite_Event e = new System_Predicate_UnityEngine_Sprite_Event(func, self);
            System.Predicate<UnityEngine.Sprite> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_UnityEngine_Sprite_Event e = new System_Predicate_UnityEngine_Sprite_Event(func);
            System.Predicate<UnityEngine.Sprite> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x13037CC
    private bool Check_System_Predicate_UnityEngine_Sprite(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<UnityEngine.Sprite>), L, pos);
    }

    // RVA: 0x1303888
    private void Push_System_Predicate_UnityEngine_Sprite(IntPtr L, System.Predicate<UnityEngine.Sprite> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1303900 (null callback: 0x23EF1B8)
    public System.Action<UnityEngine.Sprite> System_Action_UnityEngine_Sprite(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_Sprite_Event e = new System_Action_UnityEngine_Sprite_Event(func, self);
            System.Action<UnityEngine.Sprite> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_Sprite_Event e = new System_Action_UnityEngine_Sprite_Event(func);
            System.Action<UnityEngine.Sprite> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1303A98
    private bool Check_System_Action_UnityEngine_Sprite(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.Sprite>), L, pos);
    }

    // RVA: 0x1303B54
    private void Push_System_Action_UnityEngine_Sprite(IntPtr L, System.Action<UnityEngine.Sprite> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1303BCC (null callback: 0x23EF1BC)
    public System.Comparison<UnityEngine.Sprite> System_Comparison_UnityEngine_Sprite(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_UnityEngine_Sprite_Event e = new System_Comparison_UnityEngine_Sprite_Event(func, self);
            System.Comparison<UnityEngine.Sprite> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_UnityEngine_Sprite_Event e = new System_Comparison_UnityEngine_Sprite_Event(func);
            System.Comparison<UnityEngine.Sprite> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1303D64
    private bool Check_System_Comparison_UnityEngine_Sprite(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<UnityEngine.Sprite>), L, pos);
    }

    // RVA: 0x1303E20
    private void Push_System_Comparison_UnityEngine_Sprite(IntPtr L, System.Comparison<UnityEngine.Sprite> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1303E98 (null callback: 0x23EF1C4)
    public System.Predicate<UnityEngine.UI.Dropdown.OptionData> System_Predicate_UnityEngine_UI_Dropdown_OptionData(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => default;
        }

        if (flag)
        {
            System_Predicate_UnityEngine_UI_Dropdown_OptionData_Event e = new System_Predicate_UnityEngine_UI_Dropdown_OptionData_Event(func, self);
            System.Predicate<UnityEngine.UI.Dropdown.OptionData> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Predicate_UnityEngine_UI_Dropdown_OptionData_Event e = new System_Predicate_UnityEngine_UI_Dropdown_OptionData_Event(func);
            System.Predicate<UnityEngine.UI.Dropdown.OptionData> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1304030
    private bool Check_System_Predicate_UnityEngine_UI_Dropdown_OptionData(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Predicate<UnityEngine.UI.Dropdown.OptionData>), L, pos);
    }

    // RVA: 0x13040EC
    private void Push_System_Predicate_UnityEngine_UI_Dropdown_OptionData(IntPtr L, System.Predicate<UnityEngine.UI.Dropdown.OptionData> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1304164 (null callback: 0x23EF1CC)
    public System.Action<UnityEngine.UI.Dropdown.OptionData> System_Action_UnityEngine_UI_Dropdown_OptionData(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            System_Action_UnityEngine_UI_Dropdown_OptionData_Event e = new System_Action_UnityEngine_UI_Dropdown_OptionData_Event(func, self);
            System.Action<UnityEngine.UI.Dropdown.OptionData> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Action_UnityEngine_UI_Dropdown_OptionData_Event e = new System_Action_UnityEngine_UI_Dropdown_OptionData_Event(func);
            System.Action<UnityEngine.UI.Dropdown.OptionData> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x13042FC
    private bool Check_System_Action_UnityEngine_UI_Dropdown_OptionData(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Action<UnityEngine.UI.Dropdown.OptionData>), L, pos);
    }

    // RVA: 0x13043B8
    private void Push_System_Action_UnityEngine_UI_Dropdown_OptionData(IntPtr L, System.Action<UnityEngine.UI.Dropdown.OptionData> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1304430 (null callback: 0x23EF1D0)
    public System.Comparison<UnityEngine.UI.Dropdown.OptionData> System_Comparison_UnityEngine_UI_Dropdown_OptionData(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0, param1) => default;
        }

        if (flag)
        {
            System_Comparison_UnityEngine_UI_Dropdown_OptionData_Event e = new System_Comparison_UnityEngine_UI_Dropdown_OptionData_Event(func, self);
            System.Comparison<UnityEngine.UI.Dropdown.OptionData> d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            System_Comparison_UnityEngine_UI_Dropdown_OptionData_Event e = new System_Comparison_UnityEngine_UI_Dropdown_OptionData_Event(func);
            System.Comparison<UnityEngine.UI.Dropdown.OptionData> d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x13045C8
    private bool Check_System_Comparison_UnityEngine_UI_Dropdown_OptionData(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(System.Comparison<UnityEngine.UI.Dropdown.OptionData>), L, pos);
    }

    // RVA: 0x1304684
    private void Push_System_Comparison_UnityEngine_UI_Dropdown_OptionData(IntPtr L, System.Comparison<UnityEngine.UI.Dropdown.OptionData> o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x13046FC (null callback: 0x23EF1D8)
    public Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate_Event e = new Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate_Event(func, self);
            Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate_Event e = new Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate_Event(func);
            Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1304884
    private bool Check_Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate), L, pos);
    }

    // RVA: 0x1304940
    private void Push_Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate(IntPtr L, Spine.Unity.SkeletonGraphic.SkeletonRendererDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x13049B8 (null callback: 0x23EF1DC)
    public Spine.Unity.UpdateBonesDelegate Spine_Unity_UpdateBonesDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            Spine_Unity_UpdateBonesDelegate_Event e = new Spine_Unity_UpdateBonesDelegate_Event(func, self);
            Spine.Unity.UpdateBonesDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Spine_Unity_UpdateBonesDelegate_Event e = new Spine_Unity_UpdateBonesDelegate_Event(func);
            Spine.Unity.UpdateBonesDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1304B40
    private bool Check_Spine_Unity_UpdateBonesDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Spine.Unity.UpdateBonesDelegate), L, pos);
    }

    // RVA: 0x1304BFC
    private void Push_Spine_Unity_UpdateBonesDelegate(IntPtr L, Spine.Unity.UpdateBonesDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA: 0x1304C74 (null callback: 0x23EF1E0)
    public Spine.Unity.MeshGeneratorDelegate Spine_Unity_MeshGeneratorDelegate(LuaFunction func, LuaTable self, bool flag)
    {
        if (func == null)
        {
            return (param0) => { };
        }

        if (flag)
        {
            Spine_Unity_MeshGeneratorDelegate_Event e = new Spine_Unity_MeshGeneratorDelegate_Event(func, self);
            Spine.Unity.MeshGeneratorDelegate d = e.CallWithSelf;
            e.method = d.Method;
            return d;
        }
        else
        {
            Spine_Unity_MeshGeneratorDelegate_Event e = new Spine_Unity_MeshGeneratorDelegate_Event(func);
            Spine.Unity.MeshGeneratorDelegate d = e.Call;
            e.method = d.Method;
            return d;
        }
    }

    // RVA: 0x1304DFC
    private bool Check_Spine_Unity_MeshGeneratorDelegate(IntPtr L, int pos)
    {
        return TypeChecker.CheckDelegateType(typeof(Spine.Unity.MeshGeneratorDelegate), L, pos);
    }

    // RVA: 0x1304EB8
    private void Push_Spine_Unity_MeshGeneratorDelegate(IntPtr L, Spine.Unity.MeshGeneratorDelegate o)
    {
        ToLua.Push(L, o);
    }

    // RVA (dump order): 0x23F2B68, 0x23F2B70, 0x23F2B78, 0x23F2B94
    private class System_Action_Event : LuaDelegate
    {
        public System_Action_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call()
        {
            func.Call();
        }

        public void CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173F530, 0x173F538, 0x173F540, 0x173F55C
    private class UnityEngine_Events_UnityAction_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call()
        {
            func.Call();
        }

        public void CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F7E78, 0x23F7E80, 0x23F7E88, 0x23F7F10
    private class System_Predicate_int_Event : LuaDelegate
    {
        public System_Predicate_int_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(int param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(int param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F508C, 0x23F5094, 0x23F509C, 0x23F5104
    private class System_Action_int_Event : LuaDelegate
    {
        public System_Action_int_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F5600, 0x23F5608, 0x23F5610, 0x23F5698
    private class System_Action_string_int_Event : LuaDelegate
    {
        public System_Action_string_int_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_string_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(string param0, int param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(string param0, int param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F6928, 0x23F6930, 0x23F6938, 0x23F69E4
    private class System_Comparison_int_Event : LuaDelegate
    {
        public System_Comparison_int_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(int param0, int param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(int param0, int param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F6D24, 0x23F6D2C, 0x23F6D34, 0x23F6DC0
    private class System_Func_int_int_Event : LuaDelegate
    {
        public System_Func_int_int_Event(LuaFunction func) : base(func)
        {
        }

        public System_Func_int_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(int param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(int param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F7FAC, 0x23F7FB4, 0x23F7FBC, 0x23F8044
    private class System_Predicate_string_Event : LuaDelegate
    {
        public System_Predicate_string_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_string_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(string param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(string param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F550C, 0x23F5514, 0x23F551C, 0x23F5584
    private class System_Action_string_Event : LuaDelegate
    {
        public System_Action_string_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_string_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(string param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(string param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F6AA4, 0x23F6AAC, 0x23F6AB4, 0x23F6B60
    private class System_Comparison_string_Event : LuaDelegate
    {
        public System_Comparison_string_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_string_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(string param0, string param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(string param0, string param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F773C, 0x23F7744, 0x23F774C, 0x23F7808
    private class System_Predicate_UnityEngine_GameObject_Event : LuaDelegate
    {
        public System_Predicate_UnityEngine_GameObject_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_UnityEngine_GameObject_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(UnityEngine.GameObject param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(UnityEngine.GameObject param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F4580, 0x23F4588, 0x23F4590, 0x23F462C
    private class System_Action_UnityEngine_GameObject_Event : LuaDelegate
    {
        public System_Action_UnityEngine_GameObject_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_GameObject_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.GameObject param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.GameObject param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F6230, 0x23F6238, 0x23F6240, 0x23F6318
    private class System_Comparison_UnityEngine_GameObject_Event : LuaDelegate
    {
        public System_Comparison_UnityEngine_GameObject_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_UnityEngine_GameObject_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(UnityEngine.GameObject param0, UnityEngine.GameObject param1)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PushSealed<UnityEngine.GameObject>(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(UnityEngine.GameObject param0, UnityEngine.GameObject param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PushSealed<UnityEngine.GameObject>(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F78D8, 0x23F78E0, 0x23F78E8, 0x23F79A4
    private class System_Predicate_UnityEngine_RectTransform_Event : LuaDelegate
    {
        public System_Predicate_UnityEngine_RectTransform_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_UnityEngine_RectTransform_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(UnityEngine.RectTransform param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.RectTransform>(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(UnityEngine.RectTransform param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.RectTransform>(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F495C, 0x23F4964, 0x23F496C, 0x23F4A08
    private class System_Action_UnityEngine_RectTransform_Event : LuaDelegate
    {
        public System_Action_UnityEngine_RectTransform_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_RectTransform_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.RectTransform param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.RectTransform>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.RectTransform param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.RectTransform>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F6404, 0x23F640C, 0x23F6414, 0x23F64EC
    private class System_Comparison_UnityEngine_RectTransform_Event : LuaDelegate
    {
        public System_Comparison_UnityEngine_RectTransform_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_UnityEngine_RectTransform_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(UnityEngine.RectTransform param0, UnityEngine.RectTransform param1)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.RectTransform>(param0);
            func.PushSealed<UnityEngine.RectTransform>(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(UnityEngine.RectTransform param0, UnityEngine.RectTransform param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.RectTransform>(param0);
            func.PushSealed<UnityEngine.RectTransform>(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F0204, 0x23F020C, 0x23F0214, 0x23F0288
    private class DG_Tweening_Core_DOGetter_float_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_float_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_float_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public float Call()
        {
            func.BeginPCall();
            func.PCall();
            float ret = (float)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public float CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            float ret = (float)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F11F4, 0x23F11FC, 0x23F1204, 0x23F1274
    private class DG_Tweening_Core_DOSetter_float_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_float_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_float_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(float param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(float param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F00F8, 0x23F0100, 0x23F0108, 0x23F017C
    private class DG_Tweening_Core_DOGetter_double_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_double_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_double_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public double Call()
        {
            func.BeginPCall();
            func.PCall();
            double ret = func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public double CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            double ret = func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F10F0, 0x23F10F8, 0x23F1100, 0x23F1170
    private class DG_Tweening_Core_DOSetter_double_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_double_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_double_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(double param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(double param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F0310, 0x23F0318, 0x23F0320, 0x23F0394
    private class DG_Tweening_Core_DOGetter_int_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_int_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call()
        {
            func.BeginPCall();
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F12F8, 0x23F1300, 0x23F1308, 0x23F1370
    private class DG_Tweening_Core_DOSetter_int_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_int_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F0624, 0x23F062C, 0x23F0634, 0x23F06B4
    private class DG_Tweening_Core_DOGetter_uint_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_uint_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_uint_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public uint Call()
        {
            func.BeginPCall();
            func.PCall();
            uint ret = (uint)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public uint CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            uint ret = (uint)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F15D4, 0x23F15DC, 0x23F15E4, 0x23F164C
    private class DG_Tweening_Core_DOSetter_uint_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_uint_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_uint_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(uint param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(uint param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F041C, 0x23F0424, 0x23F042C, 0x23F049C
    private class DG_Tweening_Core_DOGetter_long_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_long_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_long_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public long Call()
        {
            func.BeginPCall();
            func.PCall();
            long ret = func.CheckLong();
            func.EndPCall();
            return ret;
        }

        public long CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            long ret = func.CheckLong();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F13EC, 0x23F13F4, 0x23F13FC, 0x23F1464
    private class DG_Tweening_Core_DOSetter_long_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_long_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_long_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(long param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(long param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F0748, 0x23F0750, 0x23F0758, 0x23F07C8
    private class DG_Tweening_Core_DOGetter_ulong_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_ulong_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_ulong_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public ulong Call()
        {
            func.BeginPCall();
            func.PCall();
            ulong ret = func.CheckULong();
            func.EndPCall();
            return ret;
        }

        public ulong CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            ulong ret = func.CheckULong();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F16C8, 0x23F16D0, 0x23F16D8, 0x23F1740
    private class DG_Tweening_Core_DOSetter_ulong_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_ulong_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_ulong_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(ulong param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(ulong param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F0520, 0x23F0528, 0x23F0530, 0x23F05A0
    private class DG_Tweening_Core_DOGetter_string_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_string_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_string_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public string Call()
        {
            func.BeginPCall();
            func.PCall();
            string ret = func.CheckString();
            func.EndPCall();
            return ret;
        }

        public string CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            string ret = func.CheckString();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F14E0, 0x23F14E8, 0x23F14F0, 0x23F1558
    private class DG_Tweening_Core_DOSetter_string_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_string_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_string_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(string param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(string param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23EFD54, 0x23EFD5C, 0x23EFD64, 0x23EFDE0
    private class DG_Tweening_Core_DOGetter_UnityEngine_Vector2_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_UnityEngine_Vector2_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_UnityEngine_Vector2_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public UnityEngine.Vector2 Call()
        {
            func.BeginPCall();
            func.PCall();
            UnityEngine.Vector2 ret = func.CheckVector2();
            func.EndPCall();
            return ret;
        }

        public UnityEngine.Vector2 CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            UnityEngine.Vector2 ret = func.CheckVector2();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F0D64, 0x23F0D6C, 0x23F0D74, 0x23F0DEC
    private class DG_Tweening_Core_DOSetter_UnityEngine_Vector2_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_UnityEngine_Vector2_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_UnityEngine_Vector2_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Vector2 param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Vector2 param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23EFE70, 0x23EFE78, 0x23EFE80, 0x23EFF0C
    private class DG_Tweening_Core_DOGetter_UnityEngine_Vector3_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_UnityEngine_Vector3_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_UnityEngine_Vector3_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public UnityEngine.Vector3 Call()
        {
            func.BeginPCall();
            func.PCall();
            UnityEngine.Vector3 ret = func.CheckVector3();
            func.EndPCall();
            return ret;
        }

        public UnityEngine.Vector3 CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            UnityEngine.Vector3 ret = func.CheckVector3();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F0E78, 0x23F0E80, 0x23F0E88, 0x23F0F10
    private class DG_Tweening_Core_DOSetter_UnityEngine_Vector3_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_UnityEngine_Vector3_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_UnityEngine_Vector3_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Vector3 param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Vector3 param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23EFFAC, 0x23EFFB4, 0x23EFFBC, 0x23F0050
    private class DG_Tweening_Core_DOGetter_UnityEngine_Vector4_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_UnityEngine_Vector4_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_UnityEngine_Vector4_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public UnityEngine.Vector4 Call()
        {
            func.BeginPCall();
            func.PCall();
            UnityEngine.Vector4 ret = func.CheckVector4();
            func.EndPCall();
            return ret;
        }

        public UnityEngine.Vector4 CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            UnityEngine.Vector4 ret = func.CheckVector4();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F0FAC, 0x23F0FB4, 0x23F0FBC, 0x23F104C
    private class DG_Tweening_Core_DOSetter_UnityEngine_Vector4_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_UnityEngine_Vector4_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_UnityEngine_Vector4_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Vector4 param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Vector4 param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23EF768, 0x23EF770, 0x23EF778, 0x23EF80C
    private class DG_Tweening_Core_DOGetter_UnityEngine_Quaternion_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_UnityEngine_Quaternion_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_UnityEngine_Quaternion_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public UnityEngine.Quaternion Call()
        {
            func.BeginPCall();
            func.PCall();
            UnityEngine.Quaternion ret = func.CheckQuaternion();
            func.EndPCall();
            return ret;
        }

        public UnityEngine.Quaternion CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            UnityEngine.Quaternion ret = func.CheckQuaternion();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F0990, 0x23F0998, 0x23F09A0, 0x23F0A30
    private class DG_Tweening_Core_DOSetter_UnityEngine_Quaternion_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_UnityEngine_Quaternion_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_UnityEngine_Quaternion_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Quaternion param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Quaternion param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23EF61C, 0x23EF624, 0x23EF62C, 0x23EF6C0
    private class DG_Tweening_Core_DOGetter_UnityEngine_Color_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_UnityEngine_Color_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_UnityEngine_Color_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public UnityEngine.Color Call()
        {
            func.BeginPCall();
            func.PCall();
            UnityEngine.Color ret = func.CheckColor();
            func.EndPCall();
            return ret;
        }

        public UnityEngine.Color CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            UnityEngine.Color ret = func.CheckColor();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F084C, 0x23F0854, 0x23F085C, 0x23F08EC
    private class DG_Tweening_Core_DOSetter_UnityEngine_Color_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_UnityEngine_Color_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_UnityEngine_Color_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Color param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Color param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23EFB10, 0x23EFB18, 0x23EFB20, 0x23EFC30
    private class DG_Tweening_Core_DOGetter_UnityEngine_Rect_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_UnityEngine_Rect_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_UnityEngine_Rect_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public UnityEngine.Rect Call()
        {
            func.BeginPCall();
            func.PCall();
            UnityEngine.Rect ret = (UnityEngine.Rect)func.CheckObject(typeof(UnityEngine.Rect));
            func.EndPCall();
            return ret;
        }

        public UnityEngine.Rect CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            UnityEngine.Rect ret = (UnityEngine.Rect)func.CheckObject(typeof(UnityEngine.Rect));
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F0BC8, 0x23F0BD0, 0x23F0BD8, 0x23F0C94
    private class DG_Tweening_Core_DOSetter_UnityEngine_Rect_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_UnityEngine_Rect_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_UnityEngine_Rect_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Rect param0)
        {
            func.BeginPCall();
            func.PushValue<UnityEngine.Rect>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Rect param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushValue<UnityEngine.Rect>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23EF8B4, 0x23EF8BC, 0x23EF8C4, 0x23EF9E0
    private class DG_Tweening_Core_DOGetter_UnityEngine_RectOffset_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOGetter_UnityEngine_RectOffset_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOGetter_UnityEngine_RectOffset_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public UnityEngine.RectOffset Call()
        {
            func.BeginPCall();
            func.PCall();
            UnityEngine.RectOffset ret = (UnityEngine.RectOffset)func.CheckObject(typeof(UnityEngine.RectOffset));
            func.EndPCall();
            return ret;
        }

        public UnityEngine.RectOffset CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            UnityEngine.RectOffset ret = (UnityEngine.RectOffset)func.CheckObject(typeof(UnityEngine.RectOffset));
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F0AD4, 0x23F0ADC, 0x23F0AE4, 0x23F0B4C
    private class DG_Tweening_Core_DOSetter_UnityEngine_RectOffset_Event : LuaDelegate
    {
        public DG_Tweening_Core_DOSetter_UnityEngine_RectOffset_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_Core_DOSetter_UnityEngine_RectOffset_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.RectOffset param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.RectOffset param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F17BC, 0x23F17C4, 0x23F17CC, 0x23F17E8
    private class DG_Tweening_TweenCallback_Event : LuaDelegate
    {
        public DG_Tweening_TweenCallback_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_TweenCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call()
        {
            func.Call();
        }

        public void CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F184C, 0x23F1854, 0x23F185C, 0x23F18C4
    private class DG_Tweening_TweenCallback_int_Event : LuaDelegate
    {
        public DG_Tweening_TweenCallback_int_Event(LuaFunction func) : base(func)
        {
        }

        public DG_Tweening_TweenCallback_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F9938, 0x23F9940, 0x23F9948, 0x23F99E4
    private class UnityEngine_Camera_CameraCallback_Event : LuaDelegate
    {
        public UnityEngine_Camera_CameraCallback_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Camera_CameraCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Camera param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Camera>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Camera param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Camera>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x174070C, 0x1740714, 0x174071C, 0x17407B8
    private class UnityEngine_RectTransform_ReapplyDrivenProperties_Event : LuaDelegate
    {
        public UnityEngine_RectTransform_ReapplyDrivenProperties_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_RectTransform_ReapplyDrivenProperties_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.RectTransform param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.RectTransform>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.RectTransform param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.RectTransform>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F9360, 0x23F9368, 0x23F9370, 0x23F9410
    private class UnityEngine_Application_AdvertisingIdentifierCallback_Event : LuaDelegate
    {
        public UnityEngine_Application_AdvertisingIdentifierCallback_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Application_AdvertisingIdentifierCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(string param0, bool param1, string param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(string param0, bool param1, string param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F96C0, 0x23F96C8, 0x23F96D0, 0x23F96EC
    private class UnityEngine_Application_LowMemoryCallback_Event : LuaDelegate
    {
        public UnityEngine_Application_LowMemoryCallback_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Application_LowMemoryCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call()
        {
            func.Call();
        }

        public void CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F94C4, 0x23F94CC, 0x23F94D4, 0x23F95C0
    private class UnityEngine_Application_LogCallback_Event : LuaDelegate
    {
        public UnityEngine_Application_LogCallback_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Application_LogCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(string param0, string param1, UnityEngine.LogType param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(string param0, string param1, UnityEngine.LogType param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F4E64, 0x23F4E6C, 0x23F4E74, 0x23F4EDC
    private class System_Action_bool_Event : LuaDelegate
    {
        public System_Action_bool_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_bool_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(bool param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(bool param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F6C20, 0x23F6C28, 0x23F6C30, 0x23F6CA0
    private class System_Func_bool_Event : LuaDelegate
    {
        public System_Func_bool_Event(LuaFunction func) : base(func)
        {
        }

        public System_Func_bool_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call()
        {
            func.BeginPCall();
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F9750, 0x23F9758, 0x23F9760, 0x23F97C8
    private class UnityEngine_AudioClip_PCMReaderCallback_Event : LuaDelegate
    {
        public UnityEngine_AudioClip_PCMReaderCallback_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_AudioClip_PCMReaderCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(float[] param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(float[] param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F9844, 0x23F984C, 0x23F9854, 0x23F98BC
    private class UnityEngine_AudioClip_PCMSetPositionCallback_Event : LuaDelegate
    {
        public UnityEngine_AudioClip_PCMSetPositionCallback_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_AudioClip_PCMSetPositionCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F423C, 0x23F4244, 0x23F424C, 0x23F42B4
    private class System_Action_UnityEngine_AsyncOperation_Event : LuaDelegate
    {
        public System_Action_UnityEngine_AsyncOperation_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_AsyncOperation_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.AsyncOperation param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.AsyncOperation param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F9A94, 0x23F9A9C, 0x23F9AA4, 0x23F9AC0
    private class UnityEngine_Canvas_WillRenderCanvases_Event : LuaDelegate
    {
        public UnityEngine_Canvas_WillRenderCanvases_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Canvas_WillRenderCanvases_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call()
        {
            func.Call();
        }

        public void CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x174067C, 0x1740684, 0x174068C, 0x17406A8
    private class UnityEngine_Font_FontTextureRebuildCallback_Event : LuaDelegate
    {
        public UnityEngine_Font_FontTextureRebuildCallback_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Font_FontTextureRebuildCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call()
        {
            func.Call();
        }

        public void CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F4424, 0x23F442C, 0x23F4434, 0x23F44D0
    private class System_Action_UnityEngine_Font_Event : LuaDelegate
    {
        public System_Action_UnityEngine_Font_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_Font_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Font param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Font>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Font param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Font>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x17401FC, 0x1740204, 0x174020C, 0x1740274
    private class UnityEngine_Events_UnityAction_int_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_int_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x17402F0, 0x17402F8, 0x1740300, 0x1740388
    private class UnityEngine_Events_UnityAction_int_float_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_int_float_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_int_float_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0, float param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0, float param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x1740424, 0x174042C, 0x1740434, 0x17404D4
    private class UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_int_int_Oz_GameFramework_Runtime_Resource_AssetRef_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0, int param1, Oz.GameFramework.Runtime.Resource.AssetRef param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PushObject(param2);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0, int param1, Oz.GameFramework.Runtime.Resource.AssetRef param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PushObject(param2);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173FB5C, 0x173FB64, 0x173FB6C, 0x173FBD4
    private class UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_UnityEngine_EventSystems_BaseEventData_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.BaseEventData param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.BaseEventData param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x1740004, 0x174000C, 0x1740014, 0x174007C
    private class UnityEngine_Events_UnityAction_bool_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_bool_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_bool_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(bool param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(bool param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173F6B4, 0x173F6BC, 0x173F6C4, 0x173F72C
    private class UnityEngine_Events_UnityAction_Gesture_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_Gesture_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_Gesture_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Gesture param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Gesture param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173F5C0, 0x173F5C8, 0x173F5D0, 0x173F638
    private class UnityEngine_Events_UnityAction_FingerEvent_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_FingerEvent_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_FingerEvent_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(FingerEvent param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(FingerEvent param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173FC50, 0x173FC58, 0x173FC60, 0x173FCC8
    private class UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_UnityEngine_Playables_PlayableDirector_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Playables.PlayableDirector param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Playables.PlayableDirector param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173FD44, 0x173FD4C, 0x173FD54, 0x173FE18
    private class UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_UnityEngine_Playables_Playable_Oz_Timeline_EventData_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Playables.Playable param0, Oz.Timeline.EventData param1)
        {
            func.BeginPCall();
            func.PushValue<UnityEngine.Playables.Playable>(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Playables.Playable param0, Oz.Timeline.EventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushValue<UnityEngine.Playables.Playable>(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23FA72C, 0x23FA734, 0x23FA73C, 0x23FA7C4
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IPointerEnterHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IPointerEnterHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173EDF8, 0x173EE00, 0x173EE08, 0x173EE90
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IPointerExitHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IPointerExitHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23FA5F8, 0x23FA600, 0x23FA608, 0x23FA690
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IPointerDownHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IPointerDownHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173EF2C, 0x173EF34, 0x173EF3C, 0x173EFC4
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IPointerUpHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IPointerUpHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23FA4C4, 0x23FA4CC, 0x23FA4D4, 0x23FA55C
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IPointerClickHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IPointerClickHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23FA25C, 0x23FA264, 0x23FA26C, 0x23FA2F4
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IInitializePotentialDragHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IInitializePotentialDragHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F9B24, 0x23F9B2C, 0x23F9B34, 0x23F9BBC
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IBeginDragHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IBeginDragHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F9EC0, 0x23F9EC8, 0x23F9ED0, 0x23F9F58
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IDragHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IDragHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23FA128, 0x23FA130, 0x23FA138, 0x23FA1C0
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IEndDragHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IEndDragHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F9FF4, 0x23F9FFC, 0x23FA004, 0x23FA08C
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IDropHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IDropHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173F060, 0x173F068, 0x173F070, 0x173F0F8
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IScrollHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IScrollHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173F3FC, 0x173F404, 0x173F40C, 0x173F494
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IUpdateSelectedHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IUpdateSelectedHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173F194, 0x173F19C, 0x173F1A4, 0x173F22C
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.ISelectHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.ISelectHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F9D8C, 0x23F9D94, 0x23F9D9C, 0x23F9E24
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IDeselectHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IDeselectHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23FA390, 0x23FA398, 0x23FA3A0, 0x23FA428
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.IMoveHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.IMoveHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173F2C8, 0x173F2D0, 0x173F2D8, 0x173F360
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.ISubmitHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.ISubmitHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F9C58, 0x23F9C60, 0x23F9C68, 0x23F9CF0
    private class UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler_Event : LuaDelegate
    {
        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.ICancelHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.ICancelHandler param0, UnityEngine.EventSystems.BaseEventData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23EF1E4, 0x23EF1EC, 0x23EF1F4, 0x23EF300
    private class AkCallbackManager_BankCallback_Event : LuaDelegate
    {
        public AkCallbackManager_BankCallback_Event(LuaFunction func) : base(func)
        {
        }

        public AkCallbackManager_BankCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(uint param0, IntPtr param1, AKRESULT param2, object param3)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.Push(param3);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(uint param0, IntPtr param1, AKRESULT param2, object param3)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.Push(param3);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23EF420, 0x23EF428, 0x23EF430, 0x23EF51C
    private class AkCallbackManager_EventCallback_Event : LuaDelegate
    {
        public AkCallbackManager_EventCallback_Event(LuaFunction func) : base(func)
        {
        }

        public AkCallbackManager_EventCallback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(object param0, AkCallbackType param1, AkCallbackInfo param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PushObject(param2);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(object param0, AkCallbackType param1, AkCallbackInfo param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PushObject(param2);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F3EF8, 0x23F3F00, 0x23F3F08, 0x23F3FA4
    private class System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail_Event : LuaDelegate
    {
        public System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_System_Collections_Generic_List_Oz_Framework_NetworkModule_WebNoticeDetail_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail> param0)
        {
            func.BeginPCall();
            func.PushSealed<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail> param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<System.Collections.Generic.List<Oz.Framework.NetworkModule.WebNoticeDetail>>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F3524, 0x23F352C, 0x23F3534, 0x23F359C
    private class System_Action_Oz_Framework_NetworkModule_SerNotice_Event : LuaDelegate
    {
        public System_Action_Oz_Framework_NetworkModule_SerNotice_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Oz_Framework_NetworkModule_SerNotice_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Oz.Framework.NetworkModule.SerNotice param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Oz.Framework.NetworkModule.SerNotice param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F333C, 0x23F3344, 0x23F334C, 0x23F33B4
    private class System_Action_Oz_Framework_NetworkModule_SerInfo_Event : LuaDelegate
    {
        public System_Action_Oz_Framework_NetworkModule_SerInfo_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Oz_Framework_NetworkModule_SerInfo_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Oz.Framework.NetworkModule.SerInfo param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Oz.Framework.NetworkModule.SerInfo param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F7608, 0x23F7610, 0x23F7618, 0x23F76A0
    private class System_Predicate_Phone_SwitchController_LuaCase_Event : LuaDelegate
    {
        public System_Predicate_Phone_SwitchController_LuaCase_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_Phone_SwitchController_LuaCase_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(Phone_SwitchController.LuaCase param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(Phone_SwitchController.LuaCase param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F370C, 0x23F3714, 0x23F371C, 0x23F3784
    private class System_Action_Phone_SwitchController_LuaCase_Event : LuaDelegate
    {
        public System_Action_Phone_SwitchController_LuaCase_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Phone_SwitchController_LuaCase_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Phone_SwitchController.LuaCase param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Phone_SwitchController.LuaCase param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F60B4, 0x23F60BC, 0x23F60C4, 0x23F6170
    private class System_Comparison_Phone_SwitchController_LuaCase_Event : LuaDelegate
    {
        public System_Comparison_Phone_SwitchController_LuaCase_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_Phone_SwitchController_LuaCase_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(Phone_SwitchController.LuaCase param0, Phone_SwitchController.LuaCase param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(Phone_SwitchController.LuaCase param0, Phone_SwitchController.LuaCase param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F5418, 0x23F5420, 0x23F5428, 0x23F5490
    private class System_Action_object_Event : LuaDelegate
    {
        public System_Action_object_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_object_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(object param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(object param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F1F0C, 0x23F1F14, 0x23F1F1C, 0x23F1F84
    private class Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback_Event : LuaDelegate
    {
        public Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback_Event(LuaFunction func) : base(func)
        {
        }

        public Jigbox_Delegatable_EventDelegate_Jigbox_Components_TextViewOverflow_Callback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Jigbox.Components.TextViewOverflow param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Jigbox.Components.TextViewOverflow param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F2000, 0x23F2008, 0x23F2010, 0x23F2078
    private class Jigbox_Delegatable_EventDelegate_string_Callback_Event : LuaDelegate
    {
        public Jigbox_Delegatable_EventDelegate_string_Callback_Event(LuaFunction func) : base(func)
        {
        }

        public Jigbox_Delegatable_EventDelegate_string_Callback_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(string param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(string param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F3154, 0x23F315C, 0x23F3164, 0x23F31CC
    private class System_Action_Jigbox_Components_TextView_Event : LuaDelegate
    {
        public System_Action_Jigbox_Components_TextView_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Jigbox_Components_TextView_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Jigbox.Components.TextView param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Jigbox.Components.TextView param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F7138, 0x23F7140, 0x23F7148, 0x23F71D0
    private class System_Predicate_HistoryLine_Data_Event : LuaDelegate
    {
        public System_Predicate_HistoryLine_Data_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_HistoryLine_Data_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(HistoryLine.Data param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(HistoryLine.Data param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F2BF8, 0x23F2C00, 0x23F2C08, 0x23F2C70
    private class System_Action_HistoryLine_Data_Event : LuaDelegate
    {
        public System_Action_HistoryLine_Data_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_HistoryLine_Data_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(HistoryLine.Data param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(HistoryLine.Data param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F5AC4, 0x23F5ACC, 0x23F5AD4, 0x23F5B80
    private class System_Comparison_HistoryLine_Data_Event : LuaDelegate
    {
        public System_Comparison_HistoryLine_Data_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_HistoryLine_Data_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(HistoryLine.Data param0, HistoryLine.Data param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(HistoryLine.Data param0, HistoryLine.Data param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F7A74, 0x23F7A7C, 0x23F7A84, 0x23F7B0C
    private class System_Predicate_UnityEngine_Renderer_Event : LuaDelegate
    {
        public System_Predicate_UnityEngine_Renderer_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_UnityEngine_Renderer_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(UnityEngine.Renderer param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(UnityEngine.Renderer param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F2228, 0x23F2230, 0x23F2238, 0x23F22D8
    private class Oz_Framework_NetworkModule_Dispatcher_DgtConnect_Event : LuaDelegate
    {
        public Oz_Framework_NetworkModule_Dispatcher_DgtConnect_Event(LuaFunction func) : base(func)
        {
        }

        public Oz_Framework_NetworkModule_Dispatcher_DgtConnect_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(bool param0, string param1, Oz.Framework.NetworkModule.Connector param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PushObject(param2);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(bool param0, string param1, Oz.Framework.NetworkModule.Connector param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PushObject(param2);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F238C, 0x23F2394, 0x23F239C, 0x23F243C
    private class Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect_Event : LuaDelegate
    {
        public Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect_Event(LuaFunction func) : base(func)
        {
        }

        public Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(bool param0, string param1, int param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(bool param0, string param1, int param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F25E4, 0x23F25EC, 0x23F25F4, 0x23F265C
    private class Oz_Framework_NetworkModule_Dispatcher_DgtServerError_Event : LuaDelegate
    {
        public Oz_Framework_NetworkModule_Dispatcher_DgtServerError_Event(LuaFunction func) : base(func)
        {
        }

        public Oz_Framework_NetworkModule_Dispatcher_DgtServerError_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(string param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(string param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F24F0, 0x23F24F8, 0x23F2500, 0x23F2568
    private class Oz_Framework_NetworkModule_Dispatcher_DgtMessage_Event : LuaDelegate
    {
        public Oz_Framework_NetworkModule_Dispatcher_DgtMessage_Event(LuaFunction func) : base(func)
        {
        }

        public Oz_Framework_NetworkModule_Dispatcher_DgtMessage_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Oz.Framework.NetworkModule.Dispatcher.NodeMsg param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Oz.Framework.NetworkModule.Dispatcher.NodeMsg param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F20F4, 0x23F20FC, 0x23F2104, 0x23F218C
    private class Oz_Framework_NetworkModule_Dispatcher_CshapreMessage_Event : LuaDelegate
    {
        public Oz_Framework_NetworkModule_Dispatcher_CshapreMessage_Event(LuaFunction func) : base(func)
        {
        }

        public Oz_Framework_NetworkModule_Dispatcher_CshapreMessage_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(bool param0, object param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(bool param0, object param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F52B4, 0x23F52BC, 0x23F52C4, 0x23F5364
    private class System_Action_int_string_string_Event : LuaDelegate
    {
        public System_Action_int_string_string_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_int_string_string_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0, string param1, string param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0, string param1, string param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F4C14, 0x23F4C1C, 0x23F4C24, 0x23F4CC0
    private class System_Action_UnityEngine_Texture2D_Event : LuaDelegate
    {
        public System_Action_UnityEngine_Texture2D_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_Texture2D_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Texture2D param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Texture2D>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Texture2D param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Texture2D>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173FEF0, 0x173FEF8, 0x173FF00, 0x173FF78
    private class UnityEngine_Events_UnityAction_UnityEngine_Vector2_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_UnityEngine_Vector2_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_UnityEngine_Vector2_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Vector2 param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Vector2 param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x1740868, 0x1740870, 0x1740878, 0x1740944
    private class UnityEngine_UI_InputField_OnValidateInput_Event : LuaDelegate
    {
        public UnityEngine_UI_InputField_OnValidateInput_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_UI_InputField_OnValidateInput_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public char Call(string param0, int param1, char param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            char ret = (char)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public char CallWithSelf(string param0, int param1, char param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            char ret = (char)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x1740588, 0x1740590, 0x1740598, 0x1740600
    private class UnityEngine_Events_UnityAction_string_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_string_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_string_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(string param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(string param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x17400F8, 0x1740100, 0x1740108, 0x1740178
    private class UnityEngine_Events_UnityAction_float_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_float_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_float_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(float param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(float param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F4054, 0x23F405C, 0x23F4064, 0x23F40CC
    private class System_Action_TMPro_TMP_TextInfo_Event : LuaDelegate
    {
        public System_Action_TMPro_TMP_TextInfo_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_TMPro_TMP_TextInfo_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(TMPro.TMP_TextInfo param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(TMPro.TMP_TextInfo param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F4330, 0x23F4338, 0x23F4340, 0x23F43A8
    private class System_Action_UnityEngine_EventSystems_PointerEventData_Event : LuaDelegate
    {
        public System_Action_UnityEngine_EventSystems_PointerEventData_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_EventSystems_PointerEventData_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.EventSystems.PointerEventData param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.EventSystems.PointerEventData param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F46DC, 0x23F46E4, 0x23F46EC, 0x23F47A0
    private class System_Action_UnityEngine_GameObject_UnityEngine_GameObject_Event : LuaDelegate
    {
        public System_Action_UnityEngine_GameObject_UnityEngine_GameObject_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_GameObject_UnityEngine_GameObject_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.GameObject param0, UnityEngine.GameObject param1)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PushSealed<UnityEngine.GameObject>(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.GameObject param0, UnityEngine.GameObject param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PushSealed<UnityEngine.GameObject>(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F84B4, 0x23F84BC, 0x23F84C4, 0x23F8560
    private class UISelector_OnChanged_Event : LuaDelegate
    {
        public UISelector_OnChanged_Event(LuaFunction func) : base(func)
        {
        }

        public UISelector_OnChanged_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.GameObject param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.GameObject param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F8358, 0x23F8360, 0x23F8368, 0x23F8404
    private class UISelectorSpecialEdition_OnChanged_Event : LuaDelegate
    {
        public UISelectorSpecialEdition_OnChanged_Event(LuaFunction func) : base(func)
        {
        }

        public UISelectorSpecialEdition_OnChanged_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.GameObject param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.GameObject param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.GameObject>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F8264, 0x23F826C, 0x23F8274, 0x23F82DC
    private class UISelectorObject_RefreshDelegate_Event : LuaDelegate
    {
        public UISelectorObject_RefreshDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UISelectorObject_RefreshDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173FA28, 0x173FA30, 0x173FA38, 0x173FAC0
    private class UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_UILoopScrollViewItem_bool_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UILoopScrollViewItem param0, bool param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UILoopScrollViewItem param0, bool param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x173F934, 0x173F93C, 0x173F944, 0x173F9AC
    private class UnityEngine_Events_UnityAction_UILoopScrollViewItem_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_UILoopScrollViewItem_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_UILoopScrollViewItem_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UILoopScrollViewItem param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UILoopScrollViewItem param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F8170, 0x23F8178, 0x23F8180, 0x23F81E8
    private class UIScrollTest_OnChanged_Event : LuaDelegate
    {
        public UIScrollTest_OnChanged_Event(LuaFunction func) : base(func)
        {
        }

        public UIScrollTest_OnChanged_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F80E0, 0x23F80E8, 0x23F80F0, 0x23F810C
    private class UIPointDiscover_OnDiscover_Event : LuaDelegate
    {
        public UIPointDiscover_OnDiscover_Event(LuaFunction func) : base(func)
        {
        }

        public UIPointDiscover_OnDiscover_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call()
        {
            func.Call();
        }

        public void CallWithSelf()
        {
            func.BeginPCall();
            func.Push(self);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F5180, 0x23F5188, 0x23F5190, 0x23F5218
    private class System_Action_int_int_Event : LuaDelegate
    {
        public System_Action_int_int_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_int_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(int param0, int param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(int param0, int param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F398C, 0x23F3994, 0x23F399C, 0x23F3A04
    private class System_Action_RedDotNode_Event : LuaDelegate
    {
        public System_Action_RedDotNode_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_RedDotNode_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(RedDotNode param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(RedDotNode param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F726C, 0x23F7274, 0x23F727C, 0x23F7304
    private class System_Predicate_Oz_Framework_NetworkModule_SerDistrict_Event : LuaDelegate
    {
        public System_Predicate_Oz_Framework_NetworkModule_SerDistrict_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_Oz_Framework_NetworkModule_SerDistrict_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(Oz.Framework.NetworkModule.SerDistrict param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(Oz.Framework.NetworkModule.SerDistrict param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F3248, 0x23F3250, 0x23F3258, 0x23F32C0
    private class System_Action_Oz_Framework_NetworkModule_SerDistrict_Event : LuaDelegate
    {
        public System_Action_Oz_Framework_NetworkModule_SerDistrict_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Oz_Framework_NetworkModule_SerDistrict_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Oz.Framework.NetworkModule.SerDistrict param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Oz.Framework.NetworkModule.SerDistrict param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F5C40, 0x23F5C48, 0x23F5C50, 0x23F5CFC
    private class System_Comparison_Oz_Framework_NetworkModule_SerDistrict_Event : LuaDelegate
    {
        public System_Comparison_Oz_Framework_NetworkModule_SerDistrict_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_Oz_Framework_NetworkModule_SerDistrict_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(Oz.Framework.NetworkModule.SerDistrict param0, Oz.Framework.NetworkModule.SerDistrict param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(Oz.Framework.NetworkModule.SerDistrict param0, Oz.Framework.NetworkModule.SerDistrict param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F73A0, 0x23F73A8, 0x23F73B0, 0x23F7438
    private class System_Predicate_Oz_Framework_NetworkModule_SerList_Event : LuaDelegate
    {
        public System_Predicate_Oz_Framework_NetworkModule_SerList_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_Oz_Framework_NetworkModule_SerList_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(Oz.Framework.NetworkModule.SerList param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(Oz.Framework.NetworkModule.SerList param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F3430, 0x23F3438, 0x23F3440, 0x23F34A8
    private class System_Action_Oz_Framework_NetworkModule_SerList_Event : LuaDelegate
    {
        public System_Action_Oz_Framework_NetworkModule_SerList_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Oz_Framework_NetworkModule_SerList_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Oz.Framework.NetworkModule.SerList param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Oz.Framework.NetworkModule.SerList param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F5DBC, 0x23F5DC4, 0x23F5DCC, 0x23F5E78
    private class System_Comparison_Oz_Framework_NetworkModule_SerList_Event : LuaDelegate
    {
        public System_Comparison_Oz_Framework_NetworkModule_SerList_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_Oz_Framework_NetworkModule_SerList_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(Oz.Framework.NetworkModule.SerList param0, Oz.Framework.NetworkModule.SerList param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(Oz.Framework.NetworkModule.SerList param0, Oz.Framework.NetworkModule.SerList param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F74D4, 0x23F74DC, 0x23F74E4, 0x23F756C
    private class System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail_Event : LuaDelegate
    {
        public System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_Oz_Framework_NetworkModule_WebNoticeDetail_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(Oz.Framework.NetworkModule.WebNoticeDetail param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(Oz.Framework.NetworkModule.WebNoticeDetail param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F3618, 0x23F3620, 0x23F3628, 0x23F3690
    private class System_Action_Oz_Framework_NetworkModule_WebNoticeDetail_Event : LuaDelegate
    {
        public System_Action_Oz_Framework_NetworkModule_WebNoticeDetail_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Oz_Framework_NetworkModule_WebNoticeDetail_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Oz.Framework.NetworkModule.WebNoticeDetail param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Oz.Framework.NetworkModule.WebNoticeDetail param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F5F38, 0x23F5F40, 0x23F5F48, 0x23F5FF4
    private class System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail_Event : LuaDelegate
    {
        public System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_Oz_Framework_NetworkModule_WebNoticeDetail_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(Oz.Framework.NetworkModule.WebNoticeDetail param0, Oz.Framework.NetworkModule.WebNoticeDetail param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(Oz.Framework.NetworkModule.WebNoticeDetail param0, Oz.Framework.NetworkModule.WebNoticeDetail param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x173F7A8, 0x173F7B0, 0x173F7B8, 0x173F86C
    private class UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool_Event : LuaDelegate
    {
        public UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Events_UnityAction_System_Collections_Generic_List_int_bool_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(System.Collections.Generic.List<int> param0, bool param1)
        {
            func.BeginPCall();
            func.PushSealed<System.Collections.Generic.List<int>>(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(System.Collections.Generic.List<int> param0, bool param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<System.Collections.Generic.List<int>>(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F1E18, 0x23F1E20, 0x23F1E28, 0x23F1E90
    private class Gesture_EventHandler_Event : LuaDelegate
    {
        public Gesture_EventHandler_Event(LuaFunction func) : base(func)
        {
        }

        public Gesture_EventHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Gesture param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Gesture param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F3D9C, 0x23F3DA4, 0x23F3DAC, 0x23F3E48
    private class System_Action_System_Collections_Generic_Dictionary_string_string_Event : LuaDelegate
    {
        public System_Action_System_Collections_Generic_Dictionary_string_string_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_System_Collections_Generic_Dictionary_string_string_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(System.Collections.Generic.Dictionary<string, string> param0)
        {
            func.BeginPCall();
            func.PushSealed<System.Collections.Generic.Dictionary<string, string>>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(System.Collections.Generic.Dictionary<string, string> param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<System.Collections.Generic.Dictionary<string, string>>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F3060, 0x23F3068, 0x23F3070, 0x23F30D8
    private class System_Action_Jackpot_Billing_QueryError_Event : LuaDelegate
    {
        public System_Action_Jackpot_Billing_QueryError_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Jackpot_Billing_QueryError_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Jackpot.Billing.QueryError param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Jackpot.Billing.QueryError param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F5734, 0x23F573C, 0x23F5744, 0x23F583C
    private class System_Action_string_string_string_string_System_Action_System_Action_string_int_Event : LuaDelegate
    {
        public System_Action_string_string_string_string_System_Action_System_Action_string_int_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_string_string_string_string_System_Action_System_Action_string_int_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(string param0, string param1, string param2, string param3, System.Action param4, System.Action<string, int> param5)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.Push(param3);
            func.Push(param4);
            func.Push(param5);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(string param0, string param1, string param2, string param3, System.Action param4, System.Action<string, int> param5)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.Push(param3);
            func.Push(param4);
            func.Push(param5);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F2ED4, 0x23F2EDC, 0x23F2EE4, 0x23F2F98
    private class System_Action_Jackpot_Billing_PurchaseSuccessTypes_Event : LuaDelegate
    {
        public System_Action_Jackpot_Billing_PurchaseSuccessTypes_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Jackpot_Billing_PurchaseSuccessTypes_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Jackpot.Billing.PurchaseSuccessTypes param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Jackpot.Billing.PurchaseSuccessTypes param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F2DE0, 0x23F2DE8, 0x23F2DF0, 0x23F2E58
    private class System_Action_Jackpot_Billing_PurchaseError_Event : LuaDelegate
    {
        public System_Action_Jackpot_Billing_PurchaseError_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Jackpot_Billing_PurchaseError_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Jackpot.Billing.PurchaseError param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Jackpot.Billing.PurchaseError param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F2CEC, 0x23F2CF4, 0x23F2CFC, 0x23F2D64
    private class System_Action_Jackpot_Billing_PrePurchaseProduct_Event : LuaDelegate
    {
        public System_Action_Jackpot_Billing_PrePurchaseProduct_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_Jackpot_Billing_PrePurchaseProduct_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Jackpot.Billing.PrePurchaseProduct param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Jackpot.Billing.PrePurchaseProduct param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F3BB4, 0x23F3BBC, 0x23F3BC4, 0x23F3C2C
    private class System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer_Event : LuaDelegate
    {
        public System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_SeanLib_PostProcessV2_SeanPostProcessLayer_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(SeanLib.PostProcessV2.SeanPostProcessLayer param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(SeanLib.PostProcessV2.SeanPostProcessLayer param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F3A80, 0x23F3A88, 0x23F3A90, 0x23F3B18
    private class System_Action_ReferenceObject_ReferenceObject_Event : LuaDelegate
    {
        public System_Action_ReferenceObject_ReferenceObject_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_ReferenceObject_ReferenceObject_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(ReferenceObject param0, ReferenceObject param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(ReferenceObject param0, ReferenceObject param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F3800, 0x23F3808, 0x23F3810, 0x23F38C4
    private class System_Action_PlatfromLinkState_Event : LuaDelegate
    {
        public System_Action_PlatfromLinkState_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_PlatfromLinkState_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(PlatfromLinkState param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(PlatfromLinkState param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F3CA8, 0x23F3CB0, 0x23F3CB8, 0x23F3D20
    private class System_Action_System_Action_Event : LuaDelegate
    {
        public System_Action_System_Action_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_System_Action_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(System.Action param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(System.Action param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x1740BB0, 0x1740BB8, 0x1740BC0, 0x1740C5C
    private class UnityEngine_Video_VideoPlayer_EventHandler_Event : LuaDelegate
    {
        public UnityEngine_Video_VideoPlayer_EventHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Video_VideoPlayer_EventHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Video.VideoPlayer param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Video.VideoPlayer>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Video.VideoPlayer param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Video.VideoPlayer>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x1740A24, 0x1740A2C, 0x1740A34, 0x1740AE8
    private class UnityEngine_Video_VideoPlayer_ErrorEventHandler_Event : LuaDelegate
    {
        public UnityEngine_Video_VideoPlayer_ErrorEventHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Video_VideoPlayer_ErrorEventHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Video.VideoPlayer param0, string param1)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Video.VideoPlayer>(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Video.VideoPlayer param0, string param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Video.VideoPlayer>(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x1740E98, 0x1740EA0, 0x1740EA8, 0x1740F64
    private class UnityEngine_Video_VideoPlayer_TimeEventHandler_Event : LuaDelegate
    {
        public UnityEngine_Video_VideoPlayer_TimeEventHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Video_VideoPlayer_TimeEventHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Video.VideoPlayer param0, double param1)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Video.VideoPlayer>(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Video.VideoPlayer param0, double param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Video.VideoPlayer>(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x1740D0C, 0x1740D14, 0x1740D1C, 0x1740DD0
    private class UnityEngine_Video_VideoPlayer_FrameReadyEventHandler_Event : LuaDelegate
    {
        public UnityEngine_Video_VideoPlayer_FrameReadyEventHandler_Event(LuaFunction func) : base(func)
        {
        }

        public UnityEngine_Video_VideoPlayer_FrameReadyEventHandler_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Video.VideoPlayer param0, long param1)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Video.VideoPlayer>(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Video.VideoPlayer param0, long param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Video.VideoPlayer>(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F90F8, 0x23F9100, 0x23F9108, 0x23F9190
    private class UniWebView_PageStartedDelegate_Event : LuaDelegate
    {
        public UniWebView_PageStartedDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_PageStartedDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebView param0, string param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebView param0, string param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F8E60, 0x23F8E68, 0x23F8E70, 0x23F8F10
    private class UniWebView_PageFinishedDelegate_Event : LuaDelegate
    {
        public UniWebView_PageFinishedDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_PageFinishedDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebView param0, int param1, string param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebView param0, int param1, string param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F8CFC, 0x23F8D04, 0x23F8D0C, 0x23F8DAC
    private class UniWebView_PageErrorReceivedDelegate_Event : LuaDelegate
    {
        public UniWebView_PageErrorReceivedDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_PageErrorReceivedDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebView param0, int param1, string param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebView param0, int param1, string param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F8FC4, 0x23F8FCC, 0x23F8FD4, 0x23F905C
    private class UniWebView_PageProgressChangedDelegate_Event : LuaDelegate
    {
        public UniWebView_PageProgressChangedDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_PageProgressChangedDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebView param0, float param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebView param0, float param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F8610, 0x23F8618, 0x23F8620, 0x23F86F0
    private class UniWebView_MessageReceivedDelegate_Event : LuaDelegate
    {
        public UniWebView_MessageReceivedDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_MessageReceivedDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebView param0, UniWebViewMessage param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PushValue<UniWebViewMessage>(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebView param0, UniWebViewMessage param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PushValue<UniWebViewMessage>(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F922C, 0x23F9234, 0x23F923C, 0x23F92C4
    private class UniWebView_ShouldCloseDelegate_Event : LuaDelegate
    {
        public UniWebView_ShouldCloseDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_ShouldCloseDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(UniWebView param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(UniWebView param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F8B30, 0x23F8B38, 0x23F8B40, 0x23F8C14
    private class UniWebView_OrientationChangedDelegate_Event : LuaDelegate
    {
        public UniWebView_OrientationChangedDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_OrientationChangedDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebView param0, UnityEngine.ScreenOrientation param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebView param0, UnityEngine.ScreenOrientation param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F8A3C, 0x23F8A44, 0x23F8A4C, 0x23F8AB4
    private class UniWebView_OnWebContentProcessTerminatedDelegate_Event : LuaDelegate
    {
        public UniWebView_OnWebContentProcessTerminatedDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_OnWebContentProcessTerminatedDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebView param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebView param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F8908, 0x23F8910, 0x23F8918, 0x23F89A0
    private class UniWebView_MultipleWindowOpenedDelegate_Event : LuaDelegate
    {
        public UniWebView_MultipleWindowOpenedDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_MultipleWindowOpenedDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebView param0, string param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebView param0, string param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F87D4, 0x23F87DC, 0x23F87E4, 0x23F886C
    private class UniWebView_MultipleWindowClosedDelegate_Event : LuaDelegate
    {
        public UniWebView_MultipleWindowClosedDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public UniWebView_MultipleWindowClosedDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebView param0, string param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebView param0, string param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F4148, 0x23F4150, 0x23F4158, 0x23F41C0
    private class System_Action_UniWebViewNativeResultPayload_Event : LuaDelegate
    {
        public System_Action_UniWebViewNativeResultPayload_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UniWebViewNativeResultPayload_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UniWebViewNativeResultPayload param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UniWebViewNativeResultPayload param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F4868, 0x23F4870, 0x23F4878, 0x23F48E0
    private class System_Action_UnityEngine_Playables_PlayableDirector_Event : LuaDelegate
    {
        public System_Action_UnityEngine_Playables_PlayableDirector_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_Playables_PlayableDirector_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Playables.PlayableDirector param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Playables.PlayableDirector param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F6E60, 0x23F6E68, 0x23F6E70, 0x23F6F30
    private class System_Func_string_string_string_bool_Event : LuaDelegate
    {
        public System_Func_string_string_string_bool_Event(LuaFunction func) : base(func)
        {
        }

        public System_Func_string_string_string_bool_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(string param0, string param1, string param2)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(string param0, string param1, string param2)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.Push(param2);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F4F58, 0x23F4F60, 0x23F4F68, 0x23F4FF0
    private class System_Action_float_string_Event : LuaDelegate
    {
        public System_Action_float_string_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_float_string_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(float param0, string param1)
        {
            func.BeginPCall();
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(float param0, string param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.Push(param1);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F7004, 0x23F700C, 0x23F7014, 0x23F709C
    private class System_Predicate_BehaviourData_Event : LuaDelegate
    {
        public System_Predicate_BehaviourData_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_BehaviourData_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(BehaviourData param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(BehaviourData param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F2A74, 0x23F2A7C, 0x23F2A84, 0x23F2AEC
    private class System_Action_BehaviourData_Event : LuaDelegate
    {
        public System_Action_BehaviourData_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_BehaviourData_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(BehaviourData param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(BehaviourData param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F5948, 0x23F5950, 0x23F5958, 0x23F5A04
    private class System_Comparison_BehaviourData_Event : LuaDelegate
    {
        public System_Comparison_BehaviourData_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_BehaviourData_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(BehaviourData param0, BehaviourData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(BehaviourData param0, BehaviourData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F7BA8, 0x23F7BB0, 0x23F7BB8, 0x23F7C74
    private class System_Predicate_UnityEngine_Sprite_Event : LuaDelegate
    {
        public System_Predicate_UnityEngine_Sprite_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_UnityEngine_Sprite_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(UnityEngine.Sprite param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Sprite>(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(UnityEngine.Sprite param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Sprite>(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F4AB8, 0x23F4AC0, 0x23F4AC8, 0x23F4B64
    private class System_Action_UnityEngine_Sprite_Event : LuaDelegate
    {
        public System_Action_UnityEngine_Sprite_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_Sprite_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.Sprite param0)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Sprite>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.Sprite param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Sprite>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F65D8, 0x23F65E0, 0x23F65E8, 0x23F66C0
    private class System_Comparison_UnityEngine_Sprite_Event : LuaDelegate
    {
        public System_Comparison_UnityEngine_Sprite_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_UnityEngine_Sprite_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(UnityEngine.Sprite param0, UnityEngine.Sprite param1)
        {
            func.BeginPCall();
            func.PushSealed<UnityEngine.Sprite>(param0);
            func.PushSealed<UnityEngine.Sprite>(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(UnityEngine.Sprite param0, UnityEngine.Sprite param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushSealed<UnityEngine.Sprite>(param0);
            func.PushSealed<UnityEngine.Sprite>(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F7D44, 0x23F7D4C, 0x23F7D54, 0x23F7DDC
    private class System_Predicate_UnityEngine_UI_Dropdown_OptionData_Event : LuaDelegate
    {
        public System_Predicate_UnityEngine_UI_Dropdown_OptionData_Event(LuaFunction func) : base(func)
        {
        }

        public System_Predicate_UnityEngine_UI_Dropdown_OptionData_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public bool Call(UnityEngine.UI.Dropdown.OptionData param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }

        public bool CallWithSelf(UnityEngine.UI.Dropdown.OptionData param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            bool ret = func.CheckBoolean();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F4D70, 0x23F4D78, 0x23F4D80, 0x23F4DE8
    private class System_Action_UnityEngine_UI_Dropdown_OptionData_Event : LuaDelegate
    {
        public System_Action_UnityEngine_UI_Dropdown_OptionData_Event(LuaFunction func) : base(func)
        {
        }

        public System_Action_UnityEngine_UI_Dropdown_OptionData_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(UnityEngine.UI.Dropdown.OptionData param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(UnityEngine.UI.Dropdown.OptionData param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F67AC, 0x23F67B4, 0x23F67BC, 0x23F6868
    private class System_Comparison_UnityEngine_UI_Dropdown_OptionData_Event : LuaDelegate
    {
        public System_Comparison_UnityEngine_UI_Dropdown_OptionData_Event(LuaFunction func) : base(func)
        {
        }

        public System_Comparison_UnityEngine_UI_Dropdown_OptionData_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public int Call(UnityEngine.UI.Dropdown.OptionData param0, UnityEngine.UI.Dropdown.OptionData param1)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }

        public int CallWithSelf(UnityEngine.UI.Dropdown.OptionData param0, UnityEngine.UI.Dropdown.OptionData param1)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PushObject(param1);
            func.PCall();
            int ret = (int)func.CheckNumber();
            func.EndPCall();
            return ret;
        }
    }

    // RVA (dump order): 0x23F288C, 0x23F2894, 0x23F289C, 0x23F2904
    private class Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate_Event : LuaDelegate
    {
        public Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Spine.Unity.SkeletonGraphic param0)
        {
            func.BeginPCall();
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Spine.Unity.SkeletonGraphic param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.Push(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F2980, 0x23F2988, 0x23F2990, 0x23F29F8
    private class Spine_Unity_UpdateBonesDelegate_Event : LuaDelegate
    {
        public Spine_Unity_UpdateBonesDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public Spine_Unity_UpdateBonesDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Spine.Unity.ISkeletonAnimation param0)
        {
            func.BeginPCall();
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Spine.Unity.ISkeletonAnimation param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushObject(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA (dump order): 0x23F26D8, 0x23F26E0, 0x23F26E8, 0x23F27B0
    private class Spine_Unity_MeshGeneratorDelegate_Event : LuaDelegate
    {
        public Spine_Unity_MeshGeneratorDelegate_Event(LuaFunction func) : base(func)
        {
        }

        public Spine_Unity_MeshGeneratorDelegate_Event(LuaFunction func, LuaTable self) : base(func, self)
        {
        }

        public void Call(Spine.Unity.MeshGeneratorBuffers param0)
        {
            func.BeginPCall();
            func.PushValue<Spine.Unity.MeshGeneratorBuffers>(param0);
            func.PCall();
            func.EndPCall();
        }

        public void CallWithSelf(Spine.Unity.MeshGeneratorBuffers param0)
        {
            func.BeginPCall();
            func.Push(self);
            func.PushValue<Spine.Unity.MeshGeneratorBuffers>(param0);
            func.PCall();
            func.EndPCall();
        }
    }

    // RVA: 0x1304F30
    public DelegateFactory()
    {
    }

    // RVA: 0x1304F38
    static DelegateFactory()
    {
        dict = new Dictionary<Type, DelegateCreate>();
        factory = new DelegateFactory();
    }
}
