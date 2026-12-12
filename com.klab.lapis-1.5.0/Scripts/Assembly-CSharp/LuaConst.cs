// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaConst（全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  说明：字符串常量已从 stringliteral.json 解析：
//        "/Products/Lua"、"/3rdParty/ToLua/Lua"、"Android"、"{0}/{1}/Lua"、"/mobdebug/"。
// =============================================================================

using UnityEngine;

public static class LuaConst
{
    public static string luaDir;         // 0x0
    public static string toluaDir;       // 0x8
    public static string osDir;          // 0x10
    public static string luaResDir;      // 0x18
    public static string zbsDir;         // 0x20
    public static bool openLuaSocket;    // 0x28
    public static bool openLuaDebugger;  // 0x29

    // RVA: 0x22858A0
    static LuaConst()
    {
        luaDir = Application.dataPath + "/Products/Lua";               // 0x22858E8
        toluaDir = Application.dataPath + "/3rdParty/ToLua/Lua";       // 0x2285918
        osDir = "Android";                                             // 0x228592C
        luaResDir = string.Format("{0}/{1}/Lua",                        // 0x2285968
            Application.persistentDataPath, osDir);
        zbsDir = luaResDir + "/mobdebug/";                              // 0x2285990
        openLuaSocket = true;                                           // 0x22859A8
        openLuaDebugger = false;                                        // 0x22859B0
    }
}
