using System;

namespace CORE.Serialization.Json
{
    /// <summary>
    /// Entry point for NavJson parsing.
    /// </summary>
    internal static class NavJsonParser
    {
        public static T Parse<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return default;
            }

            var parser = new NavJsonValueParser(json);
            var value = parser.ParseValue();
            return (T)NavJsonTypeConverter.ConvertToType(value, typeof(T));
        }

        public static object Deserialize(string json, Type targetType = null)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            var parser = new NavJsonValueParser(json);
            var value = parser.ParseValue();
            if (targetType == null)
            {
                return value;
            }

            return NavJsonTypeConverter.ConvertToType(value, targetType);
        }
    }
}
