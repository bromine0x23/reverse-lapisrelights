using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.SceneTransition
{
    public class SceneTransitionManager
    {
        private static SceneTransitionManager instance;                  // 0x0
        protected BaseSceneTransitionController transitionController;    // 0x10
        private bool isReadyLoadScene;                                   // 0x18
        private bool isReadyInTransition;                                // 0x19
        private string defaultTransitionPrefabPath;                      // 0x20

        // RVA: 0x1CAFB84
        public static SceneTransitionManager Instance
        {
            get
            {
                if (instance == null) instance = new SceneTransitionManager();
                return instance;
            }
        }

        // RVA: 0x1CB2D70 / 0x1CB2D78
        public bool IsReadyLoadScene { get => isReadyLoadScene; set => isReadyLoadScene = value; }
        // RVA: 0x1CB2D84 / 0x1CB2D8C
        public bool IsReadyInTransition { get => isReadyInTransition; set => isReadyInTransition = value; }

        // RVA: 0x1CAFC04
        public bool IsTransition => transitionController != null;

        // RVA: 0x1CB2D98
        public bool IsLoadingScene => transitionController != null && transitionController.IsLoadingScene;

        // RVA: 0x1CB2E30
        public bool IsAlreadyLoadScene => transitionController != null && transitionController.IsLoadedScene;

        // RVA: 0x1CB2EC8 / 0x1CB2ED0
        public string DefaultTransitionPrefabPath
        {
            get => defaultTransitionPrefabPath;
            set => defaultTransitionPrefabPath = value;
        }

        // RVA: 0x1CB19AC
        public void Begin(BaseSceneTransitionController controller)
        {
            if (controller == null) return;
            if (transitionController != null) return;
            IsReadyLoadScene = false;
            IsReadyInTransition = false;
            transitionController = controller;
            controller.Begin();
        }

        // RVA: 0x1CB1800
        public BaseSceneTransitionController CreateTransition(string prefabPath = null)
        {
            if (string.IsNullOrEmpty(prefabPath)) prefabPath = DefaultTransitionPrefabPath;
            if (string.IsNullOrEmpty(prefabPath)) return null;

            var original = Resources.Load(prefabPath);
            if (original == null) return null;

            var instance = (GameObject)UnityEngine.Object.Instantiate(original);
            var controller = instance.GetComponent<BaseSceneTransitionController>();
            if (controller == null)
            {
                controller = new GameObject("DefaultTransitionObject").AddComponent<BaseSceneTransitionController>();
            }
            else
            {
                controller.Init();
            }
            return controller;
        }

        // RVA: 0x1CB0A9C
        public void DeleteTransition()
        {
            if (transitionController != null) transitionController = null;
        }

        // RVA: 0x1CB20CC
        public void DeleteLoadAction()
        {
            if (transitionController == null) return;
            if (transitionController.IsLoadedScene) return;
            transitionController.DeleteLoadAction();
        }

        // RVA: 0x1CB2ED8
        public void OverrideLoadAction(string sceneName)
        {
            var operations = new List<AsyncOperation>();
            operations.Add(SceneManager.Instance.NoneTransitionLoadScene(sceneName, true));
            OverrideLoadAction(sceneName, () => operations);
        }

        // RVA: 0x1CB2FF0
        public void OverrideLoadAction(string sceneName, Func<List<AsyncOperation>> loadAction)
        {
            if (transitionController != null) transitionController.OverrideLoadAction(sceneName, loadAction);
        }

        // RVA: 0x1CB2D68
        protected SceneTransitionManager() { }
    }
}
