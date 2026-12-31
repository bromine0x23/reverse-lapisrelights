using System.Collections.Generic;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class ImitateInputTarget : UIBehaviour, ICanvasRaycastFilter
    {
        protected RectTransform rectTransform; // 0x18
        protected Bounds cachedBounds;          // 0x20
        protected Vector3 cachedPosition;       // 0x38
        protected Vector3 cachedScale;          // 0x44
        protected bool rectTransformChanged;    // 0x50

        // RVA: 0x1E2063C
        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null) rectTransform = transform as RectTransform;
                return rectTransform;
            }
        }

        // RVA: 0x1E206E8 / 0x1E206F0
        public bool ThroughValidateFromInputModule
        {
            get;
            set;
        }

        // RVA: 0x1E206FC
        public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (!isActiveAndEnabled) return false;
            if (this.ThroughValidateFromInputModule) return true;

            var rect = RectTransform;

            if (rectTransformChanged || cachedPosition != rect.position || cachedScale != rect.lossyScale)
            {
                cachedBounds = RectTransformUtils.GetBounds(rect);
                cachedPosition = rect.position;
                cachedScale = rect.lossyScale;
                rectTransformChanged = false;
            }

            Vector3 worldPoint = screenPoint;
            if (eventCamera != null)
                RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    rect, screenPoint, eventCamera, out worldPoint);

            bool inside = worldPoint.x >= cachedBounds.min.x && worldPoint.x <= cachedBounds.max.x
                          && worldPoint.y >= cachedBounds.min.y && worldPoint.y <= cachedBounds.max.y;
            return !inside;
        }

        // RVA: 0x1E20A04
        protected override void Start()
        {
            base.Start();
            var rect = RectTransform;
            cachedBounds = RectTransformUtils.GetBounds(rect);
            cachedPosition = rect.position;
            cachedScale = rect.lossyScale;
            this.ThroughValidateFromInputModule = false;
        }

        // RVA: 0x1E20A94
        protected override void OnEnable()
        {
            base.OnEnable();
            ImitateInputTargetManager.Register(this);
        }

        // RVA: 0x1E20C08
        protected override void OnDisable()
        {
            base.OnDisable();
            ImitateInputTargetManager.Unregister(this);
        }

        // RVA: 0x1E20DD4
        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            rectTransformChanged = true;
        }

        // RVA: 0x1E20E00
        public ImitateInputTarget()
        {
            cachedPosition = Vector3.zero;
            cachedScale = Vector3.one;
        }
    }

    public sealed class ImitateInputTargetManager : MonoBehaviour
    {
        private static ImitateInputTargetManager instance; // 0x0
        [UnityEngine.SerializeField] private Dictionary<GameObject, ImitateInputTarget> targets; // 0x18

        // RVA: 0x1E1F500
        public static ImitateInputTargetManager Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("ImitateInputTargetManager");
                    instance = go.AddComponent<ImitateInputTargetManager>();
                    Object.DontDestroyOnLoad(go);
                    go.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSave;
                }
                return instance;
            }
        }

        // RVA: 0x1E20B04
        public static void Register(ImitateInputTarget target)
        {
            if (!Instance.targets.ContainsKey(target.gameObject))
                Instance.targets.Add(target.gameObject, target);
        }

        // RVA: 0x1E20C78
        public static void Unregister(ImitateInputTarget target)
        {
            if (instance == null) return;
            if (Instance.targets.ContainsKey(target.gameObject))
                Instance.targets.Remove(target.gameObject);
        }

        // RVA: 0x1E1F670
        public void ChangeValidate(bool throughValidate)
        {
            foreach (var pair in targets)
                pair.Value.ThroughValidateFromInputModule = throughValidate;
        }

        // RVA: 0x1E20568
        public bool IsValidTarget(GameObject gameObject)
            => targets.ContainsKey(gameObject);

        // RVA: 0x1E20E88
        private void OnDestroy()
        {
            instance = null;
        }

        // RVA: 0x1E20EF0
        public ImitateInputTargetManager()
        {
            targets = new Dictionary<GameObject, ImitateInputTarget>();
        }

        // RVA: 0x1E20F60
        static ImitateInputTargetManager() { }
    }
}
