// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GrpcTestBehaviour
//  gRPC 连接测试按钮宿主。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using Oz.Framework.NetworkModule;
using UnityEngine;

public class GrpcTestBehaviour : MonoBehaviour
{
    private const string ip_port = "test-lapis.you-zhe.com:8024";
    private NetworkManager netMgr;

    // RVA: 0x1805AE4
    private void Start()
    {
        netMgr = gameObject.AddComponent<NetworkManager>();
        NetworkManager.ConnectorGate.Connect("10.203.6.44", 8080);
    }

    // RVA: 0x1805BD0
    private void OnGUI()
    {
        GUI.Button(new Rect(new Vector2(0f, 0f), new Vector2(200f, 50f)), "grpc 测试1");
        GUI.Button(new Rect(new Vector2(0f, 50f), new Vector2(200f, 50f)), "grpc 测试2");
        GUI.Button(new Rect(new Vector2(0f, 100f), new Vector2(200f, 50f)), "grpc close");
    }

    // RVA: 0x1805D7C
    public GrpcTestBehaviour()
    {
    }
}
