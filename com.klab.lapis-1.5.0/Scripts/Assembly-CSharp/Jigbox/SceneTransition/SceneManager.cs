using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jigbox.SceneTransition
{
    public partial class SceneManager
    {
        protected static SceneManager instance;                                             // 0x0
        protected Dictionary<string, BaseSceneController> loadedSceneControllers =
            new Dictionary<string, BaseSceneController>();                                  // 0x10
        protected Stack<SceneManager.ModalStatus> modalSceneStack =
            new Stack<SceneManager.ModalStatus>();                                          // 0x18
        protected SceneManager.ModalStatus lastUnloadModalScene;                            // 0x20
        protected Dictionary<string, object> passingData =
            new Dictionary<string, object>();                                               // 0x28
        protected List<string> willLoadModal = new List<string>();                          // 0x30
        protected string currentSceneName = string.Empty;                                   // 0x38

        // RVA: 0x1CAFE5C
        public static SceneManager Instance
        {
            get
            {
                if (instance == null) instance = new SceneManager();
                return instance;
            }
        }

        // RVA: 0x1CB1544
        public string CurrentSceneName => currentSceneName;

        // RVA: 0x1CAFED8
        public string CurrentModalSceneName =>
            modalSceneStack.Count > 0 ? modalSceneStack.Peek().SceneName : string.Empty;

        // RVA: 0x1CB154C
        public virtual bool LoadScene(string sceneName, string transitionResourcePath = null)
        {
            if (SceneTransitionManager.Instance.IsTransition) return false;
            var controller = SceneTransitionManager.Instance.CreateTransition(transitionResourcePath);
            controller.SetLoadAction(sceneName, () => LoadDefault(sceneName));

            int unloadHandlerCount = 0;
            foreach (var sceneController in loadedSceneControllers.Values)
            {
                if (!(sceneController is ISceneUnloadHandler unloadHandler)) continue;
                unloadHandler.OnWillUnload(new SceneTransitionTransientController(controller, false));
                unloadHandlerCount++;
            }

            if (unloadHandlerCount == 0) SceneTransitionManager.Instance.Begin(controller);
            return true;
        }

        // RVA: 0x1CB1A88
        public virtual bool OpenModalScene(string sceneName, string transitionResourcePath = null)
        {
            if (SceneTransitionManager.Instance.IsTransition) return false;
            var controller = SceneTransitionManager.Instance.CreateTransition(transitionResourcePath);
            controller.SetLoadAction(sceneName, () => LoadModal(sceneName));
            willLoadModal.Add(sceneName);
            SceneTransitionManager.Instance.Begin(controller);
            return true;
        }

        // RVA: 0x1CB1BB0
        public virtual bool CloseModalScene(string transitionResourcePath = null)
        {
            if (SceneTransitionManager.Instance.IsTransition) return false;
            if (modalSceneStack.Count == 0) return false;

            var controller = SceneTransitionManager.Instance.CreateTransition(transitionResourcePath);
            controller.SetLoadAction(string.Empty, UnloadModal);
            controller.OnFinishLoad = ActivateSceneBeforeModal;
            controller.IsBackFromModal = true;

            var modal = modalSceneStack.Peek();
            if (modal.SceneController is ISceneUnloadHandler unloadHandler)
                unloadHandler.OnWillUnload(new SceneTransitionTransientController(controller, false));
            else
                SceneTransitionManager.Instance.Begin(controller);
            return true;
        }

        // RVA: 0x1CB1DC0
        public virtual bool CloseModalSceneAll(string transitionResourcePath = null)
        {
            if (SceneTransitionManager.Instance.IsTransition) return false;
            if (modalSceneStack.Count == 0) return false;

            var controller = SceneTransitionManager.Instance.CreateTransition(transitionResourcePath);
            controller.SetLoadAction(string.Empty, UnloadModalAll);
            controller.OnFinishLoad = ActivateSceneBeforeModal;
            controller.IsBackFromModal = true;

            int unloadHandlerCount = 0;
            foreach (var modal in modalSceneStack)
            {
                if (!(modal.SceneController is ISceneUnloadHandler unloadHandler)) continue;
                unloadHandler.OnWillUnload(new SceneTransitionTransientController(controller, false));
                unloadHandlerCount++;
            }

            if (unloadHandlerCount == 0) SceneTransitionManager.Instance.Begin(controller);
            return true;
        }

        // RVA: 0x1CB20B0
        public static void LoadCancel() => SceneTransitionManager.Instance.DeleteLoadAction();

        // RVA: 0x1CB215C
        public virtual AsyncOperation NoneTransitionLoadScene(string sceneName, bool isAsync = false)
            => LoadScene(sceneName, isAsync);

        // RVA: 0x1CB2230
        public virtual AsyncOperation AddScene(string sceneName, bool isAsync = false)
            => AddLoadScene(sceneName, isAsync);

        // RVA: 0x1CB22E8
        public virtual AsyncOperation UnloadScene(string sceneName)
        {
            if (!loadedSceneControllers.ContainsKey(sceneName)) return null;
            return UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
        }

        // RVA: 0x1CB02F4
        public void RegisterScene(string sceneName, BaseSceneController sceneController)
        {
            if (willLoadModal.Contains(sceneName))
            {
                var beforeScenes = new List<BaseSceneController>();
                foreach (var controller in loadedSceneControllers.Values)
                {
                    if (controller.gameObject.activeSelf) beforeScenes.Add(controller);
                }
                modalSceneStack.Push(new ModalStatus(sceneName,
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
                    sceneController, beforeScenes));
                HideSceneExceptModal();
                willLoadModal.Remove(sceneName);
            }
            loadedSceneControllers.Add(sceneName, sceneController);
        }

        // RVA: 0x1CB05F8
        public void ActivateScene(string sceneName)
        {
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == sceneName) return;
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(
                UnityEngine.SceneManagement.SceneManager.GetSceneByName(sceneName));
        }

        // RVA: 0x1CB0718
        public void UnregisterScene(string sceneName)
        {
            if (loadedSceneControllers.ContainsKey(sceneName)) loadedSceneControllers.Remove(sceneName);
        }

        // RVA: 0x1CB2518
        public virtual void SetPassingData(string sceneName, object data)
        {
            if (passingData.ContainsKey(sceneName)) passingData[sceneName] = data;
            else passingData.Add(sceneName, data);
        }

        // RVA: 0x1CB25D4
        public virtual object GetPassingData(string sceneName)
            => passingData.ContainsKey(sceneName) ? passingData[sceneName] : null;

        // RVA: 0x1CB2670
        public virtual void RemovePassingData(string sceneName)
        {
            if (passingData.ContainsKey(sceneName)) passingData.Remove(sceneName);
        }

        // RVA: 0x1CB2708
        public virtual void ClearPassingData() => passingData.Clear();

        // RVA: 0x1CB2760
        public void SetActive(string sceneName, bool active)
        {
            if (!loadedSceneControllers.ContainsKey(sceneName)) return;
            loadedSceneControllers[sceneName].gameObject.SetActive(active);
        }

        // RVA: 0x1CAFF60
        public List<BaseSceneController> GetSceneControllers() => loadedSceneControllers.Values.ToList();

        // RVA: 0x1CAFFC8
        public BaseSceneController GetSceneController(string sceneName)
            => loadedSceneControllers.ContainsKey(sceneName) ? loadedSceneControllers[sceneName] : null;

        // RVA: 0x1CB2818
        public List<string> GetSceneNames() => loadedSceneControllers.Keys.ToList();

        // RVA: 0x1CB1444
        protected SceneManager() { }

        // RVA: 0x1CB2164
        protected AsyncOperation LoadScene(string sceneName, bool isAsync = true)
        {
            modalSceneStack.Clear();
            currentSceneName = sceneName;
            if (isAsync) return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
            return null;
        }

        // RVA: 0x1CB2238
        protected AsyncOperation AddLoadScene(string sceneName, bool isAsync = true)
        {
            if (isAsync)
                return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
            return null;
        }

        // RVA: 0x1CB2880
        protected virtual List<AsyncOperation> LoadDefault(string sceneName)
        {
            var operations = new List<AsyncOperation>();
            operations.Add(LoadScene(sceneName, true));
            return operations;
        }

        // RVA: 0x1CB2924
        protected virtual List<AsyncOperation> LoadModal(string sceneName)
        {
            var operations = new List<AsyncOperation>();
            operations.Add(AddLoadScene(sceneName, true));
            return operations;
        }

        // RVA: 0x1CB29B8
        protected virtual List<AsyncOperation> UnloadModal()
        {
            var operations = new List<AsyncOperation>();
            var modal = modalSceneStack.Pop();
            lastUnloadModalScene = modal;
            operations.Add(UnloadScene(modal.SceneName));
            return operations;
        }

        // RVA: 0x1CB2A74
        protected virtual List<AsyncOperation> UnloadModalAll()
        {
            var operations = new List<AsyncOperation>();
            while (modalSceneStack.Count > 0)
            {
                var modal = modalSceneStack.Pop();
                if (modalSceneStack.Count == 0) lastUnloadModalScene = modal;
                operations.Add(UnloadScene(modal.SceneName));
            }
            return operations;
        }

        // RVA: 0x1CB2B5C
        protected virtual void ActivateSceneBeforeModal()
        {
            if (lastUnloadModalScene == null) return;
            ActivateScene(lastUnloadModalScene.LastActiveSceneName);
            foreach (var controller in lastUnloadModalScene.BeforeScenes)
            {
                controller.gameObject.SetActive(true);
                controller.SendMessage(BaseSceneController.CallbackResumeModal);
            }
            lastUnloadModalScene = null;
        }

        // RVA: 0x1CB23E0
        protected void HideSceneExceptModal()
        {
            if (modalSceneStack.Count < 1) return;
            foreach (var controller in modalSceneStack.Peek().BeforeScenes)
                controller.gameObject.SetActive(false);
        }
    }
}
