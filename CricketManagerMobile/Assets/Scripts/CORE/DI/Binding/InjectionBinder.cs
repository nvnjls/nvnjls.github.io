using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CORE.DI
{

    public class InjectionBinder
    {
        private readonly Dictionary<Type, Binding> _bindings = new();
        public System.Collections.Generic.IEnumerable<Type> BoundTypes => _bindings.Keys;

        public void BindSingleton<TBase, TImplementation>()
            where TImplementation : TBase
        {
            ValidateImplementation<TImplementation>();
            _bindings[typeof(TBase)] = Binding.Singleton(() => ReflectionHelper.CreateInstance(typeof(TImplementation)));
        }

        public void BindSingleton<TBase>(TBase instance)
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            _bindings[typeof(TBase)] = Binding.Singleton(() => instance);
        }

        public void BindSingleton(Type baseType, object instance)
        {
            if (baseType == null) throw new ArgumentNullException(nameof(baseType));
            if (instance == null) throw new ArgumentNullException(nameof(instance));
            _bindings[baseType] = Binding.Singleton(() => instance);
        }

        public void BindTransient<TBase, TImplementation>()
            where TImplementation : TBase
        {
            ValidateImplementation<TImplementation>();
            _bindings[typeof(TBase)] = Binding.Transient(() => ReflectionHelper.CreateInstance(typeof(TImplementation)));
        }

        public void BindSingleton(Type baseType, Type implementationType)
        {
            if (baseType == null) throw new ArgumentNullException(nameof(baseType));
            if (implementationType == null) throw new ArgumentNullException(nameof(implementationType));
            ValidateImplementation(implementationType);
            _bindings[baseType] = Binding.Singleton(() => ReflectionHelper.CreateInstance(implementationType));
        }

        public void BindTransient(Type baseType, Type implementationType)
        {
            if (baseType == null) throw new ArgumentNullException(nameof(baseType));
            if (implementationType == null) throw new ArgumentNullException(nameof(implementationType));
            ValidateImplementation(implementationType);
            _bindings[baseType] = Binding.Transient(() => ReflectionHelper.CreateInstance(implementationType));
        }

        public bool IsBound<T>()
        {
            return _bindings.ContainsKey(typeof(T));
        }

        public bool IsBound(Type type)
        {
            return _bindings.ContainsKey(type);
        }

        public T Resolve<T>()
        {
            return (T)Resolve(typeof(T));
        }

        public object Resolve(Type interfaceType)
        {
            if (interfaceType == null)
            {
                throw new ArgumentNullException(nameof(interfaceType));
            }

            if (!_bindings.TryGetValue(interfaceType, out Binding binding))
            {
                throw new InvalidOperationException($"Service of type {interfaceType.Name} is not registered.");
            }

            if (binding.BindingType == BindingType.Singleton)
            {
                binding.SingletonInstance ??= binding.Factory();
                return binding.SingletonInstance;
            }

            return binding.Factory();
        }

        public void InjectPropertiesInto(object instance)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            Type instanceType = instance.GetType();

            if (!ReflectionHelper.PropertiesCache.TryGetValue(instanceType, out PropertyInfo[] properties))
            {
                properties = instanceType
                    .GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .Where(p => Attribute.IsDefined(p, typeof(Inject)))
                    .ToArray();

                ReflectionHelper.PropertiesCache[instanceType] = properties;
            }

            foreach (PropertyInfo property in properties)
            {
                try
                {
                    object value = Resolve(property.PropertyType);
                    if (value == null)
                    {
                        throw new InvalidOperationException($"No binding found for {property.PropertyType}");
                    }

                    ReflectionHelper.GetSetter(property).Invoke(instance, value);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to inject property {property.Name} on {instance.GetType()}: {ex.Message}");
                }
            }

            if (!ReflectionHelper.FieldsCache.TryGetValue(instanceType, out FieldInfo[] fields))
            {
                fields = instanceType
                    .GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .Where(f => Attribute.IsDefined(f, typeof(Inject)))
                    .ToArray();

                ReflectionHelper.FieldsCache[instanceType] = fields;
            }

            foreach (FieldInfo field in fields)
            {
                try
                {
                    object value = Resolve(field.FieldType);
                    if (value == null)
                    {
                        throw new InvalidOperationException($"No binding found for {field.FieldType}");
                    }

                    ReflectionHelper.GetFieldSetter(field).Invoke(instance, value);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to inject field {field.Name} on {instance.GetType()}: {ex.Message}");
                }
            }
        }

        private static void ValidateImplementation<TImplementation>()
        {
            if (typeof(TImplementation).IsAbstract)
            {
                throw new InvalidOperationException($"TImplementation {typeof(TImplementation).Name} must be a concrete class.");
            }
        }

        private static void ValidateImplementation(Type implementationType)
        {
            if (implementationType == null)
            {
                throw new ArgumentNullException(nameof(implementationType));
            }

            if (implementationType.IsAbstract)
            {
                throw new InvalidOperationException($"Implementation type {implementationType.Name} must be a concrete class.");
            }
        }

    }

    public class Binding
    {
        public BindingType BindingType { get; }
        public Func<object> Factory { get; }
        public object SingletonInstance { get; set; }

        private Binding(BindingType bindingType, Func<object> factory)
        {
            BindingType = bindingType;
            Factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        public static Binding Singleton(Func<object> factory) => new(BindingType.Singleton, factory);
        public static Binding Transient(Func<object> factory) => new(BindingType.Transient, factory);
    }


    /// <summary>
    /// Used for dependency injection from CORE
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class Inject : Attribute
    {

    }

    public enum BindingType
    {
        /// <summary>
        /// non static singleton, only one exist in Container but other instances can present outside DI injection 
        /// </summary>
        Singleton,

        /// <summary>
        /// create a new object of type everytime it is injected
        /// </summary>
        Transient
    }
}
