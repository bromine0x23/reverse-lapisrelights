// =============================================================================
//  Lapis Re:Lights 1.5.0 - Assembly-CSharp.dll
//  LuaCoroutine
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using System.Collections;
using LuaInterface;
using UnityEngine;

public static class LuaCoroutine
{
    private static MonoBehaviour mb;   // 0x0
    private static string strCo;       // 0x8

    // 迭代器嵌套状态机 RVA 注释：
    // <CoWaitForSeconds>d__4: .ctor 0x2286570, Dispose 0x2286AE0, MoveNext 0x2286AE4, get_Current 0x2286BB0, Reset 0x2286BB8, IEnumerator.get_Current 0x2286C18
    // <CoWaitForFixedUpdate>d__6: .ctor 0x228660C, Dispose 0x22869B0, MoveNext 0x22869B4, get_Current 0x2286A70, Reset 0x2286A78, IEnumerator.get_Current 0x2286AD8
    // <CoWaitForEndOfFrame>d__8: .ctor 0x22866A8, Dispose 0x2286880, MoveNext 0x2286884, get_Current 0x2286940, Reset 0x2286948, IEnumerator.get_Current 0x22869A8
    // <CoYield>d__10: .ctor 0x2286750, Dispose 0x2286D40, MoveNext 0x2286D44, get_Current 0x2286E90, Reset 0x2286E98, IEnumerator.get_Current 0x2286EF8
    // <CoWrap>d__13: .ctor 0x22867EC, Dispose 0x2286C20, MoveNext 0x2286C24, get_Current 0x2286CD0, Reset 0x2286CD8, IEnumerator.get_Current 0x2286D38

    // RVA: 0x2284DE8
    public static void Register(LuaState state, MonoBehaviour behaviour)
    {
        state.BeginModule(null);
        state.RegFunction("WaitForSeconds", new LuaCSFunction(_WaitForSeconds));
        state.RegFunction("WaitForFixedUpdate", new LuaCSFunction(WaitForFixedUpdate));
        state.RegFunction("WaitForEndOfFrame", new LuaCSFunction(WaitForEndOfFrame));
        state.RegFunction("Yield", new LuaCSFunction(Yield));
        state.RegFunction("StopCoroutine", new LuaCSFunction(StopCoroutine));
        state.RegFunction("WrapLuaCoroutine", new LuaCSFunction(WrapLuaCoroutine));
        state.EndModule();
        state.LuaDoString(strCo, "LuaCoroutine.cs");
        mb = behaviour;
    }

    // RVA: 0x22859C0
    private static int _WaitForSeconds(IntPtr L)
    {
        try
        {
            double sec = LuaDLL.luaL_checknumber(L, 1);
            LuaFunction func = ToLua.ToLuaFunction(L, 2);
            Coroutine coroutine = mb.StartCoroutine(CoWaitForSeconds((float)sec, func));
            ToLua.PushSealed<Coroutine>(L, coroutine);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x22863F4
    private static IEnumerator CoWaitForSeconds(float sec, LuaFunction func)
    {
        yield return new WaitForSeconds(sec);
        func.BeginPCall();
        func.PCall();
        func.EndPCall();
    }

    // RVA: 0x2285B98
    private static int WaitForFixedUpdate(IntPtr L)
    {
        try
        {
            LuaFunction func = ToLua.ToLuaFunction(L, 1);
            Coroutine coroutine = mb.StartCoroutine(CoWaitForFixedUpdate(func));
            ToLua.PushSealed<Coroutine>(L, coroutine);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x228659C
    private static IEnumerator CoWaitForFixedUpdate(LuaFunction func)
    {
        yield return new WaitForFixedUpdate();
        func.BeginPCall();
        func.PCall();
        func.EndPCall();
    }

    // RVA: 0x2285D30
    private static int WaitForEndOfFrame(IntPtr L)
    {
        try
        {
            LuaFunction func = ToLua.ToLuaFunction(L, 1);
            Coroutine coroutine = mb.StartCoroutine(CoWaitForEndOfFrame(func));
            ToLua.PushSealed<Coroutine>(L, coroutine);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2286638
    private static IEnumerator CoWaitForEndOfFrame(LuaFunction func)
    {
        yield return new WaitForEndOfFrame();
        func.BeginPCall();
        func.PCall();
        func.EndPCall();
    }

    // RVA: 0x2285EC8
    private static int Yield(IntPtr L)
    {
        try
        {
            object o = ToLua.ToVarObject(L, 1);
            LuaFunction func = ToLua.ToLuaFunction(L, 2);
            Coroutine coroutine = mb.StartCoroutine(CoYield(o, func));
            ToLua.PushSealed<Coroutine>(L, coroutine);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x22866D4
    private static IEnumerator CoYield(object o, LuaFunction func)
    {
        if (o is IEnumerator)
        {
            yield return mb.StartCoroutine((IEnumerator)o);
        }
        else
        {
            yield return o;
        }
        func.BeginPCall();
        func.PCall();
        func.EndPCall();
    }

    // RVA: 0x228607C
    private static int StopCoroutine(IntPtr L)
    {
        try
        {
            Type type = typeof(Coroutine);
            object obj = ToLua.CheckObject(L, 1, type);
            if (obj == null || obj.GetType() == typeof(Coroutine))
            {
                mb.StopCoroutine((Coroutine)obj);
                return 0;
            }
            throw new InvalidCastException();
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2286250
    private static int WrapLuaCoroutine(IntPtr L)
    {
        LuaFunction func = ToLua.ToLuaFunction(L, 1);
        IEnumerator iter = CoWrap(func);
        ToLua.Push(L, iter);
        return 1;
    }

    // RVA: 0x228677C
    private static IEnumerator CoWrap(LuaFunction func)
    {
        if (func != null && func.GetReference() >= 1)
        {
            while (func.Invoke<bool>())
            {
                yield return null;
            }
        }
    }

    // RVA: 0x2286818
    static LuaCoroutine()
    {
        mb = null;
        strCo = "\r\n        local _WaitForSeconds, _WaitForFixedUpdate, _WaitForEndOfFrame, _Yield, _StopCoroutine = WaitForSeconds, WaitForFixedUpdate, WaitForEndOfFrame, Yield, StopCoroutine        \r\n        local error = error\r\n        local debug = debug\r\n        local coroutine = coroutine\r\n        local comap = {}\r\n        setmetatable(comap, {__mode = \'k\'})\r\n\r\n        function _resume(co)\r\n            if comap[co] then\r\n                comap[co] = nil\r\n                local flag, msg = coroutine.resume(co)\r\n                    \r\n                if not flag then\r\n                    msg = debug.traceback(co, msg)\r\n                    error(msg)\r\n                end\r\n            end        \r\n        end\r\n\r\n        function WaitForSeconds(t)\r\n            local co = coroutine.running()\r\n            local resume = function()                    \r\n                _resume(co)                     \r\n            end\r\n            \r\n            comap[co] = _WaitForSeconds(t, resume)\r\n            return coroutine.yield()\r\n        end\r\n\r\n        function WaitForFixedUpdate()\r\n            local co = coroutine.running()\r\n            local resume = function()          \r\n                _resume(co)     \r\n            end\r\n        \r\n            comap[co] = _WaitForFixedUpdate(resume)\r\n            return coroutine.yield()\r\n        end\r\n\r\n        function WaitForEndOfFrame()\r\n            local co = coroutine.running()\r\n            local resume = function()        \r\n                _resume(co)     \r\n            end\r\n        \r\n            comap[co] = _WaitForEndOfFrame(resume)\r\n            return coroutine.yield()\r\n        end\r\n\r\n        function Yield(o)\r\n            local co = coroutine.running()\r\n            local resume = function()        \r\n                _resume(co)     \r\n            end\r\n        \r\n            comap[co] = _Yield(o, resume)\r\n            return coroutine.yield()\r\n        end\r\n\r\n        function StartCoroutine(func)\r\n            local co = coroutine.create(func)                       \r\n            local flag, msg = coroutine.resume(co)\r\n\r\n            if not flag then\r\n                msg = debug.traceback(co, msg)\r\n                error(msg)\r\n            end\r\n\r\n            return co\r\n        end\r\n\r\n        function StopCoroutine(co)\r\n            local _co = comap[co]\r\n\r\n            if _co == nil then\r\n                return\r\n            end\r\n\r\n            comap[co] = nil\r\n            _StopCoroutine(_co)\r\n        end\r\n        ";
    }
}
