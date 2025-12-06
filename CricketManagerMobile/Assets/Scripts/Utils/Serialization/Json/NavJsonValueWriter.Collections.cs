using System.Collections;

namespace Utils.Serialization.Json
{
    internal sealed partial class NavJsonValueWriter
    {
        private void SerializeDictionary(IDictionary obj, int depth)
        {
            GuardCycles(obj);
            _builder.Append('{');
            var first = true;
            foreach (DictionaryEntry entry in obj)
            {
                if (!first) _builder.Append(',');
                WriteNewLine(depth + 1);
                SerializeString(entry.Key.ToString());
                _builder.Append(_pretty ? ": " : ":");
                SerializeValue(entry.Value, depth + 1);
                first = false;
            }

            WriteNewLine(depth);
            _builder.Append('}');
            _visited.Remove(obj);
        }

        private void SerializeArray(IList array, int depth)
        {
            GuardCycles(array);
            _builder.Append('[');
            for (int i = 0; i < array.Count; i++)
            {
                if (i > 0) _builder.Append(',');
                WriteNewLine(depth + 1);
                SerializeValue(array[i], depth + 1);
            }

            WriteNewLine(depth);
            _builder.Append(']');
            _visited.Remove(array);
        }
    }
}
