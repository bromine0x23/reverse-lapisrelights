namespace Jigbox.SceneTransition
{
    public partial class StackableSceneManager
    {
        public class StackInfo
        {
            // RVA: 0x180EFA4 / 0x180EFAC
            public string SceneName { get; protected set; } // 0x10
            // RVA: 0x180EFB4 / 0x180EFBC
            public object Data { get; set; }                // 0x18

            // RVA: 0x180E49C
            public StackInfo(string sceneName, object data)
            {
                SceneName = sceneName;
                Data = data;
            }
        }
    }
}
