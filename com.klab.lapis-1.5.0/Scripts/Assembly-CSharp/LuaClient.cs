// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaClient（全局命名空间）
//  来源：dump_model.json / dump.cs + libil2cpp.so ARM64 反汇编
// =============================================================================

using System;
using System.IO;
using LuaInterface;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LuaClient : MonoBehaviour
{
    private static LuaClient instance; // 0x0 (<Instance>k__BackingField)
    protected LuaState luaState; // 0x18
    protected LuaLooper loop; // 0x20
    protected LuaFunction levelLoaded; // 0x28
    protected bool openLuaSocket; // 0x30
    protected bool beZbStart; // 0x31
    private LuaTable profiler; // 0x38

    public static LuaClient Instance
    {
        // RVA: 0x228438C
        get
        {
            return instance;
        }
        // RVA: 0x22843DC
        protected set
        {
            instance = value;
        }
    }

    // RVA: 0x2284430
    protected virtual LuaFileUtils InitLoader()
    {
        return LuaFileUtils.Instance;
    }

    // RVA: 0x22844D4
    protected virtual void LoadLuaFiles()
    {
        OnLoadFinished();
    }

    // RVA: 0x22844E0
    protected virtual void OpenLibs()
    {
        luaState.OpenLibs(new LuaCSFunction(LuaDLL.luaopen_pb));
        luaState.OpenLibs(new LuaCSFunction(LuaDLL.luaopen_struct));
        luaState.OpenLibs(new LuaCSFunction(LuaDLL.luaopen_lpeg));

        if (LuaConst.openLuaSocket)
        {
            OpenLuaSocket();
        }

        if (LuaConst.openLuaDebugger)
        {
            OpenZbsDebugger("localhost");
        }
    }

    // RVA: 0x2284794
    public void OpenZbsDebugger(string ip = "localhost")
    {
        if (!Directory.Exists(LuaConst.zbsDir))
        {
            Debugger.LogWarning("ZeroBraneStudio not install or LuaConst.zbsDir not right");
            return;
        }

        if (!LuaConst.openLuaSocket)
        {
            OpenLuaSocket();
        }

        if (!string.IsNullOrEmpty(LuaConst.zbsDir))
        {
            luaState.AddSearchPath(LuaConst.zbsDir, false);
        }

        string chunk = string.Format("DebugServerIp = '{0}'", ip);
        luaState.LuaDoString(chunk, "@LuaClient.cs");
    }

    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    // RVA: 0x22842C4
    private static int LuaOpen_Socket_Core(IntPtr L)
    {
        return LuaDLL.luaopen_socket_core(L);
    }

    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    // RVA: 0x2284328
    private static int LuaOpen_Mime_Core(IntPtr L)
    {
        return LuaDLL.luaopen_mime_core(L);
    }

    // RVA: 0x228466C
    protected void OpenLuaSocket()
    {
        LuaConst.openLuaSocket = true;
        luaState.BeginPreLoad();
        luaState.RegFunction("socket.core", new LuaCSFunction(LuaOpen_Socket_Core));
        luaState.RegFunction("mime.core", new LuaCSFunction(LuaOpen_Mime_Core));
        luaState.EndPreLoad();
    }

    // RVA: 0x2284A30
    protected void OpenCJson()
    {
        luaState.LuaGetField(LuaIndexes.LUA_REGISTRYINDEX, "_LOADED");
        luaState.OpenLibs(new LuaCSFunction(LuaDLL.luaopen_cjson));
        luaState.LuaSetField(-2, "cjson");

        luaState.OpenLibs(new LuaCSFunction(LuaDLL.luaopen_cjson_safe));
        luaState.LuaSetField(-2, "cjson.safe");
    }

    // RVA: 0x2284B7C
    protected virtual void CallMain()
    {
        LuaFunction function = luaState.GetFunction("Main", true);
        function.BeginPCall();
        function.PCall();
        function.EndPCall();
        function.Dispose();
    }

    // RVA: 0x2284C44
    protected virtual void StartMain()
    {
        luaState.DoFile("Main.lua");
        levelLoaded = luaState.GetFunction("OnLevelWasLoaded", true);
        CallMain();
    }

    // RVA: 0x2284CD4
    protected void StartLooper()
    {
        loop = gameObject.AddComponent<LuaLooper>();
        loop.luaState = luaState;
    }

    // RVA: 0x2284D48
    protected virtual void Bind()
    {
        LuaBinder.Bind(luaState);
        DelegateFactory.Init();
        LuaCoroutine.Register(luaState, this);
    }

    // RVA: 0x2285018
    protected void Init()
    {
        InitLoader();
        luaState = new LuaState();
        OpenLibs();
        luaState.LuaSetTop(0);
        Bind();
        LoadLuaFiles();
    }

    // RVA: 0x22850CC
    protected void Awake()
    {
        Instance = this;
        Init();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // RVA: 0x22851A8
    protected virtual void OnLoadFinished()
    {
        luaState.Start();
        StartLooper();
        StartMain();
    }

    // RVA: 0x22851EC
    private void OnLevelLoaded(int level)
    {
        if (levelLoaded != null && levelLoaded.GetReference() >= 1)
        {
            levelLoaded.BeginPCall();
            levelLoaded.Push(level);
            levelLoaded.PCall();
            levelLoaded.EndPCall();
        }

        if (luaState != null)
        {
            luaState.RefreshDelegateMap();
        }
    }

    // RVA: 0x22854AC
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        OnLevelLoaded(scene.buildIndex);
    }

    // RVA: 0x22854E4
    public virtual void Destroy()
    {
        if (luaState != null)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            luaState.Call("OnApplicationQuit", false);
            DetachProfiler();

            LuaState state = luaState;
            luaState = null;

            if (levelLoaded != null && levelLoaded.GetReference() >= 1)
            {
                levelLoaded.Dispose();
                levelLoaded = null;
            }

            if (loop != null)
            {
                loop.Destroy();
                loop = null;
            }

            state.Dispose();
            Instance = null;
        }
    }

    // RVA: 0x228576C
    protected void OnDestroy()
    {
        Destroy();
    }

    // RVA: 0x2285778
    protected void OnApplicationQuit()
    {
        Destroy();
    }

    // RVA: 0x2285784
    public static LuaState GetMainState()
    {
        return Instance.luaState;
    }

    // RVA: 0x22857E0
    public LuaLooper GetLooper()
    {
        return loop;
    }

    // RVA: 0x22857E8
    public void AttachProfiler()
    {
        if (profiler != null && profiler.GetReference() >= 1)
        {
            return;
        }

        profiler = luaState.Require<LuaTable>("UnityEngine.Profiler");
        profiler.Call<LuaTable>("start", profiler);
    }

    // RVA: 0x22856B0
    public void DetachProfiler()
    {
        if (profiler != null && profiler.GetReference() >= 1)
        {
            profiler.Call<LuaTable>("stop", profiler);
            profiler.Dispose();
            LuaProfiler.Clear();
        }
    }

    // RVA: 0x2285898
    public LuaClient()
    {
    }
}
