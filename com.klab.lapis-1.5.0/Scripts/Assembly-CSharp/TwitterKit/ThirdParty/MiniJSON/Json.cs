// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterKit.ThirdParty.MiniJSON.Json
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace TwitterKit.ThirdParty.MiniJSON
{
    public static class Json
    {
        // RVA: 0x19C5654
        public static object Deserialize(string json)
        {
            if (json == null) return null;
            return Parser.Parse(json);
        }

        // RVA: 0x19C578C
        public static string Serialize(object obj)
        {
            return Serializer.Serialize(obj);
        }

        private sealed class Parser : IDisposable
        {
            private const string WordBreak = "{}[],:\"";

            private StringReader json;

            private Parser(string jsonString)
            {
                json = new StringReader(jsonString);
            }

            public static bool IsWordBreak(char c)
                => char.IsWhiteSpace(c) || WordBreak.IndexOf(c) != -1;

            public static object Parse(string jsonString)
            {
                using (Parser instance = new Parser(jsonString))
                {
                    return instance.ParseValue();
                }
            }

            public void Dispose()
            {
                json.Dispose();
                json = null;
            }

            // RVA: 0x19C5984
            private Dictionary<string, object> ParseObject()
            {
                Dictionary<string, object> table = new Dictionary<string, object>();
                json.Read();

                while (true)
                {
                    switch (NextToken)
                    {
                        case TOKEN.NONE:
                            return null;
                        case TOKEN.COMMA:
                            continue;
                        case TOKEN.CURLY_CLOSE:
                            return table;
                        default:
                            string name = ParseString();
                            if (name == null) return null;
                            if (NextToken != TOKEN.COLON) return null;
                            // ParseObject 自行读取键值分隔符；NextToken 不消费 ':'。
                            json.Read();
                            table[name] = ParseValue();
                            break;
                    }
                }
            }

            private List<object> ParseArray()
            {
                List<object> array = new List<object>();
                json.Read();

                bool parsing = true;
                while (parsing)
                {
                    TOKEN nextToken = NextToken;
                    switch (nextToken)
                    {
                        case TOKEN.NONE:
                            return null;
                        case TOKEN.COMMA:
                            continue;
                        case TOKEN.SQUARED_CLOSE:
                            return array;
                        default:
                            LookAhead = nextToken;
                            array.Add(ParseValue());
                            break;
                    }
                }
                return array;
            }

            private object ParseValue()
            {
                switch (NextToken)
                {
                    case TOKEN.STRING: return ParseString();
                    case TOKEN.NUMBER: return ParseNumber();
                    case TOKEN.CURLY_OPEN: return ParseObject();
                    case TOKEN.SQUARED_OPEN: return ParseArray();
                    case TOKEN.TRUE: return true;
                    case TOKEN.FALSE: return false;
                    case TOKEN.NULL: return null;
                    default: return null;
                }
            }

            private string ParseString()
            {
                StringBuilder s = new StringBuilder();
                json.Read();

                bool parsing = true;
                while (parsing)
                {
                    if (json.Peek() == -1) break;

                    char c = NextChar;
                    switch (c)
                    {
                        case (char)34:
                            parsing = false;
                            break;
                        case '\\':
                            if (json.Peek() == -1)
                            {
                                parsing = false;
                                break;
                            }
                            switch (NextChar)
                            {
                                case (char)34: s.Append((char)34); break;
                                case '\\': s.Append('\\'); break;
                                case '/': s.Append('/'); break;
                                case 'b': s.Append('\b'); break;
                                case 'f': s.Append('\f'); break;
                                case 'n': s.Append('\n'); break;
                                case 'r': s.Append('\r'); break;
                                case 't': s.Append('\t'); break;
                                case 'u':
                                    char[] hex = new char[4];
                                    for (int i = 0; i < 4; i++) hex[i] = NextChar;
                                    s.Append((char)Convert.ToInt32(new string(hex), 16));
                                    break;
                            }
                            break;
                        default:
                            s.Append(c);
                            break;
                    }
                }
                return s.ToString();
            }

            private object ParseNumber()
            {
                string number = NextWord;
                if (number.IndexOf('.') == -1 && number.IndexOf('e') == -1
                    && number.IndexOf('E') == -1)
                {
                    long parsedInt;
                    if (long.TryParse(number, NumberStyles.Any, CultureInfo.InvariantCulture,
                            out parsedInt))
                        return parsedInt;
                }

                double parsedDouble;
                double.TryParse(number, NumberStyles.Any, CultureInfo.InvariantCulture,
                    out parsedDouble);
                return parsedDouble;
            }

            private void EatWhitespace()
            {
                while (json.Peek() == ' ' || json.Peek() == '\t'
                       || json.Peek() == '\n' || json.Peek() == '\r')
                {
                    json.Read();
                }
            }

            private char PeekChar => Convert.ToChar(json.Peek());

            private char NextChar => Convert.ToChar(json.Read());

            private string NextWord
            {
                get
                {
                    StringBuilder word = new StringBuilder();
                    while (!IsWordBreak(PeekChar))
                    {
                        word.Append(NextChar);
                        if (json.Peek() == -1) break;
                    }
                    return word.ToString();
                }
            }

            private TOKEN NextToken
            {
                get
                {
                    if (LookAhead != TOKEN.NONE)
                    {
                        TOKEN lookAhead = LookAhead;
                        LookAhead = TOKEN.NONE;
                        return lookAhead;
                    }

                    EatWhitespace();
                    if (json.Peek() == -1) return TOKEN.NONE;

                    switch (PeekChar)
                    {
                        case '{': return TOKEN.CURLY_OPEN;
                        case '}': json.Read(); return TOKEN.CURLY_CLOSE;
                        case '[': return TOKEN.SQUARED_OPEN;
                        case ']': json.Read(); return TOKEN.SQUARED_CLOSE;
                        case ',': json.Read(); return TOKEN.COMMA;
                        case (char)34: return TOKEN.STRING;
                        case ':': return TOKEN.COLON;
                        case '0':
                        case '1':
                        case '2':
                        case '3':
                        case '4':
                        case '5':
                        case '6':
                        case '7':
                        case '8':
                        case '9':
                        case '-':
                            return TOKEN.NUMBER;
                    }

                    switch (NextWord)
                    {
                        case "false": return TOKEN.FALSE;
                        case "true": return TOKEN.TRUE;
                        case "null": return TOKEN.NULL;
                    }
                    return TOKEN.NONE;
                }
            }

            private TOKEN LookAhead { get; set; }

            private enum TOKEN
            {
                NONE,
                CURLY_OPEN,
                CURLY_CLOSE,
                SQUARED_OPEN,
                SQUARED_CLOSE,
                COLON,
                COMMA,
                STRING,
                NUMBER,
                TRUE,
                FALSE,
                NULL,
            }
        }

        private sealed class Serializer
        {
            private readonly StringBuilder builder = new StringBuilder();

            private Serializer() { }

            public static string Serialize(object obj)
            {
                Serializer serializer = new Serializer();
                serializer.SerializeValue(obj);
                return serializer.builder.ToString();
            }

            private void SerializeValue(object value)
            {
                if (value == null) { builder.Append("null"); return; }
                if (value is string str) { SerializeString(str); return; }
                if (value is bool b) { builder.Append(b ? "true" : "false"); return; }
                if (value is IDictionary dictionary) { SerializeDictionary(dictionary); return; }
                if (value is IList list) { SerializeArray(list); return; }
                if (value is char c) { SerializeString(c.ToString()); return; }

                SerializeOther(value);
            }

            private void SerializeObject(IDictionary obj)
            {
                bool first = true;
                builder.Append('{');
                foreach (object e in obj.Keys)
                {
                    if (!first) builder.Append(',');
                    SerializeString(e.ToString());
                    builder.Append(':');
                    SerializeValue(obj[e]);
                    first = false;
                }
                builder.Append('}');
            }

            private void SerializeArray(IList anArray)
            {
                builder.Append('[');
                for (int i = 0; i < anArray.Count; i++)
                {
                    if (i > 0) builder.Append(',');
                    SerializeValue(anArray[i]);
                }
                builder.Append(']');
            }

            private void SerializeDictionary(IDictionary dictionary)
            {
                SerializeObject(dictionary);
            }

            private void SerializeString(string str)
            {
                builder.Append('"');
                foreach (char c in str)
                {
                    switch (c)
                    {
                        case (char)34: builder.Append("\\\""); break;
                        case '\\': builder.Append("\\\\"); break;
                        case '\b': builder.Append("\\b"); break;
                        case '\f': builder.Append("\\f"); break;
                        case '\n': builder.Append("\\n"); break;
                        case '\r': builder.Append("\\r"); break;
                        case '\t': builder.Append("\\t"); break;
                        default:
                            int codepoint = c;
                            if (codepoint >= 32 && codepoint <= 126) builder.Append(c);
                            else builder.Append("\\u").Append(codepoint.ToString("x4"));
                            break;
                    }
                }
                builder.Append('"');
            }

            private void SerializeOther(object value)
            {
                if (value is float f)
                    builder.Append(f.ToString(CultureInfo.InvariantCulture));
                else if (value is double d)
                    builder.Append(d.ToString(CultureInfo.InvariantCulture));
                else if (value is int || value is uint || value is long || value is sbyte
                         || value is byte || value is short || value is ushort
                         || value is ulong || value is decimal)
                    builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
                else
                    SerializeString(value.ToString());
            }
        }
    }
}
