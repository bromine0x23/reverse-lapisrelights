using System;
using LuaInterface;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Text;

public class TMPro_TextMeshProUGUIWrap
{
    // RVA: 0x1443F04
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TextMeshProUGUI), typeof(TMP_Text), null);
        L.RegFunction("ComputeMarginSize", ComputeMarginSize);
        L.RegFunction("CalculateLayoutInputHorizontal", CalculateLayoutInputHorizontal);
        L.RegFunction("CalculateLayoutInputVertical", CalculateLayoutInputVertical);
        L.RegFunction("SetVerticesDirty", SetVerticesDirty);
        L.RegFunction("SetLayoutDirty", SetLayoutDirty);
        L.RegFunction("SetMaterialDirty", SetMaterialDirty);
        L.RegFunction("SetAllDirty", SetAllDirty);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("GetModifiedMaterial", GetModifiedMaterial);
        L.RegFunction("RecalculateClipping", RecalculateClipping);
        L.RegFunction("Cull", Cull);
        L.RegFunction("UpdateMeshPadding", UpdateMeshPadding);
        L.RegFunction("ForceMeshUpdate", ForceMeshUpdate);
        L.RegFunction("GetTextInfo", GetTextInfo);
        L.RegFunction("ClearMesh", ClearMesh);
        L.RegFunction("UpdateGeometry", UpdateGeometry);
        L.RegFunction("UpdateVertexData", UpdateVertexData);
        L.RegFunction("UpdateFontAsset", UpdateFontAsset);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("materialForRendering", get_materialForRendering, null);
        L.RegVar("autoSizeTextContainer", get_autoSizeTextContainer, set_autoSizeTextContainer);
        L.RegVar("mesh", get_mesh, null);
        L.RegVar("canvasRenderer", get_canvasRenderer, null);
        L.RegVar("maskOffset", get_maskOffset, set_maskOffset);
        L.RegVar("OnPreRenderText", get_OnPreRenderText, set_OnPreRenderText);
        L.EndClass();
    }

    // RVA: 0x1440438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ComputeMarginSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.ComputeMarginSize();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14405F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.CalculateLayoutInputHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1440778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.CalculateLayoutInputVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1440900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVerticesDirty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.SetVerticesDirty();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1440AB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutDirty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.SetLayoutDirty();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1440C70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaterialDirty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.SetMaterialDirty();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1440E28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllDirty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.SetAllDirty();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1440FE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.Rebuild((CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1441238
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetModifiedMaterial(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            ToLua.Push(L, target.GetModifiedMaterial((Material)ToLua.CheckObject<Material>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1441480
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RecalculateClipping(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.RecalculateClipping();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1441638
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Cull(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.Cull(StackTraits<Rect>.Check(L, 2), LuaDLL.luaL_checkboolean(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14418CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateMeshPadding(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.UpdateMeshPadding();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1441A84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForceMeshUpdate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
                target.ForceMeshUpdate(LuaDLL.luaL_checkboolean(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
                target.ForceMeshUpdate(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
                target.ForceMeshUpdate();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TextMeshProUGUI.ForceMeshUpdate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1441EE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTextInfo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            ToLua.PushObject(L, target.GetTextInfo(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14420E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearMesh(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
                target.ClearMesh(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
                target.ClearMesh();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TextMeshProUGUI.ClearMesh");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1442410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateGeometry(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.UpdateGeometry((Mesh)ToLua.CheckObject(L, 2, typeof(Mesh)), (int)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x144269C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateVertexData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
                target.UpdateVertexData((TMP_VertexDataUpdateFlags)ToLua.CheckObject(L, 2, typeof(TMP_VertexDataUpdateFlags)));
                return 0;
            }
            if (count == 1)
            {
                TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
                target.UpdateVertexData();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: TMPro.TextMeshProUGUI.UpdateVertexData");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1442A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateFontAsset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject<TextMeshProUGUI>(L, 1);
            target.UpdateFontAsset();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1442BA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1442DE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_materialForRendering(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextMeshProUGUI)obj).materialForRendering);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index materialForRendering on a nil value"); }
    }

    // RVA: 0x1442FC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autoSizeTextContainer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((TextMeshProUGUI)obj).autoSizeTextContainer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index autoSizeTextContainer on a nil value"); }
    }

    // RVA: 0x14431D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mesh(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((TextMeshProUGUI)obj).mesh);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mesh on a nil value"); }
    }

    // RVA: 0x14433BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canvasRenderer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((TextMeshProUGUI)obj).canvasRenderer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index canvasRenderer on a nil value"); }
    }

    // RVA: 0x1443574
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maskOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TextMeshProUGUI)obj).maskOffset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maskOffset on a nil value"); }
    }

    // RVA: 0x1443720
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnPreRenderText(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(Action<TMP_TextInfo>)));
        return 1;
    }

    // RVA: 0x14437FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autoSizeTextContainer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TextMeshProUGUI)obj).autoSizeTextContainer = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index autoSizeTextContainer on a nil value"); }
    }

    // RVA: 0x1443A04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maskOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((TextMeshProUGUI)obj).maskOffset = ToLua.ToVector4(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maskOffset on a nil value"); }
    }

    // RVA: 0x1443BB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnPreRenderText(IntPtr L)
    {
        try
        {
            TextMeshProUGUI target = (TextMeshProUGUI)ToLua.CheckObject(L, 1, typeof(TextMeshProUGUI));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'TMPro.TextMeshProUGUI.OnPreRenderText' can only appear on the left hand side of += or -= when used outside of the type 'TMPro.TextMeshProUGUI'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnPreRenderText += (Action<TMP_TextInfo>)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnPreRenderText -= (Action<TMP_TextInfo>)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14446D4
    public TMPro_TextMeshProUGUIWrap() { }
}
