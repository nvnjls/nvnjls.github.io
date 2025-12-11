using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Linq.Expressions;

namespace CORE.DI
{
    internal static class ReflectionHelper
    {
        internal static readonly ConcurrentDictionary<Type, PropertyInfo[]> PropertiesCache = new();
        internal static readonly ConcurrentDictionary<Type, FieldInfo[]> FieldsCache = new();
        private static readonly ConcurrentDictionary<PropertyInfo, Action<object, object>> SettersCache = new();
        private static readonly ConcurrentDictionary<FieldInfo, Action<object, object>> FieldSettersCache = new();
        private static readonly ConcurrentDictionary<Type, Func<object>> DefaultConstructorCache = new();

        internal static object CreateInstance(Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            var activator = DefaultConstructorCache.GetOrAdd(type, CreateActivator);
            return activator();
        }

        internal static Action<object, object> GetSetter(PropertyInfo property)
        {
            if (property == null)
            {
                throw new ArgumentNullException(nameof(property));
            }

            return SettersCache.GetOrAdd(property, CreateSetter);
        }

        internal static Action<object, object> GetFieldSetter(FieldInfo field)
        {
            if (field == null)
            {
                throw new ArgumentNullException(nameof(field));
            }

            return FieldSettersCache.GetOrAdd(field, CreateFieldSetter);
        }

        private static Func<object> CreateActivator(Type type)
        {
            var constructor = type.GetConstructor(Type.EmptyTypes);
            if (constructor == null)
            {
                throw new InvalidOperationException($"Type {type.Name} does not have a public parameterless constructor.");
            }

            var newExpression = Expression.New(constructor);
            var body = Expression.Convert(newExpression, typeof(object));
            return Expression.Lambda<Func<object>>(body).Compile();
        }

        private static Action<object, object> CreateSetter(PropertyInfo property)
        {
            var setMethod = property.SetMethod;
            if (setMethod == null || !setMethod.IsPublic)
            {
                throw new InvalidOperationException($"Property {property.Name} on {property.DeclaringType} must expose a public setter for injection.");
            }

            var instance = Expression.Parameter(typeof(object), "instance");
            var value = Expression.Parameter(typeof(object), "value");

            var convertedInstance = Expression.Convert(instance, property.DeclaringType);
            var convertedValue = Expression.Convert(value, property.PropertyType);

            var body = Expression.Assign(Expression.Property(convertedInstance, property), convertedValue);
            return Expression.Lambda<Action<object, object>>(body, instance, value).Compile();
        }

        private static Action<object, object> CreateFieldSetter(FieldInfo field)
        {
            var instance = Expression.Parameter(typeof(object), "instance");
            var value = Expression.Parameter(typeof(object), "value");

            var convertedInstance = Expression.Convert(instance, field.DeclaringType);
            var convertedValue = Expression.Convert(value, field.FieldType);

            var body = Expression.Assign(Expression.Field(convertedInstance, field), convertedValue);
            return Expression.Lambda<Action<object, object>>(body, instance, value).Compile();
        }
    }
}
