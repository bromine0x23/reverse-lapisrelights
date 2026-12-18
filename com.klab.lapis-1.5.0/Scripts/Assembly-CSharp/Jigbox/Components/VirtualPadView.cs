using System;
using Jigbox.VirtualPad;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    [RequireComponent(typeof(VirtualPadController))]
    public abstract class VirtualPadActivateExtensionBase : MonoBehaviour
    {
        protected PointerEventData pointerEventData;          // 0x18
        protected VirtualPadData virtualPadData;              // 0x20
        protected Action<PointerEventData> pressRequest;      // 0x28

        // RVA: 0x1CA78BC
        public virtual void Initialize(VirtualPadData virtualPadData, Action<PointerEventData> pressRequest)
        {
            if (this.virtualPadData != null) return;
            this.virtualPadData = virtualPadData;
            this.pressRequest = pressRequest;
        }

        // RVA: 0x1CA78D0
        public virtual void Activate(PointerEventData pointerEventData)
        {
            if (this.pointerEventData != null) return;
            this.pointerEventData = pointerEventData;
        }

        // RVA: 0x1CA78E4
        public virtual void Deactivate()
        {
            if (pointerEventData == null) return;
            pointerEventData = null;
            virtualPadData.IsEnabled = false;
        }

        // RVA: 0x1CA790C
        protected virtual void EnableVirtualPad()
        {
            virtualPadData.IsEnabled = true;
            pressRequest(pointerEventData);
        }

        // RVA: 0x1CA7978
        protected VirtualPadActivateExtensionBase() { }

        public abstract void OnUpdate();
    }

    [RequireComponent(typeof(RectTransform))]
    public class VirtualPadView : MonoBehaviour
    {
        protected RectTransform rectTransform; // 0x18
        [HideInInspector, SerializeField] protected RectTransform handle; // 0x20

        // RVA: 0x1CA8894
        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null) rectTransform = transform as RectTransform;
                return rectTransform;
            }
        }

        // RVA: 0x1CA98D4
        public virtual RectTransform ValidRect => RectTransform;

        // RVA: 0x1CA98D8
        public virtual float RangeOfMotion => RectTransform.rect.size.x * 0.5f;

        // RVA: 0x1CA9924
        public virtual void Activate(Vector2 position) { }

        // RVA: 0x1CA9188
        public virtual void Diactivate()
        {
            handle.localPosition = Vector3.zero;
        }

        // RVA: 0x1CA9928
        public virtual void UpdateHandle(Vector2 position)
        {
            handle.localPosition = position;
        }

        // RVA: 0x1CA9234
        public VirtualPadView() { }
    }

    public class VirtualPadDynamicView : VirtualPadView
    {
        [HideInInspector, SerializeField] protected RectTransform validRect; // 0x28

        // RVA: 0x1CA9000
        public override RectTransform ValidRect => validRect != null ? validRect : RectTransform;

        // RVA: 0x1CA908C
        public override void Activate(Vector2 position)
        {
            gameObject.SetActive(true);
            transform.localPosition = position;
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
        [SerializeField] protected VirtualPadRotationOperator.RotationAxis axis; // 0x18

        // RVA: 0x1CA923C
        public override void OnUpdate(VirtualPadData data)
        {
            Vector3 euler = Vector3.zero;
            switch (axis)
            {
                case VirtualPadRotationOperator.RotationAxis.X:
                    euler.x = -data.EulerAngle;
                    break;
                case VirtualPadRotationOperator.RotationAxis.Y:
                    euler.y = -data.EulerAngle;
                    break;
                case VirtualPadRotationOperator.RotationAxis.Z:
                    euler.z = data.EulerAngle;
                    break;
            }
            transform.localEulerAngles = euler;
        }

        // RVA: 0x1CA934C
        public VirtualPadLookAtOperator() { axis = VirtualPadRotationOperator.RotationAxis.Y; }
    }

    public class VirtualPadPositionOperator : VirtualPadUpdateReceiver
    {
        public enum MotionPlane
        {
            XY = 0,
            XZ = 1,
        }

        [SerializeField] protected MotionPlane motionPlane; // 0x18
        [SerializeField] protected float velocityMax;       // 0x1C

        // RVA: 0x1CA95C8
        public override void OnUpdate(VirtualPadData data)
        {
            Vector3 delta = Vector3.zero;
            delta.x = data.Axis.x * velocityMax;
            if (motionPlane == MotionPlane.XY)
                delta.y = data.Axis.y * velocityMax;
            else
                delta.z = data.Axis.y * velocityMax;
            transform.localPosition += delta;
        }

        // RVA: 0x1CA96E4
        public VirtualPadPositionOperator() { velocityMax = 1f; }
    }

    public class VirtualPadRotationOperator : VirtualPadUpdateReceiver
    {
        public enum RotationAxis
        {
            X = 0,
            Y = 1,
            Z = 2,
        }

        [SerializeField] protected RotationAxis horizontalRotationAxis; // 0x18
        [SerializeField] protected RotationAxis verticalRotationAxis;   // 0x1C
        [SerializeField] protected float rotationSpeed;                 // 0x20
        protected Vector3 localAngle;                  // 0x24

        // RVA: 0x1CA96F4
        public override void OnUpdate(VirtualPadData data)
        {
            switch (horizontalRotationAxis)
            {
                case RotationAxis.X: localAngle.x += rotationSpeed * data.Axis.x; break;
                case RotationAxis.Y: localAngle.y -= rotationSpeed * data.Axis.x; break;
                case RotationAxis.Z: localAngle.z -= rotationSpeed * data.Axis.x; break;
            }
            switch (verticalRotationAxis)
            {
                case RotationAxis.X: localAngle.x += rotationSpeed * data.Axis.y; break;
                case RotationAxis.Y: localAngle.y -= rotationSpeed * data.Axis.y; break;
                case RotationAxis.Z: localAngle.z -= rotationSpeed * data.Axis.y; break;
            }
            transform.localEulerAngles = localAngle;
        }

        // RVA: 0x1CA9810
        protected virtual void Awake()
        {
            localAngle = transform.localEulerAngles;
        }

        // RVA: 0x1CA984C
        public VirtualPadRotationOperator()
        {
            horizontalRotationAxis = RotationAxis.Y;
            rotationSpeed = 1f;
            localAngle = Vector3.zero;
        }
    }

    public class VirtualPadOffsetExtension : VirtualPadActivateExtensionBase
    {
        [SerializeField] protected float activateThreshold;      // 0x30
        [SerializeField] protected float activateSecondsOffset;  // 0x34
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
            isCalculatingThreshold = false;
            fromPosition = Vector2.zero;
        }

        // RVA: 0x1CA9408
        public override void OnUpdate()
        {
            if (pointerEventData == null) return;
            if (isCalculatingThreshold)
            {
                if (IsOverThreshold(fromPosition, pointerEventData.position)) EnableVirtualPad();
            }
            else
            {
                elapsedSeconds += Time.deltaTime;
                if (elapsedSeconds >= activateSecondsOffset)
                {
                    isCalculatingThreshold = true;
                    fromPosition = pointerEventData.position;
                }
            }
        }

        // RVA: 0x1CA94B0
        protected virtual bool IsOverThreshold(Vector2 from, Vector2 current)
            => Vector2.Distance(from, current) >= activateThreshold;

        // RVA: 0x1CA9554
        public VirtualPadOffsetExtension()
        {
            fromPosition = Vector2.zero;
        }
    }
}
