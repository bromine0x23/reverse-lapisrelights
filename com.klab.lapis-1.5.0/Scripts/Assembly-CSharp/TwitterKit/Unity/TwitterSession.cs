// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterKit.Unity.TwitterSession
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;

namespace TwitterKit.Unity
{
    public class TwitterSession
    {
        private long sessionId;              // 0x10
        private string sessionUserName;      // 0x18
        private AuthToken sessionAuthToken;  // 0x20

        // RVA: 0x19C8584 / 0x19C858C
        public long id { get => sessionId; private set => sessionId = value; }
        // RVA: 0x19C8594 / 0x19C859C
        public string userName { get => sessionUserName; private set => sessionUserName = value; }
        // RVA: 0x19C85A4 / 0x19C85AC
        public AuthToken authToken { get => sessionAuthToken; private set => sessionAuthToken = value; }

        // RVA: 0x19C85B4
        internal TwitterSession(long id, string userName, AuthToken authToken)
        {
            sessionId = id;
            sessionUserName = userName;
            sessionAuthToken = authToken;
        }

        // RVA: 0x19C85F4
        internal Dictionary<string, object> ToDictionary()
        {
            return new Dictionary<string, object>
            {
                ["id"] = sessionId,
                ["userName"] = sessionUserName,
                ["authToken"] = sessionAuthToken?.ToDictionary(),
            };
        }

        // RVA: 0x19C86F0
        internal static string Serialize(TwitterSession session)
            => session == null ? null : TwitterKit.ThirdParty.MiniJSON.Json.Serialize(session.ToDictionary());

        // RVA: 0x19C870C
        internal static TwitterSession Deserialize(string session)
        {
            if (string.IsNullOrEmpty(session)) return null;

            object parsed = TwitterKit.ThirdParty.MiniJSON.Json.Deserialize(session);
            if (!(parsed is Dictionary<string, object> dict)) return null;

            long id = 0;
            if (dict.TryGetValue("id", out object idObj))
            {
                if (idObj is long l) id = l;
                else if (idObj is double d) id = (long)d;
            }

            string userName = dict.TryGetValue("userName", out object nameObj)
                ? nameObj as string
                : null;

            AuthToken token = null;
            if (dict.TryGetValue("authToken", out object tokenObj)
                && tokenObj is Dictionary<string, object> tokenDict)
            {
                token = new AuthToken(
                    tokenDict.TryGetValue("token", out object t) ? t as string : null,
                    tokenDict.TryGetValue("secret", out object s) ? s as string : null);
            }

            return new TwitterSession(id, userName, token);
        }
    }
}
