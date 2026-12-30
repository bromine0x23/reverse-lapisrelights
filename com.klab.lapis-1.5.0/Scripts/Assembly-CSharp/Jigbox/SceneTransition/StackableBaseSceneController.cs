using UnityEngine;

namespace Jigbox.SceneTransition
{
    public class StackableBaseSceneController : BaseSceneController
    {
        [UnityEngine.SerializeField] protected string backTargetSceneName = string.Empty; // 0x28
        [UnityEngine.SerializeField] protected bool autoRemoveStack;                      // 0x30

        // RVA: 0x180D8E8 / 0x180D8F0
        public bool AutoRemoveStack { get => autoRemoveStack; set => autoRemoveStack = value; }

        // RVA: 0x180D8FC
        protected override void OnEscape() => BackScene();

        // RVA: 0x180D90C
        protected virtual void BackScene()
        {
            autoRemoveStack = false;
            StackableSceneManager.Instance.BackScene(backTargetSceneName, null, null);
        }

        // RVA: 0x180DA58
        private void Awake()
        {
            StackableSceneManager.Instance.RegisterScene(SceneName, this);
            _ = BackKeyManager.Instance;
            OnAwake(StackableSceneManager.Instance.GetPassingData(SceneName));
        }

        // RVA: 0x180DB04
        private void OnDestroy()
        {
            OnDestroyed();
            StackableSceneManager.Instance.UnregisterScene(SceneName);
            if (autoRemoveStack) StackableSceneManager.Instance.AutoRemoveSceneStack(SceneName);
        }

        // RVA: 0x180DCB0
        public StackableBaseSceneController() { }
    }
}
