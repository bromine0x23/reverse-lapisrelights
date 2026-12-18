using System.Collections;
using Backtrace.Unity;
using CodeStage.AntiCheat.Detectors;
using Oz.Framework.EffectModule;
using Oz.Framework.EventListenerModule;
using Oz.Framework.LuaModule;
using Oz.Framework.NetworkModule;
using Oz.Framework.SoundModule;
using Oz.Framework.TimerModule;
using Oz.Framework.UIModule;
using Oz.Framework.Utility;
using Oz.GameFramework.Runtime;
using Oz.GameFramework.Runtime.Resource;
using Oz.GameKit.Version;
using UnityEngine;
using UnityEngine.UI;

namespace Oz.Framework
{
    public class Launcher : MonoBehaviour
    {
        public static Launcher Instance
        {
            // RVA: 0x13FF6A0
            get;
            // RVA: 0x13FF708
            set;
        }

        [SerializeField] private eLaunchMode _mode;             // 0x18
        [HideInInspector] public LuaManager LuaMgr;             // 0x20
        [HideInInspector] public BacktraceClient BKClient;      // 0x28
        [HideInInspector] public BackKeyListener BackKeyProcess; // 0x30
        public ClickEffect ClickEffect;                         // 0x38
        public static bool hasVerUpdate;
        public static bool isUpdateComplete;

        // RVA: 0x13FF774
        public void Awake()
        {
            if (Instance == null) Instance = this;
            Debug.unityLogger.filterLogType = LogType.Exception;
            LuaInterface.Debugger.useLog = false;
            isUpdateComplete = false;
            DontDestroyOnLoad(gameObject);
            Jackpot.Platform.RequestAtt();
            Screen.sleepTimeout = -1;
            Time.timeScale = 1f;
            SystemInfoUtil.GDeviceU3DInterfaceInit();

            if (_mode.Equals(eLaunchMode.Auto))
            {
                gameObject.AddComponent<ResourceManager>();
                gameObject.AddComponent<EffectManager>();
                gameObject.AddComponent<EventListenerManager>();
                gameObject.AddComponent<TimerManager>();
                gameObject.AddComponent<SceneModule.SceneManager>();
                gameObject.AddComponent<SoundManager>();
                gameObject.AddComponent<UIManager>();
                gameObject.AddComponent<NetworkManager>();
                gameObject.AddComponent<OzSDKManager>();
                BackKeyProcess = gameObject.AddComponent<BackKeyListener>();
                gameObject.AddComponent<OptionalDownload>();
                ClickEffect = gameObject.AddComponent<ClickEffect>();
                LuaMgr = gameObject.AddComponent<LuaManager>();
            }
            BKClient = BackTraceKcSupport.Create();
        }

        // RVA: 0x13FFC70
        private void OnDestroy()
        {
            if (Instance != null) Instance = null;
            SqlLiteSupport.CloseAll();
        }

        // RVA: 0x13FFDD0
        // <Start>d__13: ctor 0x13FFE40, Dispose 0x1400B08, MoveNext 0x1400B0C,
        // Current 0x1400D64 / 0x1400DCC, Reset 0x1400D6C
        private IEnumerator Start()
        {
            OzBillingJackPot.Initialize();
            AppsFlyerService.InilializeInstance();
            gameObject.AddComponent<NofiticationInit>();
            ResourceRequest request = Resources.LoadAsync<GameObject>("UIVersionControl/PanelVersionControl");
            yield return request;

            GameObject panel = Instantiate(request.asset as GameObject);
            UIManager.AttachToLayer(panel, "POPUP");
            panel.AddComponent<UIVersionControl>().Init(new VersionControl(), OnComplete);
            SpeedHackDetector.StartDetection(OnSpeedHackDetected);
        }

        // RVA: 0x13FFE6C
        private void OnSpeedHackDetected()
        {
            AssetRef prefab = ResourceManager.LoadSync("UIVersionControl/PanelWarning", typeof(GameObject));
            GameObject panel = Instantiate(prefab.Asset as GameObject);
            UIManager.AttachToLayer(panel, "LOADING");
            GameObject choice = panel.transform.Find("ChoiceRoot").gameObject;
            Button ok = choice.transform.Find("Btn_Ok").GetComponent<Button>();
            // <>c: cctor 0x14008C0, ctor 0x1400924, <OnSpeedHackDetected>b__14_0 0x140092C
            ok.onClick.AddListener(() => Instance.Restart());
        }

        // RVA: 0x14000B8
        private void HandleLogPrivate(string condition, string stackTrace, LogType type) { }

        // RVA: 0x14000BC
        private void OnComplete()
        {
            if (!AppConst.AssetBundleMode) NetworkManager.GrpcGate.LuaVersion = "";
            Application.logMessageReceivedThreaded += HandleLogPrivate;
            NetworkManager.SetResVersion(VersionControl.StrVersion);
            IAssetBundleManifest manifest = VersionControl.Manifest == null
                ? null : new KcAssetBundlesManifest(VersionControl.Manifest);
            hasVerUpdate = VersionControl.hasVerUpdate;
            isUpdateComplete = true;
            ResourceManager.Initialize(manifest);
            SoundManager.Initialize(UIManager.UICamera.gameObject);
            ClickEffect.Initialize();
            SqliteUtil.LoadSqlite();
            if (LuaMgr != null) StartCoroutine(LuaMgr.StartMain());
        }

        // RVA: 0x1400440
        public string GetVer() => AppConst.AssetBundleMode
            ? "App" + Application.version + "\nRes" + VersionControl.StrVersion : "0";

        // RVA: 0x1400504
        public string GetResVer() => AppConst.AssetBundleMode
            ? VersionControl.Manifest.ResVersion.ToString() : "0";

        // RVA: 0x1400658
        public string GetAppVer() => Application.version;

        // RVA: 0x1400660
        public void Restart()
        {
            Destroy(gameObject);
            Application.logMessageReceivedThreaded -= HandleLogPrivate;
            AkSoundEngine.Term();
            AudioSettings.Reset(AudioSettings.GetConfiguration());
            System.GC.Collect();
            RedDotManager.Clear();
            Jackpot.MainThreadDispatcher.Send(RestartScene());
        }

        // RVA: 0x14007D8
        // <RestartScene>d__21: ctor 0x1400838, Dispose 0x14009D8, MoveNext 0x14009DC,
        // Current 0x1400A98 / 0x1400B00, Reset 0x1400AA0
        private IEnumerator RestartScene()
        {
            yield return new WaitForEndOfFrame();
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }

        // RVA: 0x1400864
        public void DataRepair()
        {
            StoreUtil.DataRepair();
            Restart();
        }

        // RVA: 0x140088C
        public void DataRepairLight()
        {
            StoreUtil.DataRepairLight();
            Restart();
        }

        // RVA: 0x13F8B88
        public void Quit() => OzSDKManager.Instance.Quit();

        // RVA: 0x14008B4
        public Launcher() { }

        // RVA: 0x14008BC
        static Launcher() { }
    }
}
