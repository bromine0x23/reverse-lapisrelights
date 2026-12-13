using System;
using UnityEngine;

namespace Jigbox.Components
{
    public class VariableListCell : MonoBehaviour
    {
        [SerializeField] private bool isVariable;    // 0x18
        [SerializeField] private float cellSize;     // 0x1C
        [SerializeField] private float spacingFront; // 0x20
        [SerializeField] private float spacingBack;  // 0x24
        private int index;                           // 0x28
        private RectTransform rectTransform;         // 0x30

        // RVA: 0x1CA38D8
        public virtual bool IsVariable => isVariable;

        // RVA: 0x1CA38E0 / 0x1CA38E8
        public virtual float CellSize { get => cellSize; set => cellSize = value; }
        // RVA: 0x1CA38F0 / 0x1CA38F8
        public virtual float SpacingFront { get => spacingFront; set => spacingFront = value; }
        // RVA: 0x1CA3900 / 0x1CA3908
        public virtual float SpacingBack { get => spacingBack; set => spacingBack = value; }

        // RVA: 0x1CA3910 / 0x1CA3918
        public int Index { get => index; set => index = value; }

        // RVA: 0x1CA3920
        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
                return rectTransform;
            }
        }

        // RVA: 0x1CA39B8（lambda 体 <get_Generator>b__23_0: 0x1CA3A48）
        public virtual Func<Transform, VariableListCell> Generator
            => parent => Instantiate(this, parent, false);

        // RVA: 0x1CA3A30
        public VariableListCell()
        {
            isVariable = true;
            index = int.MaxValue;
        }

    }
}
