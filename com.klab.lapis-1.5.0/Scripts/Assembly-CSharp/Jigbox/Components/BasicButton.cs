using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class BasicButton : ButtonBase
    {
        protected static readonly Color DisableColorDefault;      // 0x0
        protected static readonly float LongPressJudgedTime;      // 0x10
        protected static readonly float RepeatIntervalDefault;    // 0x14
        protected static readonly float RepeatIntervalFastestDefault; // 0x18
        protected static readonly float RepeatIntervalAccelerationDefault; // 0x1C

        [HideInInspector, SerializeField] protected bool isEnableColorChange; // 0x50
        [HideInInspector, SerializeField] protected Color disableColor;       // 0x54
        [HideInInspector, SerializeField] protected bool isEnableColor;       // 0x64
        [HideInInspector, SerializeField] protected bool isSyncColor;         // 0x65
        [HideInInspector, SerializeField] protected ButtonTransitionBase transitionComponent; // 0x68
        [HideInInspector, SerializeField] protected ButtonSoundBase soundComponent; // 0x70
        protected float selectedTime;        // 0x78
        protected float repeatIntervalTime;  // 0x7C
        protected float lastRepeatIntervalTime; // 0x80

        public override bool Clickable
        {
            // RVA: 0x22B1F14
            get => clickable;
            // RVA: 0x22B1F1C
            set
            {
                if (clickable == value) return;
                clickable = value;
                if ((object)raycastArea != null) raycastArea.raycastTarget = value;
                ChangeColor();
            }
        }

        // RVA: 0x22B2004 / 0x22B200C
        public bool IsEnableColorChange
        {
            get => isEnableColorChange;
            set
            {
                if (isEnableColorChange == value) return;
                isEnableColorChange = value;
                ChangeColor();
            }
        }

        // RVA: 0x22B206C / 0x22B2078
        public Color DisableColor
        {
            get => disableColor;
            set
            {
                if (disableColor == value) return;
                disableColor = value;
                ChangeColor();
            }
        }

        // RVA: 0x22B2120 / 0x22B2128
        public bool IsEnableColor
        {
            get => isEnableColor;
            set
            {
                if (isEnableColor == value) return;
                isEnableColor = value;
                ChangeColor();
            }
        }

        // RVA: 0x22B2160 / 0x22B2168
        public bool IsSyncColor
        {
            get => isSyncColor;
            set
            {
                if (isSyncColor == value) return;
                isSyncColor = value;
                isEnableColor = value;
                ChangeColor();
            }
        }

        // RVA: 0x22B21A4
        public virtual Type DefaultTransitionClass => typeof(BasicButtonTransition);
        // RVA: 0x22B2214
        public virtual Type DefaultSoundClass => null;

        // RVA: 0x22B221C
        protected virtual float RepeatIntervalInitializeTime => RepeatIntervalDefault;
        // RVA: 0x22B2284
        protected virtual float RepeatIntervalFastest => RepeatIntervalFastestDefault;
        // RVA: 0x22B22EC
        protected virtual float RepeatIntervalAcceleration => RepeatIntervalAccelerationDefault;

        // RVA: 0x22B2354
        public override void OnPointerUp(PointerEventData eventData)
        {
            bool wasSelected = isSelected;
            base.OnPointerUp(eventData);
            if (!wasSelected || isSelected) return;
            if (Clickable) return;
            NoticeExtendComponents(InputEventType.OnDeselect);
        }

        // RVA: 0x22B23C0
        public override void OnPointerExit(PointerEventData eventData)
        {
            bool wasSelected = isSelected;
            base.OnPointerExit(eventData);
            if (!wasSelected || isSelected) return;
            if (Clickable) return;
            NoticeExtendComponents(InputEventType.OnDeselect);
        }

        // RVA: 0x22B242C
        public void RefreshRegisteredColor()
        {
            if (!isEnableColorChange) return;
            if (!isEnableColor) return;
            if (ImageInfo != null) ImageInfo.RegisterColor();
        }

        // RVA: 0x22B2470
        protected override bool Execute(InputEventType type)
        {
            bool result = base.Execute(type);
            NoticeExtendComponents(type);
            return result;
        }

        // RVA: 0x22B24A4 (shared generic body)
        protected override bool Execute<T>(InputEventType type, T data)
        {
            bool result = base.Execute(type, data);
            NoticeExtendComponents(type);
            return result;
        }

        // RVA: 0x22B24C0
        protected override void AutoUnlock()
        {
            base.AutoUnlock();
            if (transitionComponent != null) transitionComponent.NoticeAutoUnlock();
        }

        // RVA: 0x22B2564
        protected override void OnLongPress()
        {
            if (!Clickable) return;
            if (colleague == null || !colleague.IsEnable) return;
            if (!IsExistEvent(InputEventType.OnLongPress)) return;
            isRelease = true;
            NoticeExtendComponents(InputEventType.OnLongPress);
            OnDeselect();
        }

        // RVA: 0x22B25F8
        // 反汇编：S8 = lastRepeatIntervalTime(0x80) - RepeatIntervalAcceleration(槽 41)，
        // 与 RepeatIntervalFastest(槽 40) 取 Max，再同时写入 repeatIntervalTime(0x7C) 与 lastRepeatIntervalTime(0x80)。
        protected override void OnKeyRepeat()
        {
            if (!Clickable) return;
            if (colleague == null || !colleague.IsEnable) return;
            lastRepeatIntervalTime = Mathf.Max(
                lastRepeatIntervalTime - RepeatIntervalAcceleration, RepeatIntervalFastest);
            repeatIntervalTime = lastRepeatIntervalTime;
            Execute(InputEventType.OnKeyRepeat);
        }

        // RVA: 0x22B26F8
        protected override void OnSelect()
        {
            selectedTime = 0f;
            isSelected = true;
            float interval = RepeatIntervalInitializeTime;
            repeatIntervalTime = interval;
            lastRepeatIntervalTime = interval;
            Execute(InputEventType.OnSelect);
        }

        // RVA: 0x22B2754
        protected override void OnDeselect()
        {
            if (!isSelected) return;
            isSelected = false;
            selectedTime = 0f;
            float interval = RepeatIntervalInitializeTime;
            repeatIntervalTime = interval;
            lastRepeatIntervalTime = interval;
            Execute(InputEventType.OnDeselect);
        }

        // RVA: 0x22B27AC
        protected override void OnUpdateSelected()
        {
            if (!Clickable) return;
            if (!isSelected) return;
            Execute(InputEventType.OnUpdateSelected);
        }

        // RVA: 0x22B2810
        protected virtual void NoticeExtendComponents(InputEventType type)
        {
            if (transitionComponent != null) transitionComponent.NoticeEvent(type);
            if (soundComponent != null) soundComponent.NoticeEvent(type);
        }

        // RVA: 0x22B28FC
        protected virtual void ChangeColor()
        {
            if (!isEnableColorChange)
            {
                if (isEnableColor) ResetColor();
                else SetColorMultiply(disableColor);
                return;
            }
            if (clickable)
            {
                if (!isEnableColor) ResetColor();
                isEnableColor = true;
                return;
            }
            SetColorMultiply(disableColor);
            isEnableColor = false;
        }

        // RVA: 0x22B29B0
        protected virtual void ResetColor()
        {
            if (!isEnableColorChange) return;
            if (graphicGroup != null)
            {
                graphicGroup.ResetColor();
                return;
            }
            var info = ImageInfo;
            if (info != null) info.ResetColor();
        }

        // RVA: 0x22B2A6C
        protected virtual void SetColorMultiply(Color color)
        {
            if (!isEnableColorChange) return;
            if (graphicGroup != null)
            {
                graphicGroup.SetColorMultiply(color);
                return;
            }
            var info = ImageInfo;
            if (info != null) info.SetColorMultiply(color);
        }

        // RVA: 0x22B2B78
        protected override void Init()
        {
            base.Init();
            if ((object)transitionComponent == null)
                transitionComponent = GetComponent(DefaultTransitionClass) as ButtonTransitionBase;
            if ((object)soundComponent == null)
                soundComponent = GetComponent(DefaultSoundClass) as ButtonSoundBase;
        }

        // RVA: 0x22B2C64
        protected virtual void OnEnable() => ChangeColor();

        // RVA: 0x22B2C74
        protected virtual void Update()
        {
            if (colleague == null) return;
            if (!colleague.IsEnable) return;
            if (!isSelected) return;
            selectedTime += Time.deltaTime;
            repeatIntervalTime -= Time.deltaTime;
            if (repeatIntervalTime <= 0f) OnKeyRepeat();
            if (selectedTime >= LongPressJudgedTime) OnLongPress();
            OnUpdateSelected();
        }

        // RVA: 0x22B2D88
        public BasicButton()
        {
            isEnableColorChange = true;
            isEnableColor = true;
            isSyncColor = true;
            repeatIntervalTime = RepeatIntervalDefault;
            lastRepeatIntervalTime = RepeatIntervalDefault;
        }

        // RVA: 0x22B2E28
        static BasicButton()
        {
            DisableColorDefault = new Color(0.5f, 0.5f, 0.5f, 1f);
            LongPressJudgedTime = 0.35f;
            RepeatIntervalDefault = 0.5f;
            RepeatIntervalFastestDefault = 0.05f;
            RepeatIntervalAccelerationDefault = 0.07f;
        }
    }
}
