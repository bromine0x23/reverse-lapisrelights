using AR;
using SeanLib.Core.Event;

public class AREvents : Module
{
    public static Signal<string> OnError;
    public static Signal<int> OnStateChanged;
    public static Signal<int> OnARStepChanged;
    public static Signal<int> OnActorBehaviourComplete;

    // RVA: 0x162C344
    public override void RegistEvent()
    {
        // RVA: 0x162C90C
        OnError.AddEventListener(str => ARRoot.Instance.GetModule<ARLua>().Call<string>("OnError", str, null));
        // RVA: 0x162C99C
        OnStateChanged.AddEventListener(i => ARRoot.Instance.GetModule<ARLua>().Call<int>("OnStateChanged", i, null));
        // RVA: 0x162CA2C
        OnARStepChanged.AddEventListener(i => ARRoot.Instance.GetModule<ARLua>().Call<int>("OnARStepChanged", i, null));
        // RVA: 0x162CABC
        OnActorBehaviourComplete.AddEventListener(i => ARRoot.Instance.GetModule<ARLua>().Call<int>("OnActorBehaviourComplete", i, null));
    }

    // RVA: 0x162C6D0
    public override void UnRegistEvent()
    {
        OnError.Clear();
        OnStateChanged.Clear();
        OnARStepChanged.Clear();
        OnActorBehaviourComplete.Clear();
    }

    // RVA: 0x162C7AC
    public AREvents() : base() { }

    // RVA: 0x162C7B4
    static AREvents()
    {
        OnError = new Signal<string>();
        OnStateChanged = new Signal<int>();
        OnARStepChanged = new Signal<int>();
        OnActorBehaviourComplete = new Signal<int>();
    }
}
