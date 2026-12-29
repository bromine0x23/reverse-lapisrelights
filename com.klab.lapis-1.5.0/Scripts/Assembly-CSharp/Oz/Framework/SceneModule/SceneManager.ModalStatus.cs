// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SceneManager.ModalStatus（模态场景状态）
//  来源：Il2CppDumper 元数据
// =============================================================================

using Jigbox.SceneTransition;
using System.Collections.Generic;

namespace Oz.Framework.SceneModule
{
    public partial class SceneManager
    {
        protected class ModalStatus
        {
            public string SceneName { get; private set; }
            public string LastActiveSceneName { get; private set; }
            public BaseSceneController SceneController { get; private set; }
            public List<BaseSceneController> BeforeScenes { get; private set; }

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
