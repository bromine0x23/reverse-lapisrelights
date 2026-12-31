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

        // RVA: 0x19C8584 / 0x19C858C
        public long id { get; private set; }
        // RVA: 0x19C8594 / 0x19C859C
        public string userName { get; private set; }
        // RVA: 0x19C85A4 / 0x19C85AC
        public AuthToken authToken { get; private set; }

        // RVA: 0x19C85B4
        internal TwitterSession(long id, string userName, AuthToken authToken)
        {
            this.id = id;
            this.userName = userName;
            this.authToken = authToken;
        }

        // RVA: 0x19C85F4
        internal Dictionary<string, object> ToDictionary()
        {
            return new Dictionary<string, object>
            {
                { "id", id },
                { "user_name", userName },
                { "auth_token", authToken.ToDictionary() },
            };
        }

        // RVA: 0x19C86F0
        internal static string Serialize(TwitterSession session)
            => TwitterKit.ThirdParty.MiniJSON.Json.Serialize(session.ToDictionary());

        // RVA: 0x19C870C
        internal static TwitterSession Deserialize(string session)
        {
            if (string.IsNullOrEmpty(session)) return null;

            var dict = TwitterKit.ThirdParty.MiniJSON.Json.Deserialize(session) as Dictionary<string, object>;
            long id = System.Convert.ToInt64(dict["id"]);
            string userName = dict["user_name"] as string;
            var fields = dict["auth_token"] as Dictionary<string, object>;
            var token = new AuthToken(fields["token"] as string, fields["secret"] as string);
            return new TwitterSession(id, userName, token);
        }
    }
}
