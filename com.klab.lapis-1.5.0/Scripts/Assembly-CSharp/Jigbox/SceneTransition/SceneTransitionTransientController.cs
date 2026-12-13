namespace Jigbox.SceneTransition
{
    public class SceneTransitionTransientController
    {
        protected BaseSceneTransitionController transitionController; // 0x10
        private bool isBack;                                          // 0x18

        // RVA: 0x180D860 / 0x180D868
        public bool IsBack { get => isBack; protected set => isBack = value; }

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
