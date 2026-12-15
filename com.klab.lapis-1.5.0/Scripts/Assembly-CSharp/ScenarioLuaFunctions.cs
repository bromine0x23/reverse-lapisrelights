// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScenarioLuaFunctions
//  场景脚本 Lua 函数集合：加载 SceneScenario 表并转发 Dialog/History 相关调用。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using Oz.Framework.LuaModule;

public class ScenarioLuaFunctions
{
    private LuaTable sceneLua;
    public ScenarioLua LuaRoot;
    private LuaFunction EndScenario;
    private LuaFunction ExitLua;
    private LuaFunction ShowLoading;
    private LuaFunction HideLoading;
    private LuaFunction OnSelectOption;
    private LuaFunction ToEnd;
    private LuaFunction Lua_UpdateHistoryLine;
    private LuaFunction OnShare;

    // RVA: 0x1B86490
    public void Init(ScenarioLua root)
    {
        LuaRoot = root;
        var luaMgr = root.LuaMgr;
        if (luaMgr)
        {
            sceneLua = luaMgr.luaState.GetTable("SceneScenario", true);
            if (sceneLua != null)
            {
                ShowLoading = sceneLua.GetLuaFunction("ShowLoading");
                HideLoading = sceneLua.GetLuaFunction("HideLoading");
                EndScenario = sceneLua.GetLuaFunction("EndScenario");
                ExitLua = sceneLua.GetLuaFunction("Exit");
                OnSelectOption = sceneLua.GetLuaFunction("OnSelectOption");
                ToEnd = sceneLua.GetLuaFunction("ToEnd");
                Lua_UpdateHistoryLine = sceneLua.GetLuaFunction("Lua_UpdateHistoryLine");
                OnShare = sceneLua.GetLuaFunction("OnShare");
            }
        }
    }

    // RVA: 0x1B86690
    public void Dispose()
    {
        DisposeLuaObj(ExitLua);
        DisposeLuaObj(EndScenario);
        DisposeLuaObj(ShowLoading);
        DisposeLuaObj(HideLoading);
        DisposeLuaObj(OnSelectOption);
        DisposeLuaObj(OnShare);
    }

    // RVA: 0x1B866D8
    private void DisposeLuaObj(IDisposable luaObj)
    {
        if (luaObj != null)
        {
            luaObj.Dispose();
        }
    }

    // RVA: 0x1B8678C
    public void Exit(bool activeend)
    {
        if (activeend)
        {
            if (ExitLua != null)
            {
                ExitLua.Call<LuaTable>(sceneLua);
            }
        }
        else if (EndScenario != null)
        {
            EndScenario.Call<LuaTable>(sceneLua);
        }
    }

    // RVA: 0x1B86838
    public void SelectOption(Switch.Case cs)
    {
        if (OnSelectOption != null)
        {
            LuaTable table = LuaRoot.LuaMgr.luaState.NewTable(0, 0);
            int prizeId;
            if (int.TryParse(cs.PrizeId, out prizeId))
            {
                table["PrizeId"] = prizeId;
                OnSelectOption.Call<LuaTable, LuaTable>(sceneLua, table);
            }
        }
    }

    // RVA: 0x1B86948
    public void EndSummary(string summary)
    {
        if (ToEnd != null)
        {
            LuaTable table = LuaRoot.LuaMgr.luaState.NewTable(0, 0);
            table["summary"] = summary;
            ToEnd.Call<LuaTable, LuaTable>(sceneLua, table);
        }
    }

    // RVA: 0x1B86A24
    public void UpdateLine(HistoryLine line, int actorId)
    {
        if (Lua_UpdateHistoryLine != null)
        {
            Lua_UpdateHistoryLine.Call<LuaTable, HistoryLine, int>(sceneLua, line, actorId);
        }
    }

    // RVA: 0x1B86ABC
    public ScenarioLuaFunctions()
    {
    }
}
