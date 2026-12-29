// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16DD464
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;

public class UnityEngine_SpriteWrap
{
    // RVA: 0x16DCD58
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Sprite), typeof(UnityEngine.Object), null);
        L.RegFunction("GetPhysicsShapeCount", GetPhysicsShapeCount);
        L.RegFunction("GetPhysicsShapePointCount", GetPhysicsShapePointCount);
        L.RegFunction("GetPhysicsShape", GetPhysicsShape);
        L.RegFunction("OverridePhysicsShape", OverridePhysicsShape);
        L.RegFunction("OverrideGeometry", OverrideGeometry);
        L.RegFunction("Create", Create);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("bounds", get_bounds, null);
        L.RegVar("rect", get_rect, null);
        L.RegVar("border", get_border, null);
        L.RegVar("texture", get_texture, null);
        L.RegVar("pixelsPerUnit", get_pixelsPerUnit, null);
        L.RegVar("spriteAtlasTextureScale", get_spriteAtlasTextureScale, null);
        L.RegVar("associatedAlphaSplitTexture", get_associatedAlphaSplitTexture, null);
        L.RegVar("pivot", get_pivot, null);
        L.RegVar("packed", get_packed, null);
        L.RegVar("packingMode", get_packingMode, null);
        L.RegVar("packingRotation", get_packingRotation, null);
        L.RegVar("textureRect", get_textureRect, null);
        L.RegVar("textureRectOffset", get_textureRectOffset, null);
        L.RegVar("vertices", get_vertices, null);
        L.RegVar("triangles", get_triangles, null);
        L.RegVar("uv", get_uv, null);
        L.EndClass();
    }

    // RVA: 0x16D98D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPhysicsShapeCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Sprite obj = (Sprite)ToLua.CheckObject(L, 1, typeof(Sprite));
            int ret = obj.GetPhysicsShapeCount();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16D9AB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPhysicsShapePointCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Sprite obj = (Sprite)ToLua.CheckObject(L, 1, typeof(Sprite));
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            int ret = obj.GetPhysicsShapePointCount(arg0);
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16D9CC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPhysicsShape(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Sprite obj = (Sprite)ToLua.CheckObject(L, 1, typeof(Sprite));
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            List<Vector2> arg1 = (List<Vector2>)ToLua.CheckObject(L, 3, typeof(List<Vector2>));
            int ret = obj.GetPhysicsShape(arg0, arg1);
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16D9F54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OverridePhysicsShape(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Sprite obj = (Sprite)ToLua.CheckObject(L, 1, typeof(Sprite));
            IList<Vector2[]> arg0 = (IList<Vector2[]>)ToLua.CheckObject<IList<Vector2[]>>(L, 2);
            obj.OverridePhysicsShape(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16DA168
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OverrideGeometry(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Sprite obj = (Sprite)ToLua.CheckObject(L, 1, typeof(Sprite));
            Vector2[] arg0 = ToLua.CheckStructArray<Vector2>(L, 2);
            ushort[] arg1 = ToLua.CheckNumberArray<ushort>(L, 3);
            obj.OverrideGeometry(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16DA364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 3:
                {
                    Texture2D arg0 = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                    Rect arg1 = StackTraits<Rect>.Check(L, 2);
                    Vector2 arg2 = ToLua.ToVector2(L, 3);
                    Sprite ret = Sprite.Create(arg0, arg1, arg2);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
                case 4:
                {
                    Texture2D arg0 = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                    Rect arg1 = StackTraits<Rect>.Check(L, 2);
                    Vector2 arg2 = ToLua.ToVector2(L, 3);
                    float arg3 = (float)LuaDLL.luaL_checknumber(L, 4);
                    Sprite ret = Sprite.Create(arg0, arg1, arg2, arg3);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
                case 5:
                {
                    Texture2D arg0 = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                    Rect arg1 = StackTraits<Rect>.Check(L, 2);
                    Vector2 arg2 = ToLua.ToVector2(L, 3);
                    float arg3 = (float)LuaDLL.luaL_checknumber(L, 4);
                    uint arg4 = (uint)LuaDLL.luaL_checknumber(L, 5);
                    Sprite ret = Sprite.Create(arg0, arg1, arg2, arg3, arg4);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
                case 6:
                {
                    Texture2D arg0 = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                    Rect arg1 = StackTraits<Rect>.Check(L, 2);
                    Vector2 arg2 = ToLua.ToVector2(L, 3);
                    float arg3 = (float)LuaDLL.luaL_checknumber(L, 4);
                    uint arg4 = (uint)LuaDLL.luaL_checknumber(L, 5);
                    SpriteMeshType arg5 = (SpriteMeshType)ToLua.CheckObject(L, 6, typeof(SpriteMeshType));
                    Sprite ret = Sprite.Create(arg0, arg1, arg2, arg3, arg4, arg5);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
                case 7:
                {
                    Texture2D arg0 = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                    Rect arg1 = StackTraits<Rect>.Check(L, 2);
                    Vector2 arg2 = ToLua.ToVector2(L, 3);
                    float arg3 = (float)LuaDLL.luaL_checknumber(L, 4);
                    uint arg4 = (uint)LuaDLL.luaL_checknumber(L, 5);
                    SpriteMeshType arg5 = (SpriteMeshType)ToLua.CheckObject(L, 6, typeof(SpriteMeshType));
                    Vector4 arg6 = ToLua.ToVector4(L, 7);
                    Sprite ret = Sprite.Create(arg0, arg1, arg2, arg3, arg4, arg5, arg6);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
                case 8:
                {
                    Texture2D arg0 = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                    Rect arg1 = StackTraits<Rect>.Check(L, 2);
                    Vector2 arg2 = ToLua.ToVector2(L, 3);
                    float arg3 = (float)LuaDLL.luaL_checknumber(L, 4);
                    uint arg4 = (uint)LuaDLL.luaL_checknumber(L, 5);
                    SpriteMeshType arg5 = (SpriteMeshType)ToLua.CheckObject(L, 6, typeof(SpriteMeshType));
                    Vector4 arg6 = ToLua.ToVector4(L, 7);
                    bool arg7 = LuaDLL.luaL_checkboolean(L, 8);
                    Sprite ret = Sprite.Create(arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
                default:
                    return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Sprite.Create");
            }
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16DB0F8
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

    // RVA: 0x16DB33C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bounds(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Bounds ret = ((Sprite)o).bounds;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index bounds on a nil value"); }
    }

    // RVA: 0x16DB4E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect ret = ((Sprite)o).rect;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rect on a nil value"); }
    }

    // RVA: 0x16DB67C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_border(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector4 ret = ((Sprite)o).border;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index border on a nil value"); }
    }

    // RVA: 0x16DB80C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_texture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Texture2D ret = ((Sprite)o).texture;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index texture on a nil value"); }
    }

    // RVA: 0x16DB9A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelsPerUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Sprite)o).pixelsPerUnit;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelsPerUnit on a nil value"); }
    }

    // RVA: 0x16DBB6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spriteAtlasTextureScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Sprite)o).spriteAtlasTextureScale;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index spriteAtlasTextureScale on a nil value"); }
    }

    // RVA: 0x16DBD30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_associatedAlphaSplitTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Texture2D ret = ((Sprite)o).associatedAlphaSplitTexture;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index associatedAlphaSplitTexture on a nil value"); }
    }

    // RVA: 0x16DBECC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pivot(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Sprite)o).pivot;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pivot on a nil value"); }
    }

    // RVA: 0x16DC05C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_packed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Sprite)o).packed;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index packed on a nil value"); }
    }

    // RVA: 0x16DC214
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_packingMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            SpritePackingMode ret = ((Sprite)o).packingMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index packingMode on a nil value"); }
    }

    // RVA: 0x16DC3C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_packingRotation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            SpritePackingRotation ret = ((Sprite)o).packingRotation;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index packingRotation on a nil value"); }
    }

    // RVA: 0x16DC574
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_textureRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect ret = ((Sprite)o).textureRect;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index textureRect on a nil value"); }
    }

    // RVA: 0x16DC70C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_textureRectOffset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Sprite)o).textureRectOffset;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index textureRectOffset on a nil value"); }
    }

    // RVA: 0x16DC89C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_vertices(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2[] ret = ((Sprite)o).vertices;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index vertices on a nil value"); }
    }

    // RVA: 0x16DCA30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_triangles(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ushort[] ret = ((Sprite)o).triangles;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index triangles on a nil value"); }
    }

    // RVA: 0x16DCBC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_uv(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2[] ret = ((Sprite)o).uv;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index uv on a nil value"); }
    }

}
