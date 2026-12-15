// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UILiveDialog
//  实时对话框：监听 OnRefreshDialogData，并以打字机效果刷新文本。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using Jigbox.Components;
using Oz.Timeline;
using UnityEngine;
using UnityEngine.UI;

public class UILiveDialog : UIView
{
    public GameObject MarkLeft;
    public Text NameLeft;
    public string UserKeyName;
    public Text DialogLeft;
    public TextView DialogView;
    public string DialogText;
    private float CurrentPercent;

    // RVA: 0x1724C24
    private void OnEnable()
    {
        Reset();
    }

    // RVA: 0x1724C30
    public override void RegistEvent()
    {
        base.RegistEvent();
        Kit.Events.OnRefreshDialogData.AddEventListener(RefreshData);
    }

    // RVA: 0x1724CF0
    public override void UnRegistEvent()
    {
        base.UnRegistEvent();
        Kit.Events.OnRefreshDialogData.RemoveEventListener(RefreshData);
    }

    // RVA: 0x1724DB0
    private void RefreshData(Dialog obj, float Percent = 0)
    {
        DialogText = Kit.Language.Get(obj.Textkey);
        NameLeft.text = Kit.Language.Get(obj.NameKey);
        CurrentPercent = Percent;
        if (Percent >= 1f)
        {
            RefreshView();
        }
    }

    // RVA: 0x1725060
    private void Update()
    {
        if (CurrentPercent < 1f)
        {
            RefreshView();
        }
    }

    // RVA: 0x1724E7C
    private void RefreshView()
    {
        CurrentPercent += Time.deltaTime * 0.5f;
        int visible = Mathf.Clamp(
            (int)(CurrentPercent * DialogText.Length), 0, DialogText.Length);
        if (DialogLeft)
        {
            DialogLeft.text = DialogText.Substring(0, visible);
        }
        if (DialogView)
        {
            DialogView.Text = DialogText;
            DialogView.VisibleLength = visible;
        }
        if (MarkLeft)
        {
            MarkLeft.SetActive(CurrentPercent >= 0.98f);
        }
    }

    // RVA: 0x1725078
    public virtual void OnClickDialog()
    {
        ScenarioKit.Instance.Events.OnClickDialog.Dispatch(this);
    }

    // RVA: 0x17250E8
    public UILiveDialog()
    {
        UserKeyName = "[USER_NAME]";
        DialogText = "";
    }
}
