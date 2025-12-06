using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace Utils.DI
{
    internal static class ReflectionHelper
    {
        internal static readonly ConcurrentDictionary<Type, PropertyInfo[]> PropertiesCache = new();
        private static readonly ConcurrentDictionary<PropertyInfo, Action<object, object>> SettersCache = new();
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
    }
}

