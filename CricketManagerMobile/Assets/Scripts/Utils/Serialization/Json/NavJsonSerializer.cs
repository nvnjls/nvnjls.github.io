using System;

namespace Utils.Serialization.Json
{
    /// <summary>
    /// Entry point for NavJson serialization.
    /// </summary>
    internal static class NavJsonSerializer
    {
        public static string Serialize(object obj, bool prettyPrint, string indent)
        {
            var serializer = new NavJsonValueWriter(prettyPrint, indent);
            serializer.SerializeValue(obj, 0);
            return serializer.ToString();
        }
    }
}
