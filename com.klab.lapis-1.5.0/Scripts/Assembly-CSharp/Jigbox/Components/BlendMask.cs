using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public abstract class BlendMask : MaskableGraphic, ICanvasRaycastFilter
    {
        protected static readonly string ClipRangePropertyName; // 0x0

        [UnityEngine.SerializeField] protected bool isEnable = true;                          // 0xC0
        [UnityEngine.SerializeField] protected Material maskMaterial;                         // 0xC8
        [UnityEngine.SerializeField] protected RectTransform maskedTargetRoot;                // 0xD0
        [UnityEngine.SerializeField] protected bool isAutoUpdateMaskedTargets = true;         // 0xD8
        [UnityEngine.SerializeField] protected List<Material> updateTogetherMaterials = new List<Material>(); // 0xE0
        protected int lastUpdateChildCount = -1;                 // 0xE8
        protected Material defaultMaskMaterial;                  // 0xF0
        protected List<MaskedGraphic> targets = new List<MaskedGraphic>(); // 0xF8
        protected Vector4 clipRange = Vector4.zero;              // 0x100

        // RVA: 0x22B4618 / 0x22B4620
        public virtual bool IsEnable
        {
            get => isEnable;
            set
            {
                if (isEnable == value) return;
                isEnable = value;
                SetTargetMaterial();
                if (isEnable) UpdateMaskMaterial();
            }
        }

        // RVA: 0x22B468C / 0x22B4724
        public virtual Material MaskMaterial
        {
            get => maskMaterial != null ? maskMaterial : DefaultMaskMaterial;
            set
            {
                if (maskMaterial != value)
                {
                    maskMaterial = value;
                    if (isEnable) UpdateMaskMaterial();
                }
            }
        }

        // RVA: 0x22B47D4 / 0x22B4864
        public virtual RectTransform MaskedTargetRoot
        {
            get => maskedTargetRoot != null ? maskedTargetRoot : rectTransform;
            set
            {
                if (maskedTargetRoot != value)
                {
                    maskedTargetRoot = value;
                    lastUpdateChildCount = -1;
                }
            }
        }

        // RVA: 0x22B48F4 / 0x22B48FC
        public virtual bool IsAutoUpdateMaskedTargets
        {
            get => isAutoUpdateMaskedTargets;
            set
            {
                if (isAutoUpdateMaskedTargets == value) return;
                isAutoUpdateMaskedTargets = value;
            }
        }

        // RVA: 0x22B491C
        public virtual List<Material> UpdateTogetherMaterials => updateTogetherMaterials;

        // RVA: 0x22B4924
        public virtual Material DefaultMaskMaterial
        {
            get
            {
                if (defaultMaskMaterial == null)
                    defaultMaskMaterial =
                        UnityEngine.Object.Instantiate(Resources.Load(DefaultTargetMaterial)) as Material;
                return defaultMaskMaterial;
            }
        }

        // RVA: 0x22B4A38
        public virtual bool Add(Graphic target)
        {
            if (target == this) return false;
            foreach (var masked in targets)
            {
                if (masked.Graphic == target) return false;
            }

            var maskedGraphic = new MaskedGraphic(target);
            if (IsEnable) maskedGraphic.SetMaterial(MaskMaterial);
            targets.Add(maskedGraphic);
            return true;
        }

        // RVA: 0x22B4C3C
        public virtual bool Remove(Graphic target)
        {
            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i].Graphic == target)
                {
                    targets[i].SetDefault();
                    targets.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        // RVA: 0x22B4D70
        public virtual void RemoveAll()
        {
            foreach (var masked in targets) masked.SetDefault();
            targets.Clear();
        }

        // RVA: 0x22B4E80
        public virtual void UpdateTargetInChildren(RectTransform target)
        {
            var graphics = target.GetComponentsInChildren<Graphic>(true);
            if (targets.Count == 0)
            {
                foreach (var graphic in graphics)
                {
                    if (graphic == this) continue;
                    targets.Add(new MaskedGraphic(graphic));
                }
            }
            else
            {
                var newTargets = new List<MaskedGraphic>();
                foreach (var graphic in graphics)
                {
                    if (graphic == this) continue;

                    int found = -1;
                    for (int i = 0; i < targets.Count; i++)
                    {
                        if (targets[i].Graphic == graphic)
                        {
                            found = i;
                            break;
                        }
                    }
                    if (found >= 0)
                    {
                        newTargets.Add(targets[found]);
                        targets.RemoveAt(found);
                    }
                    else newTargets.Add(new MaskedGraphic(graphic));
                }
                RemoveAll();
                targets = newTargets;
            }

            SetTargetMaterial();
            UpdateMaskMaterial();
        }

        // RVA: 0x22B51AC
        public virtual void UpdateTargetInChildren() => UpdateTargetInChildren(MaskedTargetRoot);

        // RVA: 0x22B51EC
        public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (!isActiveAndEnabled) return true;
            return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPoint, eventCamera);
        }

        // RVA: 0x22B52B8
        protected virtual void SetTargetMaterial()
        {
            if (!isEnable)
            {
                foreach (var masked in targets) masked.SetDefault();
                return;
            }
            foreach (var masked in targets) masked.SetMaterial(MaskMaterial);
        }

        // RVA: 0x22B5488
        protected virtual void UpdateClipRange()
        {
            clipRange = transform.InverseTransformPoint(canvas.transform.position);

            var ratio = new Vector2(
                transform.lossyScale.x / canvas.transform.lossyScale.x,
                transform.lossyScale.y / canvas.transform.lossyScale.y);
            clipRange.x += clipRange.x * (ratio.x - 1f);
            clipRange.y += clipRange.y * (ratio.y - 1f);
            clipRange.x += (rectTransform.pivot.x - 0.5f) * rectTransform.rect.width * ratio.x;
            clipRange.y += (rectTransform.pivot.y - 0.5f) * rectTransform.rect.height * ratio.y;

            Vector2 renderSize = GetRenderSize();
            clipRange.z = renderSize.x != 0f ? 1f / (renderSize.x * 0.5f) : 0f;
            clipRange.w = renderSize.y != 0f ? 1f / (renderSize.y * 0.5f) : 0f;
            if (clipRange.z != 0f) clipRange.x *= clipRange.z;
            if (clipRange.w != 0f) clipRange.y *= clipRange.w;

            MaskMaterial.SetVector(ClipRangePropertyName, clipRange);
            foreach (var material in UpdateTogetherMaterials)
            {
                if (material == null) continue;
                material.SetVector(ClipRangePropertyName, clipRange);
            }
        }

        // RVA: 0x22B591C
        protected Vector2 GetRenderSize()
        {
            var ratio = new Vector2(
                transform.lossyScale.x / canvas.transform.lossyScale.x,
                transform.lossyScale.y / canvas.transform.lossyScale.y);
            Vector2 size = rectTransform.rect.size;
            return new Vector2(size.x * ratio.x, size.y * ratio.y);
        }

        // RVA: 0x22B5A28
        protected override void Awake()
        {
            base.Awake();
            if (IsAutoUpdateMaskedTargets)
            {
                UpdateTargetInChildren();
                lastUpdateChildCount = MaskedTargetRoot.childCount;
            }
            else
            {
                UpdateMaskMaterial();
            }
            rectTransform.hasChanged = true;
        }

        // RVA: 0x22B5ACC
        protected virtual void LateUpdate()
        {
            if (!isEnable) return;
            if (IsAutoUpdateMaskedTargets)
            {
                int childCount = MaskedTargetRoot.childCount;
                if (childCount != lastUpdateChildCount)
                {
                    lastUpdateChildCount = MaskedTargetRoot.childCount;
                    UpdateTargetInChildren();
                }
            }
            UpdateClipRange();
        }

        // RVA: 0x22B5B88
        protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear();

        // RVA: 0x22B5BA4
        protected BlendMask() { }

        // RVA: 0x22B5C88
        static BlendMask()
        {
            ClipRangePropertyName = "_ClipRange";
        }

        protected abstract string DefaultTargetMaterial { get; }
        public abstract void UpdateMaskMaterial();
    }
}
