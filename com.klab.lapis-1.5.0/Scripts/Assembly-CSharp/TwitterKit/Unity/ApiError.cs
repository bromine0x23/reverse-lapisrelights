// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterKit.Unity.ApiError
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;

namespace TwitterKit.Unity
{
    public class ApiError
    {
        private int apiCode;        // 0x10
        private string apiMessage;  // 0x18

        // RVA: 0x19C70EC / 0x19C70F4
        public int code { get => apiCode; private set => apiCode = value; }
        // RVA: 0x19C70FC / 0x19C7104
        public string message { get => apiMessage; private set => apiMessage = value; }

        // RVA: 0x19C710C
        internal ApiError(int code, string message)
        {
            apiCode = code;
            apiMessage = message;
        }

        // RVA: 0x19C7148
        internal static ApiError Deserialize(string error)
        {
            if (string.IsNullOrEmpty(error)) return null;

            object parsed = TwitterKit.ThirdParty.MiniJSON.Json.Deserialize(error);
            if (!(parsed is Dictionary<string, object> dict)) return null;

            int code = 0;
            if (dict.TryGetValue("code", out object codeObj))
            {
                if (codeObj is long l) code = (int)l;
                else if (codeObj is double d) code = (int)d;
            }

            string message = dict.TryGetValue("message", out object msgObj)
                ? msgObj as string
                : null;
            return new ApiError(code, message);
        }
    }
}
