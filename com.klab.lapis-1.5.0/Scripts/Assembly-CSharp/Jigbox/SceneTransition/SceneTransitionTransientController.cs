namespace Jigbox.SceneTransition
{
    public class SceneTransitionTransientController
    {
        protected BaseSceneTransitionController transitionController; // 0x10

        // RVA: 0x180D860 / 0x180D868
        public bool IsBack { get; protected set; }

        // RVA: 0x180D874
        public SceneTransitionTransientController(BaseSceneTransitionController transitionController, bool isBack = false)
        {
            this.transitionController = transitionController;
            IsBack = isBack;
        }

        // RVA: 0x180D8B4
        public void BeginTransition() => SceneTransitionManager.Instance.Begin(transitionController);
    }
}
