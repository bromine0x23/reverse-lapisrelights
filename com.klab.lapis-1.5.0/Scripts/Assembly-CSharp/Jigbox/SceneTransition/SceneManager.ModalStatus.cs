using System.Collections.Generic;

namespace Jigbox.SceneTransition
{
    public partial class SceneManager
    {
        protected class ModalStatus
        {
            // RVA: 0x1CB2D28 / 0x1CB2D30
            public string SceneName { get; private set; }              // 0x10
            // RVA: 0x1CB2D38 / 0x1CB2D40
            public string LastActiveSceneName { get; private set; }    // 0x18
            // RVA: 0x1CB2D48 / 0x1CB2D50
            public BaseSceneController SceneController { get; private set; } // 0x20
            // RVA: 0x1CB2D58 / 0x1CB2D60
            public List<BaseSceneController> BeforeScenes { get; private set; } // 0x28

            // RVA: 0x1CB2394
            public ModalStatus(string sceneName, string lastActiveSceneName,
                BaseSceneController sceneController, List<BaseSceneController> beforeScenes)
            {
                SceneName = sceneName;
                LastActiveSceneName = lastActiveSceneName;
                SceneController = sceneController;
                BeforeScenes = beforeScenes;
            }
        }
    }
}
