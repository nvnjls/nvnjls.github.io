using System;
using System.Collections.Generic;
using System.IO;
using CORE.FileIO;

namespace CORE.DI
{
    /// <summary>
    /// Binds models to persisted JSON data and exposes them as singletons via the InjectionBinder.
    /// </summary>
    public class DataBinder
    {
        private readonly InjectionBinder _injectionBinder;
        private readonly Dictionary<Type, BindingInfo> _bindings = new();

        public DataBinder(InjectionBinder injectionBinder)
        {
            _injectionBinder = injectionBinder ?? throw new ArgumentNullException(nameof(injectionBinder));
        }

        public DataBindExpression<T> Bind<T>() where T : class, new()
        {
            return new DataBindExpression<T>(this);
        }

        public void SaveAll()
        {
            foreach (var kvp in _bindings)
            {
                Save(kvp.Key, kvp.Value);
            }
        }

        private void Save(Type type, BindingInfo info)
        {
            if (info?.Instance == null)
                return;

            var (folder, file) = SplitPath(info.Path);
            LocalDataIO.EncryptAndSave(info.Instance, folder, file);
        }

        private (string folder, string file) SplitPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentNullException(nameof(path));

            var folder = Path.GetDirectoryName(path);
            var file = Path.GetFileName(path);
            if (string.IsNullOrEmpty(folder))
            {
                folder = ".";
            }
            return (folder.Replace("\\", "/"), file);
        }

        private object LoadModel(Type modelType, string path)
        {
            var (folder, file) = SplitPath(path);
            var local = LocalDataIO.DecryptAndLoad(modelType, folder, file);
            if (local != null)
            {
                return local;
            }

            var fromResources = LocalDataIO.LoadDefault(modelType, path);
            if (fromResources != null)
            {
                return fromResources;
            }

            return Activator.CreateInstance(modelType);
        }

        private class BindingInfo
        {
            public string Path { get; set; }
            public object Instance { get; set; }
        }

        public class DataBindExpression<T> where T : class, new()
        {
            private readonly DataBinder _binder;

            public DataBindExpression(DataBinder binder)
            {
                _binder = binder;
            }

            public void ToDataAt(string path)
            {
                if (string.IsNullOrWhiteSpace(path))
                    throw new ArgumentNullException(nameof(path));

                var modelType = typeof(T);
                if (_binder._bindings.ContainsKey(modelType))
                {
                    return;
                }

                var instance = (T)_binder.LoadModel(modelType, path);
                _binder._bindings[modelType] = new BindingInfo { Path = path, Instance = instance };
                _binder._injectionBinder.BindSingleton(modelType, instance);
            }
        }
    }
}
