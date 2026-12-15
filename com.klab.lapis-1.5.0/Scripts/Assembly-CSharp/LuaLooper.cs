// =============================================================================
//  Lapis Re:Lights 1.5.0 - Assembly-CSharp.dll
//  LuaLooper
//  溯源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class LuaLooper : MonoBehaviour
{
    private LuaBeatEvent updateEvent;     // 0x18
    private LuaBeatEvent lateUpdateEvent; // 0x20
    private LuaBeatEvent fixedUpdateEvent;// 0x28
    public LuaState luaState;             // 0x30

    public LuaBeatEvent UpdateEvent
    {
        // RVA: 0x1F829B4
        get { return updateEvent; }
        // RVA: 0x1F829BC
        private set { updateEvent = value; }
    }

    public LuaBeatEvent LateUpdateEvent
    {
        // RVA: 0x1F829C4
        get { return lateUpdateEvent; }
        // RVA: 0x1F829CC
        private set { lateUpdateEvent = value; }
    }

    public LuaBeatEvent FixedUpdateEvent
    {
        // RVA: 0x1F829D4
        get { return fixedUpdateEvent; }
        // RVA: 0x1F829DC
        private set { fixedUpdateEvent = value; }
    }

    // RVA: 0x1F829E4
    private void Start()
    {
        UpdateEvent = GetEvent("UpdateBeat");
        LateUpdateEvent = GetEvent("LateUpdateBeat");
        FixedUpdateEvent = GetEvent("FixedUpdateBeat");
    }

    // RVA: 0x1F82B28
    private LuaBeatEvent GetEvent(string name)
    {
        LuaTable table = luaState.GetTable(name, true);
        if (table == null)
        {
            throw new LuaException(string.Format("Lua table {0} not exists", name), null, 1);
        }
        LuaBeatEvent e = new LuaBeatEvent(table);
        table.Dispose();
        return e;
    }

    // RVA: 0x1F82C40
    private void ThrowException()
    {
        string msg = luaState.LuaToString(-1);
        luaState.LuaPop(2);
        Exception e = LuaException.GetLastError();
        throw new LuaException(msg, e, 1);
    }

    // RVA: 0x1F82D10
    private void Update()
    {
        float deltaTime = Time.deltaTime;
        float unscaledDeltaTime = Time.unscaledDeltaTime;
        if (luaState.LuaUpdate(deltaTime, unscaledDeltaTime) != 0)
        {
            ThrowException();
        }
        luaState.LuaPop(1);
        luaState.Collect();
    }

    // RVA: 0x1F82D94
    private void LateUpdate()
    {
        if (luaState.LuaLateUpdate() != 0)
        {
            ThrowException();
        }
        luaState.StepCollect();
        luaState.LuaPop(1);
    }

    // RVA: 0x1F82DF0
    private void FixedUpdate()
    {
        float fixedDeltaTime = Time.fixedDeltaTime;
        if (luaState.LuaFixedUpdate(fixedDeltaTime) != 0)
        {
            ThrowException();
        }
        luaState.LuaPop(1);
    }

    // RVA: 0x1F82E48
    public void Destroy()
    {
        if (luaState != null)
        {
            if (UpdateEvent != null)
            {
                UpdateEvent.Dispose();
                UpdateEvent = null;
            }
            if (LateUpdateEvent != null)
            {
                LateUpdateEvent.Dispose();
                LateUpdateEvent = null;
            }
            if (FixedUpdateEvent != null)
            {
                FixedUpdateEvent.Dispose();
                FixedUpdateEvent = null;
            }
            luaState = null;
        }
    }

    // RVA: 0x1F82F00
    private void OnDestroy()
    {
        if (luaState != null)
        {
            Destroy();
        }
    }

    // RVA: 0x1F82F88
    public LuaLooper()
    {
    }
}
