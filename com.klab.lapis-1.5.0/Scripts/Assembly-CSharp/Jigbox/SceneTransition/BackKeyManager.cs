using System.Collections.Generic;
using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.SceneTransition
{
    public class BackKeyManager : MonoBehaviour
    {
        private static BackKeyManager instance;                                            // 0x0
        private List<IBackKeyNoticeTarget> noticeTarget = new List<IBackKeyNoticeTarget>(); // 0x18

        // RVA: 0x1CAF2D0
        public static BackKeyManager Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("BackKeyManager");
                    instance = go.AddComponent<BackKeyManager>();
                    go.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSave;
                    Object.DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        // RVA: 0x1CAF3EC
        public void RegisterNoticeTarget(IBackKeyNoticeTarget target)
        {
            if (!noticeTarget.Contains(target)) noticeTarget.Add(target);
        }

        // RVA: 0x1CAF484
        public void UnregisterNoticeTarget(IBackKeyNoticeTarget target)
        {
            if (noticeTarget.Contains(target)) noticeTarget.Remove(target);
        }

        // RVA: 0x1CAF51C
        public void ClearNoticeTarget()
        {
            if (noticeTarget.Count > 0) noticeTarget.Clear();
        }

        // RVA: 0x1CAF58C
        public int GetPriorityMax(bool enableOnly = true)
        {
            int max = int.MinValue;
            foreach (var target in noticeTarget)
            {
                if (enableOnly && !target.Enable) continue;
                if (target.Priority > max) max = target.Priority;
            }
            return max;
        }

        // RVA: 0x1CAF7FC
        protected void InvokeEscape()
        {
            if (noticeTarget.Count > 0)
            {
                int max = GetPriorityMax(true);
                var targets = new List<IBackKeyNoticeTarget>();
                foreach (var target in noticeTarget)
                {
                    if (!target.Enable) continue;
                    if (target.Priority != max) continue;
                    targets.Add(target);
                }
                if (targets.Count > 0)
                {
                    foreach (var target in targets) target.OnEscape();
                    return;
                }
            }

            if (!SceneTransitionManager.Instance.IsTransition) NoticeMessageToScenes();
        }

        // RVA: 0x1CAFC74
        protected void NoticeMessageToScenes()
        {
            string modalSceneName = SceneManager.Instance.CurrentModalSceneName;
            if (!string.IsNullOrEmpty(modalSceneName))
            {
                SceneManager.Instance.GetSceneController(modalSceneName)
                    .SendMessage(BaseSceneController.CallBackEscapeOnModal);
                return;
            }

            foreach (var controller in SceneManager.Instance.GetSceneControllers())
            {
                if (!controller.gameObject.activeInHierarchy) continue;
                controller.SendMessage(BaseSceneController.CallbackEscape);
            }
        }

        // RVA: 0x1CB005C
        private void Update()
        {
            if (SubmitMediator.Instance.LockCount > 0) return;
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            InvokeEscape();
        }

        // RVA: 0x1CB00FC
        public BackKeyManager() { }
    }
}
