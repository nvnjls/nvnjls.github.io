using System;
using System.Collections.Generic;
using System.Globalization;

namespace Utils.Serialization.Json
{
    /// <summary>
    /// Converts loose object graphs into typed instances.
    /// </summary>
    internal static class NavJsonTypeConverter
    {
        public static object ConvertToType(object value, Type targetType)
        {
            if (targetType == typeof(object) || value == null)
            {
                return value;
            }

            if (targetType.IsAssignableFrom(value.GetType()))
            {
                return value;
            }

            if (targetType.IsEnum)
            {
                return value is string name
                    ? Enum.Parse(targetType, name, true)
                    : Enum.ToObject(targetType, value);
            }

            if (targetType == typeof(string))
            {
                return value.ToString();
            }

            if (targetType.IsPrimitive || targetType == typeof(decimal))
            {
                return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
            }

            if (typeof(System.Collections.IList).IsAssignableFrom(targetType) && targetType.IsGenericType && value is IList<object> listObj)
            {
                var elementType = targetType.GetGenericArguments()[0];
                var list = (System.Collections.IList)Activator.CreateInstance(targetType);
                foreach (var item in listObj)
                {
                    list.Add(ConvertToType(item, elementType));
                }

                return list;
            }

            if (value is Dictionary<string, object> dict)
            {
                var instance = Activator.CreateInstance(targetType);
                var props = targetType.GetProperties();
                foreach (var prop in props)
                {
                    if (!prop.CanWrite) continue;
                    if (dict.TryGetValue(prop.Name, out var propVal))
                    {
                        var converted = ConvertToType(propVal, prop.PropertyType);
                        prop.SetValue(instance, converted);
                    }
                }

                return instance;
            }

            return value;
        }
    }
}
