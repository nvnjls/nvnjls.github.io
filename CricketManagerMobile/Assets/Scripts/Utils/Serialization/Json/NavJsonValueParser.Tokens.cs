using System;
using System.IO;
using System.Text;

namespace Utils.Serialization.Json
{
    internal sealed partial class NavJsonValueParser
    {
        private void EatWhitespace()
        {
            while (reader.Peek() != -1 && char.IsWhiteSpace(PeekChar()))
            {
                reader.Read();
            }
        }

        private Token NextToken()
        {
            EatWhitespace();
            if (reader.Peek() == -1) return Token.None;
            var c = PeekChar();
            return c switch
            {
                '{' => Token.CurlyOpen,
                '}' => ReadAnd(Token.CurlyClose),
                '[' => Token.SquaredOpen,
                ']' => ReadAnd(Token.SquaredClose),
                ',' => ReadAnd(Token.Comma),
                '"' => Token.String,
                ':' => ReadAnd(Token.Colon),
                '-' or >= '0' and <= '9' => Token.Number,
                _ => WordToken()
            };
        }

        private Token WordToken()
        {
            var word = NextWord();
            return word switch
            {
                "true" => Token.True,
                "false" => Token.False,
                "null" => Token.Null,
                _ => Token.None
            };
        }

        private Token ReadAnd(Token token)
        {
            reader.Read();
            return token;
        }

        private string NextWord()
        {
            var sb = new StringBuilder();
            while (reader.Peek() != -1 && !IsWordBreak(PeekChar()))
            {
                sb.Append(NextChar());
            }

            return sb.ToString();
        }

        private char NextChar() => Convert.ToChar(reader.Read());
        private char PeekChar() => Convert.ToChar(reader.Peek());
        private static bool IsWordBreak(char c) => char.IsWhiteSpace(c) || WordBreak.IndexOf(c) != -1;
        private static void EnsureDepth(int depth)
        {
            if (depth > MaxDepth) throw new InvalidDataException($"JSON exceeds max depth {MaxDepth}.");
        }

        private enum Token { None, CurlyOpen, CurlyClose, SquaredOpen, SquaredClose, Colon, Comma, String, Number, True, False, Null }
    }
}
