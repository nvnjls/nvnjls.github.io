using System;

namespace CORE.Serialization.Json
{
    /// <summary>
    /// NavJson - Lightweight JSON utilities crafted for the CasualBlock SDK. Author: Naveen.
    /// </summary>
    public static class NavJson
    {
        private const string DefaultIndent = "  ";

        /// <summary>
        /// Deserialize JSON into a strongly-typed object.
        /// </summary>
        public static T FromJson<T>(string json) => Deserialize<T>(json);
        public static object FromJson(string json, Type type) => NavJsonParser.Deserialize(json, type);

        /// <summary>
        /// Serialize an object into compact JSON.
        /// </summary>
        public static string ToJson(object obj) => Serialize(obj, prettyPrint: false, indent: DefaultIndent);

        /// <summary>
        /// Pretty-print JSON by deserializing then reserializing with indentation.
        /// </summary>
        public static string PrettyPrint<T>(string json, string indent = DefaultIndent) =>
            Serialize(FromJson<T>(json), prettyPrint: true, indent: indent);

        /// <summary>
        /// Low-level generic deserialization entry point.
        /// </summary>
        public static T Deserialize<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return default;
            }

            return NavJsonParser.Parse<T>(json);
        }

        /// <summary>
        /// Low-level serialization entry point.
        /// </summary>
        public static string Serialize(object obj, bool prettyPrint, string indent = DefaultIndent) =>
            NavJsonSerializer.Serialize(obj, prettyPrint, indent);
    }
}
