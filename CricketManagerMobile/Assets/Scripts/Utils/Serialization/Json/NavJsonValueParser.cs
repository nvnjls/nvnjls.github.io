using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Utils.Serialization.Json
{
    /// <summary>
    /// Lightweight JSON value parser producing plain object graphs.
    /// </summary>
    internal sealed partial class NavJsonValueParser : IDisposable
    {
        private const string WordBreak = "{}[],:\"";
        private const int MaxDepth = 256;
        private readonly StringReader reader;

        public NavJsonValueParser(string json)
        {
            reader = new StringReader(json);
        }

        public void Dispose() => reader.Dispose();

        public object ParseValue(int depth = 0)
        {
            EnsureDepth(depth);
            return ParseByToken(NextToken(), depth);
        }

        private object ParseByToken(Token token, int depth)
        {
            return token switch
            {
                Token.String => ParseString(),
                Token.Number => ParseNumber(),
                Token.True => true,
                Token.False => false,
                Token.Null => null,
                Token.CurlyOpen => ParseObject(depth + 1),
                Token.SquaredOpen => ParseArray(depth + 1),
                _ => null
            };
        }
    }
}
