using System;
using Jigbox.VirtualPad;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public abstract class VirtualPadActivateExtensionBase : MonoBehaviour
    {
        protected PointerEventData pointerEventData;          // 0x18
        protected VirtualPadData virtualPadData;              // 0x20
        protected Action<PointerEventData> pressRequest;      // 0x28

        // RVA: 0x1CA78BC
        public virtual void Initialize(VirtualPadData virtualPadData, Action<PointerEventData> pressRequest)
        {
            this.virtualPadData = virtualPadData;
            this.pressRequest = pressRequest;
        }

        // RVA: 0x1CA78D0
        public virtual void Activate(PointerEventData pointerEventData)
        {
            this.pointerEventData = pointerEventData;
        }

        // RVA: 0x1CA78E4
        public virtual void Deactivate()
        {
            if (pointerEventData == null) return;
            pointerEventData = null;
        }

        // RVA: 0x1CA790C
        protected virtual void EnableVirtualPad()
        {
            if (virtualPadData == null) return;
            pressRequest?.Invoke(pointerEventData);
        }

        // RVA: 0x1CA7978
        protected VirtualPadActivateExtensionBase() { }

        public abstract void OnUpdate();
    }

    public class VirtualPadView : MonoBehaviour
    {
        protected RectTransform rectTransform; // 0x18
        protected RectTransform handle;        // 0x20

        // RVA: 0x1CA8894
        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
                return rectTransform;
            }
        }

        // RVA: 0x1CA98D4
        public virtual RectTransform ValidRect => null;

        // RVA: 0x1CA98D8
        public virtual float RangeOfMotion => RectTransform.rect.width * RectTransform.rect.height;

        // RVA: 0x1CA9924
        public virtual void Activate(Vector2 position) { }

        // RVA: 0x1CA9188
        public virtual void Diactivate()
        {
            if (handle != null) handle.gameObject.SetActive(false);
        }

        // RVA: 0x1CA9928
        public virtual void UpdateHandle(Vector2 position)
        {
            if (handle != null) handle.localPosition = position;
        }

        // RVA: 0x1CA9234
        public VirtualPadView() { }
    }

    public class VirtualPadDynamicView : VirtualPadView
    {
        protected RectTransform validRect; // 0x28

        // RVA: 0x1CA9000
        public override RectTransform ValidRect => validRect != null ? validRect : base.ValidRect;

        // RVA: 0x1CA908C
        public override void Activate(Vector2 position)
        {
            gameObject.SetActive(true);
            transform.position = position;
        }

        // RVA: 0x1CA914C
        public override void Diactivate()
        {
            base.Diactivate();
            gameObject.SetActive(false);
        }

        // RVA: 0x1CA9204
        protected virtual void Awake()
        {
            gameObject.SetActive(false);
        }

        // RVA: 0x1CA922C
        public VirtualPadDynamicView() { }
    }

    public class VirtualPadLookAtOperator : VirtualPadUpdateReceiver
    {
        protected VirtualPadRotationOperator.RotationAxis axis; // 0x18

        // RVA: 0x1CA923C
        public override void OnUpdate(VirtualPadData data)
        {
            Vector3 euler;
            switch (axis)
            {
                case VirtualPadRotationOperator.RotationAxis.X:
                    euler = new Vector3(data.EulerAngle, 0f, 0f);
                    break;
                case VirtualPadRotationOperator.RotationAxis.Y:
                    euler = new Vector3(0f, data.EulerAngle, 0f);
                    break;
                case VirtualPadRotationOperator.RotationAxis.Z:
                    euler = new Vector3(0f, 0f, data.EulerAngle);
                    break;
                default:
                    euler = Vector3.zero;
                    break;
            }
            transform.localEulerAngles = euler;
        }

        // RVA: 0x1CA934C
        public VirtualPadLookAtOperator() { }
    }

    public class VirtualPadPositionOperator : VirtualPadUpdateReceiver
    {
        public enum MotionPlane
        {
            XY = 0,
            XZ = 1,
        }

        protected MotionPlane motionPlane; // 0x18
        protected float velocityMax;       // 0x1C

        // RVA: 0x1CA95C8
        // [推断] 平面映射按枚举与 Axis 分量还原
        public override void OnUpdate(VirtualPadData data)
        {
            Vector3 delta;
            switch (motionPlane)
            {
                case MotionPlane.XZ:
                    delta = new Vector3(data.Axis.x, 0f, data.Axis.y);
                    break;
                default:
                    delta = new Vector3(data.Axis.x, data.Axis.y, 0f);
                    break;
            }
            transform.localPosition += delta * velocityMax;
        }

        // RVA: 0x1CA96E4
        public VirtualPadPositionOperator() { }
    }

    public class VirtualPadRotationOperator : VirtualPadUpdateReceiver
    {
        public enum RotationAxis
        {
            X = 0,
            Y = 1,
            Z = 2,
        }

        protected RotationAxis horizontalRotationAxis; // 0x18
        protected RotationAxis verticalRotationAxis;   // 0x1C
        protected float rotationSpeed;                 // 0x20
        protected Vector3 localAngle;                  // 0x24

        // RVA: 0x1CA96F4
        // [推断] 两轴角度按 Axis 分量与旋转速度累加
        public override void OnUpdate(VirtualPadData data)
        {
            Vector3 angle = localAngle;
            int horizontal = (int)horizontalRotationAxis;
            int vertical = (int)verticalRotationAxis;

            angle[horizontal] += data.Axis.x * rotationSpeed;
            angle[vertical] -= data.Axis.y * rotationSpeed;

            localAngle = angle;
            transform.localEulerAngles = angle;
        }

        // RVA: 0x1CA9810
        protected virtual void Awake()
        {
            localAngle = transform.localEulerAngles;
        }

        // RVA: 0x1CA984C
        public VirtualPadRotationOperator() { }
    }

    public class VirtualPadOffsetExtension : VirtualPadActivateExtensionBase
    {
        protected float activateThreshold;      // 0x30
        protected float activateSecondsOffset;  // 0x34
        protected float elapsedSeconds;         // 0x38
        protected Vector2 fromPosition;         // 0x3C
        protected bool isCalculatingThreshold;  // 0x44

        // RVA: 0x1CA935C / 0x1CA9364
        public float ActivateThreshold { get => activateThreshold; set => activateThreshold = value; }
        // RVA: 0x1CA936C / 0x1CA9374
        public float ActivateSecondsOffset { get => activateSecondsOffset; set => activateSecondsOffset = value; }

        // RVA: 0x1CA937C
        public override void Activate(PointerEventData pointerEventData)
        {
            if (this.pointerEventData != null) return;
            this.pointerEventData = pointerEventData;
            elapsedSeconds = 0f;
            fromPosition = Vector2.zero;
        }

        // RVA: 0x1CA9408
        // [推断] 阈值与时间偏移按字段语义还原
        public override void OnUpdate()
        {
            if (pointerEventData == null) return;

            elapsedSeconds += Time.deltaTime;
            if (elapsedSeconds < activateSecondsOffset) return;

            if (IsOverThreshold(fromPosition, pointerEventData.position)) EnableVirtualPad();
        }

        // RVA: 0x1CA94B0
        protected virtual bool IsOverThreshold(Vector2 from, Vector2 current)
            => Vector2.Distance(from, current) > activateThreshold;

        // RVA: 0x1CA9554
        public VirtualPadOffsetExtension()
        {
            fromPosition = Vector2.zero;
        }
    }
}
