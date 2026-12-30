// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaDebugSupport
//  来源：dump_model.json + IDA ARM64
//        GetInstance 0x2286F00 / StartDebug 0x228706C / PrcoessServerMsg 0x22870CC
//        PrcoessServerLog 0x2287184 / refreshFunc 0x2287208 / OnDestroy 0x2287300
//        Update 0x2287334 / ReSaveLuaFile 0x2287594 / ReSaveAssetBundle 0x2287708
//        EnabledLuaDebug 0x22878FC / ctor 0x2287904 / cctor 0x228790C
// =============================================================================

using System.Collections.Generic;
using System.IO;
using System.Text;
using LuaInterface;
using UnityEngine;

public class LuaDebugSupport : MonoBehaviour
{
    [NoToLua]
    public static string assetResDir;                       // 0x0
    private static Stack<SocketDataVO> msgList;             // 0x8
    private static Stack<string> logList;                   // 0x10
    private DebugSocketServer socketServer;                 // 0x18
    private static LuaDebugSupport _luaDebugSpt;            // 0x18
    private LuaFunction _refreshFunc;                       // 0x20

    // RVA: 0x2286F00
    public static LuaDebugSupport GetInstance()
    {
        if (_luaDebugSpt == null)
        {
            GameObject go = new GameObject("LuaDebugSupport");
            _luaDebugSpt = go.AddComponent<LuaDebugSupport>();
            Object.DontDestroyOnLoad(go);
        }
        return _luaDebugSpt;
    }

    // RVA: 0x228706C
    public void StartDebug()
    {
        socketServer = new DebugSocketServer();
    }

    // RVA: 0x22870CC
    [NoToLua]
    public static void PrcoessServerMsg(string content, byte[] fileContent)
    {
        msgList.Push(new SocketDataVO(content, fileContent));
    }

    // RVA: 0x2287184
    [NoToLua]
    public static void PrcoessServerLog(string content)
    {
        logList.Push(content);
    }

    // RVA: 0x2287208
    private LuaFunction refreshFunc
    {
        get
        {
            if (_refreshFunc != null && _refreshFunc.GetReference() > 0)
            {
                return _refreshFunc;
            }

            _refreshFunc = Oz.Framework.Launcher.Instance.LuaMgr.luaState.GetFunction("RefeshLua", true);
            return _refreshFunc;
        }
    }

    // RVA: 0x2287300
    private void OnDestroy()
    {
        socketServer.Destroy();
        socketServer = null;
    }

    // RVA: 0x2287334
    private void Update()
    {
        if (msgList.Count >= 1)
        {
            SocketDataVO data = msgList.Pop();
            FileVO file = JsonUtility.FromJson<FileVO>(data.json);

            if (file.cmd == 2)
            {
                ReSaveAssetBundle(file.file, data.fileConent);
            }
            else if (file.cmd == 1)
            {
                ReSaveLuaFile(file.file, file.content);

                LuaFunction function = refreshFunc;
                if (function != null && function.GetReference() > 0)
                {
                    refreshFunc.Call(file.file);
                }
            }
        }

        if (logList.Count >= 1)
        {
            Debug.Log("Server Log Getted :" + logList.Pop());
        }
    }

    // RVA: 0x2287708
    [NoToLua]
    private static void ReSaveAssetBundle(string path, byte[] content)
    {
        Debug.Log("ready to process" + path);

        string fullPath = Path.Combine(assetResDir, path);
        Debug.Log("process assetbundle" + fullPath);

        if (!File.Exists(fullPath))
        {
            string directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        Debug.Log("ab file content :" + content.Length);
        File.WriteAllBytes(fullPath, content);
    }

    // RVA: 0x2287594
    [NoToLua]
    public static void ReSaveLuaFile(string path, string content)
    {
        Debug.Log("Recieve LuaFile" + path);

        string fullPath = Path.Combine(LuaConst.luaResDir, path);
        if (!File.Exists(fullPath))
        {
            string directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        File.WriteAllText(fullPath, content, new UTF8Encoding());
    }

    // RVA: 0x22878FC
    public static bool EnabledLuaDebug
    {
        get { return false; }
    }

    // RVA: 0x2287904
    public LuaDebugSupport() : base() { }

    // RVA: 0x228790C
    static LuaDebugSupport()
    {
        assetResDir = string.Format("{0}/AssetBundles/", Application.persistentDataPath);
        msgList = new Stack<SocketDataVO>();
        logList = new Stack<string>();
    }
}
