namespace Jigbox.SceneTransition
{
    public abstract class RestrictedBaseSceneController<T> : BaseSceneController
    {
        // RVA: 0x2B2B21C
        protected sealed override void OnAwake(object passingData)
        {
            if (passingData == null) OnAwake(default(T));
            else if (passingData is T value) OnAwake(value);
        }

        // RVA: 0x2B2B2F0
        protected virtual void OnAwake(T passingData) { }
    }

    public class RestrictedStackableBaseSceneController<T> : StackableBaseSceneController
    {
        // RVA: 0x2B2B364
        protected sealed override void OnAwake(object passingData)
        {
            if (passingData == null) OnAwake(default(T));
            else if (passingData is T value) OnAwake(value);
        }

        // RVA: 0x2B2B438
        protected virtual void OnAwake(T passingData) { }
    }
}
