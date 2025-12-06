using System.Reflection;

namespace Utils.Serialization.Json
{
    internal sealed partial class NavJsonValueWriter
    {
        private void SerializeObject(object obj, int depth)
        {
            GuardCycles(obj);
            var props = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            _builder.Append('{');
            var first = true;
            foreach (var prop in props)
            {
                if (!prop.CanRead || prop.GetIndexParameters().Length > 0) continue;
                if (prop.GetCustomAttribute<NavJsonIgnoreAttribute>() != null) continue;
                if (!first) _builder.Append(',');
                WriteNewLine(depth + 1);
                SerializeString(prop.Name);
                _builder.Append(_pretty ? ": " : ":");
                SerializeValue(prop.GetValue(obj), depth + 1);
                first = false;
            }

            WriteNewLine(depth);
            _builder.Append('}');
            _visited.Remove(obj);
        }

        private void SerializeString(string str)
        {
            _builder.Append('\"');
            foreach (var c in str)
            {
                _builder.Append(c switch
                {
                    '"' => "\\\"",
                    '\\' => "\\\\",
                    '\b' => "\\b",
                    '\f' => "\\f",
                    '\n' => "\\n",
                    '\r' => "\\r",
                    '\t' => "\\t",
                    _ when c < 32 || c > 126 => "\\u" + ((int)c).ToString("x4"),
                    _ => c.ToString()
                });
            }

            _builder.Append('\"');
        }
    }
}
