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

        // RVA: 0x19C72A8 / 0x19C72B0
        public string token { get; private set; }
        // RVA: 0x19C72B8 / 0x19C72C0
        public string secret { get; private set; }

        // RVA: 0x19C72C8
        internal AuthToken(string token, string secret)
        {
            this.token = token;
            this.secret = secret;
        }

        // RVA: 0x19C7300
        internal Dictionary<string, object> ToDictionary()
        {
            return new Dictionary<string, object>
            {
                { "token", token },
                { "secret", secret },
            };
        }
    }
}
