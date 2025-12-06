using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Utils.Serialization.Json
{
    internal sealed partial class NavJsonValueParser
    {
        private Dictionary<string, object> ParseObject(int depth)
        {
            EnsureDepth(depth);
            var table = new Dictionary<string, object>(StringComparer.Ordinal);
            reader.Read(); // {

            while (true)
            {
                var token = NextToken();
                if (token == Token.CurlyClose) break;
                if (token == Token.Comma) continue;
                var name = ParseString();
                if (NextToken() != Token.Colon) return null;
                reader.Read(); // :
                table[name] = ParseValue(depth + 1);
            }

            return table;
        }

        private List<object> ParseArray(int depth)
        {
            EnsureDepth(depth);
            var list = new List<object>();
            reader.Read(); // [
            while (true)
            {
                var token = NextToken();
                if (token == Token.SquaredClose) break;
                if (token == Token.Comma) continue;
                list.Add(ParseByToken(token, depth + 1));
            }

            return list;
        }

        private string ParseString()
        {
            var sb = new StringBuilder();
            reader.Read(); // "
            while (reader.Peek() != -1)
            {
                var c = NextChar();
                if (c == '"') break;
                if (c == '\\')
                {
                    c = NextChar();
                    sb.Append(c switch
                    {
                        '"' or '\\' or '/' => c,
                        'b' => '\b',
                        'f' => '\f',
                        'n' => '\n',
                        'r' => '\r',
                        't' => '\t',
                        'u' => (char)Convert.ToInt32(new string(new[] { NextChar(), NextChar(), NextChar(), NextChar() }), 16),
                        _ => c
                    });
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        private object ParseNumber()
        {
            var word = NextWord();
            if (word.IndexOf('.') >= 0 && double.TryParse(word, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
            {
                return d;
            }

            if (long.TryParse(word, NumberStyles.Any, CultureInfo.InvariantCulture, out var l))
            {
                return l;
            }

            return 0;
        }
    }
}
