// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  OzExtendData
//  来源：Il2CppDumper 元数据 + 反汇编（0x207ED00）
// =============================================================================

/// <summary>SDK 扩展数据（角色、区服、支付等字段），供 JsonUtility 序列化。</summary>
[System.Serializable] public class OzExtendData
{
    public string roleId;
    public string roleName;
    public int roleLevel;
    public long roleCreateTime;
    public long roleLevelUpdateTime;
    public int zoneId;
    public string zoneName;
    public string submitType;
    public int roleBalance;
    public int vipLevel;
    public string partyName;
    public int professionid;
    public string Private;
    public string gender;
    public int payTotal;
    public int remainCoinNum;
    public int professionroleid;
    public string professionrolename;
    public int power;
    public int experience;
    public string balance;
    public int partyid;
    public int partyroleid;
    public string partyrolename;
    public string friendlist;
    public string ranking;

    public OzExtendData()
    {
        roleId = "无";
        roleName = "无";
        zoneName = "无";
        submitType = "createRole";
        partyName = "无";
        Private = "无";
        gender = "无";
        professionrolename = "无";
        balance = "无";
        partyrolename = "无";
        friendlist = "无";
        ranking = "无";
    }
}
