// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1D73D98
using System;
using LuaInterface;
using UnityEngine;

public class SpriteFeverControllerWrap
{
    // RVA: 0x1D736EC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SpriteFeverController), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("SetFever", SetFever);
        L.RegFunction("PlayFeverEffect", PlayFeverEffect);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("effectBeginL", get_effectBeginL, set_effectBeginL);
        L.RegVar("effectEndL", get_effectEndL, set_effectEndL);
        L.RegVar("effectTrailL", get_effectTrailL, set_effectTrailL);
        L.RegVar("effectBeginR", get_effectBeginR, set_effectBeginR);
        L.RegVar("effectEndR", get_effectEndR, set_effectEndR);
        L.RegVar("effectTrailR", get_effectTrailR, set_effectTrailR);
        L.RegVar("effectFullL", get_effectFullL, set_effectFullL);
        L.RegVar("effectFullR", get_effectFullR, set_effectFullR);
        L.RegVar("feverMaterialL", get_feverMaterialL, set_feverMaterialL);
        L.RegVar("feverMaterialR", get_feverMaterialR, set_feverMaterialR);
        L.RegVar("hitCenter", get_hitCenter, set_hitCenter);
        L.RegVar("hitCenterFever", get_hitCenterFever, set_hitCenterFever);
        L.EndClass();
    }

    // RVA: 0x1D70620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFever(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SpriteFeverController obj = (SpriteFeverController)ToLua.CheckObject<SpriteFeverController>(L, 1);
            obj.SetFever((float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D707E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayFeverEffect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SpriteFeverController obj = (SpriteFeverController)ToLua.CheckObject<SpriteFeverController>(L, 1);
            obj.PlayFeverEffect(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D709A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D70BEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectBeginL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SpriteFeverController)o).effectBeginL);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectBeginL on a nil value"); }
    }

    // RVA: 0x1D70D8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectEndL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SpriteFeverController)o).effectEndL);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectEndL on a nil value"); }
    }

    // RVA: 0x1D70F2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectTrailL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SpriteFeverController)o).effectTrailL);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectTrailL on a nil value"); }
    }

    // RVA: 0x1D710CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectBeginR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SpriteFeverController)o).effectBeginR);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectBeginR on a nil value"); }
    }

    // RVA: 0x1D7126C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectEndR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SpriteFeverController)o).effectEndR);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectEndR on a nil value"); }
    }

    // RVA: 0x1D7140C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectTrailR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SpriteFeverController)o).effectTrailR);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectTrailR on a nil value"); }
    }

    // RVA: 0x1D715AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectFullL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SpriteFeverController)o).effectFullL);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectFullL on a nil value"); }
    }

    // RVA: 0x1D7174C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectFullR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SpriteFeverController)o).effectFullR);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectFullR on a nil value"); }
    }

    // RVA: 0x1D718EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_feverMaterialL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SpriteFeverController)o).feverMaterialL);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index feverMaterialL on a nil value"); }
    }

    // RVA: 0x1D71A94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_feverMaterialR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SpriteFeverController)o).feverMaterialR);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index feverMaterialR on a nil value"); }
    }

    // RVA: 0x1D71C3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hitCenter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SpriteFeverController)o).hitCenter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hitCenter on a nil value"); }
    }

    // RVA: 0x1D71DE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hitCenterFever(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SpriteFeverController)o).hitCenterFever);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hitCenterFever on a nil value"); }
    }

    // RVA: 0x1D71F8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectBeginL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).effectBeginL = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectBeginL on a nil value"); }
    }

    // RVA: 0x1D72174
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectEndL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).effectEndL = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectEndL on a nil value"); }
    }

    // RVA: 0x1D7235C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectTrailL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).effectTrailL = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectTrailL on a nil value"); }
    }

    // RVA: 0x1D72544
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectBeginR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).effectBeginR = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectBeginR on a nil value"); }
    }

    // RVA: 0x1D7272C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectEndR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).effectEndR = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectEndR on a nil value"); }
    }

    // RVA: 0x1D72914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectTrailR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).effectTrailR = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectTrailR on a nil value"); }
    }

    // RVA: 0x1D72AFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectFullL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).effectFullL = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectFullL on a nil value"); }
    }

    // RVA: 0x1D72CE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectFullR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).effectFullR = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectFullR on a nil value"); }
    }

    // RVA: 0x1D72ECC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_feverMaterialL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).feverMaterialL = (SpriteRenderer)ToLua.CheckObject(L, 2, typeof(SpriteRenderer));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index feverMaterialL on a nil value"); }
    }

    // RVA: 0x1D730D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_feverMaterialR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).feverMaterialR = (SpriteRenderer)ToLua.CheckObject(L, 2, typeof(SpriteRenderer));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index feverMaterialR on a nil value"); }
    }

    // RVA: 0x1D732DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hitCenter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).hitCenter = (SpriteRenderer)ToLua.CheckObject(L, 2, typeof(SpriteRenderer));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hitCenter on a nil value"); }
    }

    // RVA: 0x1D734E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hitCenterFever(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpriteFeverController)o).hitCenterFever = (SpriteRenderer)ToLua.CheckObject(L, 2, typeof(SpriteRenderer));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hitCenterFever on a nil value"); }
    }
}
