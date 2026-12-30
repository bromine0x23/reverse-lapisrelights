// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UITextPreferredWidthCalculator / UIWalkingLantern
//  来源：dump_model.json + IDA ARM64（smallbatch3.json）
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class UITextPreferredWidthCalculator : MonoBehaviour
{
    // RVA: 0x1E05F44
    private void Awake()
    {
        Text text = GetComponent<Text>();
        if (text == null) return;

        float width = text.preferredWidth;
        RectTransform rect = text.rectTransform;
        rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
    }

    // RVA: 0x1E0604C
    public UITextPreferredWidthCalculator() : base() { }
}

public class UIWalkingLantern : MonoBehaviour
{
    public RectTransform child;   // 0x18
    public float offset;          // 0x20
    public float speed;           // 0x24

    // RVA: 0x189B8B4
    private void Update()
    {
        RectTransform self = transform as RectTransform;
        if (self == null) return;

        float width = self.rect.width;
        Vector3 pos = child.localPosition;
        pos.x -= speed * Time.deltaTime;

        if (pos.x < offset - width) pos.x = width;

        child.localPosition = pos;
    }

    // RVA: 0x189BA34
    public UIWalkingLantern() : base()
    {
        speed = 10f;
    }
}
