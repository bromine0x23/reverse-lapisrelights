using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.SceneTransition
{
    public class BaseSceneTransitionController : MonoBehaviour
    {
        protected enum State
        {
            None = 0,
            SceneOutTransition = 1,
            Hold = 2,
            WaitSceneLoad = 3,
            WaitInTransition = 4,
            SceneInTransition = 5,
        }

        protected State state;                          // 0x18
        protected string nextSceneName;                 // 0x20
        protected Func<List<AsyncOperation>> loadAction; // 0x28
        protected float deltatime;                      // 0x30
        private bool isLoadedScene;                     // 0x34
        private bool isBackFromModal;                   // 0x35
        protected Action onFinishLoad;                  // 0x38

        // RVA: 0x1CB0914
        public bool IsLoadingScene => state == State.WaitSceneLoad;

        // RVA: 0x1CB0924 / 0x1CB092C
        public bool IsLoadedScene { get => isLoadedScene; protected set => isLoadedScene = value; }

        // RVA: 0x1CB0938 / 0x1CB0940
        public bool IsBackFromModal { get => isBackFromModal; set => isBackFromModal = value; }

        // RVA: 0x1CB094C / 0x1CB0954
        public Action OnFinishLoad { get => onFinishLoad; set => onFinishLoad = value; }

        // RVA: 0x1CB095C
        public virtual void Init() { }

        // RVA: 0x1CB0960
        public void SetLoadAction(string nextSceneName, Func<List<AsyncOperation>> loadAction)
        {
            this.nextSceneName = nextSceneName;
            this.loadAction = loadAction;
        }

        // RVA: 0x1CB0968
        public virtual void Begin() => state = State.SceneOutTransition;

        // RVA: 0x1CB0974
        public void DeleteLoadAction() => loadAction = null;

        // RVA: 0x1CB097C
        public void OverrideLoadAction(string sceneName, Func<List<AsyncOperation>> loadAction)
        {
            if (IsLoadedScene) return;
            SetLoadAction(sceneName, loadAction);
        }

        // RVA: 0x1CB0990
        protected virtual void OnAwake()
        {
            state = State.None;
            loadAction = null;
            deltatime = 0f;
            IsLoadedScene = false;
            DontDestroyOnLoad(gameObject);
        }

        // RVA: 0x1CB0A1C
        protected virtual void OnStart() { }

        // RVA: 0x1CB0A20
        protected virtual void OnUpdate()
        {
            switch (state)
            {
                case State.SceneOutTransition:
                    SceneOutTransition();
                    break;
                case State.Hold:
                    Hold();
                    break;
                case State.WaitInTransition:
                    WaitInTransition();
                    break;
                case State.SceneInTransition:
                    SceneInTransition();
                    break;
            }
        }

        // RVA: 0x1CB0A80
        protected virtual void OnDisabled() => SceneTransitionManager.Instance.DeleteTransition();

        // RVA: 0x1CB0B18
        protected virtual void OnFinishSceneLoad() => state = State.WaitInTransition;

        // RVA: 0x1CB0B24
        protected virtual void SceneOutTransition()
        {
            InvokeFinishSceneLoadCallback();
            state = State.Hold;
        }

        // RVA: 0x1CB0B58
        protected virtual void Hold()
        {
            if (SceneTransitionManager.Instance.IsReadyLoadScene) LoadScene();
        }

        // RVA: 0x1CB0BA4
        protected virtual void WaitInTransition() => state = State.SceneInTransition;

        // RVA: 0x1CB0BB0
        protected virtual void SceneInTransition()
        {
            if (!SceneTransitionManager.Instance.IsReadyInTransition) return;
            NoticeMessageFinishInTransition();
            Destroy(gameObject);
        }

        // RVA: 0x1CB0C60
        protected virtual void LoadScene()
        {
            state = State.WaitSceneLoad;
            if (loadAction != null)
            {
                var operations = loadAction();
                if (operations != null)
                {
                    int priority = 1;
                    foreach (var operation in operations)
                    {
                        operation.priority = priority;
                        priority++;
                    }
                    StartCoroutine(WaitingSceneLoad(operations));
                    loadAction = null;
                    IsLoadedScene = false;
                    return;
                }
            }

            InvokeFinishSceneLoadCallback();
            OnFinishSceneLoad();
            IsLoadedScene = false;
        }

        // RVA: 0x1CB0E0C
        protected virtual void InvokeFinishSceneLoadCallback()
        {
            if (onFinishLoad == null) return;
            onFinishLoad();
            onFinishLoad = null;
        }

        // RVA: 0x1CB0E3C
        protected virtual void NoticeMessageFinishOutTransition()
        {
            foreach (var controller in SceneManager.Instance.GetSceneControllers())
            {
                if (!controller.gameObject.activeSelf) continue;
                controller.SendMessage(BaseSceneController.CallbackFinishSceneOutTransition, nextSceneName);
            }
        }

        // RVA: 0x1CB0FA8
        protected virtual void NoticeMessageFinishInTransition()
        {
            string methodName = IsBackFromModal
                ? BaseSceneController.CallbackFinishResumeTransitionModal
                : BaseSceneController.CallbackFinishSceneInTransition;

            foreach (var controller in SceneManager.Instance.GetSceneControllers())
            {
                if (!controller.gameObject.activeSelf) continue;
                controller.SendMessage(methodName);
            }
        }

        // RVA: 0x1CB114C（迭代器由编译器生成状态机，对应 dump 中的 <WaitingSceneLoad>d__37）
        protected virtual IEnumerator WaitingSceneLoad(List<AsyncOperation> asyncOperations)
        {
            bool isWaitLoad = true;
            while (isWaitLoad)
            {
                bool allDone = true;
                foreach (var operation in asyncOperations) allDone &= operation.isDone;
                if (allDone) isWaitLoad = false;
                else yield return null;
            }
            InvokeFinishSceneLoadCallback();
            OnFinishSceneLoad();
        }

        // RVA: 0x1CB11F4
        private void Awake() => OnAwake();

        // RVA: 0x1CB1200
        private void Start() => OnStart();

        // RVA: 0x1CB120C
        private void Update() => OnUpdate();

        // RVA: 0x1CB1218
        private void OnDisable() => OnDisabled();

        // RVA: 0x1CB1224
        public BaseSceneTransitionController() { }
    }
}
