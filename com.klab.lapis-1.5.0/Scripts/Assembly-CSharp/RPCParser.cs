// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  RPCParser / RPCParser.RpcMethod
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class RPCParser
{
    // RpcMethod delegate compiler-generated methods:
    // RVA: 0x153A750 (RpcMethod..ctor)
    // RVA: 0x153F45C (RpcMethod.Invoke)
    // RVA: 0x153FC54 (RpcMethod.BeginInvoke)
    // RVA: 0x153FC78 (RpcMethod.EndInvoke)
    public delegate object RpcMethod(List<object> param);

    protected Dictionary<string, RpcMethod> RPCHandler; // 0x10
    private JsonSerializerSettings settings;           // 0x18

    // RVA: 0x153A6A8
    public RPCParser()
    {
        RPCHandler = new Dictionary<string, RpcMethod>();
        settings = new JsonSerializerSettings
        {
            StringEscapeHandling = StringEscapeHandling.EscapeNonAscii
        };
    }

    // RVA: 0x153A760
    public void addRpcMethod(string name, RpcMethod method)
    {
        RPCHandler[name] = method;
    }

    // RVA: 0x153B8A4
    public string HandleMessage(string json)
    {
        object idAction = null;
        try
        {
            Dictionary<string, object> dict =
                JsonConvert.DeserializeObject<Dictionary<string, object>>(json, settings);
            if (dict == null)
            {
                throw new NullReferenceException();
            }
            if (!dict.ContainsKey("method"))
            {
                Debug.Log("ignore message without method");
                return null;
            }
            object methodObj = dict["method"];
            if (methodObj == null)
            {
                throw new NullReferenceException();
            }
            string methodName = methodObj.ToString();
            List<object> param = null;
            if (dict.ContainsKey("params"))
            {
                object paramObj = dict["params"];
                if (paramObj == null)
                {
                    throw new NullReferenceException();
                }
                param = ((JArray)paramObj).ToObject<List<object>>();
            }
            if (dict.ContainsKey("id"))
            {
                idAction = dict["id"];
            }
            RpcMethod handler = RPCHandler[methodName];
            if (handler == null)
            {
                throw new NullReferenceException();
            }
            object result = handler(param);
            return formatResponse(idAction, result);
        }
        catch (Exception ex)
        {
            Debug.Log(ex);
            return formatResponseError(idAction, null, ex);
        }
    }

    // RVA: 0x153FAE0
    public string formatRequest(string method, object idAction, List<object> param = null)
    {
        Dictionary<string, object> dict = new Dictionary<string, object>();
        dict["jsonrpc"] = "2.0";
        dict["method"] = method;
        if (param != null)
        {
            dict["params"] = JsonConvert.SerializeObject(param, settings);
        }
        if (idAction != null)
        {
            dict["id"] = idAction;
        }
        return JsonConvert.SerializeObject(dict, settings);
    }

    // RVA: 0x153F9C8
    public string formatResponse(object idAction, object result)
    {
        Dictionary<string, object> dict = new Dictionary<string, object>();
        dict["jsonrpc"] = "2.0";
        dict["id"] = idAction;
        dict["result"] = result;
        return JsonConvert.SerializeObject(dict, settings);
    }

    // RVA: 0x153F7F8
    public string formatResponseError(object idAction, IDictionary<string, object> data, Exception e)
    {
        Dictionary<string, object> dict = new Dictionary<string, object>();
        dict["jsonrpc"] = "2.0";
        dict["id"] = idAction;
        Dictionary<string, object> error = new Dictionary<string, object>();
        error["code"] = 1;
        error["message"] = e.Message;
        if (data != null)
        {
            error["data"] = data;
        }
        dict["error"] = error;
        return JsonConvert.SerializeObject(dict, settings);
    }
}
