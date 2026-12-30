using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.SceneTransition
{
    public partial class StackableSceneManager : SceneManager
    {
        protected static readonly int StackNotFound;          // 0x0
        protected List<StackableSceneManager.StackInfo> sceneStack =
            new List<StackableSceneManager.StackInfo>();      // 0x40
        protected int needStackCount;                         // 0x48

        // RVA: 0x180D994
        public new static StackableSceneManager Instance
        {
            get
            {
                if (instance == null) instance = new StackableSceneManager();
                return instance as StackableSceneManager;
            }
        }

        // RVA: 0x180DDA0
        public int StackCount => sceneStack.Count;

        // RVA: 0x180DDF0
        public override bool CloseModalScene(string transitionResourcePath = null)
        {
            if (!base.CloseModalScene(transitionResourcePath)) return false;
            var controller = modalSceneStack.Peek().SceneController as StackableBaseSceneController;
            if (controller != null) controller.AutoRemoveStack = false;
            return true;
        }

        // RVA: 0x180DEFC
        public override bool CloseModalSceneAll(string transitionResourcePath = null)
        {
            bool result = base.CloseModalSceneAll(transitionResourcePath);
            if (!result) return false;
            foreach (var modal in modalSceneStack)
            {
                if (modal.SceneController is StackableBaseSceneController controller)
                    controller.AutoRemoveStack = false;
            }
            return result;
        }

        // RVA: 0x180E0CC
        public override AsyncOperation NoneTransitionLoadScene(string sceneName, bool isAsync = false)
        {
            CheckSceneStack(sceneName);
            return base.NoneTransitionLoadScene(sceneName, isAsync);
        }

        // RVA: 0x180E1BC
        public virtual bool BackScene(string sceneName = null, object data = null, string transitionResourcePath = null)
            => BackScene(sceneName, data, transitionResourcePath, true);

        // RVA: 0x180E1D0
        public virtual bool BackLastScene(string sceneName, object data = null, string transitionResourcePath = null)
        {
            if (string.IsNullOrEmpty(sceneName)) return false;
            return BackScene(sceneName, data, transitionResourcePath, false);
        }

        // RVA: 0x180E244
        public override object GetPassingData(string sceneName)
        {
            int index = IndexOfSceneStack(sceneName);
            if (index == StackNotFound) return base.GetPassingData(sceneName);
            return sceneStack[index].Data;
        }

        // RVA: 0x180E328
        protected int IndexOfSceneStack(string sceneName)
        {
            for (int i = sceneStack.Count - 1; i >= 0; i--)
            {
                if (sceneStack[i].SceneName == sceneName) return i;
            }
            return StackNotFound;
        }

        // RVA: 0x180E400
        public void PushSceneStack(string sceneName, object data)
        {
            needStackCount--;
            sceneStack.Add(new StackInfo(sceneName, data));
        }

        // RVA: 0x180E4D4
        public void RemoveSceneStack(string sceneName)
        {
            int index = IndexOfSceneStack(sceneName);
            if (index == StackNotFound) return;
            RemoveSceneStack(sceneStack.Count - index - 1);
        }

        // RVA: 0x180E594
        public void RemoveSceneStack(int removeCount = 1)
        {
            if (removeCount < 1) return;
            int index = sceneStack.Count - removeCount;
            if (index < 0)
            {
                sceneStack.Clear();
                return;
            }
            sceneStack.RemoveRange(index, removeCount);
        }

        // RVA: 0x180E63C
        public void RemoveLastSceneStack(string sceneName)
        {
            int index = LastIndexOfSceneStack(sceneName);
            if (index == StackNotFound) return;
            RemoveSceneStack(sceneStack.Count - index - 1);
        }

        // RVA: 0x180E6FC
        protected int LastIndexOfSceneStack(string sceneName)
        {
            for (int i = 0; i < sceneStack.Count; i++)
            {
                if (sceneStack[i].SceneName == sceneName) return i;
            }
            return StackNotFound;
        }

        // RVA: 0x180E7D4
        public void ClearSceneStack() => sceneStack.Clear();

        // RVA: 0x180E82C
        public string GetSceneNameOfStackTop()
        {
            if (sceneStack.Count > 0) return sceneStack[sceneStack.Count - 1].SceneName;
            return string.Empty;
        }

        // RVA: 0x180E8B0
        public bool OverrideSceneStack(string sceneName, object data)
        {
            int index = IndexOfSceneStack(sceneName);
            if (index == StackNotFound) return false;
            sceneStack[index].Data = data;
            return true;
        }

        // RVA: 0x180E988
        public List<StackableSceneManager.StackInfo> GetStackList()
            => new List<StackableSceneManager.StackInfo>(sceneStack);

        // RVA: 0x180E9F8
        protected virtual bool BackScene(string sceneName, object data, string transitionResourcePath, bool isTop)
        {
            if (sceneStack.Count < 2) return false;
            if (SceneTransitionManager.Instance.IsTransition) return false;

            if (string.IsNullOrEmpty(sceneName))
            {
                RemoveSceneStack(1);
                sceneName = GetSceneNameOfStackTop();
            }
            else
            {
                if (IndexOfSceneStack(sceneName) == StackNotFound) return false;
                if (isTop) RemoveSceneStack(sceneName);
                else RemoveLastSceneStack(sceneName);
            }
            if (data != null) OverrideSceneStack(sceneName, data);

            var controller = SceneTransitionManager.Instance.CreateTransition(transitionResourcePath);
            controller.SetLoadAction(sceneName, () => base.LoadDefault(sceneName));

            int unloadHandlerCount = 0;
            foreach (var sceneController in loadedSceneControllers.Values)
            {
                if (sceneController is StackableBaseSceneController stackable)
                    stackable.AutoRemoveStack = false;
                if (!(sceneController is ISceneUnloadHandler unloadHandler)) continue;
                unloadHandler.OnWillUnload(new SceneTransitionTransientController(controller, true));
                unloadHandlerCount++;
            }

            if (unloadHandlerCount == 0) SceneTransitionManager.Instance.Begin(controller);
            return true;
        }

        // RVA: 0x180DBC4
        public void AutoRemoveSceneStack(string sceneName)
        {
            if (sceneStack.Count < 2) return;
            for (int i = sceneStack.Count - 2; i >= 0; i--)
            {
                if (sceneStack[i].SceneName == sceneName)
                {
                    sceneStack.RemoveAt(i);
                    return;
                }
            }
        }

        // RVA: 0x180DD30
        protected StackableSceneManager() { }

        // RVA: 0x180E10C
        protected void CheckSceneStack(string sceneName)
        {
            needStackCount++;
            if (needStackCount <= 0 &&
                sceneStack.Count > 0 &&
                sceneStack[sceneStack.Count - 1].SceneName == sceneName)
            {
                needStackCount = 0;
                return;
            }
            PushSceneStack(sceneName, null);
            needStackCount = 0;
        }

        // RVA: 0x180EE38
        protected override List<AsyncOperation> LoadDefault(string sceneName)
        {
            CheckSceneStack(sceneName);
            return base.LoadDefault(sceneName);
        }

        // RVA: 0x180EE68
        protected override List<AsyncOperation> LoadModal(string sceneName)
        {
            CheckSceneStack(sceneName);
            return base.LoadModal(sceneName);
        }

        // RVA: 0x180EE98
        protected override List<AsyncOperation> UnloadModal()
        {
            RemoveSceneStack(1);
            return base.UnloadModal();
        }

        // RVA: 0x180EEC4
        protected override List<AsyncOperation> UnloadModalAll()
        {
            RemoveSceneStack(modalSceneStack.Count);
            return base.UnloadModalAll();
        }

        // RVA: 0x180EF24
        static StackableSceneManager()
        {
            StackNotFound = -1;
        }
    }
}
