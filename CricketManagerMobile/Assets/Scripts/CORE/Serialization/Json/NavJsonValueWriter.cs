using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace CORE.Serialization.Json
{
    /// <summary>
    /// Root writer for JSON output.
    /// </summary>
    internal sealed partial class NavJsonValueWriter
    {
        private const int MaxDepth = 256;
        private readonly StringBuilder _builder = new();
        private readonly bool _pretty;
        private readonly string _indent;
        private readonly HashSet<object> _visited = new(ReferenceEqualityComparer.Instance);

        public NavJsonValueWriter(bool prettyPrint, string indent)
        {
            _pretty = prettyPrint;
            _indent = string.IsNullOrEmpty(indent) ? "  " : indent;
        }

        public void SerializeValue(object value, int depth)
        {
            EnsureDepth(depth);
            switch (value)
            {
                case null:
                    _builder.Append("null");
                    break;
                case DateTime dt:
                    SerializeString(dt.ToString("o"));
                    break;
                case string s:
                    SerializeString(s);
                    break;
                case Enum e:
                    SerializeString(e.ToString());
                    break;
                case bool b:
                    _builder.Append(b ? "true" : "false");
                    break;
                case IConvertible conv when conv.GetTypeCode() is >= TypeCode.SByte and <= TypeCode.Decimal:
                    _builder.Append(Convert.ToString(conv, System.Globalization.CultureInfo.InvariantCulture));
                    break;
                case IDictionary dict:
                    SerializeDictionary(dict, depth);
                    break;
                case IList list:
                    SerializeArray(list, depth);
                    break;
                default:
                    SerializeObject(value, depth);
                    break;
            }
        }

        public override string ToString() => _builder.ToString();

        private void WriteNewLine(int depth)
        {
            if (!_pretty) return;
            _builder.Append('\n');
            for (int i = 0; i < depth; i++) _builder.Append(_indent);
        }

        private void GuardCycles(object obj)
        {
            if (obj == null) return;
            if (!_visited.Add(obj))
            {
                throw new InvalidOperationException("Circular reference detected during JSON serialization.");
            }
        }

        private static void EnsureDepth(int depth)
        {
            if (depth > MaxDepth) throw new InvalidOperationException($"JSON serialization exceeded max depth {MaxDepth}.");
        }

        private sealed class ReferenceEqualityComparer : IEqualityComparer<object>
        {
            public static readonly ReferenceEqualityComparer Instance = new ReferenceEqualityComparer();
            public new bool Equals(object x, object y) => ReferenceEquals(x, y);
            public int GetHashCode(object obj) => obj == null ? 0 : RuntimeHelpers.GetHashCode(obj);
        }
    }
}
