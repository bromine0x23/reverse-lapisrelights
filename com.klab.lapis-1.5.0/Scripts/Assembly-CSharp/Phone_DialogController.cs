// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Phone_DialogController
//  Phone 对话控制器：监听 OnRefreshDialogData 并把当前对话数据转发给 Lua GetCurDialog。
// =============================================================================

using Oz.Timeline;

public class Phone_DialogController : DialogController
{
    public string UserKeyName = "[USER_NAME]";

    // RVA: 0x19B72E0
    public override void RegistEvent()
    {
        base.RegistEvent();
        Kit.Events.OnRefreshDialogData.AddEventListener(RefreshData);
    }

    // RVA: 0x19B73A0
    private void RefreshData(Dialog arg1, float arg2)
    {
        if (arg2 < 0f)
        {
            return;
        }

        string text = Kit.Language.Get(arg1.Textkey);
        Kit.Lua.Call<string, int, int, string>(
            "GetCurDialog",
            text,
            arg1.ActorId,
            (int)arg1.Flag,
            arg1.NameKey);
    }

    // RVA: 0x19B7488
    public override void UnRegistEvent()
    {
        base.UnRegistEvent();
        Kit.Events.OnRefreshDialogData.RemoveEventListener(RefreshData);
    }

    // RVA: 0x19B7548
    public Phone_DialogController()
    {
    }
}
