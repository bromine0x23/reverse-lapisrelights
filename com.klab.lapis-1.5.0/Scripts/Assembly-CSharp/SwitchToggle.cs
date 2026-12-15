// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SwitchToggle
//  Toggle 扩展：按开关状态淡入/淡出 graphicOff（toggleTransition.None 视为瞬时切换）。
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class SwitchToggle : Toggle
{
    public Graphic graphicOff;

    // RVA: 0x1ACDBE4
    protected override void OnEnable()
    {
        base.OnEnable();
        PlayOffEffect(true);
    }

    // RVA: 0x1ACDCE4
    protected override void Start()
    {
        base.Start();
        PlayOffEffect(true);
        onValueChanged.AddListener(OnValueChanged);
    }

    // RVA: 0x1ACDC10
    private void PlayOffEffect(bool instant)
    {
        if (graphicOff == null)
        {
            return;
        }

        graphicOff.CrossFadeAlpha(
            isOn ? 0f : 1f,
            instant ? 0f : 0.1f,
            true);
    }

    // RVA: 0x1ACDD98
    private void OnValueChanged(bool isOn)
    {
        PlayOffEffect(toggleTransition == ToggleTransition.None);
    }

    // RVA: 0x1ACDDA8
    public SwitchToggle()
    {
    }
}
