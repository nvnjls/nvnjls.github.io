using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Utils.DI
{

    public class InjectionBinder
    {
        private readonly Dictionary<Type, Binding> _bindings = new();

        public void BindSingleton<TInterface, TImplementation>()
            where TImplementation : TInterface
        {
            ValidateImplementation<TImplementation>();
            _bindings[typeof(TInterface)] = Binding.Singleton(() => ReflectionHelper.CreateInstance(typeof(TImplementation)));
        }

        public void BindSingleton<TInterface>(TInterface instance)
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            _bindings[typeof(TInterface)] = Binding.Singleton(() => instance);
        }

        public void BindTransient<TInterface, TImplementation>()
            where TImplementation : TInterface
        {
            ValidateImplementation<TImplementation>();
            _bindings[typeof(TInterface)] = Binding.Transient(() => ReflectionHelper.CreateInstance(typeof(TImplementation)));
        }

        public T Resolve<T>()
        {
            return (T)Resolve(typeof(T));
        }

        public void InjectPropertiesInto(object instance)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            Type instanceType = instance.GetType();

            if (!ReflectionHelper.PropertiesCache.TryGetValue(instanceType, out PropertyInfo[] properties))
            {
                properties = instanceType
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => Attribute.IsDefined(p, typeof(Dependency)))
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
        }

        private object Resolve(Type interfaceType)
        {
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

        private static void ValidateImplementation<TImplementation>()
        {
            if (typeof(TImplementation).IsAbstract)
            {
                throw new InvalidOperationException($"TImplementation {typeof(TImplementation).Name} must be a concrete class.");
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
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class Dependency : Attribute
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
