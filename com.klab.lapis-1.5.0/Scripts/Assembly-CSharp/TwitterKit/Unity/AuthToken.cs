// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterKit.Unity.AuthToken
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;

namespace TwitterKit.Unity
{
    public class AuthToken
    {
        private string authTokenValue; // 0x10
        private string authTokenSecret; // 0x18

        // RVA: 0x19C72A8 / 0x19C72B0
        public string token { get => authTokenValue; private set => authTokenValue = value; }
        // RVA: 0x19C72B8 / 0x19C72C0
        public string secret { get => authTokenSecret; private set => authTokenSecret = value; }

        // RVA: 0x19C72C8
        internal AuthToken(string token, string secret)
        {
            authTokenValue = token;
            authTokenSecret = secret;
        }

        // RVA: 0x19C7300
        internal Dictionary<string, object> ToDictionary()
        {
            return new Dictionary<string, object>
            {
                ["token"] = authTokenValue,
                ["secret"] = authTokenSecret,
            };
        }
    }
}
