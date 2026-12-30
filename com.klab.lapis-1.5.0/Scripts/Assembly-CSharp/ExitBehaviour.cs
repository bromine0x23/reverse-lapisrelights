// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ExitBehaviour
//  来源：dump_model.json + IDA ARM64（0x174EDA8/0x174EE38/0x174EE40）
// =============================================================================

using UnityEngine;
using UnityEngine.Playables;
using Oz.Timeline;
using TimeLine;

public class ExitBehaviour : ScenarioBehaviour
{
    private ExitClip clipData
    {
        // RVA: 0x174EDA8
        get { return context.clip as ExitClip; }
    }

    public override bool Await
    {
        // RVA: 0x174EE38
        get { return false; }
    }

    // RVA: 0x174EE40
    public override void OnSecoundFrame(Playable playable, FrameData info, object playerData)
    {
        base.OnSecoundFrame(playable, info, playerData);

        if (!Application.isPlaying) return;
        if (clipData == null || clipData.PlayTimeLine == null) return;

        PlayableDirector director = clipData.PlayTimeLine.Resolve<PlayableDirector>();
        if (director != null)
        {
            if (director.time > 0.0)
            {
                director.Resume();
            }
            else
            {
                director.Play();
            }

            if (!string.IsNullOrEmpty(clipData.DialogID))
            {
                Dialog dialog = ScenarioKit.Instance.Timelines.GetDialog(director, clipData.DialogID);
                if (dialog != null && dialog.clipInfo != null)
                {
                    director.time = dialog.clipInfo.start;
                }
            }
        }
        else
        {
            ScenarioKit.Instance.Events.OnExit.Dispatch(false);
        }
    }

    // RVA: 0x174F070
    public ExitBehaviour() : base() { }
}
