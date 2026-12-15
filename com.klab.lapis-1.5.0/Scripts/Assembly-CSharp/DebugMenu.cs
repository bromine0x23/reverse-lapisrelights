// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  DebugMenu
//  来源：libil2cpp.so (ARM64) 反汇编 + Il2CppDumper 元数据
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Jackpot;
using Kc.Config;
using Oz.Framework;
using Oz.Framework.LuaModule;
using Oz.GameFramework.Runtime;
using Oz.GameKit.Version;
using UnityEngine;
using UnityEngine.EventSystems;

public class DebugMenu : MonoBehaviour, ILoggerHandler
{
    private const int LogSize = 200;
    private const float PressThreshold = 0.1f;
    private const int GraphLogSize = 64;
    private const float updateFPSinterval = 1f;

    private float defaultWidth; // 0x18
    private Material material; // 0x20
    private float lowMemory; // 0x28
    private float highMemory; // 0x2C
    private float defaultHeight; // 0x30
    private float lastFPSUpdated; // 0x34
    private ButtonStatus buttonStatus; // 0x38
    private float startPressTime; // 0x3C
    private float pixelPerCentimeter; // 0x40
    private float[] memoryArray; // 0x48
    public static DebugMenu instance; // 0x0
    private DebugMenuStatus debugMenuStatus; // 0x50
    private EventSystem currentEventSystem; // 0x58
    private Texture2D texture; // 0x60
    private float[] deltaTimeArray; // 0x68
    private int averageFPS; // 0x70
    public int MaxGraphFPS; // 0x74
    private float[] fpsRateArray; // 0x78
    private Rect windowRect; // 0x80
    private int toolbarInt; // 0x90
    private Vector2 pos; // 0x94
    private string tmpServerHost; // 0xA0
    private string currLang; // 0xA8
    private int tmpServerPort; // 0xB0
    private string tmpVersion; // 0xB8
    private string[] toolbarStrings; // 0xC0
    private Queue<LoggerReport> reports; // 0xC8
    private string luaString; // 0xD0

    private enum DebugMenuStatus
    {
        Hidden = 0,
        FPSMode = 1,
        FrameTimeMode = 2,
        MonoMemoryMode = 3,
        LogMode = 4
    }

    private enum ButtonStatus
    {
        Free = 0,
        Released = 1,
        Pressed = 2,
        Hold = 3
    }

    public static DebugMenu Instance
    {
        // RVA: 0x12CED44
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject(typeof(DebugMenu).Name);
                instance = go.AddComponent<DebugMenu>();
                UnityEngine.Object.DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    // RVA: 0x12CEEEC
    public void StartDebug()
    {
    }

    // RVA: 0x12CEEF0
    private void Awake()
    {
        Jackpot.Logger.AddHandler(this);
        // RVA: 0x12D2588 (compiler-generated <Awake>b__36_0)
        Application.logMessageReceived += (condition, stackTrace, type) =>
        {
            LogLevel level;
            string callerName;
            if (type == LogType.Exception)
            {
                level = LogLevel.All;
                callerName = "Exception";
            }
            else if (type == LogType.Warning)
            {
                level = LogLevel.Warn;
                callerName = "Warning";
            }
            else
            {
                level = LogLevel.Debug;
                callerName = "Debug";
            }
            HandleLog(new LoggerReport(level, callerName, condition + "\n" + stackTrace));
        };
        defaultHeight = Screen.height;
        defaultWidth = Screen.width;
        pixelPerCentimeter = (Screen.dpi / 2.54f) * ((float)Screen.height / defaultHeight);
        windowRect = default(Rect);
        texture = Texture2D.whiteTexture;
        fpsRateArray = new float[GraphLogSize];
        deltaTimeArray = new float[GraphLogSize];
        memoryArray = new float[GraphLogSize];
        texture.wrapMode = TextureWrapMode.Repeat;
        material = new Material(Shader.Find("Custom/Debug"));
    }

    // RVA: 0x12CF09C
    private void Start()
    {
        GetLuaManagerInfo();
        currLang = KcAppSetting.CurrentLang;
    }

    // RVA: 0x12CF110
    private void GetLuaManagerInfo()
    {
        tmpServerHost = PlayerPrefs.GetString("endpoint_host", KcAppSetting.ApiEndPoint);
        tmpServerPort = PlayerPrefs.GetInt("endpoint_port", KcAppSetting.ApiPort);
    }

    // RVA: 0x12CF1B8
    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            windowRect = new Rect(0f, 0f, pixelPerCentimeter, pixelPerCentimeter);
            debugMenuStatus = DebugMenuStatus.FPSMode;
        }
        else
        {
            debugMenuStatus = DebugMenuStatus.Hidden;
        }
    }

    // RVA: 0x12CF238
    private void Update()
    {
        if (debugMenuStatus == DebugMenuStatus.Hidden)
        {
            return;
        }

        Array.Copy(fpsRateArray, 1, fpsRateArray, 0, fpsRateArray.Length - 1);
        float fps = ((float)MaxGraphFPS + (-1f / Time.deltaTime)) / (float)MaxGraphFPS;
        fps = Mathf.Max(0f, fps);
        fpsRateArray[fpsRateArray.Length - 1] = fps * fps;

        Array.Copy(deltaTimeArray, 1, deltaTimeArray, 0, deltaTimeArray.Length - 1);
        deltaTimeArray[deltaTimeArray.Length - 1] = Time.deltaTime;

        Array.Copy(memoryArray, 1, memoryArray, 0, memoryArray.Length - 1);
        float currentMemory = (float)GC.GetTotalMemory(false) * 9.536743E-07f;
        memoryArray[memoryArray.Length - 1] = currentMemory;

        if (lowMemory == 0f)
        {
            lowMemory = currentMemory;
        }
        else
        {
            lowMemory = Mathf.Min(lowMemory, currentMemory);
        }
        highMemory = Mathf.Max(highMemory, currentMemory);
    }

    // RVA: 0x12CF4B4
    private void OnGUI()
    {
        if (debugMenuStatus == DebugMenuStatus.Hidden)
        {
            if (EventSystem.current != null)
            {
                currentEventSystem = EventSystem.current;
            }
            if (currentEventSystem != null)
            {
                currentEventSystem.enabled = true;
            }
            return;
        }

        windowRect = GUI.Window(0, windowRect, new GUI.WindowFunction(Window), string.Empty, GUI.skin.box);
    }

    // RVA: 0x12CF6B0
    private void Window(int windowID)
    {
        pixelPerCentimeter = (Screen.dpi / 2.54f) * ((float)Screen.height / (Screen.width > Screen.height ? defaultHeight : defaultWidth));
        if (EventSystem.current != null)
        {
            currentEventSystem = EventSystem.current;
        }

        EventType eventType = Event.current.type;
        bool isMouseEvent = eventType == EventType.Used || eventType == EventType.MouseDown || eventType == EventType.MouseDrag;
        if ((int)(debugMenuStatus - 1) <= 2)
        {
            ShowLiteWindow();
        }
        else
        {
            ShowMainWindow();
        }

        bool inside = new Rect(0f, 0f, windowRect.width, windowRect.height).Contains(Event.current.mousePosition);
        if (isMouseEvent && inside && debugMenuStatus != DebugMenuStatus.Hidden)
        {
            if (currentEventSystem != null)
            {
                currentEventSystem.enabled = false;
            }
        }
        else if (!inside)
        {
            if (currentEventSystem != null)
            {
                currentEventSystem.enabled = true;
            }
        }
        GUI.DragWindow();
    }

    // RVA: 0x12CF9B4
    private void ShowLiteWindow()
    {
        windowRect.width = pixelPerCentimeter * 2f;
        windowRect.height = pixelPerCentimeter;
        Rect rect = new Rect(0f, 0f, windowRect.width, windowRect.height);
        if (rect.Contains(Event.current.mousePosition) && Event.current.type == EventType.MouseDown)
        {
            startPressTime = Time.time;
            buttonStatus = ButtonStatus.Pressed;
        }
        if (Time.time - startPressTime > PressThreshold && buttonStatus >= ButtonStatus.Pressed && Event.current.type == EventType.MouseDrag)
        {
            windowRect.x += Event.current.delta.x;
            windowRect.y -= Event.current.delta.y;
            buttonStatus = ButtonStatus.Hold;
        }

        GUI.skin.label.fontSize = Mathf.FloorToInt(pixelPerCentimeter * 0.25f);
        if (debugMenuStatus == DebugMenuStatus.MonoMemoryMode)
        {
            DrawMonoMemory();
        }
        else if (debugMenuStatus == DebugMenuStatus.FrameTimeMode)
        {
            DrawRenderFrameTime();
        }
        else if (debugMenuStatus == DebugMenuStatus.FPSMode)
        {
            DrawFPS();
        }

        GUIStyle style = new GUIStyle
        {
            fixedWidth = windowRect.width,
            fixedHeight = windowRect.height
        };
        bool clicked = GUI.Button(new Rect(0f, 0f, windowRect.width, windowRect.height), string.Empty, style);
        if (clicked && buttonStatus != ButtonStatus.Hold)
        {
            debugMenuStatus++;
            buttonStatus = ButtonStatus.Free;
        }
        if (Event.current.type == EventType.MouseUp)
        {
            buttonStatus = ButtonStatus.Free;
        }
    }

    // RVA: 0x12D0518
    private void DrawFPS()
    {
        if (Time.time > lastFPSUpdated + updateFPSinterval)
        {
            averageFPS = Mathf.FloorToInt((float)deltaTimeArray.Length / Enumerable.Sum(deltaTimeArray));
            lastFPSUpdated = Time.time;
            int maxFPS = Mathf.FloorToInt(1f / Enumerable.Max(deltaTimeArray));
            int minFPS = Mathf.FloorToInt(1f / Enumerable.Min(deltaTimeArray));
            if (Event.current.type == EventType.Repaint)
            {
                material.SetColor("_Color", Color.green);
                material.SetInt("_Length", fpsRateArray.Length);
                material.SetFloatArray("_Param", fpsRateArray);
                Graphics.DrawTexture(new Rect(1f, 1f, windowRect.width - 2f, windowRect.height - 2f), texture, material);
                GUILayout.Label(string.Format("{0:000} FPS ({1}-{2})", averageFPS, maxFPS, minFPS));
            }
        }
    }

    // RVA: 0x12D0910
    private void DrawRenderFrameTime()
    {
        int currentMs = Mathf.FloorToInt(deltaTimeArray[deltaTimeArray.Length - 1] * 1000f);
        int minMs = Mathf.FloorToInt(Enumerable.Min(deltaTimeArray) * 1000f);
        int maxMs = Mathf.FloorToInt(Enumerable.Max(deltaTimeArray) * 1000f);
        if (Event.current.type == EventType.Repaint)
        {
            material.SetColor("_Color", Color.blue);
            material.SetInt("_Length", deltaTimeArray.Length);
            material.SetFloatArray("_Param", deltaTimeArray);
            Graphics.DrawTexture(new Rect(1f, 1f, windowRect.width - 2f, windowRect.height - 2f), texture, material);
            GUILayout.Label(string.Format("{0:00} MS ({1}-{2})", currentMs, minMs, maxMs));
        }
    }

    // RVA: 0x12D0C8C
    private void DrawMonoMemory()
    {
        float curMB = (float)GC.GetTotalMemory(false) * 9.536743E-07f;
        if (Event.current.type == EventType.Repaint)
        {
            material.SetColor("_Color", Color.red);
            material.SetInt("_Length", memoryArray.Length);
            // RVA: 0x12D26FC (compiler-generated <DrawMonoMemory>b__46_0)
            material.SetFloatArray("_Param", Enumerable.ToArray(Enumerable.Select(memoryArray, x => (x - lowMemory) / ((highMemory - lowMemory) * 2f))));
            Graphics.DrawTexture(new Rect(1f, 1f, windowRect.width - 2f, windowRect.height - 2f), texture, material);
            GUILayout.Label(string.Format("{0} MB ({1}-{2})", curMB.ToString("0.00"), lowMemory.ToString("0.00"), highMemory.ToString("0.00")));
        }
    }

    // RVA: 0x12CFD58
    private void ShowMainWindow()
    {
        GUILayout.BeginVertical();
        GUIStyle button = GUI.skin.button;
        GUILayout.BeginHorizontal();
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.FloorToInt(pixelPerCentimeter * 0.5f)
        };
        windowRect.width = Screen.width * 0.96f;
        windowRect.height = Screen.height * 0.96f;
        button.fontSize = Mathf.FloorToInt(pixelPerCentimeter * 0.3f);
        int buttonSize = Mathf.FloorToInt(pixelPerCentimeter * 0.6f);
        button.fixedHeight = buttonSize;
        button.fixedWidth = buttonSize;
        if (GUILayout.Button("×", button))
        {
            debugMenuStatus = DebugMenuStatus.FPSMode;
        }
        GUILayout.Label(" DEBUG MENU", labelStyle);
        GUILayout.EndHorizontal();
        button.fixedWidth = 0f;
        button.fixedHeight = Mathf.FloorToInt(pixelPerCentimeter * 0.6f);
        button.fontSize = Mathf.FloorToInt(pixelPerCentimeter * 0.3f);
        toolbarInt = GUILayout.Toolbar(toolbarInt, toolbarStrings);
        GUILayout.Space(10f);
        GUI.skin.verticalScrollbar.fixedWidth = pixelPerCentimeter * 0.3f;
        GUI.skin.verticalScrollbarThumb.fixedWidth = pixelPerCentimeter * 0.3f;
        pos = GUILayout.BeginScrollView(pos);
        GUI.skin.label.fontSize = Mathf.FloorToInt(pixelPerCentimeter * 0.3f);
        if (toolbarInt == 1)
        {
            ShowLogWindow();
        }
        else if (toolbarInt == 0)
        {
            ShowToolWindow();
        }
        GUILayout.EndScrollView();
        if (toolbarInt == 1 && GUILayout.Button("ClearLog", GUI.skin.button))
        {
            reports.Clear();
        }
        GUILayout.EndVertical();
    }

    // RVA: 0x12D1DEC
    public void HandleLog(LoggerReport report)
    {
        reports.Enqueue(report);
        while (reports.Count > LogSize)
        {
            reports.Dequeue();
        }
    }

    // RVA: 0x12D1000
    private void ShowToolWindow()
    {
        GUILayout.Label("GateWayEndPoint(外网):");
        tmpServerHost = GUILayout.TextField(tmpServerHost);
        string portText = tmpServerPort.ToString();
        string newPortText = GUILayout.TextField(portText);
        int.TryParse(newPortText, out tmpServerPort);
        if (GUILayout.Button("设置", GUI.skin.button))
        {
            SetLuaValue(tmpServerHost, tmpServerPort);
        }
        if (GUILayout.Button("清除本地缓存账号(谨慎)", GUI.skin.button))
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            DeleteSqliteAndRestart();
        }
        KcAppSetting.UseSecrityAsset = GUILayout.Toggle(KcAppSetting.UseSecrityAsset, "cdn加签:");
        if (GUILayout.Button("(ios)完成当前所有交易", GUI.skin.button))
        {
            OzBillingJackPot.FinishPendingTransactions();
        }
        if (GUILayout.Button("退出游戏", GUI.skin.button))
        {
            Launcher.Instance.Quit();
        }
        GUILayout.Label("当前语言:");
        currLang = GUILayout.TextField(currLang);
        if (GUILayout.Button("切换语言", GUI.skin.button))
        {
            if (KcAppSetting.CurrentLang != currLang)
            {
                string oldDir = Path.Combine(PathUtility.GetPersistentDataPath(), KcAppSetting.CurrentLang);
                if (Directory.Exists(oldDir))
                {
                    Directory.Move(oldDir, Path.Combine(PathUtility.GetPersistentDataPath(), currLang));
                }
                KcAppSetting.CurrentLang = currLang;
                Launcher.Instance.Restart();
            }
        }
        GUILayoutOption[] options = new GUILayoutOption[]
        {
            GUILayout.Height(300f),
            GUILayout.Width(500f)
        };
        luaString = GUILayout.TextArea(luaString, options);
        GUILayoutOption[] buttonOptions = new GUILayoutOption[]
        {
            GUILayout.Height(50f),
            GUILayout.Width(100f)
        };
        if (GUILayout.Button("DOString", buttonOptions))
        {
            LuaManager.DoString(luaString);
            luaString = "";
        }
    }

    // RVA: 0x12D1F70
    private void DeleteSqliteAndRestart()
    {
        SqlLiteSupport.CloseAll();

        string path = Path.Combine(PathUtility.GetPersistentDataPath(), MasterDataInfo.MASTER_FILE_PATH);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        path = Path.Combine(PathUtility.GetPersistentDataPath(), MasterDataInfo.MASTER_LANG_PATH);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        path = Path.Combine(PathUtility.GetPersistentDataPath(), MasterDataInfo.MASTER_FILE_PATH + ".hash");
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        path = Path.Combine(PathUtility.GetPersistentDataPath(), MasterDataInfo.MASTER_LANG_PATH + ".hash");
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        path = Path.Combine(PathUtility.GetPersistentDataPath(), "manifest.xml");
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        Launcher.Instance.Restart();
    }

    // RVA: 0x12D1C38
    private void ShowLogWindow()
    {
        StringBuilder stringBuilder = new StringBuilder();
        List<LoggerReport> list = Enumerable.ToList(Enumerable.Reverse(reports));
        // RVA: 0x12D23D8 (<>c__DisplayClass52_0..ctor)
        // RVA: 0x12D2714 (compiler-generated <ShowLogWindow>b__0)
        list.ForEach(r =>
        {
            stringBuilder.Append(r.ToString());
            stringBuilder.Append("\n");
        });
        GUILayout.Label(stringBuilder.ToString());
    }

    // RVA: 0x12D1E84
    private void SetLuaValue(string host, int port)
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetString("endpoint_host", host);
        PlayerPrefs.SetInt("endpoint_port", port);
        PlayerPrefs.Save();
        Debug.Log(PlayerPrefs.GetInt("endpoint_port"));
        DeleteSqliteAndRestart();
    }

    // RVA: 0x12D23E0
    private void OnApplicationQuit()
    {
        UnityEngine.Object.Destroy(this.gameObject);
    }

    // RVA: 0x12D245C
    public DebugMenu()
    {
        debugMenuStatus = DebugMenuStatus.FPSMode;
        MaxGraphFPS = 60;
        toolbarStrings = new string[] { "Endpoint", "Log" };
        reports = new Queue<LoggerReport>();
    }

    // RVA: 0x12D2584
    static DebugMenu()
    {
    }
}
