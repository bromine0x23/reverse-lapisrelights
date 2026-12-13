namespace Jigbox.SceneTransition
{
    public interface ISceneUnloadHandler
    {
        void OnWillUnload(SceneTransitionTransientController transientController);
    }
}
