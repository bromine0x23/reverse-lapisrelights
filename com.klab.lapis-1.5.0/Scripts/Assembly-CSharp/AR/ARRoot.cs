using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

namespace AR
{
    public class ARRoot : ModuleManager
    {
        public static ARRoot Instance;

        // RVA: 0x162AB2C
        private void Awake() => Instance = this;

        // RVA: 0x162AB80 (AR_ARRoot_VTable._7_Init)
        private void Start() => Init();

        // RVA: 0x162AB8C (AR_ARRoot_VTable._8_Dispose)
        private void OnDestroy() => Dispose();

        // RVA: 0x162AB98
        public void ARReset()
        {
            var manager = XRGeneralSettings.Instance.Manager;
            manager.DeinitializeLoader();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            manager.InitializeLoaderSync();
        }

        // RVA: 0x162ACB0
        public ARRoot() : base() { }
    }
}
