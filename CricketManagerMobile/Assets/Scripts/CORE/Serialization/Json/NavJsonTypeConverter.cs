using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace CORE.Serialization.Json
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

            var nullableUnderlying = Nullable.GetUnderlyingType(targetType);
            if (nullableUnderlying == typeof(DateTime))
            {
                return ConvertToType(value, typeof(DateTime));
            }

            if (targetType == typeof(DateTime))
            {
                if (value is string s &&
                    DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
                {
                    return parsed;
                }

                return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
            }

            if (targetType.IsPrimitive || targetType == typeof(decimal))
            {
                return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
            }

            if (targetType.IsArray && value is System.Collections.IList arrVal)
            {
                var elementType = targetType.GetElementType();
                var arr = Array.CreateInstance(elementType, arrVal.Count);
                for (var i = 0; i < arrVal.Count; i++)
                {
                    arr.SetValue(ConvertToType(arrVal[i], elementType), i);
                }

                return arr;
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

            if (typeof(System.Collections.IDictionary).IsAssignableFrom(targetType) && targetType.IsGenericType && value is Dictionary<string, object> dictObj)
            {
                var args = targetType.GetGenericArguments();
                var keyType = args[0];
                var valType = args[1];
                var genericDict = (System.Collections.IDictionary)Activator.CreateInstance(targetType);
                foreach (var kvp in dictObj)
                {
                    var key = ConvertToType(kvp.Key, keyType);
                    var val = ConvertToType(kvp.Value, valType);
                    genericDict.Add(key, val);
                }

                return genericDict;
            }

            if (value is Dictionary<string, object> dict)
            {
                var instance = Activator.CreateInstance(targetType);
                var props = targetType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var setMembers = new HashSet<string>();
                foreach (var prop in props)
                {
                    if (!prop.CanWrite) continue;
                    if (prop.GetIndexParameters().Length > 0) continue;
                    if (prop.GetCustomAttribute<NavJsonIgnoreAttribute>() != null) continue;
                    if (dict.TryGetValue(prop.Name, out var propVal))
                    {
                        var converted = ConvertToType(propVal, prop.PropertyType);
                        prop.SetValue(instance, converted);
                        setMembers.Add(prop.Name);
                    }
                }

                var fields = targetType.GetFields(BindingFlags.Public | BindingFlags.Instance);
                foreach (var field in fields)
                {
                    if (setMembers.Contains(field.Name)) continue;
                    if (field.GetCustomAttribute<NavJsonIgnoreAttribute>() != null) continue;
                    if (dict.TryGetValue(field.Name, out var fieldVal))
                    {
                        var converted = ConvertToType(fieldVal, field.FieldType);
                        field.SetValue(instance, converted);
                    }
                }

                return instance;
            }

            return value;
        }
    }
}
