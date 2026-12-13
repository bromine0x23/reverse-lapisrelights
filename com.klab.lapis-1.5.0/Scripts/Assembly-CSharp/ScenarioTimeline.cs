// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScenarioTimeline
//  来源：dump_model.json + IDA ARM64（0x1941768 / 0x1941A34 / 0x1941AD0）
// =============================================================================

using UnityEngine;

public class ScenarioTimeline : ReferenceObject
{
    public ScenarioTimeline EndPlay;   // 0x20

    // RVA: 0x1941768
    public void Play(ScenarioTimeline end)
    {
        EndPlay = end;

        SceneTimelineRebinder rebinder = GetComponent<SceneTimelineRebinder>();
        rebinder.Rebind();
        rebinder.Director.Play();
    }

    // RVA: 0x1941A34
    public void Resume()
    {
        SceneTimelineRebinder rebinder = GetComponent<SceneTimelineRebinder>();
        if (rebinder.Director.time > 0.0)
        {
            rebinder.Director.Resume();
        }
        else
        {
            Play(null);
        }
    }

    // RVA: 0x1941AD0
    public void End()
    {
        if (EndPlay != null)
        {
            EndPlay.Resume();
        }
    }

    // RVA: 0x1941B60
    public ScenarioTimeline() : base() { }
}
