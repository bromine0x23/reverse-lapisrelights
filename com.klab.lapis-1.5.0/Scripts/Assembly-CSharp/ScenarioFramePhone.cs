// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScenarioFramePhone
//  来源：dump_model.json + IDA ARM64（0x1B7FC50/0x1B7FC54）
// =============================================================================

using UnityEngine;

public class ScenarioFramePhone : ScenarioFramework
{
    // RVA: 0x1B7FC50
    public override void CreateKit()
    {
    }

    // RVA: 0x1B7FC54
    public override void ReCreateKit()
    {
        ScenarioKit.Instance.Actors.transform.position = new Vector3(100f, 0f, 0f);

        foreach (Transform child in ScenarioKit.Instance.Actors.transform)
            child.localPosition = Vector3.zero;

        if (ScenarioKit.Instance.UI != null)
            Object.DestroyImmediate(ScenarioKit.Instance.UI.gameObject);
    }

    // RVA: 0x1B7FFC8
    public ScenarioFramePhone() : base() { }
}
