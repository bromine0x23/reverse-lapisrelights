using UnityEngine;

namespace Jigbox.SceneTransition
{
    public abstract class BaseSceneController : MonoBehaviour
    {
        public static readonly string CallbackFinishSceneOutTransition;       // 0x0
        public static readonly string CallbackFinishSceneInTransition;        // 0x8
        public static readonly string CallbackResumeModal;                    // 0x10
        public static readonly string CallbackFinishResumeTransitionModal;    // 0x18
        public static readonly string CallbackEscape;                         // 0x20
        public static readonly string CallBackEscapeOnModal;                  // 0x28

        [UnityEngine.SerializeField] private string sceneName = string.Empty;    // 0x18
        [UnityEngine.SerializeField] private bool isNotActivate;                 // 0x20
        private bool isPause;                       // 0x21
        private bool isReadyInTransition = true;    // 0x22

        // RVA: 0x1CB016C
        public string SceneName => sceneName;

        // RVA: 0x1CB0174 / 0x1CB017C
        protected bool IsPause { get => isPause; private set => isPause = value; }

        // RVA: 0x1CB0188 / 0x1CB0190
        protected bool IsReadyInTransition
        {
            get => isReadyInTransition;
            set
            {
                isReadyInTransition = value;
                if (SceneTransitionManager.Instance.IsTransition)
                    SceneTransitionManager.Instance.IsReadyInTransition = value;
            }
        }

        // RVA: 0x1CB01D0 / 0x1CB01F0
        protected bool IsReadyLoadScene
        {
            get => SceneTransitionManager.Instance.IsReadyLoadScene;
            set
            {
                if (!SceneTransitionManager.Instance.IsTransition) return;
                SceneTransitionManager.Instance.IsReadyLoadScene = value;
            }
        }

        // RVA: 0x1CB0230
        protected virtual void OnAwake(object passingData) { }

        // RVA: 0x1CB0234
        protected virtual void OnStart() { }

        // RVA: 0x1CB0238
        protected virtual void OnUpdate() { }

        // RVA: 0x1CB023C
        protected virtual void OnEnabled() { }

        // RVA: 0x1CB0240
        protected virtual void OnDisabled() { }

        // RVA: 0x1CB0244
        protected virtual void OnDestroyed() { }

        // RVA: 0x1CB0248
        protected virtual void OnSuspend() { }

        // RVA: 0x1CB024C
        protected virtual void OnResume() { }

        // RVA: 0x1CB0250
        protected virtual void OnFinishSceneOutTransition(string nextSceneName) => IsReadyLoadScene = true;

        // RVA: 0x1CB0258
        protected virtual void OnFinishSceneInTransition() { }

        // RVA: 0x1CB025C
        protected virtual void OnResumeModal() => IsReadyInTransition = true;

        // RVA: 0x1CB0264
        protected virtual void OnFinishResumeTransitionModal() { }

        // RVA: 0x1CB0268
        protected virtual void OnEscape() { }

        // RVA: 0x1CB026C
        protected virtual void OnEscapeModal() => SceneManager.Instance.CloseModalScene(null);

        // RVA: 0x1CB0294
        private void Awake()
        {
            SceneManager.Instance.RegisterScene(sceneName, this);
            // 反汇编中该处只读取 BackKeyManager.Instance（无后续调用，返回值未使用），
            // 作用是确保回退键管理器在场景控制器初始化前创建。
            _ = BackKeyManager.Instance;
            OnAwake(SceneManager.Instance.GetPassingData(sceneName));
        }

        // RVA: 0x1CB0594
        private void Start()
        {
            if (!isNotActivate) SceneManager.Instance.ActivateScene(sceneName);
            OnStart();
            if (isReadyInTransition) IsReadyInTransition = true;
        }

        // RVA: 0x1CB06BC
        private void OnEnable() => OnEnabled();

        // RVA: 0x1CB06C8
        private void Update() => OnUpdate();

        // RVA: 0x1CB06D4
        private void OnDisable() => OnDisabled();

        // RVA: 0x1CB06E0
        private void OnDestroy()
        {
            OnDestroyed();
            SceneManager.Instance.UnregisterScene(sceneName);
        }

        // RVA: 0x1CB07B0
        private void OnApplicationPause(bool pause)
        {
            if (pause)
            {
                if (isPause) return;
                isPause = true;
                OnSuspend();
            }
            else
            {
                if (!isPause) return;
                isPause = false;
                OnResume();
            }
        }

        // RVA: 0x1CB07E8
        protected BaseSceneController() { }

        // RVA: 0x1CB0850
        static BaseSceneController()
        {
            CallbackFinishSceneOutTransition = "OnFinishSceneOutTransition";
            CallbackFinishSceneInTransition = "OnFinishSceneInTransition";
            CallbackResumeModal = "OnResumeModal";
            CallbackFinishResumeTransitionModal = "OnFinishResumeTransitionModal";
            CallbackEscape = "OnEscape";
            CallBackEscapeOnModal = "OnEscapeModal";
        }
    }
}
