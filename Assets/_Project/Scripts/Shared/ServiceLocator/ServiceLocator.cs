using System;
using System.Collections.Generic;

namespace Shared.SL
{
    public class ServiceLocator : IServiceLocator
    {
        private readonly Dictionary<Type, IService> _services = new();
        private readonly IServiceLocator _parent;

        private bool _disposed;

        public ServiceLocator()
        {
        }

        public ServiceLocator(IServiceLocator parent)
        {
            _parent = parent;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            foreach (var service in _services.Values)
                if (service is IDisposable disposable)
                    disposable.Dispose();

            _services.Clear();
        }

        public T TryGetService<T>() where T : class, IService
        {
            var type = typeof(T);

            if (_services.TryGetValue(type, out var service)) return service as T;

            return _parent?.TryGetService<T>();
        }

        public void Register<T>(T instance) where T : class, IService
        {
            var type = typeof(T);

            if (_services.ContainsKey(type)) return;

            _services.Add(type, instance);
        }

        public IServiceLocator CreateChild()
        {
            return new ServiceLocator(this);
        }
    }
}