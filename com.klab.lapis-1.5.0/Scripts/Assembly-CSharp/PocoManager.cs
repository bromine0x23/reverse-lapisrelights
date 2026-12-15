// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp
//  PocoManager（Poco UI 自动化服务）
//  来源：Il2CppDumper 元数据 + IDA ARM64 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using Poco;
using TcpServer;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class PocoManager : MonoBehaviour
{
    public const int versionCode = 6;

    public int port; // 0x18
    private bool mRunning; // 0x1C
    public AsyncTcpServer server; // 0x20
    private RPCParser rpc; // 0x28
    private SimpleProtocolFilter prot; // 0x30
    private UnityDumper dumper; // 0x38
    private ConcurrentDictionary<string, TcpClientState> inbox; // 0x40
    private VRSupport vr_support; // 0x48
    private Dictionary<string, long> debugProfilingData; // 0x50

    private class RPC : Attribute
    {
        // RVA: 0x153BBA8
        public RPC()
        {
        }
    }

    // RVA: 0x153A04C
    private void Awake()
    {
        Application.runInBackground = true;
        UnityEngine.Object.DontDestroyOnLoad(this);

        prot = new SimpleProtocolFilter();
        rpc = new RPCParser();

        rpc.addRpcMethod("isVRSupported", new RPCParser.RpcMethod(vr_support.isVRSupported));
        rpc.addRpcMethod("hasMovementFinished", new RPCParser.RpcMethod(vr_support.IsQueueEmpty));
        rpc.addRpcMethod("RotateObject", new RPCParser.RpcMethod(vr_support.RotateObject));
        rpc.addRpcMethod("ObjectLookAt", new RPCParser.RpcMethod(vr_support.ObjectLookAt));
        rpc.addRpcMethod("Screenshot", new RPCParser.RpcMethod(Screenshot));
        rpc.addRpcMethod("GetScreenSize", new RPCParser.RpcMethod(GetScreenSize));
        rpc.addRpcMethod("Dump", new RPCParser.RpcMethod(Dump));
        rpc.addRpcMethod("GetDebugProfilingData", new RPCParser.RpcMethod(GetDebugProfilingData));
        rpc.addRpcMethod("SetText", new RPCParser.RpcMethod(SetText));
        rpc.addRpcMethod("GetSDKVersion", new RPCParser.RpcMethod(GetSDKVersion));

        mRunning = true;

        for (int i = 0; i < 5; i++)
        {
            try
            {
                server = new AsyncTcpServer(port + i);
                server.Encoding = Encoding.UTF8;
                server.ClientConnected += server_ClientConnected;
                server.ClientDisconnected += server_ClientDisconnected;
                server.DatagramReceived += server_Received;
                server.Start();
                Debug.Log(string.Format("Tcp server started and listening at {0}", server.Port));
                break;
            }
            catch (SocketException)
            {
                server = null;
            }
        }

        if (server == null)
        {
            Debug.LogError(string.Format("Unable to find an unused port from {0} to {1}", port, port + 5));
        }

        vr_support.ClearCommands();
    }

    // RVA: 0x153A7D0
    private static void server_ClientConnected(object sender, TcpClientConnectedEventArgs e)
    {
        Debug.Log(string.Format("TCP client {0} has connected.", e.TcpClient.Client.RemoteEndPoint.ToString()));
    }

    // RVA: 0x153A88C
    private static void server_ClientDisconnected(object sender, TcpClientDisconnectedEventArgs e)
    {
        Debug.Log(string.Format("TCP client {0} has disconnected.", e.TcpClient.Client.RemoteEndPoint.ToString()));
    }

    // RVA: 0x153A948
    private void server_Received(object sender, TcpDatagramReceivedEventArgs<byte[]> e)
    {
        Debug.Log(string.Format("Client : {0} --> {1}",
            e.Client.TcpClient.Client.RemoteEndPoint.ToString(),
            e.Datagram.Length));

        TcpClientState internalClient = e.Client;
        // RVA: 0x153B6BC (compiler-generated <server_Received>b__0)
        inbox.AddOrUpdate(internalClient.TcpClient.Client.RemoteEndPoint.ToString(), internalClient,
            (key, oldValue) => internalClient);
    }

    // RVA: 0x153AB14
    [RPC]
    private object Dump(List<object> param)
    {
        bool onlyVisibleNode = true;
        if (param.Count >= 1)
        {
            onlyVisibleNode = (bool)param[0];
        }

        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        Dictionary<string, object> result = dumper.dumpHierarchy(onlyVisibleNode);
        debugProfilingData["dump"] = stopwatch.ElapsedMilliseconds;
        return result;
    }

    // RVA: 0x153AC50
    [RPC]
    private object Screenshot(List<object> param)
    {
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        int width = Screen.width;
        int height = Screen.height;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
        Rect rect = new Rect(0f, 0f, (float)Screen.width, (float)Screen.height);
        tex.ReadPixels(rect, 0, 0);
        tex.Apply(false);
        byte[] image = ImageConversion.EncodeToJPG(tex, 80);
        string base64 = Convert.ToBase64String(image);
        debugProfilingData["screenshot"] = stopwatch.ElapsedMilliseconds;
        return new object[] { base64, "jpg" };
    }

    // RVA: 0x153AE94
    [RPC]
    private object GetScreenSize(List<object> param)
    {
        float[] size = new float[2];
        size[0] = Screen.width;
        size[1] = Screen.height;
        return size;
    }

    // RVA: 0x153AF34
    public void stopListening()
    {
        mRunning = false;
        if (server != null)
        {
            server.Stop();
        }
    }

    // RVA: 0x153AF58
    [RPC]
    private object GetDebugProfilingData(List<object> param)
    {
        return debugProfilingData;
    }

    // RVA: 0x153AF60
    [RPC]
    private object SetText(List<object> param)
    {
        int instanceID = Convert.ToInt32(param[0]);
        string text = param[1] as string;
        GameObject[] objects = UnityEngine.Object.FindObjectsOfType<GameObject>();
        foreach (GameObject go in objects)
        {
            if (go.GetInstanceID() == instanceID)
            {
                return UnityNode.SetText(go, text);
            }
        }
        return false;
    }

    // RVA: 0x153B130
    [RPC]
    private object GetSDKVersion(List<object> param)
    {
        return versionCode;
    }

    // RVA: 0x153B188
    private void Update()
    {
        foreach (TcpClientState client in inbox.Values)
        {
            // RVA: 0x153B6C4 (compiler-generated <Update>b__0)
            client.Prot.swap_msgs().ForEach(msg =>
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                long t0 = stopwatch.ElapsedMilliseconds;
                string result = rpc.HandleMessage(msg);
                long t1 = stopwatch.ElapsedMilliseconds;
                byte[] data = prot.pack(result);
                long t2 = stopwatch.ElapsedMilliseconds;
                server.Send(client.TcpClient, data);
                long t3 = stopwatch.ElapsedMilliseconds;
                debugProfilingData["handleRpcRequest"] = t1 - t0;
                debugProfilingData["packRpcResponse"] = t2 - t1;
                TcpClientState removed;
                inbox.TryRemove(client.TcpClient.Client.RemoteEndPoint.ToString(), out removed);
            });
        }

        vr_support.PeekCommand();
    }

    // RVA: 0x153B534
    private void OnApplicationQuit()
    {
        stopListening();
    }

    // RVA: 0x153B538
    public PocoManager()
    {
        port = 5001;
        dumper = new UnityDumper();
        inbox = new ConcurrentDictionary<string, TcpClientState>();
        vr_support = new VRSupport();
        debugProfilingData = new Dictionary<string, long>();
        debugProfilingData.Add("dump", 0L);
        debugProfilingData.Add("screenshot", 0L);
        debugProfilingData.Add("handleRpcRequest", 0L);
        debugProfilingData.Add("packRpcResponse", 0L);
        debugProfilingData.Add("sendRpcResponse", 0L);
    }
}
