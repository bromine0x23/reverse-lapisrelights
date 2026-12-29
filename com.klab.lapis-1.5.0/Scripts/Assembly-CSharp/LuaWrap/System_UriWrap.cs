using System;
using LuaInterface;

public class System_UriWrap
{
    // RVA: 0x1EAF004
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Uri), typeof(object), null);
        L.RegFunction("CheckHostName", CheckHostName);
        L.RegFunction("GetLeftPart", GetLeftPart);
        L.RegFunction("HexEscape", HexEscape);
        L.RegFunction("HexUnescape", HexUnescape);
        L.RegFunction("IsHexEncoding", IsHexEncoding);
        L.RegFunction("CheckSchemeName", CheckSchemeName);
        L.RegFunction("IsHexDigit", IsHexDigit);
        L.RegFunction("FromHex", FromHex);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("ToString", ToString);
        L.RegFunction("Equals", Equals);
        L.RegFunction("MakeRelativeUri", MakeRelativeUri);
        L.RegFunction("TryCreate", TryCreate);
        L.RegFunction("GetComponents", GetComponents);
        L.RegFunction("Compare", Compare);
        L.RegFunction("IsWellFormedOriginalString", IsWellFormedOriginalString);
        L.RegFunction("IsWellFormedUriString", IsWellFormedUriString);
        L.RegFunction("UnescapeDataString", UnescapeDataString);
        L.RegFunction("EscapeUriString", EscapeUriString);
        L.RegFunction("EscapeDataString", EscapeDataString);
        L.RegFunction("IsBaseOf", IsBaseOf);
        L.RegFunction("New", _CreateSystem_Uri);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("UriSchemeFile", get_UriSchemeFile, null);
        L.RegVar("UriSchemeFtp", get_UriSchemeFtp, null);
        L.RegVar("UriSchemeGopher", get_UriSchemeGopher, null);
        L.RegVar("UriSchemeHttp", get_UriSchemeHttp, null);
        L.RegVar("UriSchemeHttps", get_UriSchemeHttps, null);
        L.RegVar("UriSchemeMailto", get_UriSchemeMailto, null);
        L.RegVar("UriSchemeNews", get_UriSchemeNews, null);
        L.RegVar("UriSchemeNntp", get_UriSchemeNntp, null);
        L.RegVar("UriSchemeNetTcp", get_UriSchemeNetTcp, null);
        L.RegVar("UriSchemeNetPipe", get_UriSchemeNetPipe, null);
        L.RegVar("SchemeDelimiter", get_SchemeDelimiter, null);
        L.RegVar("AbsolutePath", get_AbsolutePath, null);
        L.RegVar("AbsoluteUri", get_AbsoluteUri, null);
        L.RegVar("LocalPath", get_LocalPath, null);
        L.RegVar("Authority", get_Authority, null);
        L.RegVar("HostNameType", get_HostNameType, null);
        L.RegVar("IsDefaultPort", get_IsDefaultPort, null);
        L.RegVar("IsFile", get_IsFile, null);
        L.RegVar("IsLoopback", get_IsLoopback, null);
        L.RegVar("PathAndQuery", get_PathAndQuery, null);
        L.RegVar("Segments", get_Segments, null);
        L.RegVar("IsUnc", get_IsUnc, null);
        L.RegVar("Host", get_Host, null);
        L.RegVar("Port", get_Port, null);
        L.RegVar("Query", get_Query, null);
        L.RegVar("Fragment", get_Fragment, null);
        L.RegVar("Scheme", get_Scheme, null);
        L.RegVar("OriginalString", get_OriginalString, null);
        L.RegVar("DnsSafeHost", get_DnsSafeHost, null);
        L.RegVar("IdnHost", get_IdnHost, null);
        L.RegVar("IsAbsoluteUri", get_IsAbsoluteUri, null);
        L.RegVar("UserEscaped", get_UserEscaped, null);
        L.RegVar("UserInfo", get_UserInfo, null);
        L.EndClass();
    }

    // RVA: 0x1EA83E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Uri(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string, UriKind>(L, 1))
            {
                ToLua.PushObject(L, new Uri(ToLua.ToString(L, 1), (UriKind)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ToLua.PushObject(L, new Uri(ToLua.CheckString(L, 1)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Uri, string>(L, 1))
            {
                ToLua.PushObject(L, new Uri((Uri)ToLua.ToObject(L, 1), ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Uri, Uri>(L, 1))
            {
                ToLua.PushObject(L, new Uri((Uri)ToLua.ToObject(L, 1), (Uri)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: System.Uri.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA8928
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckHostName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.Push(L, Uri.CheckHostName(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA8ABC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLeftPart(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Uri value = (Uri)ToLua.CheckObject<Uri>(L, 1);
            LuaDLL.lua_pushstring(L, value.GetLeftPart((UriPartial)ToLua.CheckObject(L, 2, typeof(UriPartial))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA8D1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HexEscape(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushstring(L, Uri.HexEscape((char)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA8ED4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HexUnescape(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string text = ToLua.CheckString(L, 1);
            int index = (int)LuaDLL.luaL_checknumber(L, 2);
            char result = Uri.HexUnescape(text, ref index);
            LuaDLL.lua_pushnumber(L, result);
            LuaDLL.lua_pushinteger(L, index);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA90AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsHexEncoding(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, Uri.IsHexEncoding(ToLua.CheckString(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA927C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckSchemeName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, Uri.CheckSchemeName(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA9420
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsHexDigit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, Uri.IsHexDigit((char)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA95D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FromHex(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushinteger(L, Uri.FromHex((char)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA9790
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Uri value = (Uri)ToLua.CheckObject<Uri>(L, 1);
            LuaDLL.lua_pushinteger(L, value.GetHashCode());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA9980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Uri value = (Uri)ToLua.CheckObject<Uri>(L, 1);
            LuaDLL.lua_pushstring(L, value.ToString());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA9B70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (Uri)ToLua.ToObject(L, 1) == (Uri)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA9DB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Uri value = (Uri)ToLua.CheckObject<Uri>(L, 1);
            object other = ToLua.ToVarObject(L, 2);
            LuaDLL.lua_pushboolean(L, value != null ? value.Equals(other) : other == null);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EA9FEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MakeRelativeUri(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Uri value = (Uri)ToLua.CheckObject<Uri>(L, 1);
            ToLua.PushObject(L, value.MakeRelativeUri((Uri)ToLua.CheckObject<Uri>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAA1EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TryCreate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<string, UriKind, LuaOut<Uri>>(L, 1))
            {
                bool ok = Uri.TryCreate(ToLua.ToString(L, 1), (UriKind)ToLua.ToObject(L, 2), out Uri result);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.PushObject(L, result);
                return 2;
            }
            if (count == 3 && TypeChecker.CheckTypes<Uri, string, LuaOut<Uri>>(L, 1))
            {
                bool ok = Uri.TryCreate((Uri)ToLua.ToObject(L, 1), ToLua.ToString(L, 2), out Uri result);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.PushObject(L, result);
                return 2;
            }
            if (count == 3 && TypeChecker.CheckTypes<Uri, Uri, LuaOut<Uri>>(L, 1))
            {
                bool ok = Uri.TryCreate((Uri)ToLua.ToObject(L, 1), (Uri)ToLua.ToObject(L, 2), out Uri result);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.PushObject(L, result);
                return 2;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Uri.TryCreate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAA794
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetComponents(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Uri value = (Uri)ToLua.CheckObject<Uri>(L, 1);
            LuaDLL.lua_pushstring(L, value.GetComponents((UriComponents)ToLua.CheckObject(L, 2, typeof(UriComponents)), (UriFormat)ToLua.CheckObject(L, 3, typeof(UriFormat))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAAA5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Compare(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            LuaDLL.lua_pushinteger(L, Uri.Compare((Uri)ToLua.CheckObject<Uri>(L, 1), (Uri)ToLua.CheckObject<Uri>(L, 2), (UriComponents)ToLua.CheckObject(L, 3, typeof(UriComponents)), (UriFormat)ToLua.CheckObject(L, 4, typeof(UriFormat)), (StringComparison)ToLua.CheckObject(L, 5, typeof(StringComparison))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAAE20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsWellFormedOriginalString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Uri value = (Uri)ToLua.CheckObject<Uri>(L, 1);
            LuaDLL.lua_pushboolean(L, value.IsWellFormedOriginalString());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAAFE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsWellFormedUriString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, Uri.IsWellFormedUriString(ToLua.CheckString(L, 1), (UriKind)ToLua.CheckObject(L, 2, typeof(UriKind))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAB220
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnescapeDataString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushstring(L, Uri.UnescapeDataString(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAB3C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EscapeUriString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushstring(L, Uri.EscapeUriString(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAB568
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EscapeDataString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushstring(L, Uri.EscapeDataString(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAB70C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsBaseOf(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Uri value = (Uri)ToLua.CheckObject<Uri>(L, 1);
            LuaDLL.lua_pushboolean(L, value.IsBaseOf((Uri)ToLua.CheckObject<Uri>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAB930
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeFile(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeFile);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EABA88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeFtp(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeFtp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EABBE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeGopher(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeGopher);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EABD38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeHttp(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeHttp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EABE90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeHttps(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeHttps);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EABFE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeMailto(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeMailto);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAC140
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeNews(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeNews);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAC298
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeNntp(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeNntp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAC3F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeNetTcp(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeNetTcp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAC548
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UriSchemeNetPipe(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.UriSchemeNetPipe);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAC6A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SchemeDelimiter(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Uri.SchemeDelimiter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EAC7F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AbsolutePath(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).AbsolutePath);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index AbsolutePath on a nil value"); }
    }

    // RVA: 0x1EAC9CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AbsoluteUri(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).AbsoluteUri);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index AbsoluteUri on a nil value"); }
    }

    // RVA: 0x1EACBA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LocalPath(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).LocalPath);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index LocalPath on a nil value"); }
    }

    // RVA: 0x1EACD74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Authority(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).Authority);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Authority on a nil value"); }
    }

    // RVA: 0x1EACF48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_HostNameType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Uri)obj).HostNameType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index HostNameType on a nil value"); }
    }

    // RVA: 0x1EAD114
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsDefaultPort(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Uri)obj).IsDefaultPort);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsDefaultPort on a nil value"); }
    }

    // RVA: 0x1EAD2E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFile(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Uri)obj).IsFile);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsFile on a nil value"); }
    }

    // RVA: 0x1EAD4BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsLoopback(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Uri)obj).IsLoopback);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsLoopback on a nil value"); }
    }

    // RVA: 0x1EAD690
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PathAndQuery(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).PathAndQuery);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index PathAndQuery on a nil value"); }
    }

    // RVA: 0x1EAD864
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Segments(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Uri)obj).Segments);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Segments on a nil value"); }
    }

    // RVA: 0x1EADA14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsUnc(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Uri)obj).IsUnc);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsUnc on a nil value"); }
    }

    // RVA: 0x1EADBE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Host(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).Host);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Host on a nil value"); }
    }

    // RVA: 0x1EADDBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Port(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Uri)obj).Port);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Port on a nil value"); }
    }

    // RVA: 0x1EADF90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Query(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).Query);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Query on a nil value"); }
    }

    // RVA: 0x1EAE164
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Fragment(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).Fragment);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Fragment on a nil value"); }
    }

    // RVA: 0x1EAE338
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Scheme(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).Scheme);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Scheme on a nil value"); }
    }

    // RVA: 0x1EAE50C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OriginalString(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).OriginalString);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index OriginalString on a nil value"); }
    }

    // RVA: 0x1EAE6E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DnsSafeHost(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).DnsSafeHost);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index DnsSafeHost on a nil value"); }
    }

    // RVA: 0x1EAE8B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IdnHost(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).IdnHost);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IdnHost on a nil value"); }
    }

    // RVA: 0x1EAEA88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsAbsoluteUri(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Uri)obj).IsAbsoluteUri);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsAbsoluteUri on a nil value"); }
    }

    // RVA: 0x1EAEC5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UserEscaped(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Uri)obj).UserEscaped);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index UserEscaped on a nil value"); }
    }

    // RVA: 0x1EAEE30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UserInfo(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Uri)obj).UserInfo);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index UserInfo on a nil value"); }
    }

    // RVA: 0x1EAFF94
    public System_UriWrap() { }
}
