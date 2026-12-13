// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  CheckArrow（全局命名空间）
//  来源：dump_model.json + IDA ARM64（checkarrow.json）
// =============================================================================

using UnityEngine;

public class CheckArrow : MonoBehaviour
{
    private GameObject arrow;       // 0x18
    private RectTransform content;  // 0x20
    private RectTransform final;    // 0x28

    // RVA: 0x19A3EF8
    private void Start()
    {
        arrow = transform.Find("Arrow").gameObject;
        content = transform.Find("Content") as RectTransform;
    }

    // RVA: 0x19A3FBC
    private void Update()
    {
        if (content == null) return;
        if (content.childCount < 1) return;

        Camera camera = Camera.current;
        if (camera == null) return;

        final = content.GetChild(content.childCount - 1) as RectTransform;

        Camera current = Camera.current;
        float selfY = current.WorldToScreenPoint(transform.position).y;
        float height = (transform as RectTransform).rect.height;

        Camera camera2 = Camera.current;
        float finalY = camera2.WorldToScreenPoint(final.position).y;
        float threshold = selfY - height * 0.5f;

        if (finalY < threshold)
        {
            if (!arrow.activeSelf) arrow.SetActive(true);
        }
        else if (arrow.activeSelf)
        {
            arrow.SetActive(false);
        }
    }

    // RVA: 0x19A41D4
    public CheckArrow() : base() { }
}
