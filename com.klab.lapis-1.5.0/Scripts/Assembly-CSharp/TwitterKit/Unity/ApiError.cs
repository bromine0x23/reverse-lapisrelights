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

        // RVA: 0x19C70EC / 0x19C70F4
        public int code { get; private set; }
        // RVA: 0x19C70FC / 0x19C7104
        public string message { get; private set; }

        // RVA: 0x19C710C
        internal ApiError(int code, string message)
        {
            this.code = code;
            this.message = message;
        }

        // RVA: 0x19C7148
        internal static ApiError Deserialize(string error)
        {
            if (string.IsNullOrEmpty(error)) return null;

            var dict = TwitterKit.ThirdParty.MiniJSON.Json.Deserialize(error) as Dictionary<string, object>;
            return new ApiError(System.Convert.ToInt32(dict["code"]), dict["message"] as string);
        }
    }
}
